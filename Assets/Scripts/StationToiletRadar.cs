using UnityEngine;
[DisallowMultipleComponent]
public sealed class StationToiletRadar : MonoBehaviour
{
    [SerializeField] private Texture2D icon;
    [SerializeField, Min(0f)] private float displaySeconds = 10f;
    [SerializeField, Min(1f)] private float iconSize = 40f;
    [SerializeField, Min(1f)] private float minimumIconSize = 20f;
    [SerializeField, Min(0f)] private float nearDistance = 5f;
    [SerializeField, Min(0f)] private float farDistance = 50f;
    [SerializeField, Min(0f)] private float screenMargin = 12f;
    private StationToiletEntrance target;
    private float remaining;
    private StationClearState state;
    public StationToiletEntrance Target => remaining > 0f ? target : null;
    private void Awake() { state = GetComponent<StationClearState>(); }
    public bool Activate()
    {
        if (state == null || state.IsCleared || state.IsFailed || icon == null) return false;
        StationToiletEntrance nearest = null;
        float distance = float.PositiveInfinity;
        foreach (var entry in FindObjectsByType<StationToiletEntrance>(FindObjectsSortMode.None))
        {
            float d = (entry.transform.position - transform.position).sqrMagnitude;
            if (d < distance) { distance = d; nearest = entry; }
        }
        if (nearest == null) return false;
        target = nearest;
        remaining = Mathf.Max(.01f, displaySeconds);
        return true;
    }
    private void Update() { Advance(Time.deltaTime); }
    public void Advance(float deltaTime)
    {
        if (state == null || state.IsCleared || state.IsFailed) { remaining = 0f; target = null; return; }
        if (remaining > 0f) remaining = Mathf.Max(0f, remaining - Mathf.Max(0f, deltaTime));
        if (remaining <= 0f) target = null;
    }
    public float IconSizeAtDistance(float distance)
    {
        float largest = Mathf.Max(1f, iconSize);
        float smallest = Mathf.Clamp(minimumIconSize, 1f, largest);
        float near = Mathf.Max(0f, nearDistance);
        float far = Mathf.Max(near + .01f, farDistance);
        return Mathf.Lerp(largest, smallest, Mathf.InverseLerp(near, far, Mathf.Max(0f, distance)));
    }
    private void OnGUI()
    {
        if (Target == null || icon == null || Camera.main == null) return;
        Camera cam = Camera.main;
        Vector3 point = cam.WorldToScreenPoint(target.transform.position);
        float size = Mathf.Max(1f, Mathf.Min(IconSizeAtDistance(Vector3.Distance(cam.transform.position, target.transform.position)), Screen.width, Screen.height));
        float margin = Mathf.Max(0f, screenMargin);
        float half = size * .5f;
        float minX = Mathf.Min(half + margin, Screen.width * .5f), maxX = Screen.width - minX;
        float minY = Mathf.Min(half + margin, Screen.height * .5f), maxY = Screen.height - minY;
        Vector2 center = new Vector2(Screen.width * .5f, Screen.height * .5f);
        Vector2 p = new Vector2(point.x, point.y);
        if (point.z <= 0f) p = center - (p - center);
        Vector2 v = p - center;
        if (point.z <= 0f && v.sqrMagnitude < .01f) v = Vector2.down;
        if (point.z <= 0f || p.x < minX || p.x > maxX || p.y < minY || p.y > maxY)
        {
            float sx = Mathf.Abs(v.x) > .0001f ? (maxX - center.x) / Mathf.Abs(v.x) : float.PositiveInfinity;
            float sy = Mathf.Abs(v.y) > .0001f ? (maxY - center.y) / Mathf.Abs(v.y) : float.PositiveInfinity;
            p = center + v * Mathf.Min(sx, sy);
        }
        GUI.DrawTexture(new Rect(p.x - half, Screen.height - p.y - half, size, size), icon, ScaleMode.ScaleToFit, true);
    }
}
