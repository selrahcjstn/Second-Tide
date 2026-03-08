using UnityEngine;

[CreateAssetMenu(fileName = "FishData", menuName = "Scriptable Objects/FishData")]
public class FishData : ScriptableObject
{
    public string fishName;
    public int itemId;

    [Header("Sprites by Quality")]
    public Sprite normalSprite;
    public Sprite goldenSprite;
    public Sprite mysticSprite;
    public Sprite divineSprite;

    [Header("Formula Settings")]
    public float basePrice;

    public enum Rarity { Common = 1, Rare = 2, Epic = 5, Legendary = 10 }
    public Rarity rarity;

    public enum FishType { Normal = 1, Golden = 3, Mystic = 10, Divine = 50 }
}