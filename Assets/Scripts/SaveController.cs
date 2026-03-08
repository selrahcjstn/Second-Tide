using System.IO;
using Unity.Cinemachine;
using UnityEngine;

public class GameController : MonoBehaviour
{
    // Caching these references in the Inspector is much better for performance
    [SerializeField] private Transform playerTransform;
    [SerializeField] private CinemachineConfiner2D confiner;

    private string saveLocation;
    private InventoryController inventoryController;

    void Start()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "savefile.json");
        inventoryController = Object.FindFirstObjectByType<InventoryController>();

        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }

        if (confiner == null)
        {
            confiner = Object.FindFirstObjectByType<CinemachineConfiner2D>();
        }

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

        SaveData data = new SaveData()
        {
            playerPosition = playerTransform.position,
            mapBoundary = boundaryName,
            inventorySaveData = inventoryController.GetInventoryItems()
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(data));
        Debug.Log("Game Saved!");
    }

    public void LoadGame()
    {
        if(File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));
            GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;
            Object.FindFirstObjectByType<CinemachineConfiner2D>().BoundingShape2D = GameObject.Find(saveData.mapBoundary).GetComponent<PolygonCollider2D>();

            inventoryController.SetInventoryItems(saveData.inventorySaveData);
        }
        else
        {
            SaveGame();
        }
    }
}
