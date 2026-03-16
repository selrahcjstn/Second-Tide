using UnityEngine;

[CreateAssetMenu(menuName = "Second Tide/Quest/Daily Quest Definition")]
public class DailyQuestData : ScriptableObject
{
    public string questId;
    public string displayName;

    [Header("Requirement")]
    public int requiredFishItemId;
    public int requiredAmount = 3;

    [Header("Turn-in Target")]
    public QuestTargetKind targetKind;
    public string targetId;

    [Header("Reward")]
    public int rewardGold = 50; 
}