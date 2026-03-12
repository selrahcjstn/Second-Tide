using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SellDescriptionPanel : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI priceText;
    public Image itemIcon;

    [Header("Controls")]
    public Slider quantitySlider;
    public TextMeshProUGUI quantityText;
    public Button sellButton;

    private Item currentItemToSell;
    private Slot currentSlot;

    private InventoryController inventoryController;
    private TimeAndEconomyManager economyManager;

    void Start()
    {
        inventoryController = Object.FindFirstObjectByType<InventoryController>();
        economyManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();

        if (quantitySlider != null) quantitySlider.onValueChanged.AddListener(UpdateQuantityText);
        if (sellButton != null) sellButton.onClick.AddListener(ConfirmSell);

        gameObject.SetActive(false);
    }

    public void ShowItemToSell(Slot slot, Item item)
    {
        currentItemToSell = item;
        currentSlot = slot;

        if (item == null || item.fishDataAsset == null) return;

        if (titleText != null) titleText.text = item.fishDataAsset.fishName;

        if (descriptionText != null)
        {
            descriptionText.text = "A freshly caught fish! The shopkeeper will pay nicely for this.";
        }

        if (itemIcon != null) itemIcon.sprite = item.GetComponent<Image>().sprite;

        if (quantitySlider != null)
        {
            quantitySlider.minValue = 1;
            quantitySlider.maxValue = item.stackSize;
            quantitySlider.value = 1;
        }

        UpdateQuantityText(1);

        gameObject.SetActive(true); 
    }

    private void UpdateQuantityText(float value)
    {
        if (currentItemToSell == null || quantityText == null || priceText == null) return;

        int amount = (int)value;
        int totalValue = Mathf.RoundToInt(currentItemToSell.currentPrice) * amount;

        quantityText.text = "x" + amount;
        priceText.text = "+" + totalValue.ToString() + " Gold";
    }

    private void ConfirmSell()
    {
        if (currentItemToSell == null || currentSlot == null) return;

        int amountToSell = 1;
        if (quantitySlider != null) amountToSell = (int)quantitySlider.value;

        int totalEarned = Mathf.RoundToInt(currentItemToSell.currentPrice) * amountToSell;

        if (economyManager != null) economyManager.currentGold += totalEarned;
        if (inventoryController != null) inventoryController.ConsumeItemInSlot(currentSlot, amountToSell);

        PlayerCoins coinUI = Object.FindFirstObjectByType<PlayerCoins>();
        if (coinUI != null) coinUI.UpdateCoinDisplay();

        if (currentItemToSell == null || currentItemToSell.stackSize <= 0)
        {
            currentItemToSell = null;
            gameObject.SetActive(false); 
        }
        else
        {
            ShowItemToSell(currentSlot, currentItemToSell); 
        }
    }
}