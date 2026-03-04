using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LocationData", menuName = "Scriptable Objects/LocationData")]
public class LocationData : ScriptableObject
{
    public string locationName;

    [Header("Rarity Chances (Species) - used later (e.g., pond)")]
    [Range(0, 100)] public int commonChance = 60;
    [Range(0, 100)] public int rareChance = 25;
    [Range(0, 100)] public int epicChance = 10;
    [Range(0, 100)] public int legendaryChance = 5;

    [Header("Quality Chances (should sum to 100)")]
    [Range(0, 100)] public int normalChance = 80;
    [Range(0, 100)] public int goldenChance = 15;
    [Range(0, 100)] public int mysticChance = 4;
    [Range(0, 100)] public int divineChance = 1;

    [Header("Fish Lists")]
    public List<FishData> commonFish = new();
    public List<FishData> rareFish = new();
    public List<FishData> epicFish = new();
    public List<FishData> legendaryFish = new();
}