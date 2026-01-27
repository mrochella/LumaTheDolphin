using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Tooltip("Camera to follow (usually your main camera).")]
    [SerializeField] private Transform cam;

    [Tooltip("How strong the parallax is. Bigger = moves more. Far background = small number, like 0.1")]
    [SerializeField] private float parallaxStrength = 0.2f;

    private Vector3 startPos;        
    private Vector3 camStartPos;     

    void Start()
    {
        if (cam == null)
        {
            cam = Camera.main.transform;
        }

        startPos = transform.position;
        camStartPos = cam.position;
    }

    void LateUpdate()
    {
        Vector3 camDelta = cam.position - camStartPos;

        Vector3 targetPos = startPos + camDelta * parallaxStrength;

        targetPos.y = startPos.y;
        targetPos.z = startPos.z;

        transform.position = targetPos;
    }
}
