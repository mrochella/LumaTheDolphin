using UnityEngine;
using System.Runtime.InteropServices;

public static class HapticManager
{
    // --- iOS INTERFACE ---
#if UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void _PlayTapticImpact(int style); // 0=Light, 1=Medium, 2=Heavy

    [DllImport("__Internal")]
    private static extern void _PlayTapticNotification(int type); // 0=Success, 1=Warning, 2=Error

    [DllImport("__Internal")]
    private static extern void _PlayTapticSelection();
#endif

    // --- PUBLIC METHODS ---

    public static void LightImpact()
    {
        if (!CanVibrate()) return;
#if UNITY_IOS && !UNITY_EDITOR
        _PlayTapticImpact(0);
#else
        Debug.Log("[Haptic] Light Impact");
#endif
    }

    public static void MediumImpact()
    {
        if (!CanVibrate()) return;
#if UNITY_IOS && !UNITY_EDITOR
        _PlayTapticImpact(1);
#else
        Debug.Log("[Haptic] Medium Impact");
#endif
    }

    public static void HeavyImpact()
    {
        if (!CanVibrate()) return;
#if UNITY_IOS && !UNITY_EDITOR
        _PlayTapticImpact(2);
#else
        Debug.Log("[Haptic] Heavy Impact (Thud)");
#endif
    }

    public static void Success()
    {
        if (!CanVibrate()) return;
#if UNITY_IOS && !UNITY_EDITOR
        _PlayTapticNotification(0);
#else
        Debug.Log("[Haptic] Success (Double Tap)");
#endif
    }

    public static void Warning()
    {
        if (!CanVibrate()) return;
#if UNITY_IOS && !UNITY_EDITOR
        _PlayTapticNotification(1);
#else
        Debug.Log("[Haptic] Warning");
#endif
    }

    public static void Error()
    {
        if (!CanVibrate()) return;
#if UNITY_IOS && !UNITY_EDITOR
        _PlayTapticNotification(2);
#else
        Debug.Log("[Haptic] Error (Triple Pulse)");
#endif
    }

    public static void Selection()
    {
        if (!CanVibrate()) return;
#if UNITY_IOS && !UNITY_EDITOR
        _PlayTapticSelection();
#else
        // Using Log specifically for selection can spam the console, uncomment if needed
        // Debug.Log("[Haptic] Selection Tick");
#endif
    }

    // --- HELPER ---
    private static bool CanVibrate()
    {
        // You can hook this up to your PlayerPrefs later to allow users to toggle haptics off
        // Example: return PlayerPrefs.GetInt("HapticsEnabled", 1) == 1;
        return true; 
    }
}