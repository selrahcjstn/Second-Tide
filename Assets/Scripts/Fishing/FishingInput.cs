using UnityEngine;
using UnityEngine.InputSystem;

public class FishingInput : MonoBehaviour
{
    public FishingManager fishingManager;
    public Transform detectionPoint;
    public Animator animator;
    public LayerMask waterEdgeLayer;
    public float detectionRadius = 0.8f;
    public float holdDuration = 1.0f;

    float holdTimer;
    bool isHolding;
    Item heldItem;

    void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (fishingManager != null && fishingManager.currentState != FishingManager.FishingState.Idle)
        {
            isHolding = false;
            holdTimer = 0f;
            return;
        }

        Collider2D waterHit = Physics2D.OverlapCircle(detectionPoint.position, detectionRadius, waterEdgeLayer);
        bool isAtEdge = waterHit != null;

        if (fishingManager != null && fishingManager.inventoryController != null)
        {
            heldItem = fishingManager.inventoryController.GetSelectedItem();
        }

        if (Mouse.current.leftButton.wasPressedThisFrame && isAtEdge)
        {
            Pond hitPond = waterHit.GetComponent<Pond>();
            Slot activeSlot = null;

            if (fishingManager != null && fishingManager.inventoryController != null)
            {
                int selectedIdx = fishingManager.inventoryController.selectedHotbarIndex;
                activeSlot = fishingManager.inventoryController.allSlots[selectedIdx];
            }

            if (hitPond != null)
            {
                if (heldItem != null && heldItem.GetComponent<FeedItem>() != null)
                {
                    hitPond.TryFeed(heldItem, activeSlot);
                    return;
                }

                if (heldItem != null && heldItem.category == ItemCategory.Binhi)
                {
                    hitPond.TryPlantFish(heldItem, activeSlot);
                    return;
                }
            }

            if (fishingManager != null) fishingManager.SetDynamicLocation(hitPond);

            isHolding = true;
            holdTimer = 0f;
        }

        if (isHolding && Mouse.current.leftButton.isPressed)
            holdTimer += Time.deltaTime;

        if (isHolding && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (holdTimer >= holdDuration)
            {
                if (heldItem != null && heldItem.category == ItemCategory.Rod)
                {
                    Pond pondToCheck = null;

                    if (isAtEdge && waterHit != null)
                        pondToCheck = waterHit.GetComponent<Pond>();

                    if (pondToCheck != null)
                    {
                        if (pondToCheck.fishList == null || pondToCheck.fishList.Count == 0)
                        {
                            if (NotificationManager.Instance != null)
                                NotificationManager.Instance.ShowNotification("Pond is empty.", IconType.Cross);

                            isHolding = false;
                            holdTimer = 0f;
                            return;
                        }

                        if (pondToCheck.GetMatureFishCount() <= 0)
                        {
                            if (NotificationManager.Instance != null)
                                NotificationManager.Instance.ShowNotification("No fish ready to harvest yet.", IconType.Cross);

                            isHolding = false;
                            holdTimer = 0f;
                            return;
                        }
                    }

                    fishingManager.equippedRod = heldItem.rodDataAsset;
                    SetDropDirectionFromFacing();
                    if (animator != null) animator.SetTrigger("Drop");
                    if (fishingManager != null) fishingManager.TryStartFishing();
                }
            }

            isHolding = false;
            holdTimer = 0f;
        }
    }

    void SetDropDirectionFromFacing()
    {
        if (animator == null || detectionPoint == null) return;

        float x = animator.GetFloat("LastInputX");
        float y = animator.GetFloat("LastInputY");

        if (Mathf.Abs(x) < 0.01f && Mathf.Abs(y) < 0.01f)
        {
            x = animator.GetFloat("InputX");
            y = animator.GetFloat("InputY");
        }

        Vector2 snapped;
        if (Mathf.Abs(x) > Mathf.Abs(y))
            snapped = new Vector2(Mathf.Sign(x), 0f);
        else
            snapped = new Vector2(0f, Mathf.Sign(y));

        animator.SetFloat("DropX", snapped.x);
        animator.SetFloat("DropY", snapped.y);

        detectionPoint.localPosition = (Vector3)(snapped.normalized * detectionRadius);
    }

    private void OnDrawGizmosSelected()
    {
        if (detectionPoint == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(detectionPoint.position, detectionRadius);
    }
}