using UnityEngine;

public class HatchAllInteract : MonoBehaviour
{
    [Header("References")]
    public Pond targetPond;
    public FishingManager fishingManager;

    [Header("Input")]
    public KeyCode interactKey = KeyCode.E;

    private bool isPlayerInRange = false;

    void Update()
    {
        if (!isPlayerInRange) return;
        if (Input.GetKeyDown(interactKey))
        {
            if (fishingManager == null)
                fishingManager = Object.FindFirstObjectByType<FishingManager>();

            if (fishingManager != null && targetPond != null)
                fishingManager.HatchAllFromPond(targetPond);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            isPlayerInRange = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            isPlayerInRange = false;
    }
}