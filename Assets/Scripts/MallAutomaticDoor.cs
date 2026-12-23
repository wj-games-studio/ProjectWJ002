using UnityEngine;
// Two sliding leaves open when the player approaches and close after they leave.
public sealed class MallAutomaticDoor : MonoBehaviour
{
    public Transform leftLeaf, rightLeaf;
    [Min(.1f)] public float detectionDistance=2.6f;
    [Min(.1f)] public float openingSpeed=3f;
    [Min(.1f)] public float slideDistance=1.55f;
    Vector3 leftClosed,rightClosed;
    CharacterController player;
    void Awake(){leftClosed=leftLeaf.localPosition;rightClosed=rightLeaf.localPosition;}
    void Start(){var walker=FindFirstObjectByType<StationWalker>();if(walker)player=walker.GetComponent<CharacterController>();}
    void Update(){Advance(Time.deltaTime);}
    public void Advance(float dt){if(!player)return;Vector3 delta=player.transform.position-transform.position;bool near=Mathf.Abs(delta.y)<2.5f&&new Vector2(delta.x,delta.z).sqrMagnitude<=detectionDistance*detectionDistance;leftLeaf.localPosition=Vector3.MoveTowards(leftLeaf.localPosition,leftClosed+(near?Vector3.left*slideDistance:Vector3.zero),openingSpeed*dt);rightLeaf.localPosition=Vector3.MoveTowards(rightLeaf.localPosition,rightClosed+(near?Vector3.right*slideDistance:Vector3.zero),openingSpeed*dt);}
}
