using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    private ItemDictionary itemDictionary;

    [Header("Inventory UI")]
    public Transform inventoryUI;
    public GameObject slotPrefab;
    public int inventorySize = 20;

    [Header("Item Prefabs  (index = itemId)")]
    public GameObject[] itemPrefabs;

    // CHANGED TO AWAKE: This guarantees the slots and dictionary are built 
    // BEFORE your Save system tries to load items into them!
    void Awake()
    {
        itemDictionary = Object.FindFirstObjectByType<ItemDictionary>();

        if (itemDictionary == null)
        {
            Debug.LogError("[InventoryController] No ItemDictionary found in scene.");
            return;
        }

        itemDictionary.BuildDictionary(itemPrefabs);
        BuildEmptySlots();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            AddItemToFirstEmptySlot(0);
        }

        if (Input.GetKeyDown(KeyCode.Y))
        {
            AddItemToFirstEmptySlot(1);
        }
    }

    public void BuildEmptySlots()
    {
        ClearSlots();
        for (int i = 0; i < inventorySize; i++)
        {
            Instantiate(slotPrefab, inventoryUI, false);
        }
    }

    private void ClearSlots()
    {
        foreach (Transform child in inventoryUI)
        {
            Destroy(child.gameObject);
        }
        // CRITICAL FIX: Instantly clears the hierarchy so index counting doesn't break
        inventoryUI.DetachChildren();
    }

    public bool SpawnItemIntoSlot(int itemId, Slot slot, bool replaceIfOccupied)
    {
        if (slot == null) return false;

        GameObject prefab = itemDictionary.GetItemPrefab(itemId);
        if (prefab == null) return false;

        if (slot.currentItem != null)
        {
            if (!replaceIfOccupied) return false;
            Destroy(slot.currentItem);
            slot.currentItem = null;
        }

        GameObject item = Instantiate(prefab, slot.transform, false);

        RectTransform rt = item.GetComponent<RectTransform>();
        if (rt == null)
        {
            Destroy(item);
            return false;
        }

        if (item.GetComponent<ItemDragHandler>() == null)
            item.AddComponent<ItemDragHandler>();
        if (item.GetComponent<CanvasGroup>() == null)
            item.AddComponent<CanvasGroup>();

        // Forces absolute center alignment, fixing the "invisible/flying item" bug
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.localRotation = Quaternion.identity;
        rt.localScale = Vector3.one;

        slot.currentItem = item;
        return true;
    }

    public bool AddItemToFirstEmptySlot(int itemId)
    {
        for (int i = 0; i < inventoryUI.childCount; i++)
        {
            Slot slot = inventoryUI.GetChild(i).GetComponent<Slot>();
            if (slot != null && slot.currentItem == null)
                return SpawnItemIntoSlot(itemId, slot, replaceIfOccupied: false);
        }
        return false;
    }

    public void HandleItemDroppedOnSlot(ItemDragHandler draggedItem, Slot targetSlot)
    {
        if (draggedItem == null || targetSlot == null) return;

        Slot fromSlot = draggedItem.OriginalSlot;
        if (fromSlot == null) return;

        if (fromSlot == targetSlot)
        {
            draggedItem.SnapToSlot(targetSlot);
            targetSlot.currentItem = draggedItem.gameObject;
            return;
        }

        if (targetSlot.currentItem != null)
        {
            // SWAP
            GameObject targetItemGO = targetSlot.currentItem;

            draggedItem.SnapToSlot(targetSlot);
            targetSlot.currentItem = draggedItem.gameObject;

            targetItemGO.transform.SetParent(fromSlot.transform, false);
            RectTransform targetRT = targetItemGO.GetComponent<RectTransform>();
            if (targetRT != null)
            {
                targetRT.anchorMin = new Vector2(0.5f, 0.5f);
                targetRT.anchorMax = new Vector2(0.5f, 0.5f);
                targetRT.pivot = new Vector2(0.5f, 0.5f);
                targetRT.anchoredPosition = Vector2.zero;
                targetRT.localRotation = Quaternion.identity;
                targetRT.localScale = Vector3.one;
            }
            fromSlot.currentItem = targetItemGO;
        }
        else
        {
            // MOVE
            fromSlot.currentItem = null;
            draggedItem.SnapToSlot(targetSlot);
            targetSlot.currentItem = draggedItem.gameObject;
        }
    }

    public List<InventorySaveData> GetInventoryItems()
    {
        List<InventorySaveData> list = new List<InventorySaveData>();

        for (int i = 0; i < inventoryUI.childCount; i++)
        {
            Slot slot = inventoryUI.GetChild(i).GetComponent<Slot>();
            if (slot == null || slot.currentItem == null) continue;

            Item item = slot.currentItem.GetComponent<Item>();
            if (item == null) continue;

            list.Add(new InventorySaveData { itemId = item.Id, slotIndex = i });
        }
        return list;
    }

    public void SetInventoryItems(List<InventorySaveData> data)
    {
        BuildEmptySlots();
        if (data == null) return;

        foreach (InventorySaveData entry in data)
        {
            if (entry.slotIndex < 0 || entry.slotIndex >= inventoryUI.childCount) continue;

            Slot slot = inventoryUI.GetChild(entry.slotIndex).GetComponent<Slot>();
            if (slot == null) continue;

            SpawnItemIntoSlot(entry.itemId, slot, replaceIfOccupied: true);
        }
    }
}