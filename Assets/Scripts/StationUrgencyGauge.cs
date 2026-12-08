using UnityEngine;

[DisallowMultipleComponent]
public sealed class StationUrgencyGauge : MonoBehaviour
{
    [SerializeField, Range(0f, 100f)] private float startValue = 20f;
    [SerializeField, Min(0f)] private float increasePerMeter = 0.7f;
    [SerializeField, Min(0f)] private float increasePerIdleSecond = 0.08f;
    [SerializeField, Min(0f)] private float increasePerFallMeter = 5f;
    public float Value { get; private set; }
    private Vector3 previousPosition;
    private GUIStyle labelStyle;
    private Font japaneseFont;
    private CharacterController controller;
    private bool airborne;
    private float fallStartHeight;

    private void Awake()
    {
        Value = Mathf.Clamp(startValue, 0f, 100f);
        previousPosition = transform.position;
        controller = GetComponent<CharacterController>();
    }

    // Repositioning for a hiding place is not travelled distance or a fall.
    public void ResetMovementTracking() { previousPosition = transform.position; airborne = false; }

    // Called once after the player has moved, before resolving a pending clear.
    public void Advance(float deltaTime)
    {
        Vector3 current = transform.position;
        Vector3 delta = current - previousPosition;
        float fallIncrease = UpdateFall(previousPosition, current);
        previousPosition = current;
        delta.y = 0f;
        float distance = delta.magnitude;
        float increase = distance > 0.0001f
            ? distance * Mathf.Max(0f, increasePerMeter) * StairMultiplier(delta)
            : Mathf.Max(0f, deltaTime) * Mathf.Max(0f, increasePerIdleSecond);
        Value = Mathf.Clamp(Value + increase + fallIncrease, 0f, 100f);
    }

    private float UpdateFall(Vector3 previous, Vector3 current)
    {
        if (controller == null) return 0f;
        if (!controller.isGrounded)
        {
            if (!airborne) { airborne = true; fallStartHeight = Mathf.Max(previous.y, current.y); }
            else fallStartHeight = Mathf.Max(fallStartHeight, current.y);
            return 0f;
        }
        if (!airborne) return 0f;
        airborne = false;
        float height = Mathf.Max(0f, fallStartHeight - current.y);
        // Normal stair treads and small steps are not high falls; qualifying falls add their full height.
        float minimum = (controller.stepOffset + controller.skinWidth) * Mathf.Abs(transform.lossyScale.y);
        return height > minimum ? height * Mathf.Max(0f, increasePerFallMeter) : 0f;
    }

    private float StairMultiplier(Vector3 movement)
    {
        // Probe beneath the centre of the feet, so adjacent floors and landings are not stair zones.
        Vector3 feet = controller != null
            ? transform.TransformPoint(controller.center) - Vector3.up * (controller.height * Mathf.Abs(transform.lossyScale.y) * .5f)
            : transform.position;
        RaycastHit[] hits = Physics.RaycastAll(feet + Vector3.up * .35f, Vector3.down, 1.0f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        float nearest = float.PositiveInfinity;
        StationStaircase staircase = null;
        foreach (var hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform)) continue;
            var candidate = hit.collider.GetComponentInParent<StationStaircase>();
            // Prefer a non-stair surface when a landing and the top tread coincide.
            if (hit.distance < nearest - .002f ||
                (Mathf.Abs(hit.distance - nearest) <= .002f && candidate == null))
            {
                nearest = hit.distance;
                staircase = candidate;
            }
        }
        return staircase != null && staircase.isActiveAndEnabled ? staircase.Multiplier(movement) : 1f;
    }

    public void Recover(float amount)
    {
        Value = Mathf.Clamp(Value - Mathf.Max(0f, amount), 0f, 100f);
    }

    public void AddCollision(float amount)
    {
        Value = Mathf.Clamp(Value + Mathf.Max(0f, amount), 0f, 100f);
    }

    private void OnGUI()
    {
        if (labelStyle == null)
        {
            japaneseFont = Font.CreateDynamicFontFromOSFont(new[] { "Yu Gothic", "Meiryo", "Arial Unicode MS" }, 20);
            labelStyle = new GUIStyle(GUI.skin.label)
            {
                font = japaneseFont,
                fontSize = 20,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(0, 0, 0, 0),
                clipping = TextClipping.Overflow
            };
            labelStyle.normal.textColor = Color.white;
        }

        // Shrink the overlay for a small Game view, keeping both the label and bar on screen.
        float scale = Mathf.Min(1f, Screen.width / 280f, Screen.height / 160f);
        Matrix4x4 oldMatrix = GUI.matrix;
        float x = (Screen.width - 250f * scale) * 0.5f;
        GUI.matrix = oldMatrix * Matrix4x4.Translate(new Vector3(x, 8f * scale, 0f))
            * Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        GUI.Box(new Rect(0, 0, 250, 72), GUIContent.none);
        GUI.Label(new Rect(8, 2, 230, 34), $"便意  {Value:F1} / 100", labelStyle);
        GUI.Box(new Rect(8, 41, 230, 17), GUIContent.none);
        Color oldColor = GUI.color;
        GUI.color = Value >= 80f ? Color.red : new Color(1f, .75f, .1f);
        GUI.DrawTexture(new Rect(10, 43, 226 * (Value / 100f), 13), Texture2D.whiteTexture);
        GUI.color = oldColor;
        GUI.matrix = oldMatrix;
    }
}


