using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingController : MonoBehaviour
{
    public Slider progressBar;
    [SerializeField] private Animator transitionAnim;

    public float loadingSpeed = 0.5f;

    void Start()
    {
        string sceneName = SceneData.sceneToLoad;
        StartCoroutine(LoadSceneAsync(sceneName));
    }

    IEnumerator LoadSceneAsync(string sceneToLoad)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneToLoad);
        operation.allowSceneActivation = false;

        if (progressBar != null)
        {
            progressBar.value = 0f;
        }

        while (!operation.isDone)
        {
            float targetProgress = Mathf.Clamp01(operation.progress / 0.9f);

            if (progressBar != null && progressBar.value < targetProgress)
            {
                progressBar.value = Mathf.MoveTowards(
                    progressBar.value,
                    targetProgress,
                    loadingSpeed * Time.deltaTime
                );
            }

            if (targetProgress >= 1f && Mathf.Approximately(progressBar.value, 1f))
            {
                transitionAnim.SetTrigger("End");
                yield return new WaitForSeconds(1f);
                operation.allowSceneActivation = true;
            }
            
            yield return null;
        }
    }

    // void Update()
    // {
    //     progressBar.value = Mathf.MoveTowards(progressBar.value, 1, 0.1f * Time.deltaTime);
    // }
}