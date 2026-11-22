using UnityEngine;

// Put this on the stair collider (or its parent); the vector points from bottom to top in world space.
[DisallowMultipleComponent]
public sealed class StationStaircase : MonoBehaviour
{
    [Tooltip("World-space horizontal direction from the bottom of these stairs to the top.")]
    public Vector3 uphillDirection = Vector3.forward;
    [Min(0f)] public float uphillMultiplier = 1.1f;
    [Min(0f)] public float downhillMultiplier = 1.3f;

    public float Multiplier(Vector3 actualMovement)
    {
        Vector3 direction = uphillDirection;
        direction.y = 0f;
        actualMovement.y = 0f;
        if (direction.sqrMagnitude < .000001f || actualMovement.sqrMagnitude < .00000001f) return 1f;
        float along = Vector3.Dot(direction.normalized, actualMovement.normalized);
        if (along > .001f) return Mathf.Max(0f, uphillMultiplier);
        if (along < -.001f) return Mathf.Max(0f, downhillMultiplier);
        return 1f;
    }
}
