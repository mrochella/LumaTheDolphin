using UnityEngine;

public class GlowPulse : MonoBehaviour
{
    public float pulseSpeed = 5f;
    public float minScale = 1.2f;
    public float maxScale = 1.8f;
    
    private Vector3 originalScale;
    private SpriteRenderer spriteRenderer;
    private float minAlpha = 0.3f;
    private float maxAlpha = 0.8f;
    
    void Start()
    {
        originalScale = transform.localScale;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        // Pulse scale
        float scale = Mathf.Lerp(minScale, maxScale, (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);
        transform.localScale = originalScale * scale;
        
        // Pulse alpha
        Color color = spriteRenderer.color;
        color.a = Mathf.Lerp(minAlpha, maxAlpha, (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);
        spriteRenderer.color = color;
    }
    
    void OnDisable()
    {
        // Reset when disabled
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = maxAlpha;
            spriteRenderer.color = color;
        }
        transform.localScale = originalScale;
    }
}