using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FishingManager : MonoBehaviour
{
    [Header("Core References")]
    public TimeAndEconomyManager economyManager; 
    public LocationData currentLocation;
    public InventoryController inventoryController;
    public Animator animator;

    [Header("Settings")]
    public int energyCostPerFish = 5; 
    public float movementThreshold = 0.2f;
    public bool forceCommonOnly = true;

    [Header("Locations")]
    public LocationData oceanLocation;
    public LocationData pondLocation;
    private Pond currentPond;

    [Header("Visuals")]
    public GameObject biteIndicator;

    public enum FishingState { Idle, Waiting, Reacting }
    public FishingState currentState = FishingState.Idle;

    public FishingRodData equippedRod;

    private Coroutine fishingCoroutine;
    private Vector3 startingPosition;
    private bool hasClickedToCatch = false;

    void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (biteIndicator != null) biteIndicator.SetActive(false);
    }

    void Update()
    {
        if (currentState == FishingState.Reacting && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            hasClickedToCatch = true;
    }

    public void TryStartFishing()
    {
        // ENERGY CHECK: Prevent fishing if exhausted
        if (economyManager != null && economyManager.currentEnergy < energyCostPerFish)
        {
            CancelFishing("Too tired to fish!", IconType.Alert);
            return;
        }

        if (currentLocation == null)
        {
            CancelFishing("No Location assigned!", IconType.Cross);
            return;
        }
        if (currentState != FishingState.Idle) return;

        startingPosition = transform.position;
        currentState = FishingState.Waiting;

        if (animator != null)
        {
            animator.ResetTrigger("Caught");
            animator.ResetTrigger("Cancel");
            animator.SetBool("IsFishing", true);
        }

        if (fishingCoroutine != null) StopCoroutine(fishingCoroutine);
        fishingCoroutine = StartCoroutine(SimulateFishing());
    }

    IEnumerator SimulateFishing()
    {
        float waitTime = Random.Range(3f, 7f);
        float elapsed = 0f;

        while (elapsed < waitTime)
        {
            if (Vector3.Distance(transform.position, startingPosition) > movementThreshold)
            {
                CancelFishing("You moved! Fishing canceled.", IconType.Alert);
                yield break;
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        currentState = FishingState.Reacting;
        hasClickedToCatch = false;
        if (biteIndicator != null) biteIndicator.SetActive(true);

        float timer = 0f;
        while (timer < 3f)
        {
            if (hasClickedToCatch)
            {
                CompleteFishing();
                fishingCoroutine = null;
                yield break;
            }
            timer += Time.deltaTime;
            yield return null;
        }

        CancelFishing("Too slow! The fish got away...", IconType.Alert);
    }

    void CompleteFishing()
    {
        if (biteIndicator != null) biteIndicator.SetActive(false);
        FishData species = null;

        // ENERGY DEDUCTION: Only happens on a successful reaction
        if (economyManager != null)
        {
            economyManager.UseEnergy(energyCostPerFish);
        }

        if (currentPond != null)
        {
            int caughtID = currentPond.CatchMatureFish();
            if (caughtID == -1)
            {
                CancelFishing("No mature fish in this pond yet.", IconType.Alert);
                return;
            }

            species = FindFishDataById(caughtID);
            if (species == null || species.itemPrefab == null)
            {
                CancelFishing("Fish data missing for this pond fish.", IconType.Cross);
                return;
            }
        }
        else
        {
            FishData.Rarity finalRarity = forceCommonOnly ? FishData.Rarity.Common : RollRarity();
            List<FishData> possibleFish = finalRarity == FishData.Rarity.Common ? currentLocation.commonFish : GetListByRarity(finalRarity);
            species = GetRandomFromList(possibleFish);
        }

        if (species == null || species.itemPrefab == null)
        {
            CancelFishing("Nothing bit...", IconType.Alert);
            return;
        }

        FishData.FishType quality = RollQuality();
        float price = species.basePrice * (float)quality * (float)species.rarity;
        Sprite look = GetSpriteByQuality(species, quality);

        int realFishID = species.itemPrefab.GetComponent<Item>().Id;

        if (inventoryController != null)
        {
            bool added = inventoryController.AddCaughtFish(realFishID, look, price, (int)quality);
            if (!added)
            {
                if (NotificationManager.Instance != null)
                    NotificationManager.Instance.ShowNotification("Inventory full! Fish dropped.", IconType.Cross);
            }
            else
            {
                if (NotificationManager.Instance != null)
                    NotificationManager.Instance.ShowNotification($"Caught a {quality} {species.fishName}!", IconType.Check);
            }
        }

        if (animator != null) animator.SetTrigger("Caught");
        StartCoroutine(ResetAfterCatching());
    }

    // 🔥 THIS IS THE ONLY METHOD THAT WAS CHANGED
    FishData FindFishDataById(int id)
    {
        // Search BOTH locations so it never misses a fish!
        LocationData[] locationsToSearch = { pondLocation, oceanLocation };

        foreach (LocationData loc in locationsToSearch)
        {
            if (loc == null) continue;

            List<List<FishData>> lists = new List<List<FishData>> { 
                loc.commonFish, loc.rareFish, 
                loc.epicFish, loc.legendaryFish 
            };

            foreach (var list in lists)
            {
                if (list == null) continue;
                foreach (var f in list)
                {
                    if (f.itemPrefab != null && f.itemPrefab.GetComponent<Item>().Id == id) 
                    {
                        return f; // Found it!
                    }
                }
            }
        }
        return null; // Still not found
    }

    IEnumerator ResetAfterCatching()
    {
        yield return new WaitForSeconds(1.0f);
        currentState = FishingState.Idle;
        if (animator != null) animator.SetBool("IsFishing", false);
    }

    FishData.Rarity RollRarity()
    {
        if (equippedRod != null && equippedRod.isLunarRod)
        {
            int lunarRoll = Random.Range(0, 100);
            if (lunarRoll < 10) return FishData.Rarity.Rare;
            if (lunarRoll < 40) return FishData.Rarity.Epic;
            return FishData.Rarity.Legendary;
        }

        int roll = Random.Range(0, 100);
        int rareChance = currentLocation.rareChance + (equippedRod != null ? equippedRod.rareBonus : 0);
        int epicChance = currentLocation.epicChance + (equippedRod != null ? equippedRod.epicBonus : 0);
        int legendaryChance = currentLocation.legendaryChance + (equippedRod != null ? equippedRod.legendaryBonus : 0);
        int commonChance = 100 - (rareChance + epicChance + legendaryChance);

        if (roll < commonChance) return FishData.Rarity.Common;
        roll -= commonChance;
        if (roll < rareChance) return FishData.Rarity.Rare;
        roll -= commonChance;
        if (roll < epicChance) return FishData.Rarity.Epic;
        return FishData.Rarity.Legendary;
    }

    FishData.FishType RollQuality()
    {
        int roll = Random.Range(0, 100);
        int goldenChance = currentLocation.goldenChance + (equippedRod != null ? equippedRod.goldenBonus : 0);
        int mysticChance = currentLocation.mysticChance + (equippedRod != null ? equippedRod.mysticBonus : 0);
        int divineChance = currentLocation.divineChance + (equippedRod != null ? equippedRod.divineBonus : 0);
        int normalChance = 100 - (goldenChance + mysticChance + divineChance);

        if (roll < normalChance) return FishData.FishType.Normal;
        roll -= normalChance;
        if (roll < goldenChance) return FishData.FishType.Golden;
        roll -= goldenChance;
        if (roll < mysticChance) return FishData.FishType.Mystic;
        return FishData.FishType.Divine;
    }

    List<FishData> GetListByRarity(FishData.Rarity r)
    {
        switch (r)
        {
            case FishData.Rarity.Rare: return currentLocation.rareFish;
            case FishData.Rarity.Epic: return currentLocation.epicFish;
            case FishData.Rarity.Legendary: return currentLocation.legendaryFish;
            default: return currentLocation.commonFish;
        }
    }

    Sprite GetSpriteByQuality(FishData fish, FishData.FishType q)
    {
        switch (q)
        {
            case FishData.FishType.Golden: return fish.goldenSprite;
            case FishData.FishType.Mystic: return fish.mysticSprite;
            case FishData.FishType.Divine: return fish.divineSprite;
            default: return fish.normalSprite;
        }
    }

    FishData GetRandomFromList(List<FishData> list) => (list != null && list.Count > 0) ? list[Random.Range(0, list.Count)] : null;

    public void CancelFishing(string msg, IconType iconType)
    {
        if (fishingCoroutine != null) { StopCoroutine(fishingCoroutine); fishingCoroutine = null; }
        if (biteIndicator != null) biteIndicator.SetActive(false);
        currentState = FishingState.Idle;

        if (animator != null)
        {
            animator.SetBool("IsFishing", false);
            animator.SetTrigger("Cancel");
        }

        if (NotificationManager.Instance != null)
            NotificationManager.Instance.ShowNotification(msg, iconType);
    }

    public void SetDynamicLocation(Pond clickedPond)
    {
        if (clickedPond != null)
        {
            currentLocation = pondLocation;
            forceCommonOnly = false;
            currentPond = clickedPond;
        }
        else
        {
            currentLocation = oceanLocation;
            forceCommonOnly = true;
            currentPond = null;
        }
    }

    public void HatchAllFromPond(Pond pond)
    {
        if (pond == null)
        {
            if (NotificationManager.Instance != null)
                NotificationManager.Instance.ShowNotification("No pond selected.", IconType.Cross);
            return;
        }

        if (inventoryController == null)
        {
            if (NotificationManager.Instance != null)
                NotificationManager.Instance.ShowNotification("Inventory missing.", IconType.Cross);
            return;
        }

        List<PlantedFish> removedMature = pond.RemoveMatureFish(maxCount: 0);

        if (removedMature.Count == 0)
        {
            if (NotificationManager.Instance != null)
                NotificationManager.Instance.ShowNotification("No fish ready to harvest yet.", IconType.Cross);
            return;
        }

        FishData.FishType forcedQuality = FishData.FishType.Normal;
        int addedCount = 0;
        List<PlantedFish> leftovers = new List<PlantedFish>();

        foreach (PlantedFish planted in removedMature)
        {
            if (inventoryController.IsInventoryFull())
            {
                leftovers.Add(planted);
                continue;
            }

            // This now uses the newly upgraded FindFishDataById!
            FishData species = FindFishDataById(planted.fishID);
            if (species == null || species.itemPrefab == null)
            {
                leftovers.Add(planted);
                continue;
            }

            Sprite look = species.normalSprite;
            float price = species.basePrice * (float)forcedQuality * (float)species.rarity;
            int realFishID = species.itemPrefab.GetComponent<Item>().Id;

            bool added = inventoryController.AddCaughtFish(realFishID, look, price, (int)forcedQuality);
            if (!added)
            {
                leftovers.Add(planted);
                continue;
            }
            addedCount++;
        }

        if (leftovers.Count > 0)
            pond.AddFishBack(leftovers);

        if (NotificationManager.Instance != null)
        {
            if (addedCount > 0 && leftovers.Count > 0)
                NotificationManager.Instance.ShowNotification($"Hatched {addedCount} fish. Inventory full — some remain.", IconType.Alert);
            else if (addedCount > 0)
                NotificationManager.Instance.ShowNotification($"Hatched {addedCount} fish!", IconType.Check);
            else
                NotificationManager.Instance.ShowNotification("Inventory full — no fish hatched.", IconType.Cross);
        }
    }
}