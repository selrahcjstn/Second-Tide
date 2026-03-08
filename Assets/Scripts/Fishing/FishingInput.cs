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

        // Check WHAT exactly we are hitting
        Collider2D waterHit = Physics2D.OverlapCircle(detectionPoint.position, detectionRadius, waterEdgeLayer);
        bool isAtEdge = waterHit != null;

        if (Mouse.current.leftButton.wasPressedThisFrame && isAtEdge)
        {
            // Check if the water we hit is a pond
            Pond hitPond = waterHit.GetComponent<Pond>();

            if (hitPond != null && hitPond.currentFishCount <= 0)
            {
                Debug.LogWarning("You can't fish here! There are no fish planted in this pond.");
                return; // Stop them from casting entirely!
            }

            // Tell the manager exactly where we are fishing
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

                if (animator != null)
                    animator.SetTrigger("Drop");

                if (fishingManager != null)
                    fishingManager.TryStartFishing();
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

        Vector2 snapped;
        if (Mathf.Abs(x) > Mathf.Abs(y))
            snapped = new Vector2(Mathf.Sign(x), 0f);
        else
            snapped = new Vector2(0f, Mathf.Sign(y));

        animator.SetFloat("DropX", snapped.x);
        animator.SetFloat("DropY", snapped.y);
    }
}