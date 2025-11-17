using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;
    private int coins = 10;
    [SerializeField] private TMP_Text coinsDisplay;
    [SerializeField] private int totalCoins = 10;

    private void Awake()
    {
        if (!instance)
            instance = this;
    }

    private void Start()
    {
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (coinsDisplay != null)
            coinsDisplay.text = coins + " / " + totalCoins;
    }

    public void ChangeCoins(int amount)
    {
        coins += amount;
        UpdateDisplay();
    }

    public void SetTotalCoins(int newTotal)
    {
        totalCoins = newTotal;
        UpdateDisplay();
        Debug.Log("Total coins changed to " + totalCoins);
    }

    // Property accessor (already exists, BoxController uses this)
    public int CurrentCoins => coins;
    
    // Optional: Method version if you prefer
    public int GetCurrentCoins()
    {
        return coins;
    }
}

// using TMPro;
// using UnityEngine;

// public class CoinManager : MonoBehaviour
// {
//     public static CoinManager instance;
//     private int coins;
//     [SerializeField] private TMP_Text coinsDisplay;
//     [SerializeField] private int totalCoins = 5;

//     private void Awake()
//     {
//         if (!instance)
//             instance = this;
//     }

//     private void Start()
//     {
//         UpdateDisplay();
//     }

//     private void UpdateDisplay()
//     {
//         if (coinsDisplay != null)
//             coinsDisplay.text = coins + " / " + totalCoins;
//     }

//     public void ChangeCoins(int amount)
//     {
//         coins += amount;
//         UpdateDisplay();
//     }

//     public void SetTotalCoins(int newTotal)
//     {
//         totalCoins = newTotal;
//         UpdateDisplay();
//         Debug.Log("Total coins changed to " + totalCoins);
//     }

//     public int CurrentCoins => coins;
// }