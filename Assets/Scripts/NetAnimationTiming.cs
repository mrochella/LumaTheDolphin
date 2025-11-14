using UnityEngine;

[RequireComponent(typeof(Animator))]
public class NetAnimationTiming : MonoBehaviour
{
    [Header("Manual Animation Control")]
    [Tooltip("Kecepatan animasi (1 = normal)")]
    public float animationSpeed = 1f;

    [Tooltip("Offset waktu awal animasi (0–1 = awal–akhir)")]
    [Range(0f, 1f)]
    public float animationOffset = 0f;

    private Animator anim;
    private int currentStateHash;

    void Start()
    {
        anim = GetComponent<Animator>();

        if (anim == null || anim.runtimeAnimatorController == null)
        {
            Debug.LogWarning($"{name} tidak memiliki Animator Controller!");
            return;
        }

        // Ambil state aktif layer 0 (biasanya default idle/run dsb)
        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
        currentStateHash = state.fullPathHash;

        // Mulai dari posisi offset yang ditentukan
        anim.Play(currentStateHash, 0, animationOffset);
        anim.speed = animationSpeed;

        // Terapkan langsung perubahan pada frame pertama
        anim.Update(0);
    }

    void Update()
    {
        // Kalau clip tidak di-loop, paksa ulang saat selesai
        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
        if (state.normalizedTime > 1f && !state.loop)
        {
            anim.Play(currentStateHash, 0, 0f);
        }
    }

    // Fungsi publik supaya bisa diatur dari script lain
    public void SetTiming(float offset, float speed)
    {
        animationOffset = Mathf.Repeat(offset, 1f);
        animationSpeed = speed;

        anim.speed = animationSpeed;
        anim.Play(currentStateHash, 0, animationOffset);
        anim.Update(0);
    }
}
