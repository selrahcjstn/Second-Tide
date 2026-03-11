using UnityEngine;

[CreateAssetMenu(fileName = "NewShopItem", menuName = "Shop/Shop Item")]
public class ShopItemData : ScriptableObject
{
    public string itemName;
    public int itemPrice;
    public Sprite itemIcon;

    [TextArea(3, 5)]
    public string itemDescription;
}