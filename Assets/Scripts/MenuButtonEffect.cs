using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Decoration Icons")]
    public GameObject leftIcon;
    public GameObject rightIcon;
    void OnEnable()
    {
        // Reset icon agar selalu hilang saat menu baru dibuka
        if(leftIcon != null) leftIcon.SetActive(false);
        if(rightIcon != null) rightIcon.SetActive(false);
    }

    // Saat mouse masuk
    public void OnPointerEnter(PointerEventData eventData)
    {
        if(leftIcon != null) leftIcon.SetActive(true);
        if(rightIcon != null) rightIcon.SetActive(true);
    }

    // Saat mouse keluar
    public void OnPointerExit(PointerEventData eventData)
    {
        if(leftIcon != null) leftIcon.SetActive(false);
        if(rightIcon != null) rightIcon.SetActive(false);
    }
}