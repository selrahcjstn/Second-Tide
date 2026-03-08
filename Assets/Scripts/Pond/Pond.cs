using UnityEngine;

public class Pond : MonoBehaviour
{
    public int currentFishCount = 0;
    public int pondLevel = 1;

    public int MaxCapacity => pondLevel == 1 ? 50 : (pondLevel == 2 ? 100 : 200);

    public bool TryPlantFish(Item item)
    {
        if (item != null && item.category == ItemCategory.Binhi)
        {
            if (currentFishCount < MaxCapacity)
            {
                currentFishCount++;
                Debug.Log($"Binhi Planted! Total: {currentFishCount}/{MaxCapacity}");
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