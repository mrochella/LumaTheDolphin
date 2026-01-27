using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System;

public class BoxController : MonoBehaviour
{
    [Header("Box GameObjects")]
    public GameObject closedBox;
    public GameObject openedBox;

    [Header("Glow Effect")]
    public GameObject glowEffect;
    public float glowDuration = 0.5f;

    [Header("Card Settings")]
    public GameObject cardPrefab;
    public Sprite cardBackSprite;
    public Canvas targetCanvas;
    public float cardPopDuration = 0.5f;
    public float cardStartScale = 0.1f;
    public float cardEndScale = 1f;
    public AnimationCurve cardScaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Overlay Settings")]
    public Color overlayColor = new Color(0, 0, 0, 0.7f);
    public float overlayFadeDuration = 0.3f;

    [Header("Tap to Continue Settings")]
    public string continueText = "Tap to Continue";
    public float textBlinkSpeed = 1.5f;
    public TMP_FontAsset customFont;
    public float tapTextFontSize = 36f;
    public Color tapTextColor = Color.white;
    public Color tapTextOutlineColor = Color.black;
    public float tapTextOutlineWidth = 0.2f;

    [Header("Settings")]
    public ParticleSystem openParticles;
    private bool isInteractable = false;
    public bool isOpened = false;
    private Collider2D boxCollider;
    private GameObject spawnedCard;
    private GameObject overlayObject;
    private GameObject tapTextObject;
    private bool waitingForTap = false;

    [Header("Box Info")]
    public int boxIndex;

    [Header("Coin Requirements")]
    public int coinsRequiredToOpen = 10;

    [Header("Audio Settings")]
    public AudioClip audioOnClose;
    [SerializeField] private AudioClip openSFX;

    [Header("UI Feedback")]
    [SerializeField] private Image damageOverlayImage;
    [SerializeField] private TextMeshProUGUI textMeshProUGUI;

    [Header("Disabled Input System (on Card Open)")]
    [SerializeField] private GameObject joystickBackground;
    [SerializeField] private GameObject joystickHandle;    

    void Awake()
    {
        if (damageOverlayImage != null)
        {
            damageOverlayImage.gameObject.SetActive(false);
        }
    }

    void Start()
    {
        boxCollider = GetComponent<Collider2D>();
        closedBox.SetActive(true);
        openedBox.SetActive(false);

        if (glowEffect != null)
            glowEffect.SetActive(false);

        if (targetCanvas == null)
        {
            targetCanvas = FindObjectOfType<Canvas>();
        }
    }

    void Update()
    {
        if (waitingForTap && (Input.GetMouseButtonDown(0) || Input.touchCount > 0))
        {
            StartCoroutine(CloseCardAndOverlay());
            if (audioOnClose != null) AudioManager.instance.Play(audioOnClose);
            if (damageOverlayImage != null)
            {
                StartCoroutine(CloseCardHaptic());
                damageOverlayImage.gameObject.SetActive(true);
                StartCoroutine(HeartbeatEffectCoroutine());
            }
            if (textMeshProUGUI != null)
            {
                StartCoroutine(PlayVOSubtitle());
            }
        }
    }

    public void SetInteractable(bool canInteract)
    {
        isInteractable = canInteract && !isOpened;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"Box {boxIndex} - Trigger entered by: {collision.gameObject.name}");
        Debug.Log($"Box {boxIndex} - isInteractable: {isInteractable}, isOpened: {isOpened}");

        if (collision.CompareTag("Player") && isInteractable && !isOpened)
        {
            // Check if player has enough coins
            if (CoinManager.instance != null)
            {
                int currentCoins = CoinManager.instance.CurrentCoins;
                Debug.Log($"Box {boxIndex} - Current coins: {currentCoins}, Required: {coinsRequiredToOpen}");

                if (currentCoins >= coinsRequiredToOpen)
                {
                    Debug.Log($"Box {boxIndex} - Opening! Player has enough coins.");
                    AudioManager.instance.Play(openSFX);
                    StartCoroutine(OpenBoxWithGlow());
                }
                else
                {
                    Debug.Log($"Box {boxIndex} - Not enough coins! Need {coinsRequiredToOpen}, have {currentCoins}");
                    ShowNotEnoughCoinsMessage();
                }
            }
            else
            {
                Debug.LogWarning($"Box {boxIndex} - CoinManager instance not found!");
            }
        }
        else if (!collision.CompareTag("Player"))
        {
            Debug.Log($"Box {boxIndex} - Collision is not Player (tag: {collision.tag})");
        }
    }

    private void ShowNotEnoughCoinsMessage()
    {
        Debug.Log($"You need {coinsRequiredToOpen} coins to open this box!");
    }

    private IEnumerator OpenBoxWithGlow()
    {
        isOpened = true;
        boxCollider.enabled = false;

        joystickBackground.SetActive(false);
        joystickHandle.SetActive(false);

        TutorialManager tutorialManager = FindObjectOfType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.OnBoxOpened(boxIndex);
        }

        if (glowEffect != null)
            glowEffect.SetActive(true);

        yield return new WaitForSeconds(glowDuration * 0.5f);

        closedBox.SetActive(false);
        openedBox.SetActive(true);

        if (boxIndex == 1)
        {
            Debug.Log("Box 1 opened — Goal changed to 20!");
            if (CoinManager.instance != null)
            {
                CoinManager.instance.SetTotalCoins(20);
            }
            else
            {
                Debug.LogWarning("CoinManager instance not found!");
            }
        }
        else if (boxIndex == 2)
        {
            Debug.Log("Box 2 opened — Tutorial completed!");
        }

        yield return new WaitForSeconds(glowDuration * 0.5f);

        // Deactivate glow
        if (glowEffect != null)
            glowEffect.SetActive(false);

        // Play particles
        if (openParticles != null)
            openParticles.Play();

        // Disable player controller and UI
        WaterPlayerWithAnimationDeadController player = FindObjectOfType<WaterPlayerWithAnimationDeadController>();
        if (player != null)
        {
            player.enabled = false;

            if (player.GetComponent<Rigidbody2D>() != null)
            {
                player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            }

            if (player.joystick != null)
            {
                player.joystick.gameObject.SetActive(false);
                player.joystick.GetComponent<VirtualJoystick>().ResetInputDirection();
            }

            if (player.jumpButton != null)
            {
                player.jumpButton.gameObject.SetActive(false);
            }
        }

        yield return StartCoroutine(CreateOverlay());

        yield return StartCoroutine(SpawnCardUI());

        CreateTapToContinueText();
        waitingForTap = true;
    }

    private IEnumerator CreateOverlay()
    {
        waitingForTap = false;

        if (targetCanvas == null) yield break;

        overlayObject = new GameObject("CardOverlay");
        overlayObject.transform.SetParent(targetCanvas.transform, false);

        RectTransform overlayRect = overlayObject.AddComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.sizeDelta = Vector2.zero;
        overlayRect.anchoredPosition = Vector2.zero;

        Image overlayImage = overlayObject.AddComponent<Image>();
        overlayImage.color = new Color(overlayColor.r, overlayColor.g, overlayColor.b, 0);

        overlayObject.AddComponent<CanvasGroup>();

        float elapsed = 0f;
        Color targetColor = overlayColor;

        while (elapsed < overlayFadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / overlayFadeDuration;
            overlayImage.color = Color.Lerp(new Color(targetColor.r, targetColor.g, targetColor.b, 0), targetColor, t);
            yield return null;
        }

        overlayImage.color = targetColor;
    }

    private IEnumerator SpawnCardUI()
    {
        if (targetCanvas == null)
        {
            Debug.LogError("No Canvas assigned for card UI!");
            yield break;
        }
        
        if (cardBackSprite == null)
        {
            Debug.LogWarning("Card Back Sprite (DummyCard) is not assigned in the Inspector!");
        }

        spawnedCard = Instantiate(cardPrefab, targetCanvas.transform);
        spawnedCard.SetActive(true);

        RectTransform cardRect = spawnedCard.GetComponent<RectTransform>();
        
        Image cardImage = spawnedCard.GetComponent<Image>();
        
        if (cardImage == null)
        {
            Debug.LogError("cardPrefab does not have an Image component attached!");
            Destroy(spawnedCard);
            yield break;
        }

        Sprite frontSprite = cardImage.sprite;

        if (cardBackSprite != null)
        {
            cardImage.sprite = cardBackSprite;
        }

        cardRect.anchoredPosition = Vector2.zero;
        cardRect.SetAsLastSibling();
        cardRect.localScale = Vector3.one * cardStartScale;
        cardRect.localRotation = Quaternion.Euler(0, 180, 0);

        float elapsed = 0f;
        Quaternion startRotation = Quaternion.Euler(0, 180, 0);
        Quaternion endRotation = Quaternion.Euler(0, 0, 0);
        bool hasFlipped = false; 

        while (elapsed < cardPopDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / cardPopDuration;
            float curveValue = cardScaleCurve.Evaluate(t);

            float scale = Mathf.Lerp(cardStartScale, cardEndScale, curveValue);
            cardRect.localScale = Vector3.one * scale;

            cardRect.localRotation = Quaternion.Slerp(startRotation, endRotation, curveValue);

            if (curveValue > 0.5f && !hasFlipped)
            {
                hasFlipped = true;
                cardImage.sprite = frontSprite;
            }

            yield return null;
        }

        cardRect.localScale = Vector3.one * cardEndScale;
        cardRect.localRotation = endRotation; // (0, 0, 0)
        
        if (cardImage.sprite != frontSprite)
        {
            cardImage.sprite = frontSprite;
        }

        StartCoroutine(PulseCard());
    }

    private IEnumerator PulseCard()
    {
        if (spawnedCard == null) yield break;

        RectTransform cardRect = spawnedCard.GetComponent<RectTransform>();
        Vector3 originalScale = cardRect.localScale;
        float pulseSpeed = 2f;
        float pulseAmount = 0.05f;

        while (spawnedCard != null && waitingForTap)
        {
            float scale = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            cardRect.localScale = originalScale * scale;
            yield return null;
        }
    }

    private void CreateTapToContinueText()
    {
        if (targetCanvas == null) return;

        tapTextObject = new GameObject("TapToContinue");
        tapTextObject.transform.SetParent(targetCanvas.transform, false);

        RectTransform textRect = tapTextObject.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 0.06f);
        textRect.anchorMax = new Vector2(0.5f, 0.06f);
        textRect.sizeDelta = new Vector2(400, 100);
        textRect.anchoredPosition = Vector2.zero;

        textRect.SetAsLastSibling();

        try
        {
            TextMeshProUGUI tmpText = tapTextObject.AddComponent<TextMeshProUGUI>();
            tmpText.text = continueText;
            tmpText.fontSize = tapTextFontSize;
            tmpText.alignment = TextAlignmentOptions.Center;
            tmpText.color = tapTextColor;

            if (customFont != null)
            {
                tmpText.font = customFont;
            }

            tmpText.outlineWidth = tapTextOutlineWidth;
            tmpText.outlineColor = tapTextOutlineColor;
        }
        catch
        {
            Text regularText = tapTextObject.AddComponent<Text>();
            regularText.text = continueText;
            regularText.fontSize = (int)tapTextFontSize;
            regularText.alignment = TextAnchor.MiddleCenter;
            regularText.color = tapTextColor;
            regularText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            Outline outline = tapTextObject.AddComponent<Outline>();
            outline.effectDistance = new Vector2(2, -2);
            outline.effectColor = tapTextOutlineColor;
        }

        StartCoroutine(BlinkText());
    }

    private IEnumerator BlinkText()
    {
        if (tapTextObject == null) yield break;

        CanvasGroup canvasGroup = tapTextObject.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = tapTextObject.AddComponent<CanvasGroup>();
        }

        while (waitingForTap && tapTextObject != null)
        {
            float elapsed = 0f;
            while (elapsed < textBlinkSpeed / 2)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(1f, 0.3f, elapsed / (textBlinkSpeed / 2));
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < textBlinkSpeed / 2)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(0.3f, 1f, elapsed / (textBlinkSpeed / 2));
                yield return null;
            }
        }
    }

    private IEnumerator CloseCardAndOverlay()
    {
        waitingForTap = false;

        float duration = 0.3f;
        float elapsed = 0f;

        RectTransform cardRect = spawnedCard?.GetComponent<RectTransform>();
        Image overlayImage = overlayObject?.GetComponent<Image>();
        CanvasGroup textCanvasGroup = tapTextObject?.GetComponent<CanvasGroup>();

        Vector3 startScale = cardRect != null ? cardRect.localScale : Vector3.one;
        Color startOverlayColor = overlayImage != null ? overlayImage.color : Color.clear;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            if (cardRect != null)
                cardRect.localScale = Vector3.Lerp(startScale, Vector3.zero, t);

            if (overlayImage != null)
            {
                Color newColor = startOverlayColor;
                newColor.a = Mathf.Lerp(startOverlayColor.a, 0, t);
                overlayImage.color = newColor;
            }

            if (textCanvasGroup != null)
                textCanvasGroup.alpha = Mathf.Lerp(1, 0, t);

            yield return null;
        }

        if (spawnedCard != null) Destroy(spawnedCard);
        if (overlayObject != null) Destroy(overlayObject);
        if (tapTextObject != null) Destroy(tapTextObject);

        WaterPlayerWithAnimationDeadController player = FindObjectOfType<WaterPlayerWithAnimationDeadController>();

        if (player != null)
        {
            player.enabled = true;

            if (player.joystick != null)
            {
                player.joystick.gameObject.SetActive(true);
            }

            if (player.jumpButton != null)
            {
                player.jumpButton.gameObject.SetActive(true);
            }
        }
    }

    IEnumerator CloseCardHaptic()
    {
        HapticManager.Error();
        yield return new WaitForSeconds(0.5f);
        HapticManager.Error();
        yield return new WaitForSeconds(0.5f);
        HapticManager.Error();
        yield return new WaitForSeconds(0.5f);
        HapticManager.Error();
    }

    IEnumerator HeartbeatEffectCoroutine()
    {
        float duration = 2f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float pingPong = Mathf.PingPong(Time.time * 3f, 1f);
            float targetAlpha = Mathf.Lerp(0.1f, 1f, pingPong);

            var c = damageOverlayImage.color;
            damageOverlayImage.color = new Color(c.r, c.g, c.b, targetAlpha);

            yield return null;
        }

        var final = damageOverlayImage.color;
        damageOverlayImage.color = new Color(final.r, final.g, final.b, 1f);
        damageOverlayImage.gameObject.SetActive(false);
    }

    IEnumerator PlayVOSubtitle()
    {
        RectTransform rt = textMeshProUGUI.rectTransform;

        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);

        rt.pivot = new Vector2(0.5f, 0.5f);

        rt.anchoredPosition = new Vector2(0f, 250f);

        rt.sizeDelta = new Vector2(800f, 150f);

        textMeshProUGUI.gameObject.SetActive(true);
        textMeshProUGUI.text = "";

        float line1Delay = 0.8f;
        float line1Duration = 1f;
        string line1Text = "The dolphins out!";

        yield return new WaitForSeconds(line1Delay);
        textMeshProUGUI.text = line1Text;
        yield return new WaitForSeconds(line1Duration);

        float line2Delay = 0.5f;
        float line2Duration = 0.6f;
        string line2Text = "It got away.";

        yield return new WaitForSeconds(line2Delay);
        textMeshProUGUI.text = line2Text;
        yield return new WaitForSeconds(line2Duration);

        float line3Delay = 0.5f;
        float line3Duration = 1f;
        string line3Text = "Find it!";

        yield return new WaitForSeconds(line3Delay);
        textMeshProUGUI.text = line3Text;
        yield return new WaitForSeconds(line3Duration);

        textMeshProUGUI.text = "";
        textMeshProUGUI.gameObject.SetActive(false);
    }
}
