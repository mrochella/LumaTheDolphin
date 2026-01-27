using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class JumpArea : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Floating Jump Visual")]
    [SerializeField] private RectTransform jumpVisual; 
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);

    private RectTransform areaRect;     
    private Image visualImage;        
    private bool isPressed = false;
    private bool jumpTriggered = false;

    private void Awake()
    {
        areaRect = transform as RectTransform;

        var areaImage = GetComponent<Image>();
        if (areaImage == null)
            areaImage = gameObject.AddComponent<Image>();

        var c = areaImage.color;
        c.a = 0f; 
        areaImage.color = c;
        areaImage.raycastTarget = true;

        if (jumpVisual != null)
        {
            visualImage = jumpVisual.GetComponent<Image>();
            jumpVisual.gameObject.SetActive(false); 

            if (visualImage != null)
                visualImage.color = normalColor;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (jumpVisual != null && areaRect != null)
        {
            Vector2 localPoint;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    areaRect,
                    eventData.position,
                    eventData.pressEventCamera,
                    out localPoint))
            {
                jumpVisual.anchoredPosition = localPoint;
            }

            jumpVisual.gameObject.SetActive(true);

            if (visualImage != null)
                visualImage.color = pressedColor;
        }

        isPressed = true;
        jumpTriggered = true; 
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;

        if (jumpVisual != null)
        {
            jumpVisual.gameObject.SetActive(false);

            if (visualImage != null)
                visualImage.color = normalColor;
        }
    }
    public bool GetJumpPressed()
    {
        if (jumpTriggered)
        {
            jumpTriggered = false;
            return true;
        }
        return false;
    }
    public bool IsPressed()
    {
        return isPressed;
    }

    private void OnDisable()
    {
        isPressed = false;
        jumpTriggered = false;

        if (jumpVisual != null)
            jumpVisual.gameObject.SetActive(false);
    }
}
