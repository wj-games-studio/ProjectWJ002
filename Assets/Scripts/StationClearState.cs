using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(StationUrgencyGauge))]
public sealed class StationClearState : MonoBehaviour
{
    // Explicit order is independent of the scenes' order in Build Settings.
    private static readonly string[] StageOrder = {
        "StationRedesignPrototype", "SchoolPrototype", "RyokanPrototype", "SkiPrototype",
        "CompanyPrototype", "NightTrainPrototype", "DemonCastlePrototype", "ShoppingMallPrototype",
        "SpaceStationPrototype", "HauntedMazePrototype"
    };
    public bool IsCleared { get; private set; }
    public bool IsFailed { get; private set; }
    private bool clearRequested;
    private StationUrgencyGauge gauge;
    private GUIStyle messageStyle;
    private Font japaneseFont;

    private void Awake() { gauge = GetComponent<StationUrgencyGauge>(); }

    public void Clear()
    {
        if (!IsCleared && !IsFailed) clearRequested = true;
    }

    // Capture uses the same failure screen and retry as a full urgency gauge.
    public void Fail() { if (IsCleared || IsFailed) return; clearRequested = false; IsFailed = true; }

    private void Update()
    {
        if ((IsCleared || IsFailed) && Input.GetKeyDown(KeyCode.R))
        {
            RetryStage();
            return;
        }
        if (IsCleared && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
            TryAdvanceToNextStage();
    }

    public static bool TryGetNextScene(string currentScene, out string nextScene)
    {
        int index = System.Array.IndexOf(StageOrder, currentScene);
        nextScene = index >= 0 && index + 1 < StageOrder.Length ? StageOrder[index + 1] : null;
        return nextScene != null;
    }

    public void RetryStage() { SceneManager.LoadScene(gameObject.scene.name); }

    public bool TryAdvanceToNextStage()
    {
        if (!IsCleared || IsFailed || !TryGetNextScene(gameObject.scene.name, out string next)) return false;
        SceneManager.LoadScene(next);
        return true;
    }

    private void LateUpdate() { AdvanceFrame(Time.deltaTime); }

    // Resolve all outcomes after movement: reaching 100 wins over a clear request.
    public void AdvanceFrame(float deltaTime)
    {
        if (IsCleared || IsFailed) return;
        gauge.Advance(deltaTime);
        if (gauge.Value >= 100f) IsFailed = true;
        else if (clearRequested) IsCleared = true;
        clearRequested = false;
    }

    private void OnGUI()
    {
        if (!IsCleared && !IsFailed) return;
        if (messageStyle == null)
        {
            japaneseFont = Font.CreateDynamicFontFromOSFont(new[] { "Yu Gothic", "Meiryo", "Arial Unicode MS" }, 32);
            messageStyle = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 24, font = japaneseFont, wordWrap = true };
            messageStyle.normal.textColor = Color.white;
        }
        string message;
        if (IsFailed) message = "失敗\nRキー：このステージをリトライ";
        else if (TryGetNextScene(gameObject.scene.name, out _))
            message = "ステージクリア\nEnter：次へ　R：リトライ";
        else if (gameObject.scene.name == StageOrder[StageOrder.Length - 1])
            message = "全ステージクリア！\nRキー：このステージをリトライ";
        else message = "ステージクリア\nRキー：リトライ";
        float width = Mathf.Min(520f, Screen.width - 24f);
        messageStyle.fontSize = Mathf.Clamp(Mathf.FloorToInt(width / 21f), 14, 24);
        GUI.Box(new Rect((Screen.width - width) / 2f, (Screen.height - 100f) / 2f, width, 100f), message, messageStyle);
    }
}

