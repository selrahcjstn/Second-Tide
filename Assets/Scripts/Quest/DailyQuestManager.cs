using UnityEngine;

public class DailyQuestManager : MonoBehaviour
{
    [Header("References")]
    public DailyQuestData[] possibleDailyQuests;

    [Header("References")]
    public InventoryController inventory;

    [Header("Runtime")]
    public DailyQuestData activeQuest;
    public int deliveredAmount;
    public int dayAssigned;
    public bool completed;

    public void AssignQuestForDay(int dayNumber)
    {
        if (activeQuest != null && !completed)
        {
            return;
        }

        if (activeQuest != null && dayAssigned == dayNumber)
        {
            return;
        }

        if (possibleDailyQuests == null || possibleDailyQuests.Length == 0)
        {
            Debug.LogWarning("[Quest] No possibleDailyQuests assigned.");
            activeQuest = null;
            return;
        }

        activeQuest = possibleDailyQuests[Random.Range(0, possibleDailyQuests.Length)];
        deliveredAmount = 0;
        completed = false;
        dayAssigned = dayNumber;

        Debug.Log($"[Quest] Day {dayNumber} quest: {activeQuest.displayName}");

        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowNotification($"New Quest: {activeQuest.displayName}", IconType.Alert);
        }
    }

    public bool TryTurnIn(QuestTarget target)
    {
        if (completed || activeQuest == null || inventory == null || target == null)
            return false;

        // Wrong person
        if (target.kind != activeQuest.targetKind || target.targetId != activeQuest.targetId)
        {
            Debug.Log("[Quest] Wrong turn-in target.");
            if (NotificationManager.Instance != null)
                NotificationManager.Instance.ShowNotification("Not the right person for this quest.", IconType.Cross);

            return false;
        }

        int remaining = activeQuest.requiredAmount - deliveredAmount;
        if (remaining <= 0) return false;

        int playerHas = inventory.CountItem(activeQuest.requiredFishItemId);
        int toRemove = Mathf.Min(playerHas, remaining);

        if (toRemove <= 0)
        {
            Debug.Log("[Quest] You don't have the required fish.");
            if (NotificationManager.Instance != null)
                NotificationManager.Instance.ShowNotification("You don't have the required fish.", IconType.Cross);

            return false;
        }

        bool removed = inventory.RemoveItem(activeQuest.requiredFishItemId, toRemove);
        if (!removed)
        {
            Debug.LogWarning("[Quest] Failed to remove quest items.");
            return false;
        }

        deliveredAmount += toRemove;
        Debug.Log($"[Quest] Turned in {toRemove}. Progress {deliveredAmount}/{activeQuest.requiredAmount}");

        if (deliveredAmount >= activeQuest.requiredAmount)
        {
            completed = true;
            Debug.Log($"[Quest] Completed! Reward: {activeQuest.rewardGold} gold.");

            if (NotificationManager.Instance != null)
                NotificationManager.Instance.ShowNotification($"Quest Complete! Earned {activeQuest.rewardGold}G", IconType.Check);
        }
        else
        {
            if (NotificationManager.Instance != null)
                NotificationManager.Instance.ShowNotification($"Turned in {toRemove}! ({deliveredAmount}/{activeQuest.requiredAmount})", IconType.Check);
        }

        return true;
    }
}