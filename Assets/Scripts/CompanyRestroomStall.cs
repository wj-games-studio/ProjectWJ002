using UnityEngine;

// Scene-specific cubicle state. Doors and goal triggers remain attached to their original stall.
public sealed class CompanyRestroomStall : MonoBehaviour
{
    public int floor;
    public Transform door;
    public StationClearTrigger clearTrigger;
    public Renderer statusRenderer;
    public TextMesh statusText;
    static Font statusFont;
    public bool IsAvailable { get; private set; }
    Vector3 closedPosition;
    Quaternion closedRotation;
    void Awake() { if (door != null) { closedPosition = door.localPosition; closedRotation = door.localRotation; } SetAvailable(false); }
    public void SetAvailable(bool value)
    {
        IsAvailable = value;
        if (clearTrigger != null) clearTrigger.SetAvailable(value);
        if (door != null) { door.localPosition = closedPosition + (value ? new Vector3(-1f, 0f, 1f) : Vector3.zero); door.localRotation = closedRotation * (value ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.identity); }
        if (statusRenderer != null) statusRenderer.material.color = value ? Color.green : Color.red;
        if (statusText != null) { if (statusFont == null) statusFont = Font.CreateDynamicFontFromOSFont(new[] { "Yu Gothic", "Meiryo", "Arial Unicode MS" }, 36); statusText.font = statusFont; statusText.GetComponent<Renderer>().material = statusFont.material; statusText.text = value ? "空き" : "使用中"; statusText.color = value ? Color.green : Color.red; }
    }
}

