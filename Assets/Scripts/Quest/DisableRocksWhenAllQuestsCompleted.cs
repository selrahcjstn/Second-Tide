using UnityEngine;

public class DisableRocksWhenAllQuestsCompleted : MonoBehaviour
{
    [SerializeField] private DailyQuestManager dailyQuestManager;
    [SerializeField] private GameObject rocksObject;

    private void Awake()
    {
        if (rocksObject == null) rocksObject = gameObject;
    }

    private void OnEnable()
    {
        if (dailyQuestManager != null)
            dailyQuestManager.OnAllQuestsCompleted += HandleAllQuestsCompleted;
    }

    private void OnDisable()
    {
        if (dailyQuestManager != null)
            dailyQuestManager.OnAllQuestsCompleted -= HandleAllQuestsCompleted;
    }

    private void HandleAllQuestsCompleted()
    {
        if (rocksObject != null)
            rocksObject.SetActive(false);
    }
}