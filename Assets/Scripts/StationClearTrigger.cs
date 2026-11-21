using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class StationClearTrigger : MonoBehaviour
{
    [SerializeField] private CharacterController player;
    [SerializeField] private bool isAvailable = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!isAvailable || player == null || other != player) return;
        var state = player.GetComponent<StationClearState>();
        if (state != null) state.Clear();
    }
}
