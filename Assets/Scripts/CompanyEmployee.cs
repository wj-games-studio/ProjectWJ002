using UnityEngine;
using System.Collections.Generic;

// Grid search is restricted to a single floor. Stair flights and elevator trips are explicit route segments.
public sealed class CompanyEmployee : MonoBehaviour
{
    public CompanyToiletDirector director;
    public bool usesElevator;
    public float speed = 1.5f;
    public float walkingImpact = 2f, dashingImpact = 5f;
    public int currentFloor = 7;
    public int targetFloor;
    public bool activeSearch;
    CharacterController body;
    StationCollisionTarget impact;
    readonly Queue<Vector3> route = new Queue<Vector3>();
    enum Stage { Choose, GoStair, PrepareUp, WalkStair, AfterStair, GoLift, GoRestroom, Inspect, ApproachStall, Enter, Leave }
    Stage stage;
    float stuck;
    int stairDestination;
    bool stairWasUp;
    OfficeElevator lift;
    const float Cell = .6f;
    const int NX = 53, NZ = 50;
    const float MinX = -15.3f, MinZ = -11.7f;
    float Height(int floor) => director.firstFloorHeight + (floor-1)*director.floorHeight;
    void Awake(){body=GetComponent<CharacterController>();impact=GetComponent<StationCollisionTarget>();if(impact){impact.walkingIncrease=walkingImpact;impact.dashingIncrease=dashingImpact;}}
    public void Begin(int fromFloor,bool elevator,bool leaving){currentFloor=fromFloor;usesElevator=elevator;activeSearch=true;targetFloor=0;stage=leaving?Stage.Leave:Stage.Choose;route.Clear();}
    void Update(){if(!activeSearch||director==null)return;var state=director.player.GetComponent<StationClearState>();if(state&&(state.IsCleared||state.IsFailed))return;Step(Time.deltaTime);}
    void Step(float dt)
    {
        if(route.Count>0){var target=route.Peek();var delta=target-transform.position;delta.y=0;if(delta.magnitude<.035f){route.Dequeue();stuck=0;return;}var before=transform.position;body.Move(delta.normalized*Mathf.Min(speed*dt,delta.magnitude)+Vector3.down*3f*dt);if(delta.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(delta),Mathf.Min(1f,8f*dt));if((transform.position-before).sqrMagnitude<.00001f)stuck+=dt;else stuck=0;if(stuck>4){route.Clear();stuck=0;stage=Stage.Choose;}return;}
        switch(stage){
        case Stage.Leave: route.Enqueue(new Vector3(-10.2f,Height(currentFloor),transform.position.z));stage=Stage.Choose;break;
        case Stage.Choose: PickFloor(); break;
        case Stage.GoStair: {bool up=targetFloor>currentFloor;Vector3 edge=up?new Vector3(15.3f,Height(currentFloor),10.6f):new Vector3(14.5f,Height(currentFloor),7.66f);if(Plan(edge)){stage=up?Stage.PrepareUp:Stage.WalkStair;}break;}
        case Stage.PrepareUp: route.Enqueue(new Vector3(8.35f,Height(currentFloor),10.6f));route.Enqueue(new Vector3(8.35f,Height(currentFloor),7.66f));stage=Stage.WalkStair;break;
        case Stage.WalkStair: {bool up=targetFloor>currentFloor;int next=currentFloor+(up?1:-1);route.Enqueue(new Vector3(up?14.5f:8.35f,Height(next),7.66f));stairDestination=next;stairWasUp=up;stage=Stage.AfterStair;break;}
        case Stage.AfterStair: currentFloor=stairDestination;if(!stairWasUp){route.Enqueue(new Vector3(8.35f,Height(currentFloor),10.6f));route.Enqueue(new Vector3(15.3f,Height(currentFloor),10.6f));}stage=currentFloor==targetFloor?Stage.GoRestroom:Stage.GoStair;break;
        case Stage.GoLift: if(lift==null){stage=Stage.Choose;break;}lift.Transport(transform,targetFloor);currentFloor=targetFloor;stage=Stage.GoRestroom;break;
        case Stage.GoRestroom: if(Plan(new Vector3(-10.4f,Height(currentFloor),11f))) stage=Stage.Inspect; break;
        case Stage.Inspect: {var vacant=director.Available;if(vacant!=null && vacant.floor==currentFloor){var p=vacant.door.position;var entry=new Vector3(p.x-1.4f,Height(currentFloor),p.z-1f);if(Plan(entry))stage=Stage.ApproachStall;}else{targetFloor=0;stage=Stage.Choose;}break;}
        case Stage.ApproachStall: {var vacancy=director.Available;if(vacancy!=null && vacancy.floor==currentFloor){var p=vacancy.door.position;route.Enqueue(new Vector3(p.x-.5f,Height(currentFloor),p.z-1f));stage=Stage.Enter;}else stage=Stage.Choose;break;}
        case Stage.Enter: {var vacancy=director.Available;if(vacancy!=null && vacancy.floor==currentFloor && director.TryOccupy(vacancy,out var next)){var spawner=FindFirstObjectByType<CompanyCrowdSpawner>();if(spawner)spawner.ReplaceEmployee(this,next);else Debug.LogError("Company employee spawner missing",this);}else{stage=Stage.Choose;}break;}
        }
    }
    void PickFloor(){var a=director.eligibleFloors;var possible=new List<int>();foreach(int n in a)if(n!=currentFloor)possible.Add(n);if(possible.Count==0)return;targetFloor=possible[Random.Range(0,possible.Count)];if(usesElevator){lift=FindLift();if(lift==null)return;var p=lift.transform.position;var front=p-lift.transform.forward*1.3f;front.y=Height(currentFloor);if(Plan(front))stage=Stage.GoLift;}else stage=Stage.GoStair;}
    OfficeElevator FindLift(){OfficeElevator best=null;float d=float.MaxValue;foreach(var e in FindObjectsByType<OfficeElevator>(FindObjectsSortMode.None)){if(Mathf.Abs(e.transform.position.y-Height(currentFloor))>.5f)continue;float k=(new Vector2(e.transform.position.x-4.64f,e.transform.position.z-10.51f)).sqrMagnitude;if(k<d){d=k;best=e;}}return best;}
    void OnControllerColliderHit(ControllerColliderHit hit){var player=hit.collider.GetComponent<StationWalker>();if(player&&impact)player.RegisterImpact(impact,player.IsDashing);}
    bool Free(int i,int j,float y){Vector3 p=new Vector3(MinX+i*Cell,y,MinZ+j*Cell);foreach(var c in Physics.OverlapCapsule(p+Vector3.up*.45f,p+Vector3.up*1.35f,.38f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){if(c.GetComponentInParent<CompanyEmployee>()||c.GetComponent<StationWalker>())continue;return false;}foreach(var h in Physics.RaycastAll(p+Vector3.up*.3f,Vector3.down,.7f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))if(!h.collider.GetComponentInParent<CompanyEmployee>()&&!h.collider.GetComponent<StationWalker>())return true;return false;}
    bool Plan(Vector3 goal)
    {
        float y=Height(currentFloor);int sx=Mathf.Clamp(Mathf.RoundToInt((transform.position.x-MinX)/Cell),0,NX-1),sz=Mathf.Clamp(Mathf.RoundToInt((transform.position.z-MinZ)/Cell),0,NZ-1),gx=Mathf.Clamp(Mathf.RoundToInt((goal.x-MinX)/Cell),0,NX-1),gz=Mathf.Clamp(Mathf.RoundToInt((goal.z-MinZ)/Cell),0,NZ-1);
        int start=sx+sz*NX,end=gx+gz*NX,total=NX*NZ;var distance=new float[total];var prev=new int[total];var status=new byte[total];var heap=new List<int>();for(int i=0;i<total;i++){distance[i]=float.PositiveInfinity;prev[i]=-1;}distance[start]=0;heap.Add(start);int chosen=-1;float best=float.MaxValue;int iterations=0;
        while(heap.Count>0 && iterations++<total){int at=0;float bestScore=float.MaxValue;for(int k=0;k<heap.Count;k++){int id=heap[k];float dx=id%NX-gx,dz=id/NX-gz;float score=distance[id]+Mathf.Sqrt(dx*dx+dz*dz);if(score<bestScore){bestScore=score;at=k;}}int cur=heap[at];heap.RemoveAt(at);if(status[cur]==2)continue;status[cur]=2;int x=cur%NX,z=cur/NX;float rem=(x-gx)*(x-gx)+(z-gz)*(z-gz);if(rem<best){best=rem;chosen=cur;}if(cur==end)break;for(int k=0;k<4;k++){int xx=x+(k==0?1:k==1?-1:0),zz=z+(k==2?1:k==3?-1:0);if(xx<0||xx>=NX||zz<0||zz>=NZ)continue;int id=xx+zz*NX;if(status[id]==2||!Free(xx,zz,y))continue;float next=distance[cur]+1;if(next>=distance[id])continue;distance[id]=next;prev[id]=cur;if(status[id]==0){heap.Add(id);status[id]=1;}}}
        if(chosen<0||best>4)return false;var path=new List<Vector3>();for(int q=chosen;q!=start && q>=0;q=prev[q])path.Add(new Vector3(MinX+(q%NX)*Cell,y,MinZ+(q/NX)*Cell));path.Reverse();route.Clear();foreach(var p in path)route.Enqueue(p);if(best<1.5f)route.Enqueue(goal);return true;
    }
}












