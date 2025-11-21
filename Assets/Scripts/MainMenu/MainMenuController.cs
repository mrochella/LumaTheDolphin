using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Settings")]
    public string nextSceneName = "StageMenu";

    [Header("Dolphin Settings")]
    public Animator dolphinAnimator;
    public Transform dolphinTransform;
    public float moveSpeed = 5f;
    public float moveDuration = 2f;

    [Header("Fade Settings")]
    public CanvasGroup fadePanel;
    public float fadeDuration = 1f;

    [SerializeField] Animator transitionAnim;

    public void OnPlayClicked()
    {
        fadePanel.blocksRaycasts = true;
        StartCoroutine(PlaySequence());
    }

    IEnumerator PlaySequence()
    {
        // 1. Jalankan Animasi Swimming
        dolphinAnimator.SetTrigger("Swim");

        // Ambil komponen RectTransform (Wajib untuk menggerakkan UI)
        RectTransform dolphinRect = dolphinTransform.GetComponent<RectTransform>();

        float timer = 0;
        while (timer < moveDuration)
        {
            // RUMUS BARU:
            // Kita kalikan dengan 100 atau 200 agar gerakannya terasa di layar Pixel
            // Vector2(x, y) -> x bergerak sesuai speed

            float realSpeed = moveSpeed * 100f; // Pengali agar tidak perlu ubah angka 5 di inspector

            dolphinRect.anchoredPosition += new Vector2(realSpeed * Time.deltaTime, 0);

            timer += Time.deltaTime;
            yield return null;
        }

        // 2. Mulai Fade Out
        // float fadeTimer = 0;
        // while (fadeTimer < fadeDuration)
        // {
        //     fadeTimer += Time.deltaTime;
        //     fadePanel.alpha = fadeTimer / fadeDuration;
        //     yield return null;
        // }
        // fadePanel.alpha = 1;
        transitionAnim.SetTrigger("End");
        yield return new WaitForSeconds(1);

        // 3. Pindah Scene
        SceneManager.LoadScene(nextSceneName);
    }
}