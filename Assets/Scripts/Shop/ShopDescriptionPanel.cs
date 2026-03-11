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

    // We will tell the strips to trigger this method when they are clicked!
    public void ShowItem(ShopItemData item)
    {
        titleText.text = item.itemName;
        descriptionText.text = item.itemDescription;
        priceText.text = item.itemPrice.ToString();
        itemIcon.sprite = item.itemIcon;
    }
}