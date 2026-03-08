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
    public float currentPrice;

    public ItemCategory category;

}