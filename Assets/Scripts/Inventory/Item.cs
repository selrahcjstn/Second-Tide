using UnityEngine;

public enum ItemCategory
{
    None,
    Fish,
    Binhi,
    Material,
    Rod,
    Feed // 1. Added Feed category here
}

public class Item : MonoBehaviour
{
    public int Id;
    public ItemCategory category;
    public int stackSize = 1;
    public int maxStackSize = 64;

    public bool isUndroppable = false;

    [Header("Dynamic Data")]
    public float currentPrice;
    public int qualityIndex;
    public FishData fishDataAsset;
    public FishingRodData rodDataAsset;

    [Header("Feed Data")]

    public int nutritionValue = 10; 
}