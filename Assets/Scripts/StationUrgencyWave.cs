using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(StationClearState))]
public sealed class StationUrgencyWave : MonoBehaviour
{
    [SerializeField, Min(0f)] private float minimumInterval = 15f;
    [SerializeField, Min(0f)] private float maximumInterval = 25f;
    [SerializeField, Min(0f)] private float duration = 2f;
    [SerializeField, Range(0f, 1f)] private float walkingSpeedMultiplier = .3f;
    public event System.Action WaveStarted;
    private StationClearState state;
    private float remaining;
    private bool active;
    private GUIStyle messageStyle;
    private Font japaneseFont;

    public bool IsActive => active && state != null && !state.IsCleared && !state.IsFailed;
    public float WalkingSpeedMultiplier => Mathf.Clamp01(walkingSpeedMultiplier);

    private void Awake()
    {
        state = GetComponent<StationClearState>();
        active = false;
        ScheduleNext();
    }

    private void ScheduleNext()
    {
        float low = Mathf.Max(.01f, minimumInterval);
        float high = Mathf.Max(low, maximumInterval);
        remaining = Random.Range(low, high);
    }

    // Called before player movement so the new wave takes effect in the same frame.
    public void Advance(float deltaTime)
    {
        if (state == null || state.IsCleared || state.IsFailed) return;
        float elapsed = Mathf.Max(0f, deltaTime);
        while (elapsed >= remaining)
        {
            elapsed -= remaining;
            if (active) { active = false; ScheduleNext(); }
            else { active = true; remaining = Mathf.Max(.01f, duration); WaveStarted?.Invoke(); }
        }
        remaining -= elapsed;
    }

    private void OnGUI()
    {
        if (!IsActive) return;
        if (messageStyle == null)
        {
            japaneseFont = Font.CreateDynamicFontFromOSFont(new[] { "Yu Gothic", "Meiryo", "Arial Unicode MS" }, 28);
            messageStyle = new GUIStyle(GUI.skin.box) { font = japaneseFont, fontSize = 28, alignment = TextAnchor.MiddleCenter };
            messageStyle.normal.textColor = Color.white;
        }
        float width = Mathf.Min(300f, Screen.width - 16f);
        float height = Mathf.Min(58f, Screen.height);
        GUI.Box(new Rect((Screen.width - width) * .5f, Mathf.Min(90f, Screen.height - height), width, height), "便意の波！", messageStyle);
    }
}
