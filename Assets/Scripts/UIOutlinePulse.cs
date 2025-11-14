// public class UIOutlinePulse : MonoBehaviour
// {
//     public Image targetImage;
//     public float pulseSpeed = 2f;
//     public Color baseColor = Color.yellow;
//     private Material mat;

//     void Start()
//     {
//         if (targetImage != null)
//             mat = targetImage.material;
//     }

//     void Update()
//     {
//         if (mat == null) return;
//         float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
//         Color c = baseColor * Mathf.Lerp(0.5f, 1.5f, t);
//         c.a = baseColor.a;
//         mat.SetColor("_OutlineColor", c);
//     }
// }