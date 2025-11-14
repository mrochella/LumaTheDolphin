using UnityEngine;

public class HidingSpot : MonoBehaviour
{
    private PolygonCollider2D polyCollider;

    void Start()
    {
        polyCollider = GetComponent<PolygonCollider2D>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        DetectCatcher player = other.GetComponent<DetectCatcher>();
        DetectCatcherOld playerOld = other.GetComponent<DetectCatcherOld>();
        if (player != null) player.RegisterHidingSpot(this);
        if (playerOld != null) playerOld.RegisterHidingSpot(this);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        DetectCatcher player = other.GetComponent<DetectCatcher>();
        DetectCatcherOld playerOld = other.GetComponent<DetectCatcherOld>();
        if (player != null) player.UnregisterHidingSpot(this);
        if (playerOld != null) player.UnregisterHidingSpot(this);
    }

    public bool ContainsPoint(Vector2 worldPoint)
    {
        return polyCollider.OverlapPoint(worldPoint);
    }
}
