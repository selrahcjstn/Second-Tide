using UnityEngine;

public class TimeAndEconomyManager : MonoBehaviour
{
    [Header("Economy & Stats")]
    public int currentGold = 0;

    public int currentEnergy = 100;
    public int maxEnergy = 100;

    [Header("Time System")]
    public int currentDay = 1;
    public float timeOfDay = 6f;

    [Tooltip("How many REAL LIFE minutes does it take to complete one full 24-hour in-game day?")]
    public float realMinutesPerDay = 15f;

    private float timeScale;

    [Header("Daily Quest")]
    public DailyQuestManager dailyQuestManager;

    void Start()
    {
        timeScale = 24f / (realMinutesPerDay * 60f);

        // Debug so you can see if the reference is set
        Debug.Log("[Time] TimeAndEconomyManager Start()");
        Debug.Log("[Time] dailyQuestManager is " + (dailyQuestManager == null ? "NULL" : "SET"));

        // Assign quest immediately for Day 1
        if (dailyQuestManager != null)
            dailyQuestManager.AssignQuestForDay(currentDay);
    }

    void Update()
    {
        timeOfDay += Time.deltaTime * timeScale;

        if (timeOfDay >= 24f)
        {
            timeOfDay = 0f;
            currentDay++;

            Debug.Log($"A new day begins! It is now Day {currentDay}.");

            if (dailyQuestManager != null)
                dailyQuestManager.AssignQuestForDay(currentDay);
        }
    }

    public void AddGold(int amount)
    {
        currentGold += amount;
        Debug.Log($"Earned {amount} gold! Total Gold: {currentGold}");
    }

    public bool TrySpendGold(int amount)
    {
        if (currentGold >= amount)
        {
            currentGold -= amount;
            Debug.Log($"Spent {amount} gold. Remaining Gold: {currentGold}");
            return true;
        }

        Debug.LogWarning("Not enough gold!");
        return false;
    }
}