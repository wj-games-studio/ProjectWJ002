using UnityEngine;
using System.Collections.Generic;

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
    StationUrgencyWave wave;
    StationClearState state;
    readonly HashSet<StationCollisionTarget> touching = new HashSet<StationCollisionTarget>();
    readonly List<StationCollisionTarget> released = new List<StationCollisionTarget>();
    bool dashingThisMove;
    public bool IsDashing { get; private set; }

    void Awake() {
        controller = GetComponent<CharacterController>();
        gauge = GetComponent<StationUrgencyGauge>();
        wave = GetComponent<StationUrgencyWave>();
        state = GetComponent<StationClearState>();
    }
    void Start() {
        if (Camera.main != null) cameraTransform = Camera.main.transform;
    }
    void Update() {
        if (wave != null) wave.Advance(Time.deltaTime);
        Move(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")),
            Input.GetKey(KeyCode.LeftShift), Time.deltaTime);
    }

    // This uses the same camera-relative direction and collision-resolved movement for walking and dashing.
    public void Move(Vector2 input, bool dashHeld, float deltaTime) {
        UpdateContactSeparation();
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
        bool waveActive = wave != null && wave.IsActive;
        if (!waveActive && dashHeld && movement.sqrMagnitude > .001f && urgency < unavailable) {
            float t = slowdown < unavailable ? Mathf.InverseLerp(slowdown, unavailable, urgency) : 0f;
            currentSpeed = Mathf.Lerp(Mathf.Max(speed, dashSpeed), speed, t);
        }
        if (waveActive) currentSpeed = speed * wave.WalkingSpeedMultiplier;
        dashingThisMove = !waveActive && dashHeld && movement.sqrMagnitude > .001f && urgency < unavailable && currentSpeed > speed + .0001f;
        Vector3 before = transform.position;
        controller.Move((movement * currentSpeed + Vector3.down * 3f) * deltaTime);
        Vector3 actualMovement = transform.position - before;
        actualMovement.y = 0f;
        IsDashing = dashingThisMove && actualMovement.sqrMagnitude > .00000001f;
        dashingThisMove = false;
    }
    void OnControllerColliderHit(ControllerColliderHit hit) {
        var target = hit.collider.GetComponentInParent<StationCollisionTarget>();
        if (target != null) RegisterImpact(target, dashingThisMove);
    }

    // A moving passenger can call this when it reaches a stationary player.
    public void RegisterImpact(StationCollisionTarget target, bool isDashing) {
        if (target == null || !target.isActiveAndEnabled || state == null || gauge == null || state.IsCleared || state.IsFailed || gauge.Value >= 100f) return;
        if (!touching.Add(target)) return;
        gauge.AddCollision(Mathf.Max(0f, isDashing ? target.dashingIncrease : target.walkingIncrease));
    }

    void UpdateContactSeparation() {
        if (touching.Count == 0) return;
        Vector3 center = transform.TransformPoint(controller.center);
        float radius = controller.radius * Mathf.Max(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.z));
        float half = Mathf.Max(0f, controller.height * Mathf.Abs(transform.lossyScale.y) * .5f - radius);
        var colliders = Physics.OverlapCapsule(center + Vector3.up * half, center - Vector3.up * half,
            radius + controller.skinWidth + .04f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        released.Clear();
        foreach (var target in touching) {
            bool near = false;
            if (target != null && target.isActiveAndEnabled) foreach (var c in colliders) {
                if (c.GetComponentInParent<StationCollisionTarget>() == target) { near = true; break; }
            }
            if (!near) released.Add(target);
        }
        foreach (var target in released) touching.Remove(target);
    }
    void OnGUI() {
        GUI.Box(new Rect(12, 12, 390, 55), "WASD: Move   Shift: Dash   Mouse: Camera   Esc: Cursor\nReach the OPEN stall. Click to capture cursor.");
    }
}
