using UnityEngine;

public class CoinScript : MonoBehaviour
{
    [SerializeField] private int value;
    private bool hasTriggered;
    private CoinManager coinManager;
    public ParticleSystem particles;
    public Animator animCoin;
    public AudioClip collectCoinSFX;
    
    [Header("Tutorial Settings")]
    public bool isTutorialCoin = false;

    private void Start()
    {
        coinManager = CoinManager.instance;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;

            // Add coins
            coinManager.ChangeCoins(value);
            AudioManager.instance.Play(collectCoinSFX, 0.4f);

            // Notify tutorial manager if this is a tutorial coin
            if (isTutorialCoin)
            {
                TutorialManager tutorialManager = FindObjectOfType<TutorialManager>();
                if (tutorialManager != null)
                {
                    tutorialManager.OnTutorialCoinCollected(gameObject);
                    Debug.Log("Tutorial coin collected!");
                }
            }

            particles.Play();
            animCoin.SetTrigger("Collect");
            Destroy(gameObject, 1f);
        }
    }
}