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
    public string pondName = "MainPond"; // IMPORTANT: Set this in the Inspector!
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
}