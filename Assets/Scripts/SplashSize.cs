using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class SplashSize : MonoBehaviour
{
    [Header("Size Over Lifetime Curve")]
    [Tooltip("Seberapa besar keseluruhan scale dikali curve")]
    [SerializeField] private float sizeMultiplier = 1f;

    [Tooltip("Waktu (0–1) kapan splash mencapai ukuran puncak")]
    [SerializeField] private float peakTime = 0.15f;

    [Tooltip("Scale relatif di puncak (1 = sama dengan Start Size)")]
    [SerializeField] private float peakValue = 1.2f;

    private void Awake()
    {
        // Ambil ParticleSystem di object ini
        ParticleSystem ps = GetComponent<ParticleSystem>();

        // Ambil module SizeOverLifetime
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;

        // Buat curve: 0 -> peak -> 0
        AnimationCurve curve = new AnimationCurve();
        curve.AddKey(peakTime, peakValue); // di sekitar peakTime, membesar
        curve.AddKey(1f, 0f);              // di akhir hidup, kembali mengecil ke 0

        // Set curve ke SizeOverLifetime
        // MinMaxCurve(multiplier, curve) => finalSize = StartSize * multiplier * curveValue
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(sizeMultiplier, curve);
    }
}
