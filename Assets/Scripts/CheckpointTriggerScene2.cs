using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CheckpointTriggerScene2 : MonoBehaviour
{
    [Header("Checkpoint Settings")]
    [Tooltip("Which checkpoint is this? (1 or 2)")]
    public int checkpointNumber = 1;
    
    private TutorialManagerScene2 tutorialManager;

    void Start()
    {
        tutorialManager = FindObjectOfType<TutorialManagerScene2>();
        
        if (tutorialManager == null)
        {
            Debug.LogError("TutorialManagerScene2 not found in scene!");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && tutorialManager != null)
        {
            if (checkpointNumber == 1)
            {
                tutorialManager.OnCheckpoint1Reached();
            }
            else if (checkpointNumber == 2)
            {
                tutorialManager.OnCheckpoint2Reached();
            }
        }
    }
}