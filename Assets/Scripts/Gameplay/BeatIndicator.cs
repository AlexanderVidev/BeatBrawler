using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class BeatIndicatorUI : MonoBehaviour
{
    [Tooltip("Optional small scale pulse on beat.")]
    public float pulseAmount = 1.10f;
    public float pulseSpeed = 5f;

    private Vector3 originalScale;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    void OnEnable()
    {
        AudioSync.OnBeat += PulseOnBeat;
    }

    void OnDisable()
    {
        AudioSync.OnBeat -= PulseOnBeat;
    }

    void PulseOnBeat()
    {
        transform.localScale = originalScale * pulseAmount;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, originalScale, Time.deltaTime * pulseSpeed);
    }
}
