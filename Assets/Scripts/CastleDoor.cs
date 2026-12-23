using UnityEngine;
// Castle-specific interaction: choose the nearest doorway in front of the player.
public sealed class CastleDoor : MonoBehaviour
{
    public Transform pivot;
    public float interactionDistance=2.4f;
    public float openAngle=-95f;
    public float angularSpeed=240f;
    bool opened;
    Quaternion closed;
    static StationWalker player;
    void Awake(){closed=pivot.localRotation;}
    void Update(){if(player==null)player=FindFirstObjectByType<StationWalker>();if(player==null)return;var state=player.GetComponent<StationClearState>();if(state&&(state.IsCleared||state.IsFailed))return;if(Input.GetMouseButtonDown(0)&&Cursor.lockState==CursorLockMode.Locked&&!Input.GetKeyDown(KeyCode.Escape)&&NearestDoor()==this)opened=!opened;pivot.localRotation=Quaternion.RotateTowards(pivot.localRotation,closed*Quaternion.Euler(0,opened?openAngle:0,0),angularSpeed*Time.deltaTime);}
    CastleDoor NearestDoor(){CastleDoor closest=null;float best=float.PositiveInfinity;var origin=player.transform.position+Vector3.up;foreach(var d in FindObjectsByType<CastleDoor>(FindObjectsSortMode.None)){var center=d.transform.position+Vector3.up;var delta=center-origin;float dist=delta.magnitude;if(dist>d.interactionDistance||dist<.01f||Vector3.Dot(player.transform.forward,delta.normalized)<.6f||dist>=best)continue;if(Physics.Raycast(origin,delta.normalized,out var hit,dist,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&hit.collider.GetComponentInParent<CastleDoor>()!=d)continue;closest=d;best=dist;}return closest;}
}

