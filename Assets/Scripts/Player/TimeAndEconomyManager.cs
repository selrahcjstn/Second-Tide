using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimeAndEconomyManager : MonoBehaviour
{
    [Header("Economy & Stats")]
    public int currentGold = 0;
    public int currentEnergy = 100;
    public int maxEnergy = 100;

    [Header("UI References")]
    public Image energyFill;
    public TextMeshProUGUI goldText;

    public TextMeshProUGUI dayText;
    public TextMeshProUGUI timeText;

    [Header("Time System")]
    public int currentDay = 1;
    public float timeOfDay = 6f;

    [Tooltip("How many REAL LIFE minutes does it take to complete one full in-game day (6 AM to 12 AM)?")]
    public float realMinutesPerDay = 15f;

    private float timeScale;

    [Header("Daily Quest")]
    public DailyQuestManager dailyQuestManager;

    void Start()
    {
        timeScale = 18f / (realMinutesPerDay * 60f);

        Debug.Log("[Time] TimeAndEconomyManager Start()");
        Debug.Log("[Time] dailyQuestManager is " + (dailyQuestManager == null ? "NULL" : "SET"));

        if (dailyQuestManager != null)
            dailyQuestManager.AssignQuestForDay(currentDay);

        UpdateUI();
    }

    void Update()
    {
        timeOfDay += Time.deltaTime * timeScale;

        if (timeOfDay >= 24f)
        {
            timeOfDay = 6f;
            currentDay++;
            Debug.Log($"A new day begins! It is now Day {currentDay}.");

            // NEW: starvation check for ALL ponds (fish not fed today will die)
            foreach (var pond in Object.FindObjectsByType<Pond>(FindObjectsSortMode.None))
                pond.ProcessDailyStarvation();

            if (dailyQuestManager != null)
                dailyQuestManager.AssignQuestForDay(currentDay);
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (energyFill != null)
        {
            float targetFill = (float)currentEnergy / maxEnergy;
            energyFill.fillAmount = Mathf.Lerp(energyFill.fillAmount, targetFill, Time.deltaTime * 5f);
        }

        if (goldText != null)
        {
            goldText.text = currentGold.ToString();
        }

        if (dayText != null)
        {
            dayText.text = "Day " + currentDay;
        }

        if (timeText != null)
        {
            int hours = Mathf.FloorToInt(timeOfDay);
            int minutes = Mathf.FloorToInt((timeOfDay - hours) * 60f);

            string amPm = (hours >= 12 && hours < 24) ? "PM" : "AM";
            int displayHours = hours % 12;
            if (displayHours == 0)
                displayHours = 12;

            timeText.text = $"{displayHours}:{minutes:00} {amPm}";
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