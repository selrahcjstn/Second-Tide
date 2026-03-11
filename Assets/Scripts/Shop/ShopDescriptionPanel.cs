using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ShopDescriptionPanel : MonoBehaviour
{
    [Header("Right Panel UI Slots")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI priceText;
    public Image itemIcon;

    [Header("Purchase Controls")]
    public Slider quantitySlider;
    public TextMeshProUGUI buttonText;
    public Button buyButton;

    [Header("Economy & Inventory")]
    public TimeAndEconomyManager economyManager;
    public InventoryController inventoryController; 

    private ShopItemData currentItem;

    public void ShowItem(ShopItemData item)
    {
        currentItem = item;

        titleText.text = item.itemName;
        descriptionText.text = item.itemDescription;
        priceText.text = item.itemPrice.ToString();
        itemIcon.sprite = item.itemIcon;

        int maxAffordable = economyManager.currentGold / item.itemPrice;
        int absoluteMax = Mathf.Min(99, maxAffordable);

        quantitySlider.minValue = 1;

        if (absoluteMax < 1)
        {
            quantitySlider.maxValue = 1;
            quantitySlider.value = 1;
            quantitySlider.interactable = false;
        }
        else
        {
            quantitySlider.maxValue = absoluteMax;
            quantitySlider.value = 1;
            quantitySlider.interactable = true;
        }

        UpdateSliderMath();
    }

    public void UpdateSliderMath()
    {
        if (currentItem == null) return;

        int amount = (int)quantitySlider.value;
        int totalCost = amount * currentItem.itemPrice;

        buttonText.text = "Buy " + amount + " for " + totalCost;

        if (totalCost > economyManager.currentGold || inventoryController.IsInventoryFull())
        {
            buyButton.interactable = false;
            buttonText.color = Color.red;
            if (inventoryController.IsInventoryFull()) buttonText.text = "Inventory Full";
        }
        else
        {
            buyButton.interactable = true;
            buttonText.color = Color.white;
        }
    }

    public void BuyItem()
    {
        if (currentItem == null) return;

        int amount = (int)quantitySlider.value;
        int totalCost = amount * currentItem.itemPrice;

        if (economyManager.currentGold >= totalCost && !inventoryController.IsInventoryFull())
        {
            int realItemID = currentItem.itemPrefab.GetComponent<Item>().Id;

            bool success = inventoryController.AddItemToInventory(realItemID, 0, currentItem.itemPrice, amount);

            if (success)
            {
                economyManager.currentGold -= totalCost;

                PlayerCoins coinUI = Object.FindFirstObjectByType<PlayerCoins>();
                if (coinUI != null) coinUI.UpdateCoinDisplay();

                Debug.Log("Bought " + amount + " " + currentItem.itemName + " for " + totalCost);

                ShowItem(currentItem);
            }
        }
    }
}