using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class InventoryController : MonoBehaviour
{
    private ItemDictionary itemDictionary;

    [Header("Inventory UI")]
    public Transform inventoryUI;
    public Transform hotbarUI;
    public GameObject slotPrefab;
    public int inventorySize = 20;
    public int startingRodID = -1;

    [Header("Shop UI Integration")]
    public bool isShopOpen = false;

    [Header("Item Prefabs")]
    public GameObject[] itemPrefabs;
    public List<Slot> allSlots = new List<Slot>();

    [Header("Hotbar Selection")]
    public int selectedHotbarIndex = 0;
    
    private MobileHotbarController mobileHotbarController;

    void Awake()
    {
        itemDictionary = Object.FindFirstObjectByType<ItemDictionary>();
        if (itemDictionary != null)
        {
            itemDictionary.BuildDictionary(itemPrefabs);
            BuildEmptySlots();
        }
    }

    void Start()
    {
        // Get or add mobile hotbar controller
        mobileHotbarController = GetComponent<MobileHotbarController>();
        if (mobileHotbarController == null)
        {
            mobileHotbarController = gameObject.AddComponent<MobileHotbarController>();
        }

        if (startingRodID != -1 && GetInventoryItems().Count == 0)
        {
            AddItemToInventory(startingRodID, 0, 0, 1);
        }
    }

    void Update()
    {
        // Keyboard controls (Desktop)
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectHotbarSlot(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectHotbarSlot(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelectHotbarSlot(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SelectHotbarSlot(3);
        if (Input.GetKeyDown(KeyCode.Alpha5)) SelectHotbarSlot(4);

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f) SelectHotbarSlot(selectedHotbarIndex - 1);
        if (scroll < 0f) SelectHotbarSlot(selectedHotbarIndex + 1);
    }

    public void SelectHotbarSlot(int index)
    {
        if (index < 0) index = 4;
        if (index > 4) index = 0;

        selectedHotbarIndex = index;

        for (int i = 0; i < 5; i++)
        {
            if (i < allSlots.Count && allSlots[i] != null)
            {
                allSlots[i].SetHighlight(i == selectedHotbarIndex);
            }
        }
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
            if (slot != null)
            {
                allSlots.Add(slot);
                slot.UpdateSlotUI();
            }
        }

        SelectHotbarSlot(0);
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
        slot.UpdateSlotUI();
        return true;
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
            Item itemA = draggedItem.GetComponent<Item>();
            Item itemB = targetSlot.currentItem.GetComponent<Item>();

            if (itemA != null && itemB != null && itemA.Id == itemB.Id &&
                itemA.qualityIndex == itemB.qualityIndex && itemB.stackSize < itemB.maxStackSize)
            {
                int spaceLeft = itemB.maxStackSize - itemB.stackSize;
                int transferAmount = Mathf.Min(spaceLeft, itemA.stackSize);

                itemB.stackSize += transferAmount;
                itemA.stackSize -= transferAmount;

                if (itemA.stackSize <= 0)
                {
                    Destroy(draggedItem.gameObject);
                    fromSlot.currentItem = null;
                }

                targetSlot.UpdateSlotUI();
                fromSlot.UpdateSlotUI();
                return;
            }

            GameObject targetItemGO = targetSlot.currentItem;
            draggedItem.SnapToSlot(targetSlot);
            targetSlot.currentItem = draggedItem.gameObject;

            targetItemGO.transform.SetParent(fromSlot.transform, false);
            RectTransform targetRT = targetItemGO.GetComponent<RectTransform>();
            if (targetRT != null)
            {
                targetRT.anchoredPosition = Vector2.zero;
                targetRT.localScale = Vector3.one;
            }
            fromSlot.currentItem = targetItemGO;

            targetSlot.UpdateSlotUI();
            fromSlot.UpdateSlotUI();
            return;
        }

        fromSlot.currentItem = null;
        draggedItem.SnapToSlot(targetSlot);
        targetSlot.currentItem = draggedItem.gameObject;

        targetSlot.UpdateSlotUI();
        fromSlot.UpdateSlotUI();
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
            if (item.stackSize <= 0) continue;

            list.Add(new InventorySaveData
            {
                itemId = item.Id,
                slotIndex = i,
                price = item.currentPrice,
                qualityIndex = item.qualityIndex,
                stackSize = item.stackSize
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

            if (SpawnItemIntoSlot(entry.itemId, slot, true))
            {
                Item itemData = slot.currentItem.GetComponent<Item>();
                if (itemData != null)
                {
                    itemData.Id = entry.itemId;
                    itemData.currentPrice = entry.price;
                    itemData.qualityIndex = entry.qualityIndex;
                    itemData.stackSize = Mathf.Max(1, entry.stackSize);

                    if (itemData.fishDataAsset != null)
                    {
                        FishData.FishType savedQuality = (FishData.FishType)entry.qualityIndex;
                        Sprite restoredSprite = itemData.fishDataAsset.normalSprite;

                        if (savedQuality == FishData.FishType.Golden) restoredSprite = itemData.fishDataAsset.goldenSprite;
                        else if (savedQuality == FishData.FishType.Mystic) restoredSprite = itemData.fishDataAsset.mysticSprite;
                        else if (savedQuality == FishData.FishType.Divine) restoredSprite = itemData.fishDataAsset.divineSprite;

                        if (restoredSprite != null) slot.currentItem.GetComponent<UnityEngine.UI.Image>().sprite = restoredSprite;
                    }
                }
                slot.UpdateSlotUI();
            }
        }
    }

    public bool AddCaughtFish(int itemId, Sprite dynamicSprite, float dynamicPrice, int qualityIndex)
    {
        bool added = AddItemToInventory(itemId, qualityIndex, dynamicPrice, 1);
        if (added)
        {
            foreach (Slot slot in allSlots)
            {
                if (slot.currentItem != null)
                {
                    Item itemData = slot.currentItem.GetComponent<Item>();
                    if (itemData.Id == itemId && itemData.qualityIndex == qualityIndex)
                    {
                        UnityEngine.UI.Image img = slot.currentItem.GetComponent<UnityEngine.UI.Image>();
                        if (img != null && dynamicSprite != null) img.sprite = dynamicSprite;
                        slot.UpdateSlotUI();
                    }
                }
            }
        }
        return added;
    }

    public Item GetSelectedItem()
    {
        if (selectedHotbarIndex < allSlots.Count && allSlots[selectedHotbarIndex].currentItem != null)
        {
            return allSlots[selectedHotbarIndex].currentItem.GetComponent<Item>();
        }
        return null;
    }

    public Slot FindEmptySlot()
    {
        for (int i = 0; i < allSlots.Count; i++)
        {
            if (allSlots[i] != null && allSlots[i].currentItem == null) return allSlots[i];
        }
        return null;
    }

    public bool IsInventoryFull()
    {
        return FindEmptySlot() == null;
    }

    public bool AddItemToInventory(int itemId, int qualityIndex = 0, float price = 0, int amount = 1)
    {
        if (amount <= 0) return true;

        int remaining = amount;

        for (int i = 0; i < allSlots.Count && remaining > 0; i++)
        {
            Slot slot = allSlots[i];
            if (slot == null || slot.currentItem == null) continue;

            Item item = slot.currentItem.GetComponent<Item>();
            if (item == null) continue;

            if (item.Id == itemId && item.qualityIndex == qualityIndex && item.stackSize < item.maxStackSize)
            {
                int space = item.maxStackSize - item.stackSize;
                int add = Mathf.Min(space, remaining);
                item.stackSize += add;
                remaining -= add;
                slot.UpdateSlotUI();
            }
        }

        while (remaining > 0)
        {
            Slot emptySlot = FindEmptySlot();
            if (emptySlot == null) return false;

            if (!SpawnItemIntoSlot(itemId, emptySlot, false)) return false;

            Item newItem = emptySlot.currentItem.GetComponent<Item>();
            if (newItem == null) return false;

            newItem.qualityIndex = qualityIndex;
            newItem.currentPrice = price;

            int toPut = Mathf.Min(newItem.maxStackSize, remaining);
            newItem.stackSize = toPut;
            remaining -= toPut;

            emptySlot.UpdateSlotUI();
        }

        return true;
    }

    public void ConsumeItemInSlot(Slot slot, int amount = 1)
    {
        if (slot.currentItem == null) return;
        Item item = slot.currentItem.GetComponent<Item>();
        item.stackSize -= amount;

        if (item.stackSize <= 0)
        {
            Destroy(slot.currentItem);
            slot.currentItem = null;
        }
        slot.UpdateSlotUI();
    }

    public void OpenShopInventory(Transform targetShopUI)
    {
        isShopOpen = true;

        foreach (Slot slot in allSlots)
        {
            slot.gameObject.SetActive(true);

            slot.transform.SetParent(targetShopUI, false);

            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();

                if (item == null || item.category != ItemCategory.Fish)
                {
                    slot.currentItem.SetActive(false);
                    if (slot.stackText != null) slot.stackText.text = "";
                }
            }
        }
    }

    public void CloseShopInventory()
    {
        isShopOpen = false;

        SellDescriptionPanel sellPanel = Object.FindFirstObjectByType<SellDescriptionPanel>(FindObjectsInactive.Include);
        if (sellPanel != null) sellPanel.gameObject.SetActive(false);

        for (int i = 0; i < allSlots.Count; i++)
        {
            Slot slot = allSlots[i];

            if (slot.currentItem != null)
            {
                slot.currentItem.SetActive(true);
            }

            if (i < 5)
            {
                slot.transform.SetParent(hotbarUI, false);
            }
            else
            {
                slot.transform.SetParent(inventoryUI, false);
            }

            slot.UpdateSlotUI();
        }
    }

    public int CountItem(int itemId)
    {
        int total = 0;

        for (int i = 0; i < allSlots.Count; i++)
        {
            Slot slot = allSlots[i];
            if (slot == null || slot.currentItem == null) continue;

            Item item = slot.currentItem.GetComponent<Item>();
            if (item == null) continue;

            if (item.Id == itemId)
            {
                total += item.stackSize;
            }
        }

        return total;
    }

    public bool RemoveItem(int itemId, int amount, int qualityIndex = -1)
    {
        if (amount <= 0) return true;

        int remaining = amount;

        for (int i = 0; i < allSlots.Count && remaining > 0; i++)
        {
            Slot slot = allSlots[i];
            if (slot == null || slot.currentItem == null) continue;

            Item item = slot.currentItem.GetComponent<Item>();
            if (item == null) continue;

            if (item.Id != itemId) continue;
            if (qualityIndex != -1 && item.qualityIndex != qualityIndex) continue;

            int take = Mathf.Min(item.stackSize, remaining);
            ConsumeItemInSlot(slot, take);  
            remaining -= take;
        }

        return remaining == 0;
    }
}