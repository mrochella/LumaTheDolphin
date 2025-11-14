using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class SFXTrigger : MonoBehaviour
{
    [SerializeField] private AudioClip audioClip;

    private BoxCollider2D boxCollider;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        AudioManager.instance.Play(audioClip);
        boxCollider.enabled = false;
    }
}
