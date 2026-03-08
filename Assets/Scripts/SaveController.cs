using System.IO;
using Unity.Cinemachine;
using UnityEngine;

public class GameController : MonoBehaviour
{
    // Caching these references in the Inspector is much better for performance
    [SerializeField] private Transform playerTransform;
    [SerializeField] private CinemachineConfiner2D confiner;

    private string saveLocation;

    void Start()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "savefile.json");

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
            mapBoundary = boundaryName
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(data));
        Debug.Log("Game Saved!");
    }

    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

            if (playerTransform != null)
            {
                playerTransform.position = saveData.playerPosition;
            }

            if (confiner != null && !string.IsNullOrEmpty(saveData.mapBoundary))
            {
                GameObject boundaryObj = GameObject.Find(saveData.mapBoundary);
                if (boundaryObj != null)
                {
                    PolygonCollider2D col = boundaryObj.GetComponent<PolygonCollider2D>();
                    if (col != null)
                    {
                        confiner.BoundingShape2D = col;

                        confiner.InvalidateBoundingShapeCache();
                    }
                    else
                    {
                        Debug.LogWarning($"Object '{saveData.mapBoundary}' is missing a PolygonCollider2D.");
                    }
                }
                else
                {
                    Debug.LogWarning($"Boundary object '{saveData.mapBoundary}' not found in scene.");
                }
            }
            Debug.Log("Game Loaded!");
        }
        else
        {
            SaveGame();
        }
    }
}
