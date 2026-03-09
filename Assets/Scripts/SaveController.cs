using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Cinemachine;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private CinemachineConfiner2D confiner;

    private string saveLocation;
    private InventoryController inventoryController;
    private TimeAndEconomyManager timeManager;

    IEnumerator Start()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "savefile.json");
        inventoryController = Object.FindFirstObjectByType<InventoryController>();
        timeManager = Object.FindFirstObjectByType<TimeAndEconomyManager>();

        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }

        if (confiner == null)
        {
            confiner = Object.FindFirstObjectByType<CinemachineConfiner2D>();
        }

        yield return new WaitForSeconds(0.1f);

        LoadGame();
    }

    public void SaveGame()
    {
        if (playerTransform == null || confiner == null)
        {
            Debug.LogWarning("Cannot save: Player or Confiner reference is missing.");
            return;
        }

        string boundaryName = confiner.BoundingShape2D != null ? confiner.BoundingShape2D.gameObject.name : "";

        // 1. GATHER ALL PONDS AND THEIR DATA
        Pond[] allPonds = Object.FindObjectsByType<Pond>(FindObjectsSortMode.None);
        List<PondSaveData> pondList = new List<PondSaveData>();

        foreach (Pond pond in allPonds)
        {
            pondList.Add(new PondSaveData()
            {
                pondName = pond.gameObject.name,
                // CHANGED: We now save the list of PlantedFish objects!
                fishList = new List<PlantedFish>(pond.fishList),
                pondLevel = pond.pondLevel
            });
        }

        // 2. CREATE THE SAVE FILE DATA
        SaveData data = new SaveData()
        {
            playerPosition = playerTransform.position,
            mapBoundary = boundaryName,
            inventorySaveData = inventoryController != null ? inventoryController.GetInventoryItems() : new List<InventorySaveData>(),
            currentDay = timeManager != null ? timeManager.currentDay : 1,
            timeOfDay = timeManager != null ? timeManager.timeOfDay : 6f,
            currentGold = timeManager != null ? timeManager.currentGold : 0,
            pondsData = pondList // Save the ponds!
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(data));
        Debug.Log("Game Saved Successfully!");
    }

    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

            if (playerTransform != null && saveData.playerPosition != Vector3.zero)
            {
                playerTransform.position = saveData.playerPosition;
            }

            if (!string.IsNullOrEmpty(saveData.mapBoundary))
            {
                GameObject boundaryObj = GameObject.Find(saveData.mapBoundary);
                if (boundaryObj != null && confiner != null)
                {
                    confiner.BoundingShape2D = boundaryObj.GetComponent<PolygonCollider2D>();
                }
            }

            if (inventoryController != null && saveData.inventorySaveData != null)
            {
                inventoryController.SetInventoryItems(saveData.inventorySaveData);
            }

            if (timeManager != null)
            {
                timeManager.currentDay = saveData.currentDay <= 0 ? 1 : saveData.currentDay;
                timeManager.timeOfDay = saveData.timeOfDay;
                timeManager.currentGold = saveData.currentGold;
            }

            // LOAD THE POND DATA
            if (saveData.pondsData != null)
            {
                Pond[] allPonds = Object.FindObjectsByType<Pond>(FindObjectsSortMode.None);
                foreach (Pond pond in allPonds)
                {
                    // Find the saved data for this specific pond by its GameObject name
                    PondSaveData savedPond = saveData.pondsData.Find(p => p.pondName == pond.gameObject.name);

                    if (savedPond != null)
                    {
                        // CHANGED: Load the list of PlantedFish objects!
                        pond.fishList = new List<PlantedFish>(savedPond.fishList);
                        pond.pondLevel = savedPond.pondLevel;
                    }
                }
            }
        }
        else
        {
            SaveGame();
        }
    }
}

