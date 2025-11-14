using System.Collections;
using UnityEngine;
using TMPro;

public class TutorialManagerScene2 : MonoBehaviour
{
    [Header("Tutorial Settings")]
    public TextMeshProUGUI tutorialText;
    public GameObject checkpoint1;
    public GameObject checkpoint2;
    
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

    void Start()
    {
        // Hide text at start
        if (tutorialText != null)
        {
            tutorialText.gameObject.SetActive(false);
        }
        
        // Start the tutorial sequence
        StartCoroutine(TutorialSequence());
    }

    IEnumerator TutorialSequence()
    {
        // Wait 1 second after game starts
        yield return new WaitForSeconds(initialDelay);
        
        // 1. Show "Tap anywhere to boost" AND WAIT for checkpoint 1
        ShowMessage(tapMessage);
        yield return new WaitUntil(() => checkpoint1Reached);
        
        // 2. Player reached CP1. Show "Try jumping too!" AND WAIT for checkpoint 2
        //    (This automatically replaces the 'tapMessage' text)
        ShowMessage(jumpMessage);
        yield return new WaitUntil(() => checkpoint2Reached);
        
        // 3. Player reached CP2. Show "Avoid all the obstacles!"
        //    Since this is the LAST message, it's okay to use a timer.
        ShowMessage(obstacleMessage);
        yield return new WaitForSeconds(messageDisplayTime);
        
        // 4. Hide the final message and complete
        HideMessage();
        tutorialComplete = true;
        Debug.Log("Tutorial Complete!");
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