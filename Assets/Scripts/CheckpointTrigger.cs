using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    [HideInInspector]
    public int checkpointNumber;
    [HideInInspector]
    public TutorialManager tutorialManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Player entered checkpoint {checkpointNumber}!");
            if (tutorialManager != null)
            {
                tutorialManager.OnCheckpointReached(checkpointNumber);
            }
        }
    }
}
