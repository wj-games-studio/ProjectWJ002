using UnityEngine;

// Castle-specific prototype: a patrol uses either waypoint list; a guard returns to its post.
[RequireComponent(typeof(CharacterController))]
public sealed class CastleWatcher : MonoBehaviour
{
    public enum Duty { Patrol, Guard }
    public enum Route { AcrossHall, Perimeter }
    public Duty duty;
    public Route patrolRoute;
    public Transform[] acrossHall;
    public Transform[] perimeter;
    [Range(1,360)] public float viewAngle=75;
    [Min(.1f)] public float viewDistance=8;
    [Min(0)] public float patrolSpeed=1.4f;
    [Min(0)] public float chaseSpeed=3.2f;
    [Min(.1f)] public float guardTurnInterval=3f;
    [Min(.1f)] public float captureDistance=.75f;
    public bool IsChasing {get;private set;}
    CharacterController body, playerBody;
    StationClearState state;
    Vector3 post;
    Quaternion initialRotation;
    float turnTimer;
    int waypoint, guardDirection;
    void Awake(){body=GetComponent<CharacterController>();post=transform.position;initialRotation=transform.rotation;turnTimer=guardTurnInterval;}
    void Start(){var w=FindFirstObjectByType<StationWalker>();if(w){playerBody=w.GetComponent<CharacterController>();state=w.GetComponent<StationClearState>();}}
    public bool CanSeePlayer(){if(!playerBody||CastleLocker.IsPlayerHidden(playerBody))return false;Vector3 from=transform.position+Vector3.up*1.2f;Vector3 to=playerBody.transform.position+Vector3.up*1f;Vector3 delta=to-from;Vector3 horizontal=delta;horizontal.y=0;if(delta.sqrMagnitude>viewDistance*viewDistance||horizontal.sqrMagnitude<.0001f||Vector3.Angle(transform.forward,horizontal)>viewAngle*.5f)return false;foreach(var hit in Physics.RaycastAll(from,delta.normalized,delta.magnitude,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){if(hit.collider.transform.IsChildOf(transform)||hit.collider==playerBody||hit.collider.transform.IsChildOf(playerBody.transform))continue;return false;}return true;}
    void Update(){Advance(Time.deltaTime);}
    public void Advance(float dt){if(!playerBody||!state||state.IsCleared||state.IsFailed)return;IsChasing=CanSeePlayer();if(IsChasing){Vector3 delta=playerBody.transform.position-transform.position;delta.y=0;if(delta.magnitude<=captureDistance){Capture();return;}MoveTo(playerBody.transform.position,chaseSpeed,dt);delta=playerBody.transform.position-transform.position;delta.y=0;if(delta.magnitude<=captureDistance&&CanSeePlayer())Capture();return;}if(duty==Duty.Guard){Vector3 d=post-transform.position;d.y=0;if(d.magnitude>.12f){MoveTo(post,patrolSpeed,dt);return;}turnTimer-=dt;if(turnTimer<=0){guardDirection=(guardDirection+1)%3;float a=guardDirection==0?0:guardDirection==1?70:-70;transform.rotation=initialRotation*Quaternion.Euler(0,a,0);turnTimer=Mathf.Max(.1f,guardTurnInterval);}return;}var route=patrolRoute==Route.AcrossHall?acrossHall:perimeter;if(route==null||route.Length==0)return;waypoint=Mathf.Clamp(waypoint,0,route.Length-1);if(!route[waypoint]){waypoint=(waypoint+1)%route.Length;return;}Vector3 diff=route[waypoint].position-transform.position;diff.y=0;if(diff.magnitude<.15f){waypoint=(waypoint+1)%route.Length;return;}MoveTo(route[waypoint].position,patrolSpeed,dt);}
    void Capture(){state.Fail();var walker=playerBody.GetComponent<StationWalker>();if(walker)walker.enabled=false;}
    void MoveTo(Vector3 target,float speed,float dt){var d=target-transform.position;d.y=0;if(d.sqrMagnitude<.0001f)return;transform.rotation=Quaternion.LookRotation(d.normalized);body.Move(d.normalized*Mathf.Min(speed*dt,d.magnitude)+Vector3.down*3f*dt);}
}



