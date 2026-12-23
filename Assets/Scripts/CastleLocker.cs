using UnityEngine;
using System.Collections.Generic;

// A castle locker can only be entered while no watcher has direct sight of the player.
public sealed class CastleLocker : MonoBehaviour
{
    public Transform insidePoint;
    public Transform exitPoint;
    [Min(.1f)] public float interactionDistance = 1.8f;
    static CastleLocker occupied;
    CharacterController occupant;
    StationWalker walker;
    StationUrgencyGauge gauge;
    StationClearState state;
    Renderer[] playerRenderers;
    bool[] originalVisibility;
    GUIStyle style;
    Font font;
    public bool IsOccupied => occupied == this && occupant != null;
    public static bool IsPlayerHidden(CharacterController player) => occupied != null && occupied.occupant == player;
    bool Playing => state != null && !state.IsCleared && !state.IsFailed;
    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E)) return;
        if (IsOccupied) { TryExit(); return; }
        var candidate = FindFirstObjectByType<StationWalker>();
        if (candidate == null || occupied != null) return;
        Vector3 direction = transform.position - candidate.transform.position;
        direction.y = 0;
        if (direction.magnitude > interactionDistance || direction.sqrMagnitude < .001f || Vector3.Dot(candidate.transform.forward, direction.normalized) < .5f) return;
        TryEnter(candidate.GetComponent<CharacterController>());
    }
    public bool TryEnter(CharacterController player)
    {
        if (player == null || occupied != null || insidePoint == null || exitPoint == null) return false;
        var candidateState = player.GetComponent<StationClearState>();
        var candidateWalker = player.GetComponent<StationWalker>();
        if (candidateState == null || candidateState.IsCleared || candidateState.IsFailed || candidateWalker == null || !candidateWalker.enabled) return false;
        Vector3 toLocker = transform.position - player.transform.position; toLocker.y = 0;
        if (toLocker.magnitude > interactionDistance) return false;
        foreach (var enemy in FindObjectsByType<CastleWatcher>(FindObjectsSortMode.None))
            if (enemy.isActiveAndEnabled && enemy.CanSeePlayer()) return false;
        occupant=player;walker=candidateWalker;state=candidateState;gauge=player.GetComponent<StationUrgencyGauge>();
        playerRenderers=player.GetComponentsInChildren<Renderer>(true);originalVisibility=new bool[playerRenderers.Length];
        for(int i=0;i<playerRenderers.Length;i++){originalVisibility[i]=playerRenderers[i].enabled;playerRenderers[i].enabled=false;}
        occupied=this;walker.enabled=false;occupant.enabled=false;occupant.transform.position=insidePoint.position;
        if(gauge)gauge.ResetMovementTracking();Physics.SyncTransforms();return true;
    }
    public bool TryExit()
    {
        if (!IsOccupied || !Playing) return false;
        float radius=occupant.radius*Mathf.Max(Mathf.Abs(occupant.transform.lossyScale.x),Mathf.Abs(occupant.transform.lossyScale.z));
        float height=occupant.height*Mathf.Abs(occupant.transform.lossyScale.y);
        Vector3 center=exitPoint.position+Vector3.up*(occupant.center.y*occupant.transform.lossyScale.y);
        float half=Mathf.Max(0,height*.5f-radius);
        foreach(var hit in Physics.OverlapCapsule(center+Vector3.up*half,center-Vector3.up*half,radius+.03f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            if(!hit.transform.IsChildOf(transform) && !hit.transform.IsChildOf(occupant.transform))return false;
        occupant.transform.position=exitPoint.position;occupant.transform.rotation=Quaternion.LookRotation(-transform.forward,Vector3.up);
        if(gauge)gauge.ResetMovementTracking();occupant.enabled=true;walker.enabled=true;
        for(int i=0;i<playerRenderers.Length;i++)if(playerRenderers[i])playerRenderers[i].enabled=originalVisibility[i];
        occupied=null;occupant=null;Physics.SyncTransforms();return true;
    }
    void OnDisable(){if(occupied!=this)return;if(occupant){if(playerRenderers!=null)for(int i=0;i<playerRenderers.Length;i++)if(playerRenderers[i])playerRenderers[i].enabled=originalVisibility[i];occupant.enabled=true;if(walker)walker.enabled=true;}occupied=null;occupant=null;}
    void OnGUI(){if(IsOccupied || (occupied==null && FindFirstObjectByType<StationWalker>() is StationWalker p && Vector3.Distance(p.transform.position,transform.position)<interactionDistance)){if(style==null){font=Font.CreateDynamicFontFromOSFont(new[]{"Yu Gothic","Meiryo"},18);style=new GUIStyle(GUI.skin.box){font=font,fontSize=18,alignment=TextAnchor.MiddleCenter};style.normal.textColor=Color.white;}string message=IsOccupied?"E：ロッカーから出る":"E：視線を切ってロッカーに隠れる";GUI.Box(new Rect((Screen.width-360)*.5f,Screen.height-85,360,35),message,style);}}
}
