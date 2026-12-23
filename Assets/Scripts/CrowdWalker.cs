using UnityEngine;

public class CrowdWalker : MonoBehaviour {
    public Vector3 a, b;
    public float speed = 1.4f;
    float t;
    CapsuleCollider bodyCollider;
    StationCollisionTarget collisionTarget;
    void Start() {
        t = Random.value;
        bodyCollider = GetComponent<CapsuleCollider>();
        collisionTarget = GetComponent<StationCollisionTarget>();
    }
    void Update() { Advance(Time.deltaTime); }
    public void Advance(float deltaTime) {
        float nextT = t + deltaTime * speed / Mathf.Max(1f, Vector3.Distance(a,b));
        Vector3 destination = Vector3.Lerp(a,b,Mathf.PingPong(nextT,1f));
        Vector3 travel = destination - transform.position;
        float fraction = 1f;
        if (bodyCollider != null && collisionTarget != null && travel.sqrMagnitude > .0000001f) {
            float radius = bodyCollider.radius * Mathf.Max(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.z));
            float half = Mathf.Max(0f, bodyCollider.height * Mathf.Abs(transform.lossyScale.y) * .5f - radius);
            Vector3 center = transform.TransformPoint(bodyCollider.center);
            float distance = travel.magnitude;
            foreach (var hit in Physics.CapsuleCastAll(center + Vector3.up * half, center - Vector3.up * half, radius,
                travel / distance, distance + .03f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) {
                var player = hit.collider.GetComponent<StationWalker>();
                if (player == null) continue;
                fraction = Mathf.Min(fraction, Mathf.Clamp01((hit.distance - .02f) / distance));
                player.RegisterImpact(collisionTarget, player.IsDashing);
            }
        }
        t = Mathf.Lerp(t, nextT, fraction);
        transform.position += travel * fraction;
        var direction = Mathf.Repeat(t,2f) < 1f ? b-a : a-b;
        if (direction.sqrMagnitude > .0001f) transform.rotation = Quaternion.LookRotation(direction.normalized);
    }
}

