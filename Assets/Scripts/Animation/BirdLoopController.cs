// using System.Collections;
// using UnityEngine;

// public class BirdLoopController : MonoBehaviour
// {
//     [Header("Movement")]
//     public Transform startPoint;
//     public Transform endPoint;
//     public float speed = 5.0f;

//     [Header("Fading")]
//     public float fadeTime = 1.0f;

//     private SpriteRenderer[] renderers;

//     void Start()
//     {
//         renderers = GetComponentsInChildren<SpriteRenderer>();
//         transform.position = startPoint.position;
//         StartCoroutine(FlyLoop());
//     }

//     IEnumerator FlyLoop()
//     {
//         while (true)
//         {
//             transform.position = startPoint.position;
//             yield return StartCoroutine(Fade(1.0f));

//             while (transform.position != endPoint.position)
//             {
//                 transform.position = Vector3.MoveTowards(
//                     transform.position, 
//                     endPoint.position, 
//                     speed * Time.deltaTime
//                 );
//                 yield return null;
//             }

//             yield return StartCoroutine(Fade(0.0f));
//         }
//     }

//     IEnumerator Fade(float targetAlpha)
//     {
//         float startAlpha = renderers[0].color.a;
        
//         float timer = 0.0f;

//         while (timer < fadeTime)
//         {
//             float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, timer / fadeTime);

//             foreach (SpriteRenderer sr in renderers)
//             {
//                 Color newColor = sr.color;
//                 newColor.a = newAlpha;
//                 sr.color = newColor;
//             }

//             timer += Time.deltaTime;
//             yield return null;
//         }

//         foreach (SpriteRenderer sr in renderers)
//         {
//             Color newColor = sr.color;
//             newColor.a = targetAlpha;
//             sr.color = newColor;
//         }
//     }
// }

using System.Collections;
using UnityEngine;

public class BirdLoopController : MonoBehaviour
{
    [Header("Movement")]
    public Transform startPoint;
    public Transform endPoint;
    public float speed = 5.0f;

    [Header("Fading")]
    public float fadeTime = 1.0f;
    public float fadeStartDistance = 5.0f;

    private SpriteRenderer[] renderers;

    void Start()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        transform.position = startPoint.position;
        SetAlpha(0f);
        StartCoroutine(FlyLoop());
    }

    void SetAlpha(float alpha)
    {
        foreach (SpriteRenderer sr in renderers)
        {
            if (sr == null) continue;
            Color newColor = sr.color;
            newColor.a = alpha;
            sr.color = newColor;
        }
    }

    IEnumerator FlyLoop()
    {
        while (true)
        {
            transform.position = startPoint.position;

            float totalDistance = Vector3.Distance(startPoint.position, endPoint.position);
            if (totalDistance < 0.01f) yield break;

            float totalTime = totalDistance / speed;
            float timer = 0.0f;

            while (timer < totalTime)
            {
                timer += Time.deltaTime;
                float t = Mathf.Min(timer / totalTime, 1.0f);
                
                transform.position = Vector3.Lerp(startPoint.position, endPoint.position, t);

                float distanceToEnd = Vector3.Distance(transform.position, endPoint.position);

                if (timer < fadeTime)
                {
                    SetAlpha(Mathf.Lerp(0f, 1f, timer / fadeTime));
                }
                else if (distanceToEnd < fadeStartDistance)
                {
                    float fadeT = 1.0f - (distanceToEnd / Mathf.Max(fadeStartDistance, 0.01f));
                    SetAlpha(Mathf.Lerp(1f, 0f, fadeT));
                }
                else
                {
                    SetAlpha(1f);
                }
                
                yield return null;
            }
            
            SetAlpha(0f);
        }
    }
}