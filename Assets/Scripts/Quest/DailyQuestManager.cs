using System;
using System.Collections.Generic;
using UnityEngine;

public class DailyQuestManager : MonoBehaviour
{
    [Header("References")]
    public DailyQuestData[] possibleDailyQuests;

    [Header("References")]
    public InventoryController inventory;

    [Header("Runtime (Stacking)")]
    public List<DailyQuestEntry> quests = new List<DailyQuestEntry>();

    public event Action OnAllQuestsCompleted;

    [Serializable]
    public class DailyQuestEntry
    {
        public DailyQuestData data;
        public int deliveredAmount;
        public int dayAssigned;
        public bool completed;
    }

    public void AssignQuestForDay(int dayNumber)
    {
        if (quests.Exists(q => q != null && q.dayAssigned == dayNumber))
            return;

        if (possibleDailyQuests == null || possibleDailyQuests.Length == 0)
        {
            Debug.LogWarning("[Quest] No possibleDailyQuests assigned.");
            return;
        }

        List<DailyQuestData> availableQuests = new List<DailyQuestData>();

        foreach (var possibleQuest in possibleDailyQuests)
        {
            bool isAlreadyActive = quests.Exists(q => q != null && !q.completed && q.data == possibleQuest);

            if (!isAlreadyActive)
            {
                availableQuests.Add(possibleQuest);
            }
        }

        if (availableQuests.Count == 0)
        {
            Debug.Log($"[Quest] Day {dayNumber}: All possible quests are already active. No new quest assigned.");
            return;
        }

        DailyQuestData picked = availableQuests[UnityEngine.Random.Range(0, availableQuests.Count)];

        var entry = new DailyQuestEntry
        {
            data = picked,
            deliveredAmount = 0,
            completed = false,
            dayAssigned = dayNumber
        };

        quests.Add(entry);

        Debug.Log($"[Quest] Day {dayNumber} quest added: {picked.displayName}");

        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowNotification($"New Quest: {picked.displayName}", IconType.Alert);
        }

        CheckAllQuestsCompleted();
    }

    public bool TryTurnIn(QuestTarget target)
    {
        if (inventory == null || target == null)
            return false;

        DailyQuestEntry quest = null;
        int bestDay = int.MaxValue;

        foreach (var q in quests)
        {
            if (q == null || q.completed || q.data == null) continue;

            if (target.kind == q.data.targetKind && target.targetId == q.data.targetId)
            {
                if (q.dayAssigned < bestDay)
                {
                    bestDay = q.dayAssigned;
                    quest = q;
                }
            }
        }

        if (quest == null)
        {
            Debug.Log("[Quest] No matching quest for this target.");
            if (NotificationManager.Instance != null)
                NotificationManager.Instance.ShowNotification("Not the right person for any active quest.", IconType.Cross);
            return false;
        }

        int remaining = quest.data.requiredAmount - quest.deliveredAmount;
        if (remaining <= 0) return false;

        int playerHas = inventory.CountItem(quest.data.requiredFishItemId);
        int toRemove = Mathf.Min(playerHas, remaining);

        if (toRemove <= 0)
        {
            Debug.Log("[Quest] You don't have the required fish.");
            if (NotificationManager.Instance != null)
                NotificationManager.Instance.ShowNotification("You don't have the required fish.", IconType.Cross);
            return false;
        }

        bool removed = inventory.RemoveItem(quest.data.requiredFishItemId, toRemove);
        if (!removed)
        {
            Debug.LogWarning("[Quest] Failed to remove quest items.");
            return false;
        }

        quest.deliveredAmount += toRemove;
        Debug.Log($"[Quest] Turned in {toRemove}. Progress {quest.deliveredAmount}/{quest.data.requiredAmount}");

        if (quest.deliveredAmount >= quest.data.requiredAmount)
        {
            quest.completed = true;
            Debug.Log($"[Quest] Completed! Reward: {quest.data.rewardGold} gold.");

            if (NotificationManager.Instance != null)
                NotificationManager.Instance.ShowNotification($"Quest Complete! Earned {quest.data.rewardGold}G", IconType.Check);

            CheckAllQuestsCompleted();
        }
        else
        {
            if (NotificationManager.Instance != null)
                NotificationManager.Instance.ShowNotification($"Turned in {toRemove}! ({quest.deliveredAmount}/{quest.data.requiredAmount})", IconType.Check);
        }

        return true;
    }

    private void CheckAllQuestsCompleted()
    {
        bool hasAny = false;

        for (int i = 0; i < quests.Count; i++)
        {
            var q = quests[i];
            if (q == null || q.data == null) continue;
            hasAny = true;
            if (!q.completed) return;
        }

        if (!hasAny) return;

        OnAllQuestsCompleted?.Invoke();
    }
}