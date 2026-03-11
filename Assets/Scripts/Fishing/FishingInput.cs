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

    void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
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

        if (Mouse.current.leftButton.wasPressedThisFrame && isAtEdge)
        {
            Pond hitPond = waterHit.GetComponent<Pond>();
            Item heldItem = null;
            Slot activeSlot = null;

            if (fishingManager != null && fishingManager.inventoryController != null)
            {
                if (fishingManager.inventoryController.IsInventoryFull())
                {
                    Debug.LogWarning("Inventory is full!");
                    return;
                }

                int selectedIdx = fishingManager.inventoryController.selectedHotbarIndex;
                activeSlot = fishingManager.inventoryController.allSlots[selectedIdx];
                heldItem = fishingManager.inventoryController.GetSelectedItem();
            }

            if (hitPond != null)
            {
                if (heldItem != null && heldItem.category == ItemCategory.Binhi)
                {
                    hitPond.TryPlantFish(heldItem, activeSlot);
                    return;
                }

                if (hitPond.fishList.Count <= 0)
                {
                    Debug.LogWarning("Pond is empty!");
                    return;
                }
            }

            if (fishingManager != null)
            {
                fishingManager.SetDynamicLocation(hitPond);
            }

            isHolding = true;
            holdTimer = 0f;
        }

        if (isHolding && Mouse.current.leftButton.isPressed)
            holdTimer += Time.deltaTime;

        if (isHolding && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (holdTimer >= holdDuration)
            {
                SetDropDirectionFromFacing();
                if (animator != null) animator.SetTrigger("Drop");
                if (fishingManager != null) fishingManager.TryStartFishing();
            }
            isHolding = false;
            holdTimer = 0f;
        }
    }

    void SetDropDirectionFromFacing()
    {
        if (animator == null) return;
        float x = animator.GetFloat("LastInputX");
        float y = animator.GetFloat("LastInputY");
        if (Mathf.Abs(x) < 0.01f && Mathf.Abs(y) < 0.01f)
        {
            x = animator.GetFloat("InputX");
            y = animator.GetFloat("InputY");
        }
        Vector2 snapped = Mathf.Abs(x) > Mathf.Abs(y) ? new Vector2(Mathf.Sign(x), 0f) : new Vector2(0f, Mathf.Sign(y));
        animator.SetFloat("DropX", snapped.x);
        animator.SetFloat("DropY", snapped.y);
    }
}