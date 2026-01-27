using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private BoxCollider2D checkCollider;

    void Start()
    {
        checkCollider = GetComponent<BoxCollider2D>();
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        Debug.Log(name);
        if (collider.CompareTag("Player"))
        {
            RespawnNewManager.Instance.SetRespawnPosition(transform.position);

            checkCollider.enabled = false;
        }
    }
}
