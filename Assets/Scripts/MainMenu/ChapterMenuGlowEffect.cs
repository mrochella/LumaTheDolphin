using UnityEngine;
using System.Collections.Generic; // Penting untuk List

public class ChapterMenuGlowEffect : MonoBehaviour
{
    [Header("Content Visibility")]
    [Tooltip("Masukkan object Teks atau elemen lain yang ingin dihilangkan saat tidak aktif")]
    public List<GameObject> contentsToToggle; 

    [Header("Glow Sprite Settings")]
    [SerializeField] private Sprite glowSprite;
    [SerializeField] private Color glowColor = new Color(0f, 1f, 1f, 0.5f);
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
        glowObject = new GameObject("DolphinGlow");
        glowObject.transform.SetParent(transform);
        glowObject.transform.localPosition = Vector3.zero;
        glowObject.transform.localRotation = Quaternion.identity;
        
        glowRenderer = glowObject.AddComponent<SpriteRenderer>();
        
        if (glowSprite != null)
        {
            glowRenderer.sprite = glowSprite;
        }
        else
        {
            glowRenderer.sprite = CreateCircleSprite();
        }
        
        Material glowMat = new Material(Shader.Find("Sprites/Default"));
        glowMat.color = glowColor;
        glowRenderer.material = glowMat;
        
        glowRenderer.sortingLayerName = "Default";
        glowRenderer.sortingOrder = -1;

        glowObject.transform.localScale = new Vector3(glowSize, glowSize, glowSize);
        baseScale = glowObject.transform.localScale;
    }

    Sprite CreateCircleSprite()
    {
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
        if (enablePulse && glowObject != null && glowObject.activeSelf)
        {
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            glowObject.transform.localScale = baseScale * pulse;
            
            Color currentColor = glowColor;
            currentColor.a = glowColor.a * (0.7f + pulse * 0.3f);
            glowRenderer.color = currentColor;
        }
    }

    // --- MODIFIED METHODS ---

    public void SetActiveState(bool isActive)
    {
        if (isActive) EnableGlow();
        else DisableGlow();
    }

    public void EnableGlow()
    {
        // Nyalakan Glow
        if (glowObject != null) glowObject.SetActive(true);
        
        // Nyalakan Teks/Konten lain
        foreach(var obj in contentsToToggle)
        {
            if(obj != null) obj.SetActive(true);
        }
    }

    public void DisableGlow()
    {
        // Matikan Glow
        if (glowObject != null) glowObject.SetActive(false);

        // Matikan Teks/Konten lain
        foreach(var obj in contentsToToggle)
        {
            if(obj != null) obj.SetActive(false);
        }
    }

    // Helper methods sisa
    public void SetGlowColor(Color color)
    {
        glowColor = color;
        if (glowRenderer != null) glowRenderer.color = color;
    }

    public void SetGlowSize(float size)
    {
        glowSize = size;
        baseScale = Vector3.one * size;
        if (glowObject != null) glowObject.transform.localScale = baseScale;
    }
    
    public void EnableTrail() { trailEnabled = true; if (trailParticles != null) trailParticles.Play(); }
    public void DisableTrail() { trailEnabled = false; if (trailParticles != null) trailParticles.Stop(); }
}