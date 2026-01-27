using UnityEngine;
using System.Collections;

public class Timer : MonoBehaviour
{
    public float rotateAmount = -180f;   
    public float rotateSpeed = 300f;   
    public float pauseDuration = 0.2f; 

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

            while (Mathf.Abs(Mathf.DeltaAngle(currentZ, targetZ)) > 0.1f)
            {
                currentZ = Mathf.Lerp(currentZ, targetZ, rotateSpeed * Time.deltaTime / 360f);
                transform.rotation = Quaternion.Euler(0, 0, currentZ);
                yield return null;
            }

            transform.rotation = Quaternion.Euler(0, 0, targetZ);

            yield return new WaitForSeconds(pauseDuration);
        }
    }
}
