using UnityEngine;
using System.Collections.Generic;

// All values and references belong to the company scene, not the station rules.
public sealed class CompanyToiletDirector : MonoBehaviour
{
    public Transform player;
    public CharacterController playerController;
    public CompanyRestroomStall[] stalls;
    public int[] eligibleFloors = {4,5,6,8,9,10};
    public float floorHeight = 4f;
    public float firstFloorHeight;
    public float floorArrivalTolerance = .25f;
    public int PlayerFloor { get; private set; } = 7;
    public bool Started { get; private set; }
    public CompanyRestroomStall Available { get; private set; }
    public event System.Action<CompanyRestroomStall> FirstVacancy;
    void Update() { if (player == null) return; float v = (player.position.y-firstFloorHeight)/floorHeight; int f = Mathf.RoundToInt(v)+1; if (f>=1&&f<=10&&Mathf.Abs(v-Mathf.Round(v))*floorHeight<=floorArrivalTolerance && (playerController==null||playerController.isGrounded)) PlayerFloor=f; }
    public void BeginSearch()
    {
        if (Started) return;
        var next = Pick(-1, -1);
        if (next == null) { Debug.LogError("Company toilets: no eligible stalls",this); return; }
        Started=true; Available=next; next.SetAvailable(true); FirstVacancy?.Invoke(next);
    }
    public bool TryOccupy(CompanyRestroomStall stall, out CompanyRestroomStall next)
    {
        next = null;
        if (!Started || stall == null || stall != Available || !stall.IsAvailable) return false;
        next = Pick(PlayerFloor, stall.floor);
        if (next == null) return false;
        stall.SetAvailable(false); Available=next; next.SetAvailable(true); return true;
    }
    CompanyRestroomStall Pick(int excludedPlayerFloor,int excludedStallFloor)
    {
        var choices = new List<CompanyRestroomStall>();
        foreach(var s in stalls) { if (s==null || s.floor==excludedPlayerFloor || s.floor==excludedStallFloor || s.IsAvailable) continue; foreach(int f in eligibleFloors) if(s.floor==f){choices.Add(s);break;} }
        return choices.Count==0?null:choices[Random.Range(0,choices.Count)];
    }
}
