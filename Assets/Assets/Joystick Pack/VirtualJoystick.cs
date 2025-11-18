using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    [Header("References")]
    public Image joystickBackground;
    public Image joystickHandle;
    
    [Header("Settings")]
    [SerializeField]
    private float handleRange = 75f; 

    private Vector2 inputDirection = Vector2.zero;
    
    // Store the center position set on PointerDown
    private Vector2 joystickCenter = Vector2.zero;

    void Start()
    {
        // Hide the joystick elements at the start
        joystickBackground.gameObject.SetActive(false);
        joystickHandle.gameObject.SetActive(false);
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Compare the new touch position to the center of the joystick
        Vector2 direction = eventData.position - joystickCenter;
        
        // Clamp the handle's movement to the 'handleRange'
        Vector2 clampedDirection = Vector2.ClampMagnitude(direction, handleRange);

        // Calculate input direction (normalized from -1 to 1)
        inputDirection = clampedDirection / handleRange;
        
        // Move the handle
        joystickHandle.rectTransform.position = joystickCenter + clampedDirection;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // 1. Set the joystick's new center to the touch position
        joystickCenter = eventData.position;

        // 2. Move the joystick background to this new center
        joystickBackground.rectTransform.position = joystickCenter;
        
        // 3. Move the joystick handle to this new center
        joystickHandle.rectTransform.position = joystickCenter;

        // 4. Show the joystick
        joystickBackground.gameObject.SetActive(true);
        joystickHandle.gameObject.SetActive(true);

        // 5. Run the OnDrag logic immediately to snap the handle
        //    if the user's finger is already slightly off-center
        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // 1. Reset the input direction
        inputDirection = Vector2.zero;
        
        // 2. Hide the joystick elements
        joystickBackground.gameObject.SetActive(false);
        joystickHandle.gameObject.SetActive(false);
        joystickHandle.rectTransform.anchoredPosition = Vector3.zero;
    }

    /// <summary>
    /// Gets the current input direction of the joystick.
    /// </summary>
    /// <returns>A Vector2 with X and Y values between -1 and 1.</returns>
    public Vector2 GetInputDirection()
    {
        return inputDirection;
    }

    public void ResetInputDirection()
    {
        inputDirection = Vector2.zero;
    }
}

// using UnityEngine;
// using UnityEngine.UI;
// using UnityEngine.EventSystems;

// public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
// {
//     public Image joystickBackground;
//     public Image joystickHandle;
    
//     private Vector2 inputDirection = Vector2.zero;
//     private Vector2 joystickStartPosition;
    
//     [SerializeField]
//     private float handleRange = 50f; // Maximum distance the handle can move from center

//     void Start()
//     {
//         joystickStartPosition = joystickHandle.rectTransform.anchoredPosition;
//     }

//     public void OnDrag(PointerEventData eventData)
//     {
//         Vector2 direction = eventData.position - (Vector2)joystickBackground.rectTransform.position;
        
//         // Calculate input direction normalized
//         inputDirection = (direction.magnitude > joystickBackground.rectTransform.sizeDelta.x / 2f) 
//             ? direction.normalized 
//             : direction / (joystickBackground.rectTransform.sizeDelta.x / 2f);
        
//         // Move the handle
//         joystickHandle.rectTransform.anchoredPosition = 
//             joystickStartPosition + inputDirection * handleRange;
//     }

//     public void OnPointerDown(PointerEventData eventData)
//     {
//         OnDrag(eventData);
//     }

//     public void OnPointerUp(PointerEventData eventData)
//     {
//         // Reset joystick
//         inputDirection = Vector2.zero;
//         joystickHandle.rectTransform.anchoredPosition = joystickStartPosition;
//     }

//     public Vector2 GetInputDirection()
//     {
//         return inputDirection;
//     }
// }