using UnityEngine;

// The train stays still while scenery loops past its windows.
public sealed class TrainNightScenery : MonoBehaviour
{
    [Min(0f)] public float speed = 14f;
    [Min(1f)] public float loopLength = 240f;
    void Update()
    {
        foreach (Transform item in transform)
        {
            var p = item.localPosition;
            p.x -= speed * Time.deltaTime;
            while (p.x < -loopLength / 2f) p.x += loopLength;
            item.localPosition = p;
        }
    }
}
