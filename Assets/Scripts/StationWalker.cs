using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class StationWalker : MonoBehaviour
{
    public float speed = 4f;
    public float turnSpeed = 12f;
    [Min(0f)] public float dashSpeed = 7f;
    [Range(0f, 99f)] public float dashSlowdownStart = 60f;
    [Range(0.01f, 99.99f)] public float dashUnavailableAt = 80f;
    CharacterController controller;
    Transform cameraTransform;
    StationUrgencyGauge gauge;

    void Awake() {
        controller = GetComponent<CharacterController>();
        gauge = GetComponent<StationUrgencyGauge>();
    }
    void Start() {
        if (Camera.main != null) cameraTransform = Camera.main.transform;
    }
    void Update() {
        Move(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")),
            Input.GetKey(KeyCode.LeftShift), Time.deltaTime);
    }

    // This uses the same camera-relative direction and collision-resolved movement for walking and dashing.
    public void Move(Vector2 input, bool dashHeld, float deltaTime) {
        Vector3 forward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
        forward.y = 0; forward.Normalize();
        Vector3 right = new Vector3(forward.z, 0, -forward.x);
        Vector3 movement = Vector3.ClampMagnitude(right * input.x + forward * input.y, 1f);
        if (movement.sqrMagnitude > .001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(movement), turnSpeed * deltaTime);
        float currentSpeed = speed;
        float urgency = gauge != null ? gauge.Value : 0f;
        float unavailable = Mathf.Clamp(dashUnavailableAt, .01f, 99.99f);
        float slowdown = Mathf.Clamp(dashSlowdownStart, 0f, unavailable);
        if (dashHeld && movement.sqrMagnitude > .001f && urgency < unavailable) {
            float t = slowdown < unavailable ? Mathf.InverseLerp(slowdown, unavailable, urgency) : 0f;
            currentSpeed = Mathf.Lerp(Mathf.Max(speed, dashSpeed), speed, t);
        }
        controller.Move((movement * currentSpeed + Vector3.down * 3f) * deltaTime);
    }
    void OnGUI() {
        GUI.Box(new Rect(12, 12, 390, 55), "WASD: Move   Shift: Dash   Mouse: Camera   Esc: Cursor\nReach the OPEN stall. Click to capture cursor.");
    }
}
