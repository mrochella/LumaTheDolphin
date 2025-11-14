using UnityEngine;

public class RespawnNewManager : MonoBehaviour
{
    public static RespawnNewManager Instance;
    public Vector3 respawnPosition = new Vector3(-5, 1, 0);

    [Header("Camera Control")]
    [SerializeField] private FollowPlayerNewXY mainCameraFollow;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);

        if (mainCameraFollow == null)
        {
            mainCameraFollow = Camera.main.GetComponent<FollowPlayerNewXY>();
            
            if (mainCameraFollow == null)
            {
                Debug.LogError("RespawnManager: Tidak dapat menemukan script FollowPlayerXY di Main Camera!");
            }
        }
    }

    public void RespawnPlayer(Transform playerTransform)
    {
        playerTransform.position = respawnPosition;
        playerTransform.rotation = Quaternion.identity;
        Rigidbody2D playerRb = playerTransform.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.angularVelocity = 0f;
        }

        if (mainCameraFollow != null)
        {
            mainCameraFollow.SnapToTarget();
        }
    }

    public void SetRespawnPosition(Vector3 newPosition)
    {
        respawnPosition = newPosition;
    }
}