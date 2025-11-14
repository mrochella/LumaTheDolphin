using UnityEngine;

public class FloatingBoat : MonoBehaviour
{
    [Header("Motion Settings")]
    public float floatAmplitude = 0.15f;     // tinggi naik-turun
    public float floatFrequency = 0.5f;     // kecepatan naik-turun
    public float tiltAngle = 3f;            // derajat miring kiri-kanan

    [Header("Drift Settings")]
    public float driftAmplitude = 0.3f;     // jarak maju-mundur
    public float driftFrequency = 0.6f;    // kecepatan gerak maju-mundur

    float startY;
    float startX;
    float timeOffset;

    void Start()
    {
        startY = transform.position.y;
        startX = transform.position.x;
        timeOffset = Random.value * 10f; // fase acak supaya tiap boat beda
    }

    void Update()
    {
        float t = Time.time + timeOffset;

        // naik-turun lembut
        float newY = startY + Mathf.Sin(t * floatFrequency) * floatAmplitude;

        // maju-mundur perlahan
        float newX = startX + Mathf.Sin(t * driftFrequency) * driftAmplitude;

        // goyang kiri-kanan kecil
        float tilt = Mathf.Sin(t * floatFrequency * 2f) * tiltAngle;

        transform.position = new Vector3(newX, newY, transform.position.z);
        transform.rotation = Quaternion.Euler(0, transform.eulerAngles.y, tilt);
    }
}
