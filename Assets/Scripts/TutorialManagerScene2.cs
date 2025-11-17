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
        
        // Store the finger's original position *once* at the start
        if (fingerIconRect != null)
        {
            fingerStartPosition = fingerIconRect.anchoredPosition;
        }
        
        StartCoroutine(TutorialSequence());
    }

    IEnumerator TutorialSequence()
    {
        yield return new WaitForSeconds(initialDelay);
        
        // 1. Show "Tap anywhere to boost"
        ShowMessage(tapMessage);
        if (tappingIconContainer != null) 
        {
            StartCoroutine(ShowIconForDuration(5f)); 
        }

        yield return new WaitUntil(() => checkpoint1Reached);
        
        // 2. Player reached CP1.
        
        // Manually stop the icon in case the player was faster than 5s
        StopTapAnimation();

        ShowMessage(jumpMessage);
        yield return new WaitUntil(() => checkpoint2Reached);
        
        // 3. Player reached CP2.
        ShowMessage(obstacleMessage);
        yield return new WaitForSeconds(messageDisplayTime);
        
        // 4. Hide final message
        HideMessage();
        tutorialComplete = true;
        Debug.Log("Tutorial Complete!");
    }

    private void StopTapAnimation()
    {
        // 1. Stop the finger animation coroutine if it's running
        if (tapAnimationCoroutine != null)
        {
            StopCoroutine(tapAnimationCoroutine);
            tapAnimationCoroutine = null;
        }
        
        // 2. Stop the circle scaling coroutine if it's running
        if (scaleAnimationCoroutine != null)
        {
            StopCoroutine(scaleAnimationCoroutine);
            scaleAnimationCoroutine = null;
        }

        // 3. Reset the finger to its start position
        if (fingerIconRect != null)
        {
            fingerIconRect.anchoredPosition = fingerStartPosition;
        }
        
        // 4. Reset the circle scale to 1
        if (circleIconRect != null)
        {
            circleIconRect.localScale = Vector3.one;
        }
        
        // 5. Hide the whole container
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
            // Sin wave for smooth back-and-forth movement (0 to 1)
            float t = (Mathf.Sin(Time.time * tapAnimationSpeed) + 1f) / 2f; 
            fingerIconRect.anchoredPosition = Vector2.Lerp(fingerStartPosition, endPosition, t);
            yield return null; 
        }
    }
    
    // Coroutine for circle scaling animation
    IEnumerator AnimateCircleScale()
    {
        if (circleIconRect == null) yield break;
        
        // Define the start and end scales
        Vector3 minScale = Vector3.one;
        Vector3 maxScaleVector = new Vector3(maxScale, maxScale, 1f);
        
        while (true)
        {
            // Use a Sin wave to scale the circle between minScale and maxScale
            float t = (Mathf.Sin(Time.time * scaleAnimationSpeed) + 1f) / 2f;
            circleIconRect.localScale = Vector3.Lerp(minScale, maxScaleVector, t);
            yield return null;
        }
    }

    IEnumerator ShowIconForDuration(float duration)
    {
        if (tappingIconContainer != null)
        {
            // 1. Show the whole icon (container)
            tappingIconContainer.gameObject.SetActive(true);

            // 2. Start the animation for the finger
            tapAnimationCoroutine = StartCoroutine(AnimateTap());
            
            // 3. Start the animation for the circle scale
            scaleAnimationCoroutine = StartCoroutine(AnimateCircleScale());

            // 4. Wait for the 5-second duration
            yield return new WaitForSeconds(duration);

            // 5. Stop and hide everything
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
        
        // Make sure the tapping icon is also hidden
        StopTapAnimation();
    }

    // Call this method when the player reaches checkpoint1
    public void OnCheckpoint1Reached()
    {
        if (!checkpoint1Reached)
        {
            checkpoint1Reached = true;
            Debug.Log("Checkpoint 1 reached!");
        }
    }

    // Call this method when the player reaches checkpoint2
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