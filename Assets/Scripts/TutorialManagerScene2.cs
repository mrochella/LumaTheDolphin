using System.Collections;
using UnityEngine;
using TMPro;

public class TutorialManagerScene2 : MonoBehaviour
{
    [Header("Tutorial Settings")]
    public TextMeshProUGUI tutorialText;
    public GameObject tappingIconContainer;
    public RectTransform fingerIconRect;
    public RectTransform circleIconRect; 
    public GameObject checkpoint1;
    public GameObject checkpoint2;

    [Header("Tapping Animation")]
    public float tapMoveDistance = 30f;
    public float tapAnimationSpeed = 5f; 
    public float maxScale = 1.3f;
    public float scaleAnimationSpeed = 4f;

    [Header("Tutorial Messages")]
    public string tapMessage = "Tap anywhere to boost";
    public string jumpMessage = "Try jumping too!";
    public string obstacleMessage = "Avoid all the obstacles!";
    
    [Header("Timing")]
    public float initialDelay = 1f;
    public float messageDisplayTime = 5f;
    
    private bool checkpoint1Reached = false;
    private bool checkpoint2Reached = false;
    private bool tutorialComplete = false;
    
    private Coroutine tapAnimationCoroutine; 
    private Coroutine scaleAnimationCoroutine; 
    private Vector2 fingerStartPosition;     

    void Start()
    {
        if (tutorialText != null)
        {
            tutorialText.gameObject.SetActive(false);
        }
        
        if (tappingIconContainer != null) 
        {
            tappingIconContainer.gameObject.SetActive(false);
        }
        
        if (fingerIconRect != null)
        {
            fingerStartPosition = fingerIconRect.anchoredPosition;
        }
        
        StartCoroutine(TutorialSequence());
    }

    IEnumerator TutorialSequence()
    {
        yield return new WaitForSeconds(initialDelay);
        
        ShowMessage(tapMessage);
        if (tappingIconContainer != null) 
        {
            StartCoroutine(ShowIconForDuration(5f)); 
        }

        yield return new WaitUntil(() => checkpoint1Reached);
        
        StopTapAnimation();

        ShowMessage(jumpMessage);
        yield return new WaitUntil(() => checkpoint2Reached);
        
        ShowMessage(obstacleMessage);
        yield return new WaitForSeconds(messageDisplayTime);
        
        HideMessage();
        tutorialComplete = true;
        Debug.Log("Tutorial Complete!");
    }

    private void StopTapAnimation()
    {
        if (tapAnimationCoroutine != null)
        {
            StopCoroutine(tapAnimationCoroutine);
            tapAnimationCoroutine = null;
        }
        
        if (scaleAnimationCoroutine != null)
        {
            StopCoroutine(scaleAnimationCoroutine);
            scaleAnimationCoroutine = null;
        }

        if (fingerIconRect != null)
        {
            fingerIconRect.anchoredPosition = fingerStartPosition;
        }
        
        if (circleIconRect != null)
        {
            circleIconRect.localScale = Vector3.one;
        }
        
        if (tappingIconContainer != null)
        {
            tappingIconContainer.gameObject.SetActive(false);
        }
    }

    IEnumerator AnimateTap()
    {
        if (fingerIconRect == null) yield break; 

        Vector2 endPosition = new Vector2(fingerStartPosition.x, fingerStartPosition.y - tapMoveDistance);

        while (true) 
        {
            float t = (Mathf.Sin(Time.time * tapAnimationSpeed) + 1f) / 2f; 
            fingerIconRect.anchoredPosition = Vector2.Lerp(fingerStartPosition, endPosition, t);
            yield return null; 
        }
    }
    
    IEnumerator AnimateCircleScale()
    {
        if (circleIconRect == null) yield break;
        
        Vector3 minScale = Vector3.one;
        Vector3 maxScaleVector = new Vector3(maxScale, maxScale, 1f);
        
        while (true)
        {
            float t = (Mathf.Sin(Time.time * scaleAnimationSpeed) + 1f) / 2f;
            circleIconRect.localScale = Vector3.Lerp(minScale, maxScaleVector, t);
            yield return null;
        }
    }

    IEnumerator ShowIconForDuration(float duration)
    {
        if (tappingIconContainer != null)
        {
            tappingIconContainer.gameObject.SetActive(true);

            tapAnimationCoroutine = StartCoroutine(AnimateTap());
            
            scaleAnimationCoroutine = StartCoroutine(AnimateCircleScale());

            yield return new WaitForSeconds(duration);

            StopTapAnimation();
        }
    }

    void ShowMessage(string message)
    {
        if (tutorialText != null)
        {
            tutorialText.text = message;
            tutorialText.gameObject.SetActive(true);
        }
    }
    void HideMessage()
    {
        if (tutorialText != null)
        {
            tutorialText.gameObject.SetActive(false);
        }
        
        StopTapAnimation();
    }

    public void OnCheckpoint1Reached()
    {
        if (!checkpoint1Reached)
        {
            checkpoint1Reached = true;
            Debug.Log("Checkpoint 1 reached!");
        }
    }

    public void OnCheckpoint2Reached()
    {
        if (!checkpoint2Reached)
        {
            checkpoint2Reached = true;
            Debug.Log("Checkpoint 2 reached!");
        }
    }

    public bool IsTutorialComplete()
    {
        return tutorialComplete;
    }
}