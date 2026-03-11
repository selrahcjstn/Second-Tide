using UnityEngine;

public enum ItemCategory
{
    None,
    Fish,
    Binhi,
    Material,
    Rod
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
}