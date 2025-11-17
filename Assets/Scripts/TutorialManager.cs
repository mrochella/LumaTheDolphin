using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public enum TutorialState
    {
        Inactive = 0,
        DelayStart = 1,
        
        Step1_AvoidLight = 10,
        Step2_UseHidingSpot = 20,
        Step3_CollectCoins = 30,
        Step4_FinalMessage = 40,
        
        Complete = 100
    }

    [Header("Tutorial UI")]
    public TextMeshProUGUI tutorialText;
    public RectTransform tutorialTextRect;

    [Header("Text Position Settings")]
    
    [Tooltip("Choose anchor preset for each step")]
    public TextAnchorPreset step1Anchor = TextAnchorPreset.MiddleCenter;
    public TextAnchorPreset step2Anchor = TextAnchorPreset.BottomCenter;
    public TextAnchorPreset step3Anchor = TextAnchorPreset.MiddleCenter;
    public TextAnchorPreset step4Anchor = TextAnchorPreset.TopCenter;
    
    [Tooltip("Fine-tune position offset from anchor")]
    public Vector2 step1Offset = new Vector2(0, 15);
    public Vector2 step2Offset = new Vector2(0, 100);
    public Vector2 step3Offset = new Vector2(0, 15);
    public Vector2 step4Offset = new Vector2(0, -100);

    [Header("Game Objects")]
    public GameObject hidingSpot_bottom2;
    public GameObject hidingSpot_top2;
    public GameObject checkpoint1;
    public GameObject checkpoint2;
    public ProgressBarController progressBar;
    public int[] targetBoxIndices = new int[] { 1, 2 };
    public int totalTutorialCoins = 3;
    public GameObject[] tutorialCoins;

    [Header("Tutorial Settings")]
    public float message4DisplayTime = 8f; 

    [Header("Box Marker Glow Settings")]
    public Color glowColor = Color.yellow;
    public float glowBrightness = 3f;
    public int outlineWidth = 5;
    public bool enableGlowPulse = true;

    [Header("Tutorial Messages")]
    public string message1 = "Watch out for the security light!";
    public string message2 = "You can hide in the corals to avoid detection";
    public string message3 = "Follow the echo's orbs";
    public string message4 = "They'll guide you to what you truly seek";

    // Tutorial state tracking
    private TutorialState currentState = TutorialState.Inactive;
    private bool checkpointReached = false;
    private bool checkpoint2Reached = false;
    private Transform playerTransform;
    private bool coral1Hidden = false;
    private bool coral2Hidden = false;
    private int coinsCollected = 0;
    private bool[] boxMarkersGlowing;
    private Coroutine[] glowPulseCoroutines;
    private Coroutine coral1Coroutine;
    private Coroutine coral2Coroutine;
    private Coroutine[] coinGlowCoroutines;
    private Coroutine currentTextCoroutine;
    void Start()
    {
        // Get RectTransform if not assigned
        if (tutorialText != null && tutorialTextRect == null)
        {
            tutorialTextRect = tutorialText.GetComponent<RectTransform>();
        }

        currentState = TutorialState.Inactive;
        checkpointReached = false;
        checkpoint2Reached = false;

        // Initialize arrays
        boxMarkersGlowing = new bool[targetBoxIndices.Length];
        glowPulseCoroutines = new Coroutine[targetBoxIndices.Length];

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        if (tutorialText != null)
            tutorialText.gameObject.SetActive(false);

        if (tutorialCoins != null)
        {
            totalTutorialCoins = tutorialCoins.Length;
            coinGlowCoroutines = new Coroutine[tutorialCoins.Length];

            foreach (var coin in tutorialCoins)
            {
                if (coin != null)
                    coin.SetActive(false);
            }
        }

        SetupCheckpoints();
        // Start the main, single coroutine that controls the flow
        StartCoroutine(TutorialFlow());
    }

    // --- MAIN TUTORIAL FLOW COROUTINE ---
    IEnumerator TutorialFlow()
    {
        currentState = TutorialState.DelayStart;
        yield return new WaitForSeconds(1f);
        Debug.Log(">>> TUTORIAL DELAY COMPLETE, STARTING FLOW <<<");

        // === STEP 1: AVOID THE LIGHT ===
        currentState = TutorialState.Step1_AvoidLight;
        Debug.Log("▶▶▶ STARTING STEP 1: Avoid Light ◀◀◀");
        
        // Start showing text
        currentTextCoroutine = StartCoroutine(ShowText(message1, step1Anchor, step1Offset));
        
        // WAIT for Checkpoint 1 to be reached
        yield return new WaitUntil(() => checkpointReached);
        
        // Clean up current step (hide text)
        HideText(); 
        Debug.Log("Step 1 complete, transitioning to Step 2.");

        // === STEP 2: USE HIDING SPOT ===
        currentState = TutorialState.Step2_UseHidingSpot;
        Debug.Log("▶▶▶ STARTING STEP 2: Use Hiding Spot ◀◀◀");

        // Start effects for this step
        StartCoralBlinking(); 
        currentTextCoroutine = StartCoroutine(ShowText(message2, step2Anchor, step2Offset));

        // WAIT for Checkpoint 2 to be reached
        yield return new WaitUntil(() => checkpoint2Reached);
        
        // Clean up current step (stop effects and hide text)
        StopCoralBlinking();
        HideText();
        Debug.Log("Step 2 complete, transitioning to Step 3.");


        // === STEP 3: COLLECT COINS ===
        currentState = TutorialState.Step3_CollectCoins;
        Debug.Log("▶▶▶ STARTING STEP 3: Collect Coins ◀◀◀");
        
        StartCoinCollection();
        currentTextCoroutine = StartCoroutine(ShowText(message3, step3Anchor, step3Offset));
        
        // WAIT for all coins to be collected
        yield return new WaitUntil(() => coinsCollected >= totalTutorialCoins);
        
        // Clean up current step (stop effects and hide text)
        StopCoinCollection();
        HideText();
        Debug.Log("Step 3 complete, transitioning to Step 4.");


        // === STEP 4: FINAL MESSAGE ===
        currentState = TutorialState.Step4_FinalMessage;
        Debug.Log("▶▶▶ STARTING STEP 4: Final Message ◀◀◀");

        StartAllBoxMarkersGlow();
        
        // This is the one step with a fixed duration
        yield return StartCoroutine(ShowTextForDuration(message4, message4DisplayTime, step4Anchor, step4Offset));
        
        StopAllBoxMarkersGlow();

        // === TUTORIAL COMPLETE ===
        currentState = TutorialState.Complete;
        Debug.Log("TUTORIAL COMPLETE!");
        NotifyTutorialComplete();
    }
    
    // --- TEXT UTILITIES ---
    IEnumerator ShowText(string message, TextAnchorPreset anchor, Vector2 offset)
    {
        if (tutorialText != null)
        {
            SetTextPositionWithAnchor(anchor, offset);
            tutorialText.text = message;
            tutorialText.gameObject.SetActive(true);
        }
        yield return null; // Coroutine finishes immediately after displaying text
    }

    // Used only for the final, timed message
    IEnumerator ShowTextForDuration(string message, float duration, TextAnchorPreset anchor, Vector2 offset)
    {
        if (tutorialText != null)
        {
            SetTextPositionWithAnchor(anchor, offset);
            tutorialText.text = message;
            tutorialText.gameObject.SetActive(true);
            yield return new WaitForSeconds(duration);
            tutorialText.gameObject.SetActive(false);
        }
    }
    
    // Cleanly hides the current text message
    private void HideText()
    {
        if (currentTextCoroutine != null)
        {
            StopCoroutine(currentTextCoroutine);
            currentTextCoroutine = null;
        }
        if (tutorialText != null)
            tutorialText.gameObject.SetActive(false);
    }
    
    // --- STEP 2 LOGIC ---
    
    private void StartCoralBlinking()
    {
        CoralGlow coralBottom = hidingSpot_bottom2?.GetComponent<CoralGlow>();
        CoralGlow coralTop = hidingSpot_top2?.GetComponent<CoralGlow>();

        if (coralBottom != null)
            coral1Coroutine = StartCoroutine(BlinkCoralGlow(coralBottom));

        if (coralTop != null)
            coral2Coroutine = StartCoroutine(BlinkCoralGlow(coralTop));
    }

    private void StopCoralBlinking()
    {
        if (coral1Coroutine != null)
        {
            StopCoroutine(coral1Coroutine);
            coral1Coroutine = null;
        }

        if (coral2Coroutine != null)
        {
            StopCoroutine(coral2Coroutine);
            coral2Coroutine = null;
        }

        if (hidingSpot_bottom2 != null)
        {
            var coralGlow = hidingSpot_bottom2.GetComponent<CoralGlow>();
            if (coralGlow != null) coralGlow.SetGlowActive(false);
        }

        if (hidingSpot_top2 != null)
        {
            var coralGlow = hidingSpot_top2.GetComponent<CoralGlow>();
            if (coralGlow != null) coralGlow.SetGlowActive(false);
        }
    }

    IEnumerator BlinkCoralGlow(CoralGlow coralGlow)
    {
        // Loop while we are in the correct state
        while (currentState == TutorialState.Step2_UseHidingSpot)
        {
            coralGlow.SetGlowActive(true);
            yield return new WaitForSeconds(0.5f);
            coralGlow.SetGlowActive(false);
            yield return new WaitForSeconds(0.5f);
        }
    }
    
    // --- STEP 3 LOGIC ---

    private void StartCoinCollection()
    {
        if (tutorialCoins == null) return;
        
        for (int i = 0; i < tutorialCoins.Length; i++)
        {
            var coin = tutorialCoins[i];
            if (coin != null)
            {
                coin.SetActive(true);
                CoralGlow glow = coin.GetComponent<CoralGlow>();
                if (glow != null)
                {
                    glow.SetGlowActive(false);
                    coinGlowCoroutines[i] = StartCoroutine(BlinkCoinGlow(glow, i));
                }
            }
        }
    }

    private void StopCoinCollection()
    {
        for (int i = 0; i < tutorialCoins.Length; i++)
        {
            if (coinGlowCoroutines[i] != null)
            {
                StopCoroutine(coinGlowCoroutines[i]);
                coinGlowCoroutines[i] = null;
            }

            var glow = tutorialCoins[i]?.GetComponent<CoralGlow>();
            if (glow != null)
                glow.SetGlowActive(false);
        }
    }

    IEnumerator BlinkCoinGlow(CoralGlow glow, int index)
    {
        // Loop while we are in the correct state
        while (currentState == TutorialState.Step3_CollectCoins && glow != null)
        {
            glow.SetGlowActive(true);
            yield return new WaitForSeconds(0.5f);
            glow.SetGlowActive(false);
            yield return new WaitForSeconds(0.5f);
        }
    }

    // --- EXTERNAL EVENT HANDLERS (Only set flags or check state) ---

    public void OnCheckpointReached(int checkpointNumber)
    {
        Debug.Log($"✓✓✓ CHECKPOINT {checkpointNumber} REACHED! ✓✓✓");

        if (checkpointNumber == 1 && currentState == TutorialState.Step1_AvoidLight && !checkpointReached)
        {
            checkpointReached = true;
            // The main TutorialFlow will handle the transition and cleanup
        }
        else if (checkpointNumber == 2 && currentState == TutorialState.Step2_UseHidingSpot && !checkpoint2Reached)
        {
            checkpoint2Reached = true;
            // The main TutorialFlow will handle the transition and cleanup
        }
    }

    public void OnPlayerHidden(GameObject hiddenCoral)
    {
        if (currentState != TutorialState.Step2_UseHidingSpot) return;

        // Clean up the glow for the specific coral that was used
        var coralGlow = hiddenCoral.GetComponent<CoralGlow>();
        if (coralGlow != null)
            coralGlow.SetGlowActive(false);

        // Stop the coroutine for the specific coral that was used
        if (hiddenCoral == hidingSpot_bottom2)
        {
            coral1Hidden = true;
            if (coral1Coroutine != null)
            {
                StopCoroutine(coral1Coroutine);
                coral1Coroutine = null;
            }
        }
        else if (hiddenCoral == hidingSpot_top2)
        {
            coral2Hidden = true;
            if (coral2Coroutine != null)
            {
                StopCoroutine(coral2Coroutine);
                coral2Coroutine = null;
            }
        }

        if (coral1Hidden && coral2Hidden)
        {
            Debug.Log("Player hid in both corals in Step 2!");
        }
    }
    
    public void OnTutorialCoinCollected(GameObject collectedCoin = null)
    {
        if (currentState != TutorialState.Step3_CollectCoins) return;

        // Stop the blink coroutine for the collected coin
        if (collectedCoin != null && tutorialCoins != null)
        {
            for (int i = 0; i < tutorialCoins.Length; i++)
            {
                if (tutorialCoins[i] == collectedCoin)
                {
                    if (coinGlowCoroutines[i] != null)
                    {
                        StopCoroutine(coinGlowCoroutines[i]);
                        coinGlowCoroutines[i] = null;
                    }

                    var glow = collectedCoin.GetComponent<CoralGlow>();
                    if (glow != null)
                        glow.SetGlowActive(false);

                    break;
                }
            }
        }

        coinsCollected++;
        Debug.Log($"Tutorial coin collected! ({coinsCollected}/{totalTutorialCoins})");

        // The main TutorialFlow will handle the transition when coinsCollected is >= totalTutorialCoins
    }

    private void SetTextPositionWithAnchor(TextAnchorPreset preset, Vector2 offset)
    {
        if (tutorialTextRect == null) return;

        switch (preset)
        {
            case TextAnchorPreset.TopLeft:
                tutorialTextRect.anchorMin = new Vector2(0, 1);
                tutorialTextRect.anchorMax = new Vector2(0, 1);
                tutorialTextRect.pivot = new Vector2(0, 1);
                break;

            case TextAnchorPreset.TopCenter:
                tutorialTextRect.anchorMin = new Vector2(0.5f, 1);
                tutorialTextRect.anchorMax = new Vector2(0.5f, 1);
                tutorialTextRect.pivot = new Vector2(0.5f, 1);
                break;

            case TextAnchorPreset.TopRight:
                tutorialTextRect.anchorMin = new Vector2(1, 1);
                tutorialTextRect.anchorMax = new Vector2(1, 1);
                tutorialTextRect.pivot = new Vector2(1, 1);
                break;

            case TextAnchorPreset.MiddleLeft:
                tutorialTextRect.anchorMin = new Vector2(0, 0.5f);
                tutorialTextRect.anchorMax = new Vector2(0, 0.5f);
                tutorialTextRect.pivot = new Vector2(0, 0.5f);
                break;

            case TextAnchorPreset.MiddleCenter:
                tutorialTextRect.anchorMin = new Vector2(0.5f, 0.5f);
                tutorialTextRect.anchorMax = new Vector2(0.5f, 0.5f);
                tutorialTextRect.pivot = new Vector2(0.5f, 0.5f);
                break;

            case TextAnchorPreset.MiddleRight:
                tutorialTextRect.anchorMin = new Vector2(1, 0.5f);
                tutorialTextRect.anchorMax = new Vector2(1, 0.5f);
                tutorialTextRect.pivot = new Vector2(1, 0.5f);
                break;

            case TextAnchorPreset.BottomLeft:
                tutorialTextRect.anchorMin = new Vector2(0, 0);
                tutorialTextRect.anchorMax = new Vector2(0, 0);
                tutorialTextRect.pivot = new Vector2(0, 0);
                break;

            case TextAnchorPreset.BottomCenter:
                tutorialTextRect.anchorMin = new Vector2(0.5f, 0);
                tutorialTextRect.anchorMax = new Vector2(0.5f, 0);
                tutorialTextRect.pivot = new Vector2(0.5f, 0);
                break;

            case TextAnchorPreset.BottomRight:
                tutorialTextRect.anchorMin = new Vector2(1, 0);
                tutorialTextRect.anchorMax = new Vector2(1, 0);
                tutorialTextRect.pivot = new Vector2(1, 0);
                break;
        }

        tutorialTextRect.anchoredPosition = offset;
    }

    void SetupCheckpoints()
    {
        if (checkpoint1 != null)
        {
            var trigger = checkpoint1.GetComponent<CheckpointTrigger>();
            if (trigger == null)
            {
                trigger = checkpoint1.AddComponent<CheckpointTrigger>();
            }
            trigger.checkpointNumber = 1;
            trigger.tutorialManager = this;

            var collider = checkpoint1.GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.isTrigger = true;
            }
        }

        if (checkpoint2 != null)
        {
            var trigger = checkpoint2.GetComponent<CheckpointTrigger>();
            if (trigger == null)
            {
                trigger = checkpoint2.AddComponent<CheckpointTrigger>();
            }
            trigger.checkpointNumber = 2;
            trigger.tutorialManager = this;

            var collider = checkpoint2.GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.isTrigger = true;
            }
        }
    }

    private void StartAllBoxMarkersGlow()
    {
        Debug.Log("=== StartAllBoxMarkersGlow CALLED ===");

        if (progressBar == null)
        {
            Debug.LogError("ProgressBar is NULL!");
            return;
        }

        if (progressBar.boxMarkers == null)
        {
            Debug.LogError("boxMarkers array is NULL!");
            return;
        }

        Debug.Log($"Total box markers: {progressBar.boxMarkers.Length}, Target indices: {string.Join(", ", targetBoxIndices)}");

        for (int i = 0; i < targetBoxIndices.Length; i++)
        {
            int boxIndex = targetBoxIndices[i];
            Debug.Log($"Processing target box index {i}: boxIndex = {boxIndex}");

            if (boxIndex >= progressBar.boxMarkers.Length)
            {
                Debug.LogError($"Box index {boxIndex} is out of range!");
                continue;
            }

            var boxMarker = progressBar.boxMarkers[boxIndex];
            if (boxMarker == null)
            {
                Debug.LogError($"Box marker at index {boxIndex} is NULL!");
                continue;
            }

            var image = boxMarker.GetComponent<Image>();
            if (image == null)
            {
                Debug.LogError($"Box marker {boxIndex} missing Image component!");
                continue;
            }

            Material loadedMat = Resources.Load<Material>("UIOutlineMaterial");
            if (loadedMat == null)
            {
                Debug.LogError("UIOutlineMaterial not found in Resources folder!");
                continue;
            }

            Material customMat = new Material(loadedMat);
            image.material = customMat;

            if (customMat.HasProperty("_OutlineColor"))
                customMat.SetColor("_OutlineColor", glowColor);
            if (customMat.HasProperty("_OutlineWidth"))
                customMat.SetFloat("_OutlineWidth", outlineWidth);
            if (customMat.HasProperty("_GlowBrightness"))
                customMat.SetFloat("_GlowBrightness", glowBrightness);

            boxMarkersGlowing[i] = true;
            Debug.Log($"Box marker {boxIndex} glowing!");
        }
    }

    private void StopAllBoxMarkersGlow()
    {
        if (progressBar == null || progressBar.boxMarkers == null) return;

        for (int i = 0; i < targetBoxIndices.Length; i++)
        {
            int boxIndex = targetBoxIndices[i];
            if (boxIndex >= progressBar.boxMarkers.Length) continue;

            var boxMarker = progressBar.boxMarkers[boxIndex];
            if (boxMarker == null) continue;

            var image = boxMarker.GetComponent<Image>();
            if (image != null && image.material != null)
            {
                Destroy(image.material);
                image.material = null;
            }

            boxMarkersGlowing[i] = false;
        }

        Debug.Log("All box markers glow turned OFF.");
    }

    public void OnBoxOpened(int boxIndex)
    {
        Debug.Log($"Box {boxIndex} opened!");
    }

    private void NotifyTutorialComplete()
    {
        // Add your game manager notification here
    }

    public bool IsTutorialComplete()
    {
        return currentState == TutorialState.Complete;
    }
}

public enum TextAnchorPreset
{
    TopLeft,
    TopCenter,
    TopRight,
    MiddleLeft,
    MiddleCenter,
    MiddleRight,
    BottomLeft,
    BottomCenter,
    BottomRight
}

// using UnityEngine;
// using UnityEngine.UI;
// using System.Collections;
// using TMPro;

// public class TutorialManager : MonoBehaviour
// {
//     [Header("Tutorial UI")]
//     public TextMeshProUGUI tutorialText;
//     public RectTransform tutorialTextRect;

//     [Header("Text Position Settings")]
//     [Tooltip("Choose anchor preset for each step")]
//     public TextAnchorPreset step1Anchor = TextAnchorPreset.MiddleCenter;
//     public TextAnchorPreset step2Anchor = TextAnchorPreset.BottomCenter;
//     public TextAnchorPreset step3Anchor = TextAnchorPreset.MiddleCenter;
//     public TextAnchorPreset step4Anchor = TextAnchorPreset.TopCenter;
    
//     [Tooltip("Fine-tune position offset from anchor")]
//     public Vector2 step1Offset = new Vector2(0, 15);
//     public Vector2 step2Offset = new Vector2(0, 100);
//     public Vector2 step3Offset = new Vector2(0, 15);
//     public Vector2 step4Offset = new Vector2(0, -100);

//     [Header("Game Objects")]
//     public GameObject hidingSpot_bottom2;
//     public GameObject hidingSpot_top2;
//     public GameObject checkpoint1;
//     public GameObject checkpoint2;
//     public ProgressBarController progressBar;
//     public int[] targetBoxIndices = new int[] { 1, 2 };
//     public int totalTutorialCoins = 3;
//     public GameObject[] tutorialCoins;

//     [Header("Tutorial Settings")]
//     public float textDisplayTime = 5f;
//     public float message4DisplayTime = 8f;

//     [Header("Box Marker Glow Settings")]
//     public Color glowColor = Color.yellow;
//     public float glowBrightness = 3f;
//     public int outlineWidth = 5;
//     public bool enableGlowPulse = true;

//     [Header("Tutorial Messages")]
//     public string message1 = "Watch out for the security light!";
//     public string message2 = "You can hide in the corals to avoid detection";
//     public string message3 = "Follow the echo's orbs";
//     public string message4 = "They'll guide you to what you truly seek";

//     // Tutorial state tracking
//     private int tutorialStep = 0;
//     private bool checkpointReached = false;
//     private bool checkpoint2Reached = false;
//     private Transform playerTransform;
//     private bool coral1Hidden = false;
//     private bool coral2Hidden = false;
//     private int coinsCollected = 0;
//     private bool[] boxMarkersGlowing;
//     private Coroutine[] glowPulseCoroutines;
//     private Coroutine coral1Coroutine;
//     private Coroutine coral2Coroutine;
//     private Coroutine[] coinGlowCoroutines;
//     private Coroutine currentTextCoroutine;

//     void Start()
//     {
//         // Get RectTransform if not assigned
//         if (tutorialText != null && tutorialTextRect == null)
//         {
//             tutorialTextRect = tutorialText.GetComponent<RectTransform>();
//         }

//         tutorialStep = 0;
//         checkpointReached = false;
//         checkpoint2Reached = false;

//         // Initialize arrays
//         boxMarkersGlowing = new bool[targetBoxIndices.Length];
//         glowPulseCoroutines = new Coroutine[targetBoxIndices.Length];

//         GameObject player = GameObject.FindGameObjectWithTag("Player");
//         if (player != null)
//         {
//             playerTransform = player.transform;
//         }

//         if (tutorialText != null)
//             tutorialText.gameObject.SetActive(false);

//         if (tutorialCoins != null)
//         {
//             totalTutorialCoins = tutorialCoins.Length;
//             coinGlowCoroutines = new Coroutine[tutorialCoins.Length];

//             foreach (var coin in tutorialCoins)
//             {
//                 if (coin != null)
//                     coin.SetActive(false);
//             }
//         }

//         SetupCheckpoints();
//         StartCoroutine(StartTutorialWithDelay());
//     }

//     // FIXED: Proper text positioning that sets both anchor and position
//     private void SetTextPositionWithAnchor(TextAnchorPreset preset, Vector2 offset)
//     {
//         if (tutorialTextRect == null) return;

//         // First set the anchor preset
//         switch (preset)
//         {
//             case TextAnchorPreset.TopLeft:
//                 tutorialTextRect.anchorMin = new Vector2(0, 1);
//                 tutorialTextRect.anchorMax = new Vector2(0, 1);
//                 tutorialTextRect.pivot = new Vector2(0, 1);
//                 break;

//             case TextAnchorPreset.TopCenter:
//                 tutorialTextRect.anchorMin = new Vector2(0.5f, 1);
//                 tutorialTextRect.anchorMax = new Vector2(0.5f, 1);
//                 tutorialTextRect.pivot = new Vector2(0.5f, 1);
//                 break;

//             case TextAnchorPreset.TopRight:
//                 tutorialTextRect.anchorMin = new Vector2(1, 1);
//                 tutorialTextRect.anchorMax = new Vector2(1, 1);
//                 tutorialTextRect.pivot = new Vector2(1, 1);
//                 break;

//             case TextAnchorPreset.MiddleLeft:
//                 tutorialTextRect.anchorMin = new Vector2(0, 0.5f);
//                 tutorialTextRect.anchorMax = new Vector2(0, 0.5f);
//                 tutorialTextRect.pivot = new Vector2(0, 0.5f);
//                 break;

//             case TextAnchorPreset.MiddleCenter:
//                 tutorialTextRect.anchorMin = new Vector2(0.5f, 0.5f);
//                 tutorialTextRect.anchorMax = new Vector2(0.5f, 0.5f);
//                 tutorialTextRect.pivot = new Vector2(0.5f, 0.5f);
//                 break;

//             case TextAnchorPreset.MiddleRight:
//                 tutorialTextRect.anchorMin = new Vector2(1, 0.5f);
//                 tutorialTextRect.anchorMax = new Vector2(1, 0.5f);
//                 tutorialTextRect.pivot = new Vector2(1, 0.5f);
//                 break;

//             case TextAnchorPreset.BottomLeft:
//                 tutorialTextRect.anchorMin = new Vector2(0, 0);
//                 tutorialTextRect.anchorMax = new Vector2(0, 0);
//                 tutorialTextRect.pivot = new Vector2(0, 0);
//                 break;

//             case TextAnchorPreset.BottomCenter:
//                 tutorialTextRect.anchorMin = new Vector2(0.5f, 0);
//                 tutorialTextRect.anchorMax = new Vector2(0.5f, 0);
//                 tutorialTextRect.pivot = new Vector2(0.5f, 0);
//                 break;

//             case TextAnchorPreset.BottomRight:
//                 tutorialTextRect.anchorMin = new Vector2(1, 0);
//                 tutorialTextRect.anchorMax = new Vector2(1, 0);
//                 tutorialTextRect.pivot = new Vector2(1, 0);
//                 break;
//         }

//         // Then apply the offset
//         tutorialTextRect.anchoredPosition = offset;
//     }

//     void SetupCheckpoints()
//     {
//         if (checkpoint1 != null)
//         {
//             var trigger = checkpoint1.GetComponent<CheckpointTrigger>();
//             if (trigger == null)
//             {
//                 trigger = checkpoint1.AddComponent<CheckpointTrigger>();
//             }
//             trigger.checkpointNumber = 1;
//             trigger.tutorialManager = this;

//             var collider = checkpoint1.GetComponent<Collider2D>();
//             if (collider != null)
//             {
//                 collider.isTrigger = true;
//             }
//         }

//         if (checkpoint2 != null)
//         {
//             var trigger = checkpoint2.GetComponent<CheckpointTrigger>();
//             if (trigger == null)
//             {
//                 trigger = checkpoint2.AddComponent<CheckpointTrigger>();
//             }
//             trigger.checkpointNumber = 2;
//             trigger.tutorialManager = this;

//             var collider = checkpoint2.GetComponent<Collider2D>();
//             if (collider != null)
//             {
//                 collider.isTrigger = true;
//             }
//         }
//     }

//     public void OnCheckpointReached(int checkpointNumber)
//     {
//         Debug.Log($"✓✓✓ CHECKPOINT {checkpointNumber} REACHED! ✓✓✓");

//         if (checkpointNumber == 1 && tutorialStep == 1 && !checkpointReached)
//         {
//             checkpointReached = true;
//             StopAllCoroutines();
//             StartCoroutine(ShowTutorialStep2());
//         }
//         else if (checkpointNumber == 2 && tutorialStep == 2 && !checkpoint2Reached)
//         {
//             checkpoint2Reached = true;

//             if (coral1Coroutine != null)
//             {
//                 StopCoroutine(coral1Coroutine);
//                 coral1Coroutine = null;
//             }

//             if (coral2Coroutine != null)
//             {
//                 StopCoroutine(coral2Coroutine);
//                 coral2Coroutine = null;
//             }

//             if (hidingSpot_bottom2 != null)
//             {
//                 var coralGlow = hidingSpot_bottom2.GetComponent<CoralGlow>();
//                 if (coralGlow != null)
//                 {
//                     coralGlow.SetGlowActive(false);
//                 }
//             }

//             if (hidingSpot_top2 != null)
//             {
//                 var coralGlow = hidingSpot_top2.GetComponent<CoralGlow>();
//                 if (coralGlow != null)
//                 {
//                     coralGlow.SetGlowActive(false);
//                 }
//             }

//             StopAllCoroutines();
//             StartCoroutine(ShowTutorialStep3());
//         }
//     }

//     private IEnumerator StartTutorialWithDelay()
//     {
//         yield return new WaitForSeconds(1f);
//         Debug.Log(">>> TUTORIAL DELAY COMPLETE, STARTING STEP 1 <<<");
//         StartCoroutine(ShowTutorialStep1());
//     }

//     IEnumerator ShowTutorialStep1()
//     {
//         tutorialStep = 1;
//         Debug.Log("▶▶▶ STARTING STEP 1 ◀◀◀");
//         yield return ShowTextForDuration(message1, textDisplayTime, step1Anchor, step1Offset);
//         Debug.Log("Step 1 text finished, now waiting for checkpoint...");
//     }

//     IEnumerator ShowTutorialStep2()
//     {
//         tutorialStep = 2;
//         Debug.Log("▶▶▶ STARTING STEP 2 ◀◀◀");

//         CoralGlow coralBottom = hidingSpot_bottom2?.GetComponent<CoralGlow>();
//         CoralGlow coralTop = hidingSpot_top2?.GetComponent<CoralGlow>();

//         if (coralBottom != null)
//             coral1Coroutine = StartCoroutine(BlinkCoralGlow(coralBottom));

//         if (coralTop != null)
//             coral2Coroutine = StartCoroutine(BlinkCoralGlow(coralTop));

//         yield return ShowTextForDuration(message2, textDisplayTime, step2Anchor, step2Offset);
//         Debug.Log("Step 2 text finished, waiting for checkpoint 2...");
//     }

//     IEnumerator BlinkCoralGlow(CoralGlow coralGlow)
//     {
//         while (tutorialStep == 2)
//         {
//             coralGlow.SetGlowActive(true);
//             yield return new WaitForSeconds(0.5f);
//             coralGlow.SetGlowActive(false);
//             yield return new WaitForSeconds(0.5f);
//         }
//     }

//     IEnumerator BlinkCoinGlow(CoralGlow glow, int index)
//     {
//         while (tutorialStep == 3 && glow != null)
//         {
//             glow.SetGlowActive(true);
//             yield return new WaitForSeconds(0.5f);
//             glow.SetGlowActive(false);
//             yield return new WaitForSeconds(0.5f);
//         }
//     }

//     public void OnPlayerHidden(GameObject hiddenCoral)
//     {
//         if (tutorialStep != 2) return;

//         var coralGlow = hiddenCoral.GetComponent<CoralGlow>();
//         if (coralGlow != null)
//             coralGlow.SetGlowActive(false);

//         if (hiddenCoral == hidingSpot_bottom2)
//         {
//             coral1Hidden = true;
//             Debug.Log("Player hid in bottom coral!");
//             if (coral1Coroutine != null)
//             {
//                 StopCoroutine(coral1Coroutine);
//                 coral1Coroutine = null;
//             }
//         }
//         else if (hiddenCoral == hidingSpot_top2)
//         {
//             coral2Hidden = true;
//             Debug.Log("Player hid in top coral!");
//             if (coral2Coroutine != null)
//             {
//                 StopCoroutine(coral2Coroutine);
//                 coral2Coroutine = null;
//             }
//         }

//         if (coral1Hidden && coral2Hidden)
//         {
//             Debug.Log("Both corals hidden - now waiting for checkpoint 2!");
//         }
//     }

//     IEnumerator ShowTutorialStep3()
//     {
//         tutorialStep = 3;
//         Debug.Log("▶▶▶ STARTING STEP 3 ◀◀◀");

//         // Stop previous text coroutine if running
//         if (currentTextCoroutine != null)
//         {
//             StopCoroutine(currentTextCoroutine);
//         }
        
//         currentTextCoroutine = StartCoroutine(ShowTextForDuration(message3, textDisplayTime, step3Anchor, step3Offset));

//         if (tutorialCoins != null)
//         {
//             for (int i = 0; i < tutorialCoins.Length; i++)
//             {
//                 var coin = tutorialCoins[i];
//                 if (coin != null)
//                 {
//                     coin.SetActive(true);
//                     CoralGlow glow = coin.GetComponent<CoralGlow>();
//                     if (glow != null)
//                     {
//                         glow.SetGlowActive(false);
//                         coinGlowCoroutines[i] = StartCoroutine(BlinkCoinGlow(glow, i));
//                     }
//                 }
//             }
//         }

//         yield return null;
//     }

//     public void OnTutorialCoinCollected(GameObject collectedCoin = null)
//     {
//         if (tutorialStep != 3) return;

//         if (collectedCoin != null && tutorialCoins != null)
//         {
//             for (int i = 0; i < tutorialCoins.Length; i++)
//             {
//                 if (tutorialCoins[i] == collectedCoin)
//                 {
//                     if (coinGlowCoroutines[i] != null)
//                     {
//                         StopCoroutine(coinGlowCoroutines[i]);
//                         coinGlowCoroutines[i] = null;
//                     }

//                     var glow = collectedCoin.GetComponent<CoralGlow>();
//                     if (glow != null)
//                         glow.SetGlowActive(false);

//                     break;
//                 }
//             }
//         }

//         coinsCollected++;
//         Debug.Log($"Tutorial coin collected! ({coinsCollected}/{totalTutorialCoins})");

//         if (coinsCollected >= totalTutorialCoins)
//         {
//             // Stop previous text first
//             if (currentTextCoroutine != null)
//             {
//                 StopCoroutine(currentTextCoroutine);
//                 currentTextCoroutine = null;
//             }
            
//             // Stop all coin glows
//             for (int i = 0; i < tutorialCoins.Length; i++)
//             {
//                 if (coinGlowCoroutines[i] != null)
//                 {
//                     StopCoroutine(coinGlowCoroutines[i]);
//                     coinGlowCoroutines[i] = null;
//                 }

//                 var glow = tutorialCoins[i]?.GetComponent<CoralGlow>();
//                 if (glow != null)
//                     glow.SetGlowActive(false);
//             }

//             StartCoroutine(ShowTutorialStep4());
//         }
//     }

//     IEnumerator ShowTutorialStep4()
//     {
//         tutorialStep = 4;
//         Debug.Log("▶▶▶ STARTING STEP 4 ◀◀◀");

//         StartAllBoxMarkersGlow();
        
//         // Store the text coroutine reference
//         currentTextCoroutine = StartCoroutine(ShowTextForDuration(message4, message4DisplayTime, step4Anchor, step4Offset));
//         yield return currentTextCoroutine;
        
//         StopAllBoxMarkersGlow();

//         tutorialStep = 5;
//         Debug.Log("Step 4 complete — text hidden, glow OFF.");
//     }

//     private void StartAllBoxMarkersGlow()
//     {
//         Debug.Log("=== StartAllBoxMarkersGlow CALLED ===");

//         if (progressBar == null)
//         {
//             Debug.LogError("ProgressBar is NULL!");
//             return;
//         }

//         if (progressBar.boxMarkers == null)
//         {
//             Debug.LogError("boxMarkers array is NULL!");
//             return;
//         }

//         Debug.Log($"Total box markers: {progressBar.boxMarkers.Length}, Target indices: {string.Join(", ", targetBoxIndices)}");

//         for (int i = 0; i < targetBoxIndices.Length; i++)
//         {
//             int boxIndex = targetBoxIndices[i];
//             Debug.Log($"Processing target box index {i}: boxIndex = {boxIndex}");

//             if (boxIndex >= progressBar.boxMarkers.Length)
//             {
//                 Debug.LogError($"Box index {boxIndex} is out of range!");
//                 continue;
//             }

//             var boxMarker = progressBar.boxMarkers[boxIndex];
//             if (boxMarker == null)
//             {
//                 Debug.LogError($"Box marker at index {boxIndex} is NULL!");
//                 continue;
//             }

//             var image = boxMarker.GetComponent<Image>();
//             if (image == null)
//             {
//                 Debug.LogError($"Box marker {boxIndex} missing Image component!");
//                 continue;
//             }

//             Material loadedMat = Resources.Load<Material>("UIOutlineMaterial");
//             if (loadedMat == null)
//             {
//                 Debug.LogError("UIOutlineMaterial not found in Resources folder!");
//                 continue;
//             }

//             Material customMat = new Material(loadedMat);
//             image.material = customMat;

//             if (customMat.HasProperty("_OutlineColor"))
//                 customMat.SetColor("_OutlineColor", glowColor);
//             if (customMat.HasProperty("_OutlineWidth"))
//                 customMat.SetFloat("_OutlineWidth", outlineWidth);
//             if (customMat.HasProperty("_GlowBrightness"))
//                 customMat.SetFloat("_GlowBrightness", glowBrightness);

//             boxMarkersGlowing[i] = true;
//             Debug.Log($"Box marker {boxIndex} glowing!");
//         }
//     }

//     private void StopAllBoxMarkersGlow()
//     {
//         if (progressBar == null || progressBar.boxMarkers == null) return;

//         for (int i = 0; i < targetBoxIndices.Length; i++)
//         {
//             int boxIndex = targetBoxIndices[i];
//             if (boxIndex >= progressBar.boxMarkers.Length) continue;

//             var boxMarker = progressBar.boxMarkers[boxIndex];
//             if (boxMarker == null) continue;

//             var image = boxMarker.GetComponent<Image>();
//             if (image != null && image.material != null)
//             {
//                 Destroy(image.material);
//                 image.material = null;
//             }

//             boxMarkersGlowing[i] = false;
//         }

//         Debug.Log("All box markers glow turned OFF.");
//     }

//     public void OnBoxOpened(int boxIndex)
//     {
//         Debug.Log($"Box {boxIndex} opened!");
//     }

//     private void NotifyTutorialComplete()
//     {
//         // Add your game manager notification here
//     }

//     // UPDATED: Now uses anchor preset + offset
//     IEnumerator ShowTextForDuration(string message, float duration, TextAnchorPreset anchor, Vector2 offset)
//     {
//         if (tutorialText != null)
//         {
//             SetTextPositionWithAnchor(anchor, offset);
//             tutorialText.text = message;
//             tutorialText.gameObject.SetActive(true);
//             yield return new WaitForSeconds(duration);
//             tutorialText.gameObject.SetActive(false);
//         }
//     }

//     public bool IsTutorialComplete()
//     {
//         return tutorialStep >= 6;
//     }
// }

// public enum TextAnchorPreset
// {
//     TopLeft,
//     TopCenter,
//     TopRight,
//     MiddleLeft,
//     MiddleCenter,
//     MiddleRight,
//     BottomLeft,
//     BottomCenter,
//     BottomRight
// }