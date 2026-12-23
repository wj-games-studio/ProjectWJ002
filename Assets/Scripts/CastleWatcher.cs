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
    [Min(.1f)] public float obstacleProbeDistance=1.1f;
    public bool IsChasing {get;private set;}
    CharacterController body, playerBody;
    StationClearState state;
    Vector3 post;
    Quaternion initialRotation;
    float turnTimer;
    int waypoint, guardDirection;
    int preferredSide;
    void Awake(){body=GetComponent<CharacterController>();post=transform.position;initialRotation=transform.rotation;turnTimer=guardTurnInterval;}
    void Start(){var w=FindFirstObjectByType<StationWalker>();if(w){playerBody=w.GetComponent<CharacterController>();state=w.GetComponent<StationClearState>();}}
    public bool CanSeePlayer(){if(!playerBody||CastleLocker.IsPlayerHidden(playerBody))return false;Vector3 from=transform.position+Vector3.up*1.2f;Vector3 to=playerBody.transform.position+Vector3.up*1f;Vector3 delta=to-from;Vector3 horizontal=delta;horizontal.y=0;if(delta.sqrMagnitude>viewDistance*viewDistance||horizontal.sqrMagnitude<.0001f||Vector3.Angle(transform.forward,horizontal)>viewAngle*.5f)return false;foreach(var hit in Physics.RaycastAll(from,delta.normalized,delta.magnitude,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){if(hit.collider.transform.IsChildOf(transform)||hit.collider==playerBody||hit.collider.transform.IsChildOf(playerBody.transform))continue;return false;}return true;}
    void Update(){Advance(Time.deltaTime);}
    public void Advance(float dt){if(!playerBody||!state||state.IsCleared||state.IsFailed)return;IsChasing=CanSeePlayer();if(IsChasing){Vector3 delta=playerBody.transform.position-transform.position;delta.y=0;if(delta.magnitude<=captureDistance){Capture();return;}Chase(playerBody.transform.position,dt);delta=playerBody.transform.position-transform.position;delta.y=0;if(delta.magnitude<=captureDistance&&CanSeePlayer())Capture();return;}preferredSide=0;if(duty==Duty.Guard){Vector3 d=post-transform.position;d.y=0;if(d.magnitude>.12f){MoveTo(post,patrolSpeed,dt);return;}turnTimer-=dt;if(turnTimer<=0){guardDirection=(guardDirection+1)%3;float a=guardDirection==0?0:guardDirection==1?70:-70;transform.rotation=initialRotation*Quaternion.Euler(0,a,0);turnTimer=Mathf.Max(.1f,guardTurnInterval);}return;}var route=patrolRoute==Route.AcrossHall?acrossHall:perimeter;if(route==null||route.Length==0)return;waypoint=Mathf.Clamp(waypoint,0,route.Length-1);if(!route[waypoint]){waypoint=(waypoint+1)%route.Length;return;}Vector3 diff=route[waypoint].position-transform.position;diff.y=0;if(diff.magnitude<.15f){waypoint=(waypoint+1)%route.Length;return;}MoveTo(route[waypoint].position,patrolSpeed,dt);}
    void Capture(){state.Fail();var walker=playerBody.GetComponent<StationWalker>();if(walker)walker.enabled=false;}
    void MoveTo(Vector3 target,float speed,float dt){var d=target-transform.position;d.y=0;if(d.sqrMagnitude<.0001f)return;transform.rotation=Quaternion.LookRotation(d.normalized);body.Move(d.normalized*Mathf.Min(speed*dt,d.magnitude)+Vector3.down*3f*dt);}
    // Look at the player even while sidestepping, so steering does not itself break the field of view.
    void Chase(Vector3 target,float dt){var d=target-transform.position;d.y=0;if(d.sqrMagnitude<.0001f)return;var forward=d.normalized;transform.rotation=Quaternion.LookRotation(forward);float distance=Mathf.Min(Mathf.Max(.1f,obstacleProbeDistance),d.magnitude);Vector3 direction=forward;if(!ClearPath(forward,distance)){bool found=false;int first=preferredSide==0?1:preferredSide;foreach(float angle in new[]{25f,45f,65f,85f,110f}){for(int k=0;k<2;k++){int side=k==0?first:-first;var candidate=Quaternion.AngleAxis(angle*side,Vector3.up)*forward;if(!ClearPath(candidate,distance))continue;direction=candidate;preferredSide=side;found=true;break;}if(found)break;}if(!found){body.Move(Vector3.down*3f*dt);return;}}else preferredSide=0;body.Move(direction*Mathf.Min(chaseSpeed*dt,d.magnitude)+Vector3.down*3f*dt);}
    bool ClearPath(Vector3 direction,float distance){float scale=Mathf.Max(Mathf.Abs(transform.lossyScale.x),Mathf.Abs(transform.lossyScale.z));float radius=body.radius*scale*.9f;float height=body.height*Mathf.Abs(transform.lossyScale.y);float half=Mathf.Max(0,height*.5f-radius);Vector3 center=transform.TransformPoint(body.center)+Vector3.up*.04f;foreach(var hit in Physics.CapsuleCastAll(center+Vector3.up*half,center-Vector3.up*half,radius,direction,distance,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){if(hit.collider.transform.IsChildOf(transform)||hit.collider==playerBody||hit.collider.transform.IsChildOf(playerBody.transform))continue;return false;}Vector3 ahead=transform.position+direction*Mathf.Min(distance,.6f);foreach(var hit in Physics.RaycastAll(ahead+Vector3.up*.45f,Vector3.down,1.2f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){if(hit.collider.transform.IsChildOf(transform)||hit.collider==playerBody||hit.collider.transform.IsChildOf(playerBody.transform))continue;return true;}return false;}
}
