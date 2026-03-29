using UnityEngine;
using TMPro;
using System.Collections.Generic; // 🔥 Added so we can use Lists!

public class PondUIController : MonoBehaviour
{
    [Header("Target selection")]
    public Pond targetPond;
    public string targetPondName = "MainPond";
    public FishingManager fishingManager; 

    [Header("UI")]
    public TextMeshProUGUI pondLevelText;
    public TextMeshProUGUI totalFishText; 
    public TextMeshProUGUI growingText;
    public TextMeshProUGUI starvingText; 

    [Header("Rarity UI")] 
    public TextMeshProUGUI commonText;
    public TextMeshProUGUI rareText;
    public TextMeshProUGUI epicText;
    public TextMeshProUGUI legendaryText;

    private void OnEnable()
    {
        ResolveTargetPond();

        // Auto-find FishingManager if it's missing
        if (fishingManager == null)
            fishingManager = Object.FindFirstObjectByType<FishingManager>();

        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (targetPond == null) return;

        int total = targetPond.fishList != null ? targetPond.fishList.Count : 0;
        int mature = targetPond.GetMatureFishCount();
        
        // Temporarily using 0 for starving since it was removed in your clean revert
        int starving = 0; 
        int growing = total - mature - starving; 

        if (pondLevelText) pondLevelText.text = $"Pond Level: {targetPond.pondLevel}";
        if (totalFishText) totalFishText.text = $"Total Fish: {mature}x";
        if (growingText) growingText.text = $"Growing: {growing}x";
        if (starvingText) starvingText.text = $"Starving: {starving}x"; 

        // ==========================================
        // 🔥 MATURE FISH RARITY COUNTER
        // ==========================================
        int common = 0, rare = 0, epic = 0, legendary = 0;

        if (fishingManager != null && targetPond.fishList != null)
        {
            // Get ONLY the fish that are mature
            List<int> matureIndices = targetPond.GetMatureFishIndices();

            foreach (int index in matureIndices)
            {
                PlantedFish matureFish = targetPond.fishList[index];
                FishData data = fishingManager.FindFishDataById(matureFish.fishID);
                
                if (data != null)
                {
                    switch (data.rarity)
                    {
                        case FishData.Rarity.Common: common++; break;
                        case FishData.Rarity.Rare: rare++; break;
                        case FishData.Rarity.Epic: epic++; break;
                        case FishData.Rarity.Legendary: legendary++; break;
                    }
                }
                else
                {
                    // If a fish isn't counting, this will tell you why in the console!
                    Debug.LogWarning($"[PondUI] Could not find FishData for ID: {matureFish.fishID}. Make sure this fish is added to a LocationData list (like commonFish) in the inspector!");
                }
            }
        }
        else if (fishingManager == null)
        {
            Debug.LogWarning("[PondUI] FishingManager is missing! Drag it into the PondUIController inspector to count rarities.");
        }

        if (commonText) commonText.text = $"Common Fish: {common}x";
        if (rareText) rareText.text = $"Rare Fish: {rare}x";
        if (epicText) epicText.text = $"Epic Fish: {epic}x";
        if (legendaryText) legendaryText.text = $"Legendary Fish: {legendary}x";
    }

    private void ResolveTargetPond()
    {
        if (targetPond != null) return;

        Pond[] ponds = Object.FindObjectsByType<Pond>(FindObjectsSortMode.None);
        if (ponds == null || ponds.Length == 0) return;

        foreach (var p in ponds)
        {
            if (p != null && p.pondName == targetPondName)
            {
                targetPond = p;
                return;
            }
        }

        targetPond = ponds[0];
    }
}