using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic; 

public class ShopManager : MonoBehaviour
{
    public GameObject shopItemPrefab;
    public Transform contentContainer;
    public ShopDescriptionPanel rightPanel;
    public ShopItemData[] itemsForSale;

    private List<Image> stripImages = new List<Image>();

    public void PopulateShop()
    {
        stripImages.Clear(); 

        for (int i = 0; i < itemsForSale.Length; i++)
        {
            GameObject newStrip = Instantiate(shopItemPrefab, contentContainer);
            ShopItemUI stripScript = newStrip.GetComponent<ShopItemUI>();

            stripScript.SetupItem(itemsForSale[i], this, i);

            stripImages.Add(stripScript.backgroundImage);
        }
        if (itemsForSale.Length > 0)
        {
            ActivateItem(0);
        }
    }

    public void ActivateItem(int itemIndex)
    {
        Color32 selectedColor = new Color32(255, 255, 255, 255);

        Color32 unselectedColor = new Color32(240, 240, 240, 255);

        for (int i = 0; i < stripImages.Count; i++)
        {
            if (i == itemIndex)
            {
                stripImages[i].color = unselectedColor;
                
            }
            else
            {
                stripImages[i].color = selectedColor;
            }
        }
        rightPanel.ShowItem(itemsForSale[itemIndex]);
    }

    private void OnEnable()
    {
        if (stripImages.Count == 0)
        {
            PopulateShop();
        }
        else if (itemsForSale.Length > 0)
        {
            ActivateItem(0);
        }
    }
}