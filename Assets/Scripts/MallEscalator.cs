using UnityEngine;
// Carries the player along the ramp without teleporting; direction is configured per instance.
public sealed class MallEscalator : MonoBehaviour
{
    public bool goesUp = true;
    [Min(.1f)] public float run = 12f;
    [Min(.1f)] public float rise = 6f;
    [Min(0f)] public float speed = 1.7f;
    public Transform[] treadMarkers;
    public float treadSpacing = .7f;
    CharacterController passenger;
    StationClearState state;
    float phase;
    void OnTriggerEnter(Collider other){var walker=other.GetComponent<StationWalker>();if(walker){passenger=other.GetComponent<CharacterController>();state=other.GetComponent<StationClearState>();}}
    void OnTriggerExit(Collider other){if(other==passenger){passenger=null;state=null;}}
    void LateUpdate(){Advance(Time.deltaTime);}
    public void Advance(float dt){phase=Mathf.Repeat(phase+(goesUp?1:-1)*speed*dt,Mathf.Max(.1f,treadSpacing));if(treadMarkers!=null)for(int i=0;i<treadMarkers.Length;i++){var t=treadMarkers[i];if(!t)continue;float z=Mathf.Repeat(i*treadSpacing+phase,run);t.localPosition=new Vector3(0,(rise/run)*z+.13f,z);}if(!passenger||!passenger.enabled||!state||state.IsCleared||state.IsFailed)return;Vector3 local=transform.InverseTransformPoint(passenger.transform.position);if(local.z<-.2f||local.z>run+.2f||Mathf.Abs(local.y-(rise/run)*local.z)>.65f)return;Vector3 travel=transform.TransformDirection(new Vector3(0,rise,run).normalized)*(goesUp?1:-1);if((goesUp&&local.z>=run)||( !goesUp&&local.z<=0))return;passenger.Move(travel*speed*dt);}
}
