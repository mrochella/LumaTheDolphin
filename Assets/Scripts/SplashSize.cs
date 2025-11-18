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
        // Ambil ParticleSystem di object ini
        ParticleSystem ps = GetComponent<ParticleSystem>();

        // Ambil module SizeOverLifetime
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;

        // Buat curve
        AnimationCurve curve = new AnimationCurve();
        curve.AddKey(0f, peakValue); 
        curve.AddKey(0.5f, 0f);             

        // Set curve ke SizeOverLifetime
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(sizeMultiplier, curve);
    }
}
