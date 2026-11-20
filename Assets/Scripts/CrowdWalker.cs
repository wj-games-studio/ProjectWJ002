using UnityEngine;

public class CrowdWalker : MonoBehaviour {
    public Vector3 a, b;
    public float speed = 1.4f;
    float t;
    void Start() { t = Random.value; }
    void Update() {
        t += Time.deltaTime * speed / Mathf.Max(1f, Vector3.Distance(a,b));
        float p = Mathf.PingPong(t, 1f);
        transform.position = Vector3.Lerp(a,b,p);
        transform.rotation = Quaternion.LookRotation((Mathf.Repeat(t,2f) < 1f ? b-a : a-b).normalized);
    }
}
