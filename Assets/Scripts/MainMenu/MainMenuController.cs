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
        dolphinAnimator.SetTrigger("Swim");

        RectTransform dolphinRect = dolphinTransform.GetComponent<RectTransform>();

        float timer = 0;
        while (timer < moveDuration)
        {
            float realSpeed = moveSpeed * 100f;

            dolphinRect.anchoredPosition += new Vector2(realSpeed * Time.deltaTime, 0);

            timer += Time.deltaTime;
            yield return null;
        }

        transitionAnim.SetTrigger("End");
        yield return new WaitForSeconds(1);

        SceneManager.LoadScene(nextSceneName);
    }
}