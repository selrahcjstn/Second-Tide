using UnityEngine;

[RequireComponent(typeof(QuestTarget))]
public class QuestTurnInInteract : MonoBehaviour
{
    public DailyQuestManager questManager;
    private bool playerInRange;

    void Update()
    {
        if (!playerInRange) return;
        if (questManager == null) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            QuestTarget target = GetComponent<QuestTarget>();
            questManager.TryTurnIn(target);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) playerInRange = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) playerInRange = false;
    }
}