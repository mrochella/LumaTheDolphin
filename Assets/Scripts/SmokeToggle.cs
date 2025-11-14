using UnityEngine;
using System.Collections;

public class SmokePattern : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem smokeSystem;

    [Header("Pengaturan Collider Bertahap")]
    [Tooltip("Seret semua objek Collider2D Anda ke sini, dalam urutan aktivasi (misalnya dari bawah ke atas).")]
    [SerializeField]
    private Collider2D[] smokeColliders;

    [Tooltip("Total durasi asap menyembur. Aktivasi collider akan dibagi rata selama durasi ini.")]
    [SerializeField]
    private float smokeDuration = 5.0f;

    [Tooltip("Total durasi asap menghilang. Penonaktifan collider akan dibagi rata selama durasi ini.")]
    [SerializeField]
    private float dissipationDuration = 3.0f;

    [Tooltip("Waktu jeda sebelum siklus asap berikutnya dimulai.")]
    [SerializeField]
    private float timeBetweenCycles = 3.5f;


    private ParticleSystem.EmissionModule smokeEmission;

    void Start()
    {
        if (smokeSystem != null)
        {
            smokeEmission = smokeSystem.emission;
        }
        else
        {
            Debug.LogError("Tolong assign 'Smoke System' di Inspector!", this);
            return;
        }

        if (smokeColliders == null || smokeColliders.Length == 0)
        {
            Debug.LogError("Tolong assign 'Smoke Colliders' di Inspector!", this);
            return;
        }

        // Pastikan semua collider nonaktif di awal
        foreach (Collider2D col in smokeColliders)
        {
            if (col != null)
            {
                col.enabled = false;
            }
        }

        StartCoroutine(SmokeCycle());
    }

    void Update()
    {
        // Bagian ini (fade out partikel) tidak perlu diubah, bisa tetap ada.
        if (smokeSystem == null) return;

        ParticleSystem.Particle[] particles = new ParticleSystem.Particle[smokeSystem.main.maxParticles];
        int particleCount = smokeSystem.GetParticles(particles);

        for (int i = 0; i < particleCount; i++)
        {
            float lifeLeft = particles[i].remainingLifetime / particles[i].startLifetime;
            Color particleColor = particles[i].startColor;
            particleColor.a = lifeLeft;
            particles[i].startColor = particleColor;
        }

        smokeSystem.SetParticles(particles, particleCount);
    }

    IEnumerator SmokeCycle()
    {
        while (true)
        {
            // --- FASE AKTIVASI ---
            smokeEmission.rateOverTime = 40f; // Mulai semburkan asap
            yield return StartCoroutine(ActivateColliders()); // Aktifkan collider satu per satu

            // --- FASE DEAKTIVASI ---
            smokeEmission.rateOverTime = 0f; // Berhenti semburkan asap
            yield return StartCoroutine(DeactivateColliders()); // Nonaktifkan collider satu per satu

            // --- FASE JEDA ---
            yield return new WaitForSeconds(timeBetweenCycles);
        }
    }

    IEnumerator ActivateColliders()
    {
        if (smokeColliders.Length == 0) yield break;

        // Hitung waktu jeda antar aktivasi collider
        float timePerCollider = smokeDuration / smokeColliders.Length;

        for (int i = 0; i < smokeColliders.Length; i++)
        {
            if (smokeColliders[i] != null)
            {
                smokeColliders[i].enabled = true;
            }
            yield return new WaitForSeconds(timePerCollider);
        }
    }

    IEnumerator DeactivateColliders()
    {
        if (smokeColliders.Length == 0) yield break;

        // Hitung waktu jeda antar penonaktifan collider
        float timePerCollider = dissipationDuration / smokeColliders.Length;

        for (int i = 0; i < smokeColliders.Length; i++)
        {
            if (smokeColliders[i] != null)
            {
                smokeColliders[i].enabled = false;
            }
            yield return new WaitForSeconds(timePerCollider);
        }
    }
}