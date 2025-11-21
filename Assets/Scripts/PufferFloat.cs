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
        // 1. CHECK PLAYER DISTANCE
        // If player isn't assigned, default to huge distance so it keeps moving
        float distToPlayer = (player != null) ? Vector2.Distance(transform.position, player.position) : 100f;

        // 2. DECIDE TO MOVE OR STOP
        // If player is close, target distance is 0 (Stop). Otherwise, normal patrol.
        float targetDist = (distToPlayer < stopDistance) ? 0f : distance;
        
        // Smoothly transition between moving and stopping
        currentDist = Mathf.Lerp(currentDist, targetDist, Time.deltaTime * 3f);

        // 3. CALCULATE MOVEMENT (Left/Right Sine Wave)
        // Mathf.Cos creates a smooth back-and-forth motion
        float waveValue = Mathf.Cos((Time.time + randomOffset) * speed);
        float newX = startPos.x + waveValue * currentDist;

        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        // 4. HANDLE SPRITE FLIPPING (For Right-Facing Sprites)
        if (spriteRenderer != null && currentDist > 0.1f)
        {
            // Calculate velocity to know which way we are heading
            // The derivative of Cos is -Sin
            float velocity = -Mathf.Sin((Time.time + randomOffset) * speed);
            
            if (velocity > 0) 
            {
                // Moving RIGHT -> Don't flip (Keep original Right face)
                spriteRenderer.flipX = false; 
            }
            else if (velocity < 0) 
            {
                // Moving LEFT -> Flip (Face Left)
                spriteRenderer.flipX = true; 
            }
        }
    }

    // Draws the patrol line and stop zone in the Editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(new Vector3(transform.position.x - distance, transform.position.y, 0), 
                        new Vector3(transform.position.x + distance, transform.position.y, 0));
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}