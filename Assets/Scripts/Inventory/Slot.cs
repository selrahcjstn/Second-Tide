using UnityEngine;
using UnityEngine.EventSystems;

public class Slot : MonoBehaviour, IDropHandler
{
    public GameObject currentItem;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        InventoryController inventory =
            Object.FindFirstObjectByType<InventoryController>();

        if (inventory == null)
        {
            Debug.LogError("Slot.OnDrop: No InventoryController found in scene.");
            return;
        }

        // Case 1: moving an existing inventory item
        ItemDragHandler draggedItem =
            eventData.pointerDrag.GetComponent<ItemDragHandler>();

        if (draggedItem != null)
        {
            inventory.HandleItemDroppedOnSlot(draggedItem, this);
            return;
        }

        // Case 2: spawning from palette
        ItemDragSource dragSource =
            eventData.pointerDrag.GetComponent<ItemDragSource>();

        if (dragSource != null)
        {
            inventory.SpawnItemIntoSlot(
                dragSource.itemId, this, replaceIfOccupied: true);
            return;
        }
    }
}