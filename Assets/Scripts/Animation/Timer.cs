using UnityEngine;
using System.Collections;

public class Timer : MonoBehaviour
{
    public float rotateAmount = -180f;   // berapa derajat sekali muter
    public float rotateSpeed = 300f;   // kecepatan muter (deg/s)
    public float pauseDuration = 0.2f; // jeda setelah muter

    void Start()
    {
        StartCoroutine(SpinLoop());
    }

    IEnumerator SpinLoop()
    {
        while (true)
        {
            float targetZ = transform.eulerAngles.z - rotateAmount;
            float currentZ = transform.eulerAngles.z;

            if(currentZ < targetZ) targetZ -= 360f;

            // Rotasi halus ke target
            while (Mathf.Abs(Mathf.DeltaAngle(currentZ, targetZ)) > 0.1f)
            {
                currentZ = Mathf.Lerp(currentZ, targetZ, rotateSpeed * Time.deltaTime / 360f);
                transform.rotation = Quaternion.Euler(0, 0, currentZ);
                yield return null;
            }

            // Pastikan tepat di target
            transform.rotation = Quaternion.Euler(0, 0, targetZ);

            // Berhenti dulu
            yield return new WaitForSeconds(pauseDuration);
        }
    }
}
