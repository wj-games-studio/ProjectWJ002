using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class StationWalker : MonoBehaviour
{
    public float speed = 4f;
    public float turnSpeed = 12f;
    CharacterController controller;
    Transform cameraTransform;
    void Start() {
        controller = GetComponent<CharacterController>();
        if (Camera.main != null) cameraTransform = Camera.main.transform;
    }
    void Update() {
        Vector3 forward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
        forward.y = 0; forward.Normalize();
        Vector3 right = new Vector3(forward.z, 0, -forward.x);
        Vector3 movement = Vector3.ClampMagnitude(right * Input.GetAxisRaw("Horizontal") + forward * Input.GetAxisRaw("Vertical"), 1f);
        if (movement.sqrMagnitude > .001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(movement), turnSpeed * Time.deltaTime);
        controller.Move((movement * speed + Vector3.down * 3f) * Time.deltaTime);
    }
    void OnGUI() {
        GUI.Box(new Rect(12, 12, 390, 55), "WASD: Move   Mouse: Rotate camera   Esc: Release cursor\nReach the OPEN stall. Click to capture cursor.");
    }
}
