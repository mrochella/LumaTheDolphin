using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Decoration Icons")]
    public GameObject leftIcon;
    public GameObject rightIcon;
    void OnEnable()
    {
        if(leftIcon != null) leftIcon.SetActive(false);
        if(rightIcon != null) rightIcon.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(leftIcon != null) leftIcon.SetActive(true);
        if(rightIcon != null) rightIcon.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if(leftIcon != null) leftIcon.SetActive(false);
        if(rightIcon != null) rightIcon.SetActive(false);
    }
}