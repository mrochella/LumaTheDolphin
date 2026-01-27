using UnityEngine;
using System.Collections;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D))]
public class CatcherLightEffect : MonoBehaviour
{
    [Header("Blink Settings")]
    [SerializeField] private Color caughtColor = Color.red; 
    [SerializeField] private float blinkIntensity = 5f;    
    [SerializeField] private int blinkCount = 3;          
    [SerializeField] private float blinkDuration = 0.1f;    

    private Light2D spotLight;
    private Color originalColor;
    private float originalIntensity;
    private bool isBlinking = false;

    void Awake()
    {
        spotLight = GetComponent<Light2D>();
        
        originalColor = spotLight.color;
        originalIntensity = spotLight.intensity;
    }

    public void TriggerCaughtEffect()
    {
        if (!isBlinking)
        {
            StartCoroutine(BlinkEffectCoroutine());
        }
    }

    private IEnumerator BlinkEffectCoroutine()
    {
        isBlinking = true;

        for (int i = 0; i < blinkCount; i++)
        {
            spotLight.color = caughtColor;
            spotLight.intensity = blinkIntensity;
            yield return new WaitForSeconds(blinkDuration);

            spotLight.color = originalColor;
            spotLight.intensity = originalIntensity;
            yield return new WaitForSeconds(blinkDuration);
        }

        spotLight.color = originalColor;
        spotLight.intensity = originalIntensity;
        
        isBlinking = false;
    }
}