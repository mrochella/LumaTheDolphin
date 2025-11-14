using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class JumpArea : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Floating Jump Visual")]
    [SerializeField] private RectTransform jumpVisual;          // Ikon yang nongol di jempol
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);

    private RectTransform areaRect;     // RectTransform area klik (this)
    private Image visualImage;          // Image di jumpVisual
    private bool isPressed = false;
    private bool jumpTriggered = false;

    private void Awake()
    {
        areaRect = transform as RectTransform;

        // Pastikan area bisa nangkep tap: butuh Image + raycastTarget
        var areaImage = GetComponent<Image>();
        if (areaImage == null)
            areaImage = gameObject.AddComponent<Image>();

        var c = areaImage.color;
        c.a = 0f; // transparan tapi tetap ada komponen Image
        areaImage.color = c;
        areaImage.raycastTarget = true;

        // Setup visual
        if (jumpVisual != null)
        {
            visualImage = jumpVisual.GetComponent<Image>();
            jumpVisual.gameObject.SetActive(false);    // sembunyikan di awal

            if (visualImage != null)
                visualImage.color = normalColor;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (jumpVisual != null && areaRect != null)
        {
            // Konversi posisi tap (screen) ke lokal di dalam areaRect
            Vector2 localPoint;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    areaRect,
                    eventData.position,
                    eventData.pressEventCamera,
                    out localPoint))
            {
                // Taruh ikon tepat di posisi tap
                jumpVisual.anchoredPosition = localPoint;
            }

            jumpVisual.gameObject.SetActive(true);

            if (visualImage != null)
                visualImage.color = pressedColor;
        }

        isPressed = true;
        jumpTriggered = true;  // Kayak GetKeyDown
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

    /// <summary>
    /// Sekali per tap (kayak Input.GetKeyDown)
    /// </summary>
    public bool GetJumpPressed()
    {
        if (jumpTriggered)
        {
            jumpTriggered = false;
            return true;
        }
        return false;
    }

    /// <summary>
    /// True selama tombol ditahan (kayak Input.GetKey)
    /// </summary>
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
