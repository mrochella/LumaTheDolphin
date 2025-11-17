using UnityEngine;

public class DolphinSpriteGlow : MonoBehaviour
{
    [Header("Glow Sprite Settings")]
    [SerializeField] private Sprite glowSprite;
    [SerializeField] private Color glowColor = new Color(0f, 1f, 1f, 0.5f);
    // [SerializeField] private Color glowColor = new Color(0f, 1f, 1f, 0.25f);
    [SerializeField] private float glowSize = 3f;
    [SerializeField] private bool enablePulse = true;
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseAmount = 0.2f;
    
    [Header("Trail Settings")]
    [SerializeField] private ParticleSystem trailParticles;
    [SerializeField] private bool trailEnabled = true;
    [SerializeField] private float trailEmissionRate = 40f;
    
    private GameObject glowObject;
    private SpriteRenderer glowRenderer;
    private Vector3 baseScale;

    void Start()
    {
        CreateGlowSprite();
        SetupParticleTrail();
    }

    void CreateGlowSprite()
    {
        // Create glow object
        glowObject = new GameObject("DolphinGlow");
        glowObject.transform.SetParent(transform);
        glowObject.transform.localPosition = Vector3.zero;
        glowObject.transform.localRotation = Quaternion.identity;
        
        // Add sprite renderer
        glowRenderer = glowObject.AddComponent<SpriteRenderer>();
        
        // If no sprite assigned, create a simple circle
        if (glowSprite != null)
        {
            glowRenderer.sprite = glowSprite;
        }
        else
        {
            // Try to find a circle sprite in resources
            glowRenderer.sprite = CreateCircleSprite();
        }
        
        // Setup material with additive blending
        Material glowMat = new Material(Shader.Find("Sprites/Default"));
        glowMat.color = glowColor;
        glowRenderer.material = glowMat;
        
        // Set sorting - try to match dolphin's layer
        // Start with order 0, adjust if needed
        glowRenderer.sortingLayerName = "Default";
        glowRenderer.sortingOrder = -1;

        // Set scale
        glowObject.transform.localScale = new Vector3(glowSize * 2f, glowSize, glowSize);
        baseScale = glowObject.transform.localScale;
    }

    Sprite CreateCircleSprite()
    {
        // Create a simple circle texture
        int size = 40;
        Texture2D tex = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f;
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                float alpha = Mathf.Clamp01(1f - (dist / radius));
                alpha = Mathf.Pow(alpha, 3f);
                pixels[y * size + x] = new Color(1, 1, 1, alpha);
            }
        }
        
        tex.SetPixels(pixels);
        tex.Apply();
        
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100);
    }

    void SetupParticleTrail()
    {
        if (trailParticles != null)
        {
            var emission = trailParticles.emission;
            emission.rateOverTime = trailEmissionRate;
            
            if (trailEnabled)
                trailParticles.Play();
            else
                trailParticles.Stop();
        }
    }

    void Update()
    {
        if (enablePulse && glowObject != null)
        {
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            glowObject.transform.localScale = baseScale * pulse;
            
            // Also pulse the alpha
            Color currentColor = glowColor;
            currentColor.a = glowColor.a * (0.7f + pulse * 0.3f);
            glowRenderer.color = currentColor;
        }
    }

    // Public control methods
    public void SetGlowColor(Color color)
    {
        glowColor = color;
        if (glowRenderer != null)
            glowRenderer.color = color;
    }

    public void SetGlowSize(float size)
    {
        glowSize = size;
        baseScale = Vector3.one * size;
        if (glowObject != null)
            glowObject.transform.localScale = baseScale;
    }

    public void EnableGlow()
    {
        if (glowObject != null)
            glowObject.SetActive(true);
    }

    public void DisableGlow()
    {
        if (glowObject != null)
            glowObject.SetActive(false);
    }

    public void EnableTrail()
    {
        trailEnabled = true;
        if (trailParticles != null)
            trailParticles.Play();
    }

    public void DisableTrail()
    {
        trailEnabled = false;
        if (trailParticles != null)
            trailParticles.Stop();
    }
}