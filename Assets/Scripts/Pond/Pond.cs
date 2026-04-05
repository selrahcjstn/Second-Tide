using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlantedFish
{
    public int fishID;
    public int harvestDay;
    public int lastFedDay;
}

public class Pond : MonoBehaviour
{
    public string pondName = "MainPond";
    public List<PlantedFish> fishList = new List<PlantedFish>();
    public int pondLevel = 1;

    [Header("Pond Species Source (LocationData asset for THIS pond)")]
    public LocationData assetPond;

    [Header("Feeding Settings")]
    [Min(0)] public int feedEnergyCost = 3;

    public int MaxCapacity => pondLevel == 1 ? 50 : (pondLevel == 2 ? 100 : 200);
    public int currentFishCount => fishList.Count;

    private TimeAndEconomyManager timeManager;
    private Dictionary<int, FishData> fishDataById;

    void Start()
    {
        timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();
        BuildFishLookup();
    }

    private void BuildFishLookup()
    {
        fishDataById = new Dictionary<int, FishData>();

        if (assetPond == null) return;

        List<List<FishData>> lists = new List<List<FishData>> {
            assetPond.commonFish, assetPond.rareFish, assetPond.epicFish, assetPond.legendaryFish
        };

        foreach (var list in lists)
        {
            if (list == null) continue;
            foreach (var f in list)
            {
                if (f == null || f.itemPrefab == null) continue;

                Item item = f.itemPrefab.GetComponent<Item>();
                if (item == null) continue;

                if (!fishDataById.ContainsKey(item.Id))
                    fishDataById.Add(item.Id, f);
            }
        }
    }

    public FishData GetFishDataFromThisPond(int id)
    {
        if (fishDataById == null || fishDataById.Count == 0)
            BuildFishLookup();

        if (fishDataById == null) return null;

        fishDataById.TryGetValue(id, out var data);
        return data;
    }

    public void GetRarityCountsFromThisPond(out int common, out int rare, out int epic, out int legendary, bool matureOnly = true)
    {
        common = rare = epic = legendary = 0;
        if (fishList == null) return;

        if (matureOnly)
        {
            List<int> matureIndices = GetMatureFishIndices();
            foreach (int index in matureIndices)
            {
                FishData data = GetFishDataFromThisPond(fishList[index].fishID);
                if (data == null) continue;

                switch (data.rarity)
                {
                    case FishData.Rarity.Common: common++; break;
                    case FishData.Rarity.Rare: rare++; break;
                    case FishData.Rarity.Epic: epic++; break;
                    case FishData.Rarity.Legendary: legendary++; break;
                }
            }
        }
        else
        {
            for (int i = 0; i < fishList.Count; i++)
            {
                FishData data = GetFishDataFromThisPond(fishList[i].fishID);
                if (data == null) continue;

                switch (data.rarity)
                {
                    case FishData.Rarity.Common: common++; break;
                    case FishData.Rarity.Rare: rare++; break;
                    case FishData.Rarity.Epic: epic++; break;
                    case FishData.Rarity.Legendary: legendary++; break;
                }
            }
        }
    }

    public int GetMatureFishCount()
    {
        if (timeManager == null) return 0;

        int count = 0;
        foreach (var fish in fishList)
        {
            if (timeManager.currentDay >= fish.harvestDay) count++;
        }
        return count;
    }

    public int GetGrowingFishCount()
    {
        int total = fishList == null ? 0 : fishList.Count;
        int mature = GetMatureFishCount();
        return total - mature;
    }

    public bool TryFeed(Item item, Slot sourceSlot)
    {
        if (item == null) return false;

        FeedItem feed = item.GetComponent<FeedItem>();
        if (feed == null) return false;

        if (timeManager == null)
            timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();

        int currentDay = timeManager != null ? timeManager.currentDay : 1;

        if (fishList == null || fishList.Count == 0)
        {
            if (NotificationManager.Instance != null)
                NotificationManager.Instance.ShowNotification("There are no fish in the pond to feed.", IconType.Cross);
            return false;
        }

        bool needsFeeding = false;
        foreach (var f in fishList)
        {
            if (f.lastFedDay < currentDay)
            {
                needsFeeding = true;
                break;
            }
        }

        if (!needsFeeding)
        {
            if (NotificationManager.Instance != null)
                NotificationManager.Instance.ShowNotification("All fish are already full for today!", IconType.Cross);
            return false;
        }

        if (feedEnergyCost > 0)
        {
            if (timeManager == null || !timeManager.UseEnergy(feedEnergyCost))
            {
                if (NotificationManager.Instance != null)
                    NotificationManager.Instance.ShowNotification("Not enough energy to feed.", IconType.Cross);
                return false;
            }
        }

        int capacity = feed.feedType switch
        {
            FeedType.Basic => 10,
            FeedType.Standard => 20,
            FeedType.Gold => int.MaxValue,
            _ => 0
        };

        if (capacity <= 0) return false;

        int fed = 0;

        for (int i = 0; i < fishList.Count && fed < capacity; i++)
        {
            if (fishList[i].lastFedDay < currentDay)
            {
                fishList[i].lastFedDay = currentDay;
                fed++;
            }
        }

        if (fed <= 0) return false;

        InventoryController inventory = Object.FindFirstObjectByType<InventoryController>();
        if (inventory != null && sourceSlot != null)
        {
            inventory.ConsumeItemInSlot(sourceSlot, 1);
        }

        if (NotificationManager.Instance != null)
        {
            // Note: If you have an IconType.Check or similar success icon, use that instead of Cross here!
            NotificationManager.Instance.ShowNotification($"Successfully fed {fed} fish!", IconType.Cross); 
        }

        FindFirstObjectByType<PondUIController>()?.Refresh();
        return true;
    }

    public int ProcessDailyStarvation()
    {
        if (timeManager == null)
            timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();

        int currentDay = timeManager != null ? timeManager.currentDay : 1;

        int died = 0;
        for (int i = fishList.Count - 1; i >= 0; i--)
        {
            if (fishList[i].lastFedDay < currentDay)
            {
                fishList.RemoveAt(i);
                died++;
            }
        }

        if (died > 0)
            FindFirstObjectByType<PondUIController>()?.Refresh();

        return died;
    }

    public bool TryPlantFish(Item item, Slot sourceSlot)
    {
        if (item != null && item.category == ItemCategory.Binhi && item.fishDataAsset != null && item.fishDataAsset.itemPrefab != null)
        {
            int countInStack = item.stackSize;
            int roeUsed = 0;
            int totalFishToSpawn = 0;

            for (int i = 0; i < countInStack; i++)
            {
                int spawnAmount = Random.Range(5, 11);
                if (fishList.Count + totalFishToSpawn + spawnAmount <= MaxCapacity)
                {
                    totalFishToSpawn += spawnAmount;
                    roeUsed++;
                }
                else break;
            }

            if (roeUsed > 0)
            {
                if (timeManager == null)
                    timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();

                int currentDay = timeManager != null ? timeManager.currentDay : 1;
                int harvestDay = currentDay + item.fishDataAsset.daysToMature;
                int fishID = item.fishDataAsset.itemPrefab.GetComponent<Item>().Id;

                for (int i = 0; i < totalFishToSpawn; i++)
                {
                    fishList.Add(new PlantedFish
                    {
                        fishID = fishID,
                        harvestDay = harvestDay,
                        lastFedDay = currentDay
                    });
                }

                InventoryController inventory = Object.FindFirstObjectByType<InventoryController>();
                if (inventory != null && sourceSlot != null)
                {
                    inventory.ConsumeItemInSlot(sourceSlot, roeUsed);
                }

                FindFirstObjectByType<PondUIController>()?.Refresh();
                return roeUsed == countInStack;
            }
            else
            {
                if (NotificationManager.Instance != null)
                    NotificationManager.Instance.ShowNotification("Pond is completely full!", IconType.Cross);
                return false;
            }
        }
        return false;
    }

    public int CatchMatureFish()
    {
        if (timeManager == null) return -1;

        List<PlantedFish> matureFish = new List<PlantedFish>();
        foreach (var fish in fishList)
        {
            if (timeManager.currentDay >= fish.harvestDay)
                matureFish.Add(fish);
        }

        if (matureFish.Count > 0)
        {
            int randomIndex = Random.Range(0, matureFish.Count);
            PlantedFish caught = matureFish[randomIndex];
            fishList.Remove(caught);

            FindFirstObjectByType<PondUIController>()?.Refresh();
            return caught.fishID;
        }

        return -1;
    }

    public int GetStarvingFishCount()
    {
        if (timeManager == null)
            timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();

        int currentDay = timeManager != null ? timeManager.currentDay : 1;

        int count = 0;
        for (int i = 0; i < fishList.Count; i++)
        {
            if (fishList[i].lastFedDay < currentDay)
                count++;
        }

        return count;
    }

    public List<int> GetMatureFishIndices()
    {
        if (timeManager == null)
            timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();

        List<int> indices = new List<int>();
        if (timeManager == null) return indices;

        for (int i = 0; i < fishList.Count; i++)
        {
            if (timeManager.currentDay >= fishList[i].harvestDay)
                indices.Add(i);
        }

        return indices;
    }

    public List<PlantedFish> RemoveMatureFish(int maxCount = 0)
    {
        List<PlantedFish> removed = new List<PlantedFish>();

        List<int> matureIndices = GetMatureFishIndices();
        if (matureIndices.Count == 0) return removed;

        if (maxCount <= 0) return removed;

        int toRemove = Mathf.Min(maxCount, matureIndices.Count);

        for (int i = toRemove - 1; i >= 0; i--)
        {
            int idx = matureIndices[i];
            removed.Add(fishList[idx]);
            fishList.RemoveAt(idx);
        }

        FindFirstObjectByType<PondUIController>()?.Refresh();
        return removed;
    }

    public List<PlantedFish> RemoveAllMatureFish()
    {
        List<int> matureIndices = GetMatureFishIndices();
        List<PlantedFish> removed = new List<PlantedFish>();

        for (int i = matureIndices.Count - 1; i >= 0; i--)
        {
            int idx = matureIndices[i];
            removed.Add(fishList[idx]);
            fishList.RemoveAt(idx);
        }

        FindFirstObjectByType<PondUIController>()?.Refresh();
        return removed;
    }

    public void AddFishBack(List<PlantedFish> fishes)
    {
        if (fishes == null || fishes.Count == 0) return;
        fishList.AddRange(fishes);

        FindFirstObjectByType<PondUIController>()?.Refresh();
    }
}