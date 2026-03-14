using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlantedFish
{
    public int fishID;
    public int harvestDay;
}

public class Pond : MonoBehaviour
{
    public string pondName = "MainPond";
    public List<PlantedFish> fishList = new List<PlantedFish>();
    public int pondLevel = 1;

    public int MaxCapacity => pondLevel == 1 ? 50 : (pondLevel == 2 ? 100 : 200);
    public int currentFishCount => fishList.Count;

    private TimeAndEconomyManager timeManager;

    void Start()
    {
        timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();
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
                else
                {
                    break;
                }
            }

            if (roeUsed > 0)
            {
                if (timeManager == null) timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();

                int currentDay = timeManager != null ? timeManager.currentDay : 1;
                int specificHarvestDay = currentDay + item.fishDataAsset.daysToMature;
                int realFishID = item.fishDataAsset.itemPrefab.GetComponent<Item>().Id;

                for (int i = 0; i < totalFishToSpawn; i++)
                {
                    fishList.Add(new PlantedFish { fishID = realFishID, harvestDay = specificHarvestDay });
                }

                InventoryController inventory = Object.FindFirstObjectByType<InventoryController>();
                if (inventory != null && sourceSlot != null)
                {
                    inventory.ConsumeItemInSlot(sourceSlot, roeUsed);
                }

                Debug.Log($"Planted {roeUsed} Roe! {totalFishToSpawn} fish added.");
                return roeUsed == countInStack;
            }
            else
            {
                Debug.LogWarning("Pond is completely full! Cannot plant any more.");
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
            if (timeManager.currentDay >= fish.harvestDay) matureFish.Add(fish);
        }

        if (matureFish.Count > 0)
        {
            int randomIndex = Random.Range(0, matureFish.Count);
            PlantedFish caughtFish = matureFish[randomIndex];
            fishList.Remove(caughtFish);
            return caughtFish.fishID;
        }

        return -1;
    }

    public PondSaveData GetSaveData()
    {
        PondSaveData data = new PondSaveData();
        data.pondName = this.pondName;
        data.pondLevel = this.pondLevel;
        data.fishList = new List<PlantedFish>(this.fishList);
        return data;
    }

    public void LoadFromSaveData(PondSaveData data)
    {
        this.pondName = data.pondName;
        this.pondLevel = data.pondLevel;
        this.fishList = new List<PlantedFish>(data.fishList);
    }

    // Returns a list of indices in fishList that are mature (based on current day).
    public List<int> GetMatureFishIndices()
    {
        if (timeManager == null) timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();
        if (timeManager == null) return new List<int>();

        List<int> indices = new List<int>();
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

        if (timeManager == null) timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();
        if (timeManager == null) return removed;

        List<int> matureIndices = GetMatureFishIndices();
        if (matureIndices.Count == 0) return removed;

        int toRemove = (maxCount <= 0) ? matureIndices.Count : Mathf.Min(maxCount, matureIndices.Count);

        for (int k = toRemove - 1; k >= 0; k--)
        {
            int idx = matureIndices[k];
            removed.Add(fishList[idx]);
            fishList.RemoveAt(idx);
        }

        return removed;
    }

    public void AddFishBack(List<PlantedFish> fishes)
    {
        if (fishes == null || fishes.Count == 0) return;
        fishList.AddRange(fishes);
    }

}