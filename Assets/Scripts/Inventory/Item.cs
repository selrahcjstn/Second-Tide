using UnityEngine;

public enum ItemCategory
{
    None,
    Fish,
    Binhi,
    Material
}

public class Item : MonoBehaviour
{
    public int Id;
    public ItemCategory category;
    public int stackSize = 1;
    public int maxStackSize = 64;

    [Header("Dynamic Data")]
    public float currentPrice;
    public int qualityIndex;
    public FishData fishDataAsset; 
}