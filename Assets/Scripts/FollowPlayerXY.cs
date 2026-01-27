using UnityEngine;

public class FollowPlayerXY : MonoBehaviour
{
    [Header("Target")]
    public Transform playerTransform;

    [Header("Follow Settings")]
    public float moveSpeed = 1000f; 

    [Header("X Clamp")]
    public float minX = 0f;   
    public float maxX = 300f;     

    [Header("Y Clamp")]
    public float minY = 0f;       
    public float maxY = 50f;      

    [Header("Z / Depth Lock")]
    public float cameraZPosition = -10f;

    private FollowPlayerXYLogic logic;

    private void Awake()
    {
        logic = new FollowPlayerXYLogic();
    }

    private void Start()
    {
        transform.position = logic.CalculateClampedPosition(
            playerTransform.position,
            minX, maxX,
            minY, maxY,
            cameraZPosition
        );
    }

    private void LateUpdate()
    {
        Vector3 targetPosition = logic.CalculateClampedPosition(
            playerTransform.position,
            minX, maxX,
            minY, maxY,
            cameraZPosition
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
    }
}
