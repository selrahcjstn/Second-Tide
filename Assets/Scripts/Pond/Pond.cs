using System.Collections.Generic;
using UnityEngine;

public class Pond : MonoBehaviour
{
    // Now it remembers EXACTLY which species (IDs) were planted!
    public List<int> plantedFishIDs = new List<int>();
    public int pondLevel = 1;

    public int MaxCapacity => pondLevel == 1 ? 50 : (pondLevel == 2 ? 100 : 200);

    // This automatically counts the list, so we don't need a separate variable
    public int currentFishCount => plantedFishIDs.Count;

    public bool TryPlantFish(Item item)
    {
        if (item != null && item.category == ItemCategory.Binhi)
        {
            if (plantedFishIDs.Count < MaxCapacity)
            {
                plantedFishIDs.Add(item.Id);
                Debug.Log($"Binhi (ID {item.Id}) Planted! Total: {plantedFishIDs.Count}/{MaxCapacity}");
                return true;
            }
            else
            {
                Debug.LogWarning("Pond is full! Upgrade your pond capacity.");
                return false;
            }
        }

        Debug.Log("The pond only accepts Binhi!");
        return false;
    }
}