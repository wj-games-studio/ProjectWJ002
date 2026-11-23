using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(StationUrgencyGauge), typeof(StationClearState))]
public sealed class StationItemSlot : MonoBehaviour
{
    [SerializeField, Min(.1f)] private float pickupDistance = 2f;
    private StationPickup held;
    private StationUrgencyGauge gauge;
    private StationClearState state;
    private StationToiletRadar radar;
    private GUIStyle style;
    private Font japaneseFont;
    public bool HasItem => held != null;

    private void Awake() { gauge = GetComponent<StationUrgencyGauge>(); state = GetComponent<StationClearState>(); radar = GetComponent<StationToiletRadar>(); }
    private bool Playing => state != null && !state.IsCleared && !state.IsFailed && gauge != null && gauge.Value < 100f;

    private void Update()
    {
        // The camera relocks in LateUpdate; reject the click while unlocked and on an Escape frame.
        if (!Playing || Cursor.lockState != CursorLockMode.Locked || Input.GetKeyDown(KeyCode.Escape)) return;
        if (Input.GetMouseButtonDown(0)) TryPickUp();
        if (Input.GetMouseButtonDown(1)) TryUse();
    }

    public bool TryPickUp()
    {
        if (!Playing || held != null) return false;
        StationPickup closest = null;
        float maxDistance = Mathf.Max(.1f, pickupDistance);
        float nearest = maxDistance * maxDistance;
        foreach (var item in FindObjectsByType<StationPickup>(FindObjectsSortMode.None))
        {
            float distance = (item.transform.position - transform.position).sqrMagnitude;
            if (distance <= nearest) { closest = item; nearest = distance; }
        }
        if (closest == null) return false;
        held = closest;
        closest.gameObject.SetActive(false);
        return true;
    }

    public bool TryUse()
    {
        if (!Playing || held == null) return false;
        if (!held.Use(gauge, radar)) return false;
        held = null;
        return true;
    }

    private void OnGUI()
    {
        if (style == null)
        {
            japaneseFont = Font.CreateDynamicFontFromOSFont(new[] { "Yu Gothic", "Meiryo", "Arial Unicode MS" }, 20);
            style = new GUIStyle(GUI.skin.box) { font = japaneseFont, fontSize = 20, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(10, 4, 3, 3) };
            style.normal.textColor = Color.white;
        }
        float scale = Mathf.Min(1f, Screen.width / 420f, Screen.height / 210f);
        var old = GUI.matrix;
        GUI.matrix = old * Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        GUI.Box(new Rect(12, 75, 390, 68), HasItem ? "所持：" + held.DisplayName + "\n左クリック：拾う　右クリック：使う" : "所持：なし\n左クリック：拾う　右クリック：使う", style);
        GUI.matrix = old;
    }
}
