using UnityEngine;

public class FloatingBoat : MonoBehaviour
{
    [Header("Motion Settings")]
    public float floatAmplitude = 0.15f;    
    public float floatFrequency = 0.5f; 
    public float tiltAngle = 3f; 

    [Header("Drift Settings")]
    public float driftAmplitude = 0.3f; 
    public float driftFrequency = 0.6f; 

    float startY;
    float startX;
    float timeOffset;

    void Start()
    {
        startY = transform.position.y;
        startX = transform.position.x;
        timeOffset = Random.value * 10f;
    }

    void Update()
    {
        float t = Time.time + timeOffset;

        float newY = startY + Mathf.Sin(t * floatFrequency) * floatAmplitude;

        float newX = startX + Mathf.Sin(t * driftFrequency) * driftAmplitude;

        float tilt = Mathf.Sin(t * floatFrequency * 2f) * tiltAngle;

        transform.position = new Vector3(newX, newY, transform.position.z);
        transform.rotation = Quaternion.Euler(0, transform.eulerAngles.y, tilt);
    }
}
