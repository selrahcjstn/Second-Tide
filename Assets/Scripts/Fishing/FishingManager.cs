using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FishingManager : MonoBehaviour
{
    public LocationData currentLocation;
    public InventoryManager playerInventory;
    public Animator animator;
    public float movementThreshold = 0.2f;
    public bool forceCommonOnly = true;

    [Header("Visuals")]
    public GameObject biteIndicator;

    public enum FishingState { Idle, Waiting, Reacting }
    public FishingState currentState = FishingState.Idle;

    Coroutine fishingCoroutine;
    Vector3 startingPosition;

    // Tracks the mouse click perfectly every frame
    private bool hasClickedToCatch = false;

    void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (biteIndicator != null)
            biteIndicator.SetActive(false);
    }

    // Guarantees we never miss a fast mouse click!
    void Update()
    {
        if (currentState == FishingState.Reacting)
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                hasClickedToCatch = true;
            }
        }
    }

    public void TryStartFishing()
    {
        if (currentLocation == null)
        {
            Debug.LogError("No LocationData assigned!");
            return;
        }

        if (currentState != FishingState.Idle)
            return;

        Debug.Log($"[{Time.time:F2}] Starting to fish at {currentLocation.locationName}...");

        startingPosition = transform.position;
        currentState = FishingState.Waiting;

        if (animator != null)
        {
            animator.ResetTrigger("Caught");
            animator.ResetTrigger("Cancel");
            animator.SetBool("IsFishing", true);
        }

        if (fishingCoroutine != null)
            StopCoroutine(fishingCoroutine);

        fishingCoroutine = StartCoroutine(SimulateFishing());
    }

    IEnumerator SimulateFishing()
    {
        float waitTime = Random.Range(3f, 7f);
        float elapsed = 0f;

        Debug.Log($"[{Time.time:F2}] Waiting for a bite... (Wait time: {waitTime:F2}s)");

        while (elapsed < waitTime)
        {
            if (Vector3.Distance(transform.position, startingPosition) > movementThreshold)
            {
                CancelFishing("You moved! Fishing canceled.");
                yield break;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        currentState = FishingState.Reacting;
        hasClickedToCatch = false; // Reset click tracker

        Debug.Log($"[{Time.time:F2}] A fish is biting! Click now!");

        if (biteIndicator != null)
            biteIndicator.SetActive(true);

        float timer = 0f;
        while (timer < 3f)
        {
            if (hasClickedToCatch)
            {
                Debug.Log($"[{Time.time:F2}] Player reacted in {timer:F2} seconds! Catching fish...");
                CompleteFishing();
                fishingCoroutine = null;
                yield break;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        CancelFishing("Too slow! The fish got away...");
    }

    void CompleteFishing()
    {
        if (biteIndicator != null)
            biteIndicator.SetActive(false);

        FishData.Rarity finalRarity = forceCommonOnly ? FishData.Rarity.Common : RollRarity();

        List<FishData> possibleFish = finalRarity == FishData.Rarity.Common
            ? currentLocation.commonFish
            : GetListByRarity(finalRarity);

        FishData species = GetRandomFromList(possibleFish);
        if (species == null)
        {
            Debug.LogError($"Could not find any fish of rarity {finalRarity} in {currentLocation.locationName}!");
            EndFishingAnim();
            currentState = FishingState.Idle;
            return;
        }

        FishData.FishType quality = RollQuality();
        float price = species.basePrice * (float)quality * (float)finalRarity;
        Sprite look = GetSpriteByQuality(species, quality);

        Debug.Log($"[{Time.time:F2}] SUCCESS: Caught a {quality} {finalRarity} {species.fishName}! Base Price: {species.basePrice} | Multiplier: {(float)quality * (float)finalRarity} | Final Value: {price}");

        try
        {
            if (playerInventory != null)
                playerInventory.AddFishToInventory(species, quality, price, look);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Inventory Error: {e.Message}");
        }

        if (animator != null)
            animator.SetTrigger("Caught");

        StartCoroutine(ResetAfterCatching());
    }

    IEnumerator ResetAfterCatching()
    {
        yield return new WaitForSeconds(1.0f);

        Debug.Log($"[{Time.time:F2}] Fishing cycle complete. Returning to Idle.");
        currentState = FishingState.Idle;
        EndFishingAnim();
    }

    void EndFishingAnim()
    {
        if (animator != null)
            animator.SetBool("IsFishing", false);
    }

    FishData.Rarity RollRarity()
    {
        int roll = Random.Range(0, 100);

        if (roll < currentLocation.commonChance) return FishData.Rarity.Common;
        roll -= currentLocation.commonChance;

        if (roll < currentLocation.rareChance) return FishData.Rarity.Rare;
        roll -= currentLocation.rareChance;

        if (roll < currentLocation.epicChance) return FishData.Rarity.Epic;

        return FishData.Rarity.Legendary;
    }

    FishData.FishType RollQuality()
    {
        int roll = Random.Range(0, 100);

        if (roll < currentLocation.normalChance) return FishData.FishType.Normal;
        roll -= currentLocation.normalChance;

        if (roll < currentLocation.goldenChance) return FishData.FishType.Golden;
        roll -= currentLocation.goldenChance;

        if (roll < currentLocation.mysticChance) return FishData.FishType.Mystic;
        roll -= currentLocation.mysticChance;

        if (roll < currentLocation.divineChance) return FishData.FishType.Divine;

        return FishData.FishType.Normal;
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

    FishData GetRandomFromList(List<FishData> list)
        => (list != null && list.Count > 0) ? list[Random.Range(0, list.Count)] : null;

    public void CancelFishing(string msg)
    {
        if (fishingCoroutine != null)
        {
            StopCoroutine(fishingCoroutine);
            fishingCoroutine = null;
        }

        if (biteIndicator != null)
            biteIndicator.SetActive(false);

        currentState = FishingState.Idle;
        Debug.Log($"[{Time.time:F2}] Canceled: {msg}");

        if (animator != null)
        {
            animator.SetBool("IsFishing", false);
            animator.SetTrigger("Cancel");
        }
    }
}