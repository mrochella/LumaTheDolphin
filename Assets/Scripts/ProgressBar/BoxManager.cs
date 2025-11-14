using UnityEngine;

public class BoxManager : MonoBehaviour
{
    public CoinManager coinManager;
    public BoxController[] boxes;
    public int coinsPerBox = 5;
    
    void Start()
    {
        // All boxes visible from start
        foreach (var box in boxes)
        {
            box.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        int availableBoxes = coinManager.CurrentCoins / coinsPerBox;

        for (int i = 0; i < boxes.Length; i++)
        {
            // Enable interaction only if player has enough coins
            boxes[i].SetInteractable(i < availableBoxes);
        }
    }
}