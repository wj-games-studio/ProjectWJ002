using UnityEngine;
[DisallowMultipleComponent]
public sealed class StationOmamori : StationPickup
{
    [SerializeField, Min(0f)] private float recoveryAmount = 25f;
    public float RecoveryAmount => Mathf.Max(0f, recoveryAmount);
    public override string DisplayName => "お守り";
    public override bool Use(StationUrgencyGauge gauge, StationToiletRadar radar) { if (gauge == null) return false; gauge.Recover(RecoveryAmount); return true; }
}
