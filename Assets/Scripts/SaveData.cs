using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public Vector3 playerPosition;
    public string mapBoundary;
    public List<InventorySaveData> inventorySaveData;

    public int currentDay;
    public float timeOfDay;
    public int currentGold;

    public List<PondSaveData> pondsData;
}

[System.Serializable]
public class PondSaveData
{
    public string pondName;
    // CHANGED: Match the new list type!
    public List<PlantedFish> fishList;
    public int pondLevel;
}