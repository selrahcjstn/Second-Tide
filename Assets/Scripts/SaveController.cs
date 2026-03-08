using System.Collections;
using System.IO;
using Unity.Cinemachine;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private CinemachineConfiner2D confiner;

    private string saveLocation;
    private InventoryController inventoryController;

    // CHANGED TO IEnumerator: This allows us to pause the code!
    IEnumerator Start()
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

        // THE MAGIC FIX: Wait a fraction of a second for the UI Canvas to finish 
        // building before we try to spawn items and change their graphics!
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
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

            if (playerTransform != null && saveData.playerPosition != Vector2.zero)
            {
                playerTransform.position = saveData.playerPosition;
            }

            // SAFETY CHECK: Prevents the loader from crashing if mapBoundary is empty!
            if (!string.IsNullOrEmpty(saveData.mapBoundary))
            {
                GameObject boundaryObj = GameObject.Find(saveData.mapBoundary);
                if (boundaryObj != null && confiner != null)
                {
                    confiner.BoundingShape2D = boundaryObj.GetComponent<PolygonCollider2D>();
                }
            }

            if (inventoryController != null)
            {
                inventoryController.SetInventoryItems(saveData.inventorySaveData);
            }
        }
        else
        {
            SaveGame();
        }
    }
}