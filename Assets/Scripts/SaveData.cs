using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public Vector2 playerPosition;
    public string mapBoundary;
    public List<InventorySaveData> inventorySaveData;
}

