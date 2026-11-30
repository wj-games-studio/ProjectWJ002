using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class StationClearTrigger : MonoBehaviour
{
    [SerializeField] private CharacterController player;
    [SerializeField] private bool isAvailable = true;

    public void SetAvailable(bool value) { isAvailable = value; }

    private void Awake()
    {
        // Prefabs cannot serialize a reference to a scene player.
        if (player == null)
        {
            var walker = FindFirstObjectByType<StationWalker>();
            if (walker != null) player = walker.GetComponent<CharacterController>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isAvailable || player == null || other != player) return;
        var state = player.GetComponent<StationClearState>();
        if (state != null) state.Clear();
    }
}

