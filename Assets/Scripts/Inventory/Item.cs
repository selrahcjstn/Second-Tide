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

    [Header("Dynamic Data")]
    public float currentPrice;
    public int qualityIndex;
    public FishData fishDataAsset; 
}