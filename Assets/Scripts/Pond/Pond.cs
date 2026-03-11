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
            int totalFishToSpawn = 0;

            for (int i = 0; i < countInStack; i++)
            {
                totalFishToSpawn += Random.Range(1, 10);
            }

            if (fishList.Count + totalFishToSpawn <= MaxCapacity)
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
                    inventory.ConsumeItemInSlot(sourceSlot, countInStack);
                }

                Debug.Log($"Planted {countInStack} Roe! {totalFishToSpawn} fish added to pond.");
                return true;
            }
            else
            {
                Debug.LogWarning("Pond cannot fit this many fish!");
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
}