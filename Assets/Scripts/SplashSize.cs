using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class SplashSize : MonoBehaviour
{
    [Header("Size Over Lifetime Curve")]
    [Tooltip("Seberapa besar keseluruhan scale dikali curve")]
    [SerializeField] private float sizeMultiplier = 1f;

    [Tooltip("Scale relatif di puncak (1 = sama dengan Start Size)")]
    [SerializeField] private float peakValue = 1.2f;

    private void Awake()
    {
        ParticleSystem ps = GetComponent<ParticleSystem>();

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;

        AnimationCurve curve = new AnimationCurve();
        curve.AddKey(0f, peakValue); 
        curve.AddKey(0.5f, 0f);             

        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(sizeMultiplier, curve);
    }
}
