using UnityEngine;

public class CoralGlow : MonoBehaviour
{
    private SpriteGlow.SpriteGlow spriteGlowComponent;
    private bool isGlowing = false;

    void Awake()
    {
        spriteGlowComponent = GetComponent<SpriteGlow.SpriteGlow>();

        if (spriteGlowComponent == null)
        {
            Debug.LogError($"CoralGlow: No SpriteGlow component found on {gameObject.name}");
            return;
        }

        var renderer = spriteGlowComponent.Renderer;
        if (renderer != null && renderer.sharedMaterial != null)
        {
            renderer.material = new Material(renderer.sharedMaterial);
            renderer.material.EnableKeyword("SPRITE_OUTLINE_OUTSIDE");

            Debug.Log($"✅ Created unique material instance for {gameObject.name}");
            Debug.Log($"Material: {renderer.material.name}, Shader: {renderer.material.shader.name}");
        }

        // Configure glow defaults
        spriteGlowComponent.GlowColor = Color.cyan;
        spriteGlowComponent.GlowBrightness = 1f;
        spriteGlowComponent.OutlineWidth = 1;
        spriteGlowComponent.AlphaThreshold = 0.2f;
        spriteGlowComponent.DrawOutside = true;

        Debug.Log($"CoralGlow: SpriteGlow configured on {gameObject.name}");

        SetGlowActive(false);
    }

    public void SetGlowActive(bool active)
    {
        if (spriteGlowComponent == null)
        {
            Debug.LogWarning("CoralGlow: Cannot set glow - component is null");
            return;
        }

        isGlowing = active;

        spriteGlowComponent.GlowBrightness = active ? 1f : 0f;
        spriteGlowComponent.OutlineWidth = (int)(active ? 1f : 0f);
        spriteGlowComponent.enabled = active;

        var renderer = spriteGlowComponent.Renderer;
        if (renderer != null)
        {
            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            block.SetFloat("_GlowBrightness", spriteGlowComponent.GlowBrightness);
            block.SetFloat("_OutlineWidth", spriteGlowComponent.OutlineWidth);
            renderer.SetPropertyBlock(block);
        }

        Debug.Log($"[{Time.time:F2}] CoralGlow: Glow set to {active} on {gameObject.name}, enabled: {spriteGlowComponent.enabled}");
    }

    public bool IsGlowing()
    {
        return isGlowing;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            TutorialManager tutorial = FindFirstObjectByType<TutorialManager>();
            if (tutorial != null)
            {
                tutorial.OnPlayerHidden(gameObject);
            }

            SetGlowActive(false);

            Debug.Log($"Player hid in {gameObject.name} - notified TutorialManager");
        }
    }
}