using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [Min(1)] public int currentLevel = 1;
    public List<int> capacityLevels = new() { 10, 20, 30 };
    public List<InventoryFishItem> fishInventory = new();

    public int TotalItems => fishInventory.Count;

    public int MaxCapacity
    {
        get
        {
            if (capacityLevels == null || capacityLevels.Count == 0)
                return 0;

            int levelIndex = Mathf.Clamp(currentLevel - 1, 0, capacityLevels.Count - 1);
            return capacityLevels[levelIndex];
        }
    }

    public bool CanAddFish() => TotalItems < MaxCapacity;

    public bool AddFishToInventory(FishData fish, FishData.FishType quality, float value, Sprite sprite = null)
    {
        if (fish == null) return false;
        if (!CanAddFish()) return false;

        fishInventory.Add(new InventoryFishItem(fish, quality, value, sprite));
        return true;
    }

    public bool RemoveFishFromInventory(InventoryFishItem item)
    {
        if (item == null) return false;
        return fishInventory.Remove(item);
    }

    public void UpgradeInventory()
    {
        if (capacityLevels == null || capacityLevels.Count == 0)
            return;

        currentLevel = Mathf.Clamp(currentLevel, 1, capacityLevels.Count);
        if (currentLevel < capacityLevels.Count)
            currentLevel++;
    }
}