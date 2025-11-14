using UnityEngine;
using SpriteGlow;

public class GlowSetup : MonoBehaviour
{
    private SpriteGlow.SpriteGlow spriteGlow;

    void Start()
    {
        spriteGlow = GetComponent<SpriteGlow.SpriteGlow>();

        if (spriteGlow != null)
        {
            // Just use the base color - don't multiply it!
            spriteGlow.GlowColor = Color.white;
            
            // Keep brightness low when using bloom (1-2 range is usually good)
            spriteGlow.GlowBrightness = 1.5f;
            
            // You can also adjust these for better results:
            spriteGlow.OutlineWidth = 2;  // Try 1-3 depending on sprite size
            spriteGlow.AlphaThreshold = 0.01f;
        }
    }
}