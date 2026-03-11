using UnityEngine;

[CreateAssetMenu(fileName = "NewRod", menuName = "Fishing/Rod Stats")]
public class FishingRodData : ScriptableObject
{
    public string rodName;

    [Header("Rarity Bonuses (%)")]
    public int rareBonus;
    public int epicBonus;
    public int legendaryBonus;

    [Header("Quality Bonuses (%)")]
    public int goldenBonus;
    public int mysticBonus;
    public int divineBonus;

    [Header("Special Logic")]
    public bool isLunarRod;
}