using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class ChapterController : MonoBehaviour
{
    [Header("Item Chapters")]
    public List<RectTransform> chapterItems;
    public RectTransform container;
    public Button selectButton;
    
    [Header("Pengaturan Scene")]
    public string[] sceneNames; 
    public string mainMenuSceneName = "MainMenu";

    [Header("Pengaturan Visual")]
    public float itemSpacing = 500f;
    public float centerScale = 1.2f;
    public float sideScale = 0.7f;
    public float lerpSpeed = 5f;
    public float swipeThreshold = 100f;

    [SerializeField] Animator transitionAnim;

    private int currentChapterIndex = 0;
    private Vector2 targetContainerPosition;
    private Vector2 startTouchPosition;

    void Update()
    {
        container.anchoredPosition = Vector2.Lerp(
            container.anchoredPosition,
            targetContainerPosition,
            Time.deltaTime * lerpSpeed
        );

        UpdateChapterScalesAndGlow();
    }

    void UpdateChapterPositions()
    {
        targetContainerPosition = new Vector2(
            -currentChapterIndex * itemSpacing,
            container.anchoredPosition.y
        );
    }
    
    void UpdateChapterScalesAndGlow()
    {
        for (int i = 0; i < chapterItems.Count; i++)
        {
            bool isSelected = (i == currentChapterIndex);

            float targetScale = isSelected ? centerScale : sideScale;
            
            chapterItems[i].localScale = Vector3.Lerp(
                chapterItems[i].localScale,
                new Vector3(targetScale, targetScale, 1f),
                Time.deltaTime * lerpSpeed
            );
            
            ChapterMenuGlowEffect glowEffect = chapterItems[i].GetComponentInChildren<ChapterMenuGlowEffect>();
            
            if (glowEffect != null)
            {
                glowEffect.SetActiveState(isSelected);
            }
        }

        if (selectButton != null)
        {
            bool isChapterAvailable = currentChapterIndex < sceneNames.Length && !string.IsNullOrEmpty(sceneNames[currentChapterIndex]);
            selectButton.interactable = isChapterAvailable;
        }
    }

    public void SelectNext()
    {
        if (currentChapterIndex < chapterItems.Count - 1)
        {
            currentChapterIndex++;
            UpdateChapterPositions();
        }
    }

    public void SelectPrevious()
    {
        if (currentChapterIndex > 0)
        {
            currentChapterIndex--;
            UpdateChapterPositions();
        }
    }

    public void OnStartSwipe(BaseEventData eventData)
    {
        PointerEventData pointerData = (PointerEventData)eventData;
        startTouchPosition = pointerData.position;
    }

    public void OnEndSwipe(BaseEventData eventData)
    {
        PointerEventData pointerData = (PointerEventData)eventData;
        Vector2 endTouchPosition = pointerData.position;

        float swipeDistance = endTouchPosition.x - startTouchPosition.x;

        if (Mathf.Abs(swipeDistance) > swipeThreshold)
        {
            if (swipeDistance < 0)
            {
                SelectNext();
            }
            else
            {
                SelectPrevious();
            }
        }
    }

    public void PlaySelectedChapter()
    {
        if (currentChapterIndex < sceneNames.Length && !string.IsNullOrEmpty(sceneNames[currentChapterIndex]))
        {
            StartCoroutine(StartPlaySelectedChapter());
        }
        else
        {
            Debug.Log("This chapter is not yet available.");
        }
    }

    public void BackToMainMenu()
    {
        StartCoroutine(StartBackToMainMenu());
    }

    IEnumerator StartBackToMainMenu()
    {
        transitionAnim.SetTrigger("End");
        
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(mainMenuSceneName);
    }

    IEnumerator StartPlaySelectedChapter()
    {
        transitionAnim.SetTrigger("End");
        yield return new WaitForSeconds(1);
        if (sceneNames.Length > currentChapterIndex)
        {
            string targetScene = sceneNames[currentChapterIndex];
            
            SceneData.sceneToLoad = targetScene;
            SceneManager.LoadScene("Loading Screen New");
            
            Debug.Log("Membuka Scene: " + targetScene);
        }
        else
        {
            Debug.LogError("Nama Scene belum diisi di Inspector untuk index: " + currentChapterIndex);
        }
    }
}