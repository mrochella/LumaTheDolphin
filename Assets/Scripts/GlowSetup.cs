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
            spriteGlow.GlowColor = Color.white;
            
            spriteGlow.GlowBrightness = 1.5f;
            
            spriteGlow.OutlineWidth = 2;
            spriteGlow.AlphaThreshold = 0.01f;
        }
    }
}