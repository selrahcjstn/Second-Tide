using System.Collections.Generic;
using UnityEngine;

// NEW: This small class gives every single fish its own personal timer!
[System.Serializable]
public class PlantedFish
{
    public int fishID;
    public int harvestDay;
}

public class Pond : MonoBehaviour
{
    // CHANGED: We now store PlantedFish objects instead of just flat integers
    public List<PlantedFish> fishList = new List<PlantedFish>();
    public int pondLevel = 1;

    public int MaxCapacity => pondLevel == 1 ? 50 : (pondLevel == 2 ? 100 : 200);
    public int currentFishCount => fishList.Count;

    private TimeAndEconomyManager timeManager;

    void Start()
    {
        timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();
    }

    // NEW: A helper method to easily check exactly how many fish are mature TODAY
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

    public bool TryPlantFish(Item item)
    {
        if (item != null && item.category == ItemCategory.Binhi && item.fishDataAsset != null)
        {
            int spawnAmount = Random.Range(5, 11);

            if (fishList.Count + spawnAmount <= MaxCapacity)
            {
                if (timeManager == null) timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();

                int currentDay = timeManager != null ? timeManager.currentDay : 1;
                int specificHarvestDay = currentDay + item.fishDataAsset.daysToMature;

                // We add the fish, and stamp them with their specific harvest day!
                for (int i = 0; i < spawnAmount; i++)
                {
                    fishList.Add(new PlantedFish { fishID = item.fishDataAsset.itemId, harvestDay = specificHarvestDay });
                }

                Debug.Log($"Planted! {spawnAmount} {item.fishDataAsset.fishName}s added. They will mature on Day {specificHarvestDay}!");
                return true;
            }
            else
            {
                Debug.LogWarning("Pond is full!");
                return false;
            }
        }
        return false;
    }

    // NEW: The FishingManager will call this to pull a mature fish out of the pond!
    public int CatchMatureFish()
    {
        if (timeManager == null) return -1;

        // Find all fish that are ready to be caught
        List<PlantedFish> matureFish = new List<PlantedFish>();
        foreach (var fish in fishList)
        {
            if (timeManager.currentDay >= fish.harvestDay) matureFish.Add(fish);
        }

        if (matureFish.Count > 0)
        {
            // Pick a random mature fish from the pool
            int randomIndex = Random.Range(0, matureFish.Count);
            PlantedFish caughtFish = matureFish[randomIndex];

            // Remove it from the main pond list
            fishList.Remove(caughtFish);

            return caughtFish.fishID; // Hand the ID back to the fishing rod
        }

        return -1; // No mature fish found
    }
}