using UnityEngine;
[DisallowMultipleComponent]
public sealed class StationRadarPickup : StationPickup
{
    public override string DisplayName => "トイレレーダー";
    public override bool Use(StationUrgencyGauge gauge, StationToiletRadar radar) { return radar != null && radar.Activate(); }
}
