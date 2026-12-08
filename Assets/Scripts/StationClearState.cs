using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(StationUrgencyGauge))]
public sealed class StationClearState : MonoBehaviour
{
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
            SceneManager.LoadScene(gameObject.scene.name);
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
            messageStyle = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 26, font = japaneseFont };
            messageStyle.normal.textColor = Color.white;
        }
        string message = IsFailed ? "失敗\nRキー：リトライ" : "ステージクリア\nRキー：リトライ";
        GUI.Box(new Rect((Screen.width - 360f) / 2f, (Screen.height - 90f) / 2f, 360f, 90f), message, messageStyle);
    }
}

