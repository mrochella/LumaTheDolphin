using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private BoxCollider2D checkCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        checkCollider = GetComponent<BoxCollider2D>();
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        Debug.Log(name);
        if (collider.CompareTag("Player"))
        {
            // update the respawn point on the respawnController to the current checkpoint
            RespawnNewManager.Instance.SetRespawnPosition(transform.position);

            // stop the player using the old checkpoint
            checkCollider.enabled = false;
        }
    }
}
