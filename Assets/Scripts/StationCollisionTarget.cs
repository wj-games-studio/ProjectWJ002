using UnityEngine;

// Place on the shared parent of the solid colliders belonging to one object.
[DisallowMultipleComponent]
public sealed class StationCollisionTarget : MonoBehaviour
{
    [Min(0f)] public float walkingIncrease = 2f;
    [Min(0f)] public float dashingIncrease = 5f;
}
