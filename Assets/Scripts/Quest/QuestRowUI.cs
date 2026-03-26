using UnityEngine;
using TMPro; 

public class QuestRowUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI rewardText;
    
    public void Setup(DailyQuestManager.DailyQuestEntry quest)
    {
        if (titleText != null)
        {
            titleText.text = $"Day {quest.dayAssigned}: {quest.data.displayName}";
        }
        
        if (rewardText != null)
        {
            rewardText.text = $"{quest.data.rewardGold}G";
        }
    }
}