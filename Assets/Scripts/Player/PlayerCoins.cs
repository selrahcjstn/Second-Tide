using TMPro;
using UnityEngine;

public class PlayerCoins : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    public TimeAndEconomyManager economyManager;
    // Update is called once per frame

    public void UpdateCoinDisplay()
    {
        coinText.text = economyManager.currentGold.ToString();
    }

    private void Start()
    {
        UpdateCoinDisplay();
    }
}
