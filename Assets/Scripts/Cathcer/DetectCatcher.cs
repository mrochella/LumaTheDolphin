using UnityEngine;
using System.Collections.Generic;

public class DetectCatcher : MonoBehaviour
{
    private HashSet<HidingSpot> currentHidingSpots = new HashSet<HidingSpot>();
    private SpriteRenderer spriteRenderer;
    
    public Transform[] checkPoints;

    public bool isHiding;
    private WaterPlayerWithAnimationDeadController playerController;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        playerController = GetComponent<WaterPlayerWithAnimationDeadController>();
        if (playerController == null)
        {
            Debug.LogError("DetectCatcher: Tidak dapat menemukan script WaterPlayerWithAnimationDeadController!");
        }

        if (checkPoints.Length == 0)
        {
            Debug.LogWarning("Warning: Tidak ada 'checkPoints' yang di-assign di DetectCatcher!");
        }
    }
    
    public void RegisterHidingSpot(HidingSpot spot)
    {
        currentHidingSpots.Add(spot);
        CheckIfFullyHidden();
        Debug.Log("REGISTER HIDING SPOT");
    }
    
    public void UnregisterHidingSpot(HidingSpot spot)
    {
        currentHidingSpots.Remove(spot);
        CheckIfFullyHidden();
        Debug.Log("UNREGISTER HIDING SPOT");
    }
    
    void OnTriggerStay2D(Collider2D collision)
    {

        if (playerController != null && playerController.IsDead())
        {
             return;
        }

        if (collision.CompareTag("Catcher"))
        {
            Collider2D catcherCollider = collision;

            if (IsCaughtBy(catcherCollider))
            {
                spriteRenderer.color = new Color(155 / 255f, 0 / 255f, 0 / 255f);

                CatcherLightEffect lightEffect = collision.GetComponent<CatcherLightEffect>();
                if (lightEffect != null)
                {
                    lightEffect.TriggerCaughtEffect();
                }

                if (playerController != null)
                {
                    playerController.StartDeathSequence("Light"); 
                }
            }
            else
            {
                spriteRenderer.color = new Color(255 / 255f, 255 / 255f, 255 / 255f);
            }
        }
    }
    
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Catcher"))
        {
            spriteRenderer.color = new Color(255 / 255f, 255 / 255f, 255 / 255f);
        }
    }
    
    bool IsCaughtBy(Collider2D catcherCollider)
    {

        foreach (Transform pointTransform in checkPoints)
        {
            Vector2 worldPoint = pointTransform.position;
            
            bool pointIsHidden = false;
            foreach (HidingSpot spot in currentHidingSpots)
            {
                if (spot.ContainsPoint(worldPoint))
                {
                    pointIsHidden = true;
                    break;
                }
            }
            
            if (!pointIsHidden)
            {
                if (catcherCollider.OverlapPoint(worldPoint))
                {
                    return true;
                }
            }
        }
        
        return false;
    }
    
    void CheckIfFullyHidden()
    {
        if (currentHidingSpots.Count == 0)
        {
            isHiding = false;
            return;
        }
        
        foreach (Transform pointTransform in checkPoints)
        {
            Vector2 worldPoint = pointTransform.position;

            bool pointIsInAnySpot = false;
            
            foreach (HidingSpot spot in currentHidingSpots)
            {
                if (spot.ContainsPoint(worldPoint))
                {
                    pointIsInAnySpot = true;
                    break;
                }
            }
            
            if (!pointIsInAnySpot)
            {
                isHiding = false;
                return;
            }
        }
        
        bool wasHiding = isHiding;
        isHiding = true;

        if (!wasHiding)
        {
            foreach (HidingSpot spot in currentHidingSpots)
            {
                TutorialManager tutManager = FindObjectOfType<TutorialManager>();
                if (tutManager != null)
                {
                    tutManager.OnPlayerHidden(spot.gameObject);
                }
            }
        }
    }
}
