using UnityEngine;

// A fixed station pickup; leaving it inactive keeps its Inspector-configured effect in the item slot.
[DisallowMultipleComponent]
public sealed class StationOmamori : MonoBehaviour
{
    [SerializeField, Min(0f)] private float recoveryAmount = 25f;
    public float RecoveryAmount => Mathf.Max(0f, recoveryAmount);
}
