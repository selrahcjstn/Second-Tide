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

    public bool TryPlantFish(Item item)
    {
        if (item != null && item.category == ItemCategory.Binhi && item.fishDataAsset != null && item.fishDataAsset.itemPrefab != null)
        {
            int spawnAmount = Random.Range(5, 11);

            if (fishList.Count + spawnAmount <= MaxCapacity)
            {
                if (timeManager == null) timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();

                int currentDay = timeManager != null ? timeManager.currentDay : 1;
                int specificHarvestDay = currentDay + item.fishDataAsset.daysToMature;

                int realFishID = item.fishDataAsset.itemPrefab.GetComponent<Item>().Id;

                for (int i = 0; i < spawnAmount; i++)
                {
                    fishList.Add(new PlantedFish { fishID = realFishID, harvestDay = specificHarvestDay });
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