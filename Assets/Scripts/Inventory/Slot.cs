using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class Slot : MonoBehaviour, IDropHandler, IPointerClickHandler
{
    public GameObject currentItem;
    public TextMeshProUGUI stackText;

    void Awake()
    {
        if (stackText == null) stackText = GetComponentInChildren<TextMeshProUGUI>(true);
        RefreshCurrentItemFromChildren();
        UpdateSlotUI();
    }

    void OnTransformChildrenChanged()
    {
        RefreshCurrentItemFromChildren();
        UpdateSlotUI();
    }

    void RefreshCurrentItemFromChildren()
    {
        currentItem = null;

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.GetComponent<Item>() != null)
            {
                currentItem = child.gameObject;
                return;
            }
        }
    }

 public void OnPointerClick(PointerEventData eventData)
    {
        if (currentItem != null)
        {
            InventoryController inventory = Object.FindFirstObjectByType<InventoryController>();

            if (inventory != null && inventory.isShopOpen)
            {
                Item itemData = currentItem.GetComponent<Item>();

                if (itemData != null && itemData.category == ItemCategory.Fish)
                {
                    ShopManager localShop = GetComponentInParent<ShopManager>();
                    
                    if (localShop != null)
                    {
    
                        SellDescriptionPanel sellPanel = localShop.GetComponentInChildren<SellDescriptionPanel>(true);
                        
                        if (sellPanel != null)
                        {
                            sellPanel.ShowItemToSell(this, itemData);
                        }
                        else
                        {
                            Debug.LogWarning("Local shop found, but it is missing a SellDescriptionPanel!");
                        }
                    }
                }

                return; 
            }
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        InventoryController inventory = Object.FindFirstObjectByType<InventoryController>();
        if (inventory == null) return;

        ItemDragHandler draggedItem = eventData.pointerDrag.GetComponent<ItemDragHandler>();

        if (draggedItem != null)
        {
            inventory.HandleItemDroppedOnSlot(draggedItem, this);
            RefreshCurrentItemFromChildren();
            UpdateSlotUI();
            if (draggedItem.OriginalSlot != null)
            {
                draggedItem.OriginalSlot.RefreshCurrentItemFromChildren();
                draggedItem.OriginalSlot.UpdateSlotUI();
            }
            return;
        }

        ItemDragSource dragSource = eventData.pointerDrag.GetComponent<ItemDragSource>();

        if (dragSource != null)
        {
            inventory.SpawnItemIntoSlot(dragSource.itemId, this, true);
            RefreshCurrentItemFromChildren();
            UpdateSlotUI();
            return;
        }
    }

    public void UpdateSlotUI()
    {
        if (stackText == null) return;

        if (currentItem != null)
        {
            Item item = currentItem.GetComponent<Item>();

            if (item != null && item.stackSize > 1)
            {
                stackText.text = item.stackSize.ToString();
            }
            else
            {
                stackText.text = "";
            }
        }
        else
        {
            stackText.text = "";
        }
    }

    public void SetHighlight(bool isSelected)
    {
        Image bgImage = GetComponent<Image>();
        if (bgImage != null)
        {
            bgImage.color = isSelected ? new Color32(255, 215, 0, 255) : Color.white;
        }
    }
}