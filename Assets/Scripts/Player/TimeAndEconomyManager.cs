using UnityEngine;
using UnityEngine.UI;
using TMPro; // Added for Gold text

public class TimeAndEconomyManager : MonoBehaviour
{
    [Header("Economy & Stats")]
    public int currentGold = 0;
    public int currentEnergy = 100;
    public int maxEnergy = 100;

    [Header("UI References")]
    public Image energyFill; 
    public TextMeshProUGUI goldText; 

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

        Debug.Log("[Time] TimeAndEconomyManager Start()");
        Debug.Log("[Time] dailyQuestManager is " + (dailyQuestManager == null ? "NULL" : "SET"));

        if (dailyQuestManager != null)
            dailyQuestManager.AssignQuestForDay(currentDay);
            
        UpdateUI();
    }

    void Update()
    {
        // Handle Time Logic
        timeOfDay += Time.deltaTime * timeScale;
        if (timeOfDay >= 24f)
        {
            timeOfDay = 0f;
            currentDay++;
            Debug.Log($"A new day begins! It is now Day {currentDay}.");
            if (dailyQuestManager != null)
                dailyQuestManager.AssignQuestForDay(currentDay);
        }

        // Keep UI Updated
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (energyFill != null)
        {
            // Calculate 0 to 1 value for the fill bar
            float targetFill = (float)currentEnergy / maxEnergy;
            // Smoothly move the bar (Lerp)
            energyFill.fillAmount = Mathf.Lerp(energyFill.fillAmount, targetFill, Time.deltaTime * 5f);
        }

        if (goldText != null)
        {
            goldText.text = currentGold.ToString();
        }
    }

    public bool UseEnergy(int amount)
    {
        if (currentEnergy >= amount)
        {
            currentEnergy -= amount;
            return true;
        }
        return false;
    }

    public void AddGold(int amount)
    {
        currentGold += amount;
    }

    public bool TrySpendGold(int amount)
    {
        if (currentGold >= amount)
        {
            currentGold -= amount;
            return true;
        }
        return false;
    }
}