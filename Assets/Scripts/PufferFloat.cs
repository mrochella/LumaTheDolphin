using UnityEngine;

public class PufferFloat : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("How far Left/Right it moves from start")]
    public float distance = 2.0f; 
    
    [Tooltip("How fast it swims")]
    public float speed = 1.0f; 

    [Header("Player Interaction")]
    public Transform player; 
    public float stopDistance = 3.0f;

    private Vector3 startPos;
    private float currentDist; 
    private float randomOffset;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        startPos = transform.position;
        currentDist = distance;
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        randomOffset = Random.Range(0f, 10f);
    }

    void Update()
    {
        float distToPlayer = (player != null) ? Vector2.Distance(transform.position, player.position) : 100f;

        float targetDist = (distToPlayer < stopDistance) ? 0f : distance;
        
        currentDist = Mathf.Lerp(currentDist, targetDist, Time.deltaTime * 3f);

        float waveValue = Mathf.Cos((Time.time + randomOffset) * speed);
        float newX = startPos.x + waveValue * currentDist;

        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        if (spriteRenderer != null && currentDist > 0.1f)
        {
            float velocity = -Mathf.Sin((Time.time + randomOffset) * speed);
            
            if (velocity > 0) 
            {
                spriteRenderer.flipX = false; 
            }
            else if (velocity < 0) 
            {
                spriteRenderer.flipX = true; 
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(new Vector3(transform.position.x - distance, transform.position.y, 0), 
                        new Vector3(transform.position.x + distance, transform.position.y, 0));
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}