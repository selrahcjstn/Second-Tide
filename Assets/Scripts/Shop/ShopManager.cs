using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    public GameObject shopItemPrefab;
    public Transform contentContainer;
    public ShopDescriptionPanel rightPanel;
    public ShopItemData[] itemsForSale;

    [Header("Panel Toggles")]
    public GameObject buyGridPanel;
    public GameObject buyDescriptionPanel;
    public GameObject sellGridPanel;
    public GameObject sellDescriptionPanel;

    public TextMeshProUGUI playerCoinText;

    private List<Image> stripImages = new List<Image>();

    private void OnEnable()
    {
        SwitchToBuyMode();

        if (stripImages.Count == 0) PopulateShop();
        else if (itemsForSale.Length > 0) ActivateItem(0);

        UpdateCoinDisplay();

        InventoryController inventory = Object.FindFirstObjectByType<InventoryController>();
        if (inventory != null)
        {
            inventory.OpenShopInventory(sellGridPanel.transform);
        }
    }

    private void OnDisable()
    {
        InventoryController inventory = Object.FindFirstObjectByType<InventoryController>();
        if (inventory != null) inventory.CloseShopInventory();
    }

    public void PopulateShop()
    {
        stripImages.Clear();

        foreach (Transform child in contentContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < itemsForSale.Length; i++)
        {
            GameObject newStrip = Instantiate(shopItemPrefab, contentContainer);
            ShopItemUI stripScript = newStrip.GetComponent<ShopItemUI>();

            stripScript.SetupItem(itemsForSale[i], this, i);
            stripImages.Add(stripScript.backgroundImage);
        }

        if (itemsForSale.Length > 0) ActivateItem(0);
    }

    public void ActivateItem(int itemIndex)
    {
        Color32 selectedColor = new Color32(255, 255, 255, 255);
        Color32 unselectedColor = new Color32(240, 240, 240, 255);

        for (int i = 0; i < stripImages.Count; i++)
        {
            stripImages[i].color = (i == itemIndex) ? unselectedColor : selectedColor;
        }

        rightPanel.ShowItem(itemsForSale[itemIndex]);
    }

    public void UpdateCoinDisplay()
    {
        if (playerCoinText != null)
        {
            TimeAndEconomyManager economy = Object.FindFirstObjectByType<TimeAndEconomyManager>();
            if (economy != null)
            {
                playerCoinText.text = economy.currentGold.ToString();
            }
        }
    }

    public void SwitchToBuyMode()
    {
        buyGridPanel.SetActive(true);
        buyDescriptionPanel.SetActive(true);

        sellGridPanel.SetActive(false);
        sellDescriptionPanel.SetActive(false);

        SellDescriptionPanel sellPanel = Object.FindFirstObjectByType<SellDescriptionPanel>(FindObjectsInactive.Include);
        if (sellPanel != null) sellPanel.gameObject.SetActive(false);
    }

    public void SwitchToSellMode()
    {
        buyGridPanel.SetActive(false);
        buyDescriptionPanel.SetActive(false);

        sellGridPanel.SetActive(true);
        sellDescriptionPanel.SetActive(true);

        SellDescriptionPanel sellPanel = Object.FindFirstObjectByType<SellDescriptionPanel>(FindObjectsInactive.Include);
        if (sellPanel != null) sellPanel.gameObject.SetActive(false);
    }
}