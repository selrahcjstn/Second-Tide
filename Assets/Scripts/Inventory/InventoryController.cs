using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    private ItemDictionary itemDictionary;

    [Header("Inventory UI")]
    public Transform inventoryUI;
    public Transform hotbarUI;
    public GameObject slotPrefab;
    public int inventorySize = 20;

    [Header("Item Prefabs")]
    public GameObject[] itemPrefabs;
    public List<Slot> allSlots = new List<Slot>();

    void Awake()
    {
        itemDictionary = Object.FindFirstObjectByType<ItemDictionary>();
        if (itemDictionary != null)
        {
            itemDictionary.BuildDictionary(itemPrefabs);
            BuildEmptySlots();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T)) AddItemToFirstEmptySlot(3);
        if (Input.GetKeyDown(KeyCode.Y)) AddItemToFirstEmptySlot(4);
    }

    public void BuildEmptySlots()
    {
        allSlots.Clear();
        if (hotbarUI != null) allSlots.AddRange(hotbarUI.GetComponentsInChildren<Slot>());

        ClearSlots();
        for (int i = 0; i < inventorySize; i++)
        {
            GameObject slotGO = Instantiate(slotPrefab, inventoryUI, false);
            Slot slot = slotGO.GetComponent<Slot>();
            if (slot != null) allSlots.Add(slot);
        }
    }

    private void ClearSlots()
    {
        foreach (Transform child in inventoryUI) Destroy(child.gameObject);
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
        if (rt == null) { Destroy(item); return false; }

        if (item.GetComponent<ItemDragHandler>() == null) item.AddComponent<ItemDragHandler>();
        if (item.GetComponent<CanvasGroup>() == null) item.AddComponent<CanvasGroup>();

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
        for (int i = 0; i < allSlots.Count; i++)
        {
            Slot slot = allSlots[i];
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
            fromSlot.currentItem = null;
            draggedItem.SnapToSlot(targetSlot);
            targetSlot.currentItem = draggedItem.gameObject;
        }
    }

    public List<InventorySaveData> GetInventoryItems()
    {
        List<InventorySaveData> list = new List<InventorySaveData>();
        for (int i = 0; i < allSlots.Count; i++)
        {
            Slot slot = allSlots[i];
            if (slot == null || slot.currentItem == null) continue;
            Item item = slot.currentItem.GetComponent<Item>();
            if (item == null) continue;

            list.Add(new InventorySaveData
            {
                itemId = item.Id,
                slotIndex = i,
                price = item.currentPrice,
                qualityIndex = item.qualityIndex
            });
        }
        return list;
    }

    public void SetInventoryItems(List<InventorySaveData> data)
    {
        BuildEmptySlots();
        if (data == null) return;

        foreach (InventorySaveData entry in data)
        {
            if (entry.slotIndex < 0 || entry.slotIndex >= allSlots.Count) continue;
            Slot slot = allSlots[entry.slotIndex];
            if (slot == null) continue;

            if (SpawnItemIntoSlot(entry.itemId, slot, replaceIfOccupied: true))
            {
                Item itemData = slot.currentItem.GetComponent<Item>();
                if (itemData != null)
                {
                    itemData.Id = entry.itemId;
                    itemData.currentPrice = entry.price;
                    itemData.qualityIndex = entry.qualityIndex;

                    if (itemData.fishDataAsset != null)
                    {
                        // This magic line converts the saved number safely back to your exact list!
                        FishData.FishType savedQuality = (FishData.FishType)entry.qualityIndex;

                        Sprite restoredSprite = itemData.fishDataAsset.normalSprite;

                        if (savedQuality == FishData.FishType.Golden)
                            restoredSprite = itemData.fishDataAsset.goldenSprite;
                        else if (savedQuality == FishData.FishType.Mystic)
                            restoredSprite = itemData.fishDataAsset.mysticSprite;
                        else if (savedQuality == FishData.FishType.Divine)
                            restoredSprite = itemData.fishDataAsset.divineSprite;

                        if (restoredSprite != null)
                        {
                            slot.currentItem.GetComponent<UnityEngine.UI.Image>().sprite = restoredSprite;
                        }
                    }
                }
            }
        }
    }

    public bool AddCaughtFish(int itemId, Sprite dynamicSprite, float dynamicPrice, int qualityIndex)
    {
        for (int i = 0; i < allSlots.Count; i++)
        {
            Slot slot = allSlots[i];
            if (slot != null && slot.currentItem == null)
            {
                if (SpawnItemIntoSlot(itemId, slot, replaceIfOccupied: false))
                {
                    Item itemData = slot.currentItem.GetComponent<Item>();
                    if (itemData != null)
                    {
                        itemData.currentPrice = dynamicPrice;
                        itemData.qualityIndex = qualityIndex;
                    }

                    // INSTANTLY FORCE THE PICTURE ON CATCH
                    UnityEngine.UI.Image img = slot.currentItem.GetComponent<UnityEngine.UI.Image>();
                    if (img != null && dynamicSprite != null)
                    {
                        img.sprite = dynamicSprite;
                    }

                    return true;
                }
            }
        }
        return false;
    }

    public Item GetSelectedItem()
    {
        if (allSlots.Count > 0 && allSlots[0].currentItem != null)
        {
            return allSlots[0].currentItem.GetComponent<Item>();
        }
        return null;
    }

    public Slot FindEmptySlot()
    {
        for (int i = 0; i < allSlots.Count; i++)
        {
            if (allSlots[i] != null && allSlots[i].currentItem == null)
            {
                return allSlots[i];
            }
        }
        return null;
    }
    public bool IsInventoryFull()
    {
        return FindEmptySlot() == null;
    }
}