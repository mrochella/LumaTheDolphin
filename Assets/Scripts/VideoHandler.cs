using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections;

public class VideoHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject nextButton;
    [SerializeField] private GameObject blackScreen;
    [SerializeField] private string nextSceneName;

    private void Awake()
    {
        videoPlayer.playOnAwake = false;
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoFinished;
        videoPlayer.Prepare();

        blackScreen.SetActive(true);

        if (nextButton != null)
            nextButton.SetActive(false);
    }

    private void OnEnable()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached += OnVideoFinished;
    }

    private void OnDisable()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoFinished;
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        blackScreen.SetActive(false);
        videoPlayer.Play();
        // StartAfterDelay();
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        // if (nextButton != null)
        //     nextButton.SetActive(true);

        GoToNextScene();
    }

    public void GoToNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("Next scene name is empty!");
        }
    }
}
