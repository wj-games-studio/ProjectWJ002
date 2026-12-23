using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource), typeof(AudioLowPassFilter))]
public sealed class StationBgmDistance : MonoBehaviour
{
    [SerializeField] private StationUrgencyGauge gauge;
    [SerializeField, Range(0f, 1f)] private float normalVolume = .5f;
    [SerializeField, Range(0f, 1f)] private float maxUrgencyVolume = .1f;
    [SerializeField, Range(10f, 22000f)] private float normalCutoffHz = 22000f;
    [SerializeField, Range(10f, 22000f)] private float maxUrgencyCutoffHz = 1400f;
    [SerializeField, Min(0f)] private float transitionSeconds = .5f;
    private AudioSource source;
    private AudioLowPassFilter lowPass;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        lowPass = GetComponent<AudioLowPassFilter>();
    }

    private void Start() { Refresh(0f, true); }
    private void LateUpdate() { Refresh(Time.deltaTime, false); }

    public void Refresh(float deltaTime, bool immediate)
    {
        if (gauge == null || source == null || lowPass == null) return;
        float t = Mathf.Clamp01(gauge.Value / 100f);
        float targetVolume = Mathf.Lerp(Mathf.Clamp01(normalVolume), Mathf.Clamp01(maxUrgencyVolume), t);
        float fromHz = Mathf.Clamp(normalCutoffHz, 10f, 22000f);
        float toHz = Mathf.Clamp(maxUrgencyCutoffHz, 10f, 22000f);
        float targetHz = Mathf.Exp(Mathf.Lerp(Mathf.Log(fromHz), Mathf.Log(toHz), t));
        float blend = immediate || transitionSeconds <= 0f ? 1f : 1f - Mathf.Exp(-Mathf.Max(0f, deltaTime) / transitionSeconds);
        source.volume = Mathf.Lerp(source.volume, targetVolume, blend);
        lowPass.cutoffFrequency = Mathf.Lerp(lowPass.cutoffFrequency, targetHz, blend);
    }
}
