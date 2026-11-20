using UnityEngine;

public class StationFollowCamera : MonoBehaviour
{
    public Transform target;
    [Min(0.5f)] public float height = 6f;
    [Min(0.5f)] public float distance = 8f;
    [Range(5f, 80f)] public float angle = 29f;
    [Range(40f, 100f)] public float fieldOfView = 65f;
    public float mouseSensitivity = 2f;
    public float collisionRadius = 0.2f;
    float yaw;
    Camera cameraComponent;
    void Awake() {
        cameraComponent = GetComponent<Camera>();
        if (target != null) yaw = target.eulerAngles.y;
        PositionCamera();
    }
    void Start() { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
    void LateUpdate() {
        if (Input.GetKeyDown(KeyCode.Escape)) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        if (Input.GetMouseButtonDown(0)) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        if (Cursor.lockState == CursorLockMode.Locked) yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        PositionCamera();
    }
    void PositionCamera() {
        if (target == null) return;
        Vector3 backward = Quaternion.Euler(0, yaw, 0) * Vector3.back;
        Vector3 focus = target.position + Vector3.up * 1.1f;
        Vector3 desired = target.position + Vector3.up * height + backward * distance;
        Vector3 offset = desired - focus;
        RaycastHit[] hits = Physics.SphereCastAll(focus, collisionRadius, offset.normalized, offset.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        float allowed = offset.magnitude;
        foreach (var hit in hits) {
            if (hit.collider.transform.IsChildOf(target)) continue;
            allowed = Mathf.Min(allowed, Mathf.Max(.5f, hit.distance - .05f));
        }
        transform.position = focus + offset.normalized * allowed;
        transform.rotation = Quaternion.Euler(angle, yaw, 0);
        if (cameraComponent != null) cameraComponent.fieldOfView = fieldOfView;
    }
}
