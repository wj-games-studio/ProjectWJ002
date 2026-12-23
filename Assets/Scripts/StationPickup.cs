using UnityEngine;
public abstract class StationPickup : MonoBehaviour
{
    public abstract string DisplayName { get; }
    public abstract bool Use(StationUrgencyGauge gauge, StationToiletRadar radar);
}
