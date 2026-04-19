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

        Pond[] allPonds = Object.FindObjectsByType<Pond>(FindObjectsSortMode.None);
        List<PondSaveData> pondList = new List<PondSaveData>();

        foreach (Pond pond in allPonds)
        {
            pondList.Add(new PondSaveData()
            {
                pondName = pond.gameObject.name,
                fishList = new List<PlantedFish>(pond.fishList),
                pondLevel = pond.pondLevel
            });
        }

        SaveData data = new SaveData()
        {
            playerPosition = playerTransform.position,
            mapBoundary = boundaryName,
            inventorySaveData = inventoryController != null ? inventoryController.GetInventoryItems() : new List<InventorySaveData>(),
            currentDay = timeManager != null ? timeManager.currentDay : 1,
            timeOfDay = timeManager != null ? timeManager.timeOfDay : 6f,
            currentGold = timeManager != null ? timeManager.currentGold : 0,
            pondsData = pondList
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(data, true)); // true = pretty print for debugging
        Debug.Log("Game Saved Successfully to: " + saveLocation);
    }

    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            string json = File.ReadAllText(saveLocation);
            SaveData saveData = JsonUtility.FromJson<SaveData>(json);

            Debug.Log("Loading game from: " + saveLocation);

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

                PlayerCoins coinUI = Object.FindFirstObjectByType<PlayerCoins>();
                if (coinUI != null)
                {
                    coinUI.UpdateCoinDisplay();
                }
            }

            if (saveData.pondsData != null && saveData.pondsData.Count > 0)
            {
                Pond[] allPonds = Object.FindObjectsByType<Pond>(FindObjectsSortMode.None);
                foreach (Pond pond in allPonds)
                {
                    PondSaveData savedPond = saveData.pondsData.Find(p => p.pondName == pond.gameObject.name);

                    if (savedPond != null)
                    {
                        pond.pondLevel = savedPond.pondLevel;
                        pond.fishList = new List<PlantedFish>(savedPond.fishList);
                    }
                }
            }
        }
        else
        {
            Debug.Log("No save file found. Starting fresh game.");
        }
    }

    public void DeleteSaveFile()
    {
        if (File.Exists(saveLocation))
        {
            File.Delete(saveLocation);
            Debug.Log("Save file deleted!");
        }
    }
}