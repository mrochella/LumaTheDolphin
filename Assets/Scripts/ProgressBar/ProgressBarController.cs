using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ProgressBarController : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform levelStart;
    public Transform levelEnd;
    public Slider progressBar;
    public RectTransform fillRect;
    public RectTransform playerMarker;
    public Transform[] boxPositions;
    public RectTransform[] boxMarkers;

    private RectTransform sliderRect;
    private RectTransform fillAreaRect;
    private float fillAreaWidth;

    IEnumerator Start()
    {
        // sanity
        if (progressBar == null) yield break;
        sliderRect = progressBar.GetComponent<RectTransform>();

        // Find the Fill Area rect (common default name). If your hierarchy differs, assign fillAreaRect in inspector instead.
        Transform fa = progressBar.transform.Find("Fill Area");
        if (fa != null) fillAreaRect = fa.GetComponent<RectTransform>();
        else fillAreaRect = sliderRect; // fallback to slider rect if Fill Area missing

        // Wait one frame to avoid initial UI flicker, then initialize
        yield return null;

        // Ensure slider values are 0-1 and start at 0
        progressBar.minValue = 0f;
        progressBar.maxValue = 1f;
        progressBar.value = 0f;

        // Calculate current fill area width
        fillAreaWidth = fillAreaRect.rect.width;

        // Make sure fillRect is left-anchored and pivoted so resizing grows to the right
        if (fillRect != null)
        {
            fillRect.anchorMin = new Vector2(0f, fillRect.anchorMin.y);
            fillRect.anchorMax = new Vector2(0f, fillRect.anchorMax.y);
            fillRect.pivot = new Vector2(0f, fillRect.pivot.y); // left pivot
            // position at left edge of Fill Area
            fillRect.anchoredPosition = new Vector2(0f, fillRect.anchoredPosition.y);
            // start empty
            fillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0f);
        }
    }

    void Update()
    {
        if (player == null || levelStart == null || levelEnd == null) return;

        // Recalculate fill area width if layout changed (optional but useful)
        fillAreaWidth = fillAreaRect.rect.width;

        // compute player progress (0..1) based on world x positions
        float totalDistance = levelEnd.position.x - levelStart.position.x;
        float playerDistance = player.position.x - levelStart.position.x;
        float progress = (totalDistance == 0f) ? 0f : Mathf.Clamp01(playerDistance / totalDistance);

        // Update slider value (optional — slider will not control the fill rect since you cleared the Fill Rect in inspector)
        progressBar.value = progress;

        if (fillRect != null)
        {
            float fillWidth = progress * fillAreaWidth;
            fillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fillWidth);
            // anchoredPosition.x should stay 0 because pivot=0 and anchors pinned to left of Fill Area:
            Vector2 aPos = fillRect.anchoredPosition;
            aPos.x = 0f;
            fillRect.anchoredPosition = aPos;
        }

        // Move the player marker (if you still want it)
        if (playerMarker != null)
        {
            float barWidth = sliderRect.rect.width;
            Vector2 pos = playerMarker.anchoredPosition;
            pos.x = progress * barWidth - (barWidth / 2f);
            playerMarker.anchoredPosition = pos;
        }

        // Update box markers (same coordinate space as playerMarker)
        if (boxPositions != null && boxMarkers != null)
        {
            float total = totalDistance;
            for (int i = 0; i < boxPositions.Length && i < boxMarkers.Length; i++)
            {
                if (boxMarkers[i] == null || boxPositions[i] == null) continue;
                float boxProg = (total == 0f) ? 0f : Mathf.Clamp01((boxPositions[i].position.x - levelStart.position.x) / total);
                Vector2 markerPos = boxMarkers[i].anchoredPosition;
                markerPos.x = boxProg * sliderRect.rect.width - (sliderRect.rect.width / 2f);
                boxMarkers[i].anchoredPosition = markerPos;
            }
        }
    }
}