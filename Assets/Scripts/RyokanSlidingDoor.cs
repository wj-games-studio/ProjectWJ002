using UnityEngine;

// The lock can be changed by future quest logic with SetLocked.
public sealed class RyokanSlidingDoor : MonoBehaviour
{
    public Transform panel;
    public bool locked;
    public float slideDistance = 1.9f;
    public float interactionDistance = 2.5f;
    Vector3 closed;
    bool open;
    void Awake() { if (panel != null) closed = panel.localPosition; }
    public void SetLocked(bool value) { locked = value; if (locked) open = false; }
    void Update()
    {
        if (panel == null) return;
        var player = FindFirstObjectByType<StationWalker>();
        if (player == null) return;
        var state = player.GetComponent<StationClearState>();
        if (state != null && (state.IsCleared || state.IsFailed)) return;
        if (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.Locked && !Input.GetKeyDown(KeyCode.Escape))
        {
            var origin = player.transform.position + Vector3.up;
            var delta = transform.position + Vector3.up - origin;
            if (delta.magnitude <= interactionDistance && Vector3.Dot(player.transform.forward, delta.normalized) > .6f &&
                Physics.Raycast(origin, delta.normalized, out var hit, interactionDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                hit.collider.GetComponentInParent<RyokanSlidingDoor>() == this && !locked) open = !open;
        }
        panel.localPosition = Vector3.MoveTowards(panel.localPosition, closed + Vector3.right * (open ? slideDistance : 0f), Time.deltaTime * 3f);
    }
}
