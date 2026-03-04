using System.Collections.Generic;
using UnityEngine;

public class PondManager : MonoBehaviour
{
    public List<PlacedFish> fishInPond = new();

  
    public void ProcessNextDay()
    {
        foreach (PlacedFish fish in fishInPond)
        {
            fish.GrowValue();
            Debug.Log($"{fish.fish.fishName} grew! Current Value: {fish.currentPrice}");
        }
    }

    public void AddFishToPond(FishData data, float initialPrice)
    {

    }
}