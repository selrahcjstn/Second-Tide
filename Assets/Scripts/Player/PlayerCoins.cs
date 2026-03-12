using TMPro;
using UnityEngine;

public class PlayerCoins : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    public TimeAndEconomyManager economyManager;

    public void UpdateCoinDisplay()
    {
        if (economyManager != null && coinText != null)
        {
            coinText.text = economyManager.currentGold.ToString();
        }
    }

    private void OnEnable()
    {
        UpdateCoinDisplay();
    }
}