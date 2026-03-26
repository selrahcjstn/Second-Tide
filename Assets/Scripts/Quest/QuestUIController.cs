using UnityEngine;
using UnityEngine.UI;

public class QuestUIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject questPanel;
    [SerializeField] private Button questButton;
    [SerializeField] private Button closeButton;

    [Header("Quest")]
    [SerializeField] private DailyQuestManager dailyQuestManager;

    [Header("List UI")]
    [SerializeField] private Transform content;      // QuestPanel/Viewport/Content
    [SerializeField] private GameObject questPrefab; // your Prefabs/UI/Quest

    [SerializeField] private Transform header;       // QuestUIHeader (optional)

    private void Awake()
    {
        if (questPanel != null)
            questPanel.SetActive(false);

        if (questButton != null)
            questButton.onClick.AddListener(OnQuestButtonClicked);

        if (closeButton != null)
            closeButton.onClick.AddListener(CloseQuestPanel);
    }

    private void OnQuestButtonClicked()
    {
        ToggleQuestPanel();

        // If opened, rebuild list
        if (questPanel != null && questPanel.activeSelf)
            RebuildQuestList();
    }

    public void ToggleQuestPanel()
    {
        if (questPanel == null) return;
        questPanel.SetActive(!questPanel.activeSelf);
    }

    public void CloseQuestPanel()
    {
        if (questPanel == null) return;
        questPanel.SetActive(false);
    }

   private void RebuildQuestList()
    {
        if (content == null || questPrefab == null || dailyQuestManager == null)
            return;

        foreach (Transform child in content)
        {
            if (header != null && child == header) continue;
            Destroy(child.gameObject);
        }

        foreach (var q in dailyQuestManager.quests)
        {
            if (q == null || q.data == null || q.completed) continue;

            GameObject row = Instantiate(questPrefab, content);

            QuestRowUI rowScript = row.GetComponent<QuestRowUI>();
            if (rowScript != null)
            {
                rowScript.Setup(q);
            }
            else
            {
                Debug.LogWarning("Missing QuestRowUI script on your Quest prefab!");
            }
        }
    }
}