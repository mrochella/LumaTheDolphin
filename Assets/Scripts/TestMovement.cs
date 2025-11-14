using UnityEngine;

public class TestMovement : MonoBehaviour
{
    void Update()
    {
        // Move right continuously
        transform.position += Vector3.right * 3f * Time.deltaTime;
    }
}