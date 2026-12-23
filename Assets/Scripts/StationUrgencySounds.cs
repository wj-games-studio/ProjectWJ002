using UnityEngine;

[DisallowMultipleComponent]
public sealed class StationUrgencySounds : MonoBehaviour
{
    [SerializeField] private StationUrgencyGauge gauge;
    [SerializeField] private StationUrgencyWave wave;
    [SerializeField] private StationClearState state;
    [SerializeField] private AudioSource heartbeatSource;
    [SerializeField] private AudioSource stomachSource;
    [SerializeField, Range(0f, 1f)] private float heartbeatAtZero = 0f;
    [SerializeField, Range(0f, 1f)] private float heartbeatAtMaximum = .6f;
    [SerializeField, Range(0f, 1f)] private float stomachVolume = .7f;
    [SerializeField, Min(0f)] private float transitionSeconds = .5f;
    private bool stopped;

    private void OnEnable() { if (wave != null) wave.WaveStarted += PlayStomach; }
    private void OnDisable() { if (wave != null) wave.WaveStarted -= PlayStomach; }
    private void Start() { Refresh(0f, true); }
    private void LateUpdate() { Refresh(Time.deltaTime, false); }

    public void Refresh(float deltaTime, bool immediate)
    {
        if (state == null || gauge == null || heartbeatSource == null) return;
        if (state.IsCleared || state.IsFailed)
        {
            if (!stopped) { heartbeatSource.Stop(); if (stomachSource != null) stomachSource.Stop(); stopped = true; }
            return;
        }
        float target = Mathf.Lerp(Mathf.Clamp01(heartbeatAtZero), Mathf.Clamp01(heartbeatAtMaximum), Mathf.Clamp01(gauge.Value / 100f));
        float blend = immediate || transitionSeconds <= 0f ? 1f : 1f - Mathf.Exp(-Mathf.Max(0f, deltaTime) / transitionSeconds);
        heartbeatSource.volume = Mathf.Lerp(heartbeatSource.volume, target, blend);
    }

    private void PlayStomach()
    {
        if (state == null || state.IsCleared || state.IsFailed || stomachSource == null || stomachSource.clip == null) return;
        stomachSource.PlayOneShot(stomachSource.clip, Mathf.Clamp01(stomachVolume));
    }
}
