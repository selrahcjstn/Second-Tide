using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ShopItemUI : MonoBehaviour
{
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI itemPriceText;
    public Image itemIcon;
    public Image backgroundImage;

    private int myIndex;
    private ShopManager myManager;

    public void SetupItem(ShopItemData data, ShopManager manager, int index)
    {
        myManager = manager;
        myIndex = index;

        itemNameText.text = data.itemName;
        itemPriceText.text = data.itemPrice.ToString();

        if (data.itemIcon != null)
        {
            itemIcon.sprite = data.itemIcon;
        }
    }

    public void OnStripClicked()
    {
        myManager.ActivateItem(myIndex);
    }
}