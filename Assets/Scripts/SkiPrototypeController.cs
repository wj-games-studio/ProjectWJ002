using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class SkiPrototypeController : MonoBehaviour
{
    [Min(0f)] public float downhillSpeed = 12f;
    [Min(0f)] public float steeringSpeed = 7f;
    [Min(0f)] public float acceleration = 6f;
    [Min(0f)] public float braking = 16f;
    [Min(0f)] public float lodgeWalkSpeed = 4f;
    public float skiEndZ = -4f;
    CharacterController controller;
    StationClearState state;
    StationUrgencyWave wave;
    float velocity;
    void Awake(){controller=GetComponent<CharacterController>();state=GetComponent<StationClearState>();wave=GetComponent<StationUrgencyWave>();}
    void Update(){if(state&&(state.IsCleared||state.IsFailed))return;if(wave)wave.Advance(Time.deltaTime);Advance(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"),Time.deltaTime);}
    public void Advance(float horizontal,float vertical,float dt){
        if(state&&(state.IsCleared||state.IsFailed))return;
        if(transform.position.z<=skiEndZ){var f=Camera.main?Camera.main.transform.forward:Vector3.back;f.y=0;f.Normalize();var r=new Vector3(f.z,0,-f.x);var direction=Vector3.ClampMagnitude(r*horizontal+f*vertical,1);controller.Move((direction*lodgeWalkSpeed+Vector3.down*8)*dt);if(direction.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(direction),10*dt);velocity=0;return;}
        float target=vertical<-.1f?0:downhillSpeed*(vertical>.1f?1.25f:1);velocity=Mathf.MoveTowards(velocity,target,(vertical<-.1f?braking:acceleration)*dt);var move=new Vector3(horizontal*steeringSpeed,-9.81f,-velocity);controller.Move(move*dt);var facing=new Vector3(horizontal*.3f,0,-1);transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(facing),8*dt);
    }
}
