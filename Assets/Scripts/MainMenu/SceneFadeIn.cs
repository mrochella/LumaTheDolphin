using System.Collections;
using UnityEngine;

public class SceneFadeIn : MonoBehaviour
{
    public CanvasGroup fadePanel;
    public float fadeDuration = 1f;

    void Start()
    {
        fadePanel.alpha = 1;
        fadePanel.blocksRaycasts = true;
        StartCoroutine(FadeInRoutine());
    }

    IEnumerator FadeInRoutine()
    {
        float timer = 0;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float newAlpha = 1 - (timer / fadeDuration);
            fadePanel.alpha = newAlpha;
            
            yield return null;
        }

        fadePanel.alpha = 0;
        fadePanel.blocksRaycasts = false; 
    }
}