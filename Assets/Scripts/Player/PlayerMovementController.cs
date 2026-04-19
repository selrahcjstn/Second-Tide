using UnityEngine;
using UnityEngine.InputSystem;

public class MobileMovementController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float stopDistance = 0.2f;
    
    private Rigidbody2D rb;
    private Animator animator;
    private FishingManager fishingManager;
    
    private Vector2 targetPosition;
    private bool isMoving = false;
    private Vector2 currentDirection = Vector2.down;
    
    private Touch touchInput;
    private Camera mainCamera;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        mainCamera = Camera.main;

        if (fishingManager == null)
        {
            fishingManager = Object.FindFirstObjectByType<FishingManager>();
        }
    }

    void Update()
    {
        // Only handle touch input on mobile
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            HandleTouchInput();
        }

        // Update movement
        if (isMoving)
        {
            MoveTowardTarget();
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsWalking", false);
        }
    }

    private void HandleTouchInput()
    {
        var touch = Touchscreen.current.primaryTouch;
        
        // Ignore if touching UI
        if (IsPointerOverUI()) return;

        if (touch.press.wasPressedThisFrame)
        {
            Vector2 touchWorldPos = mainCamera.ScreenToWorldPoint(touch.position.ReadValue());
            SetTarget(touchWorldPos);
        }
    }

    private void SetTarget(Vector2 target)
    {
        targetPosition = target;
        isMoving = true;
    }

    private void MoveTowardTarget()
    {
        // Check if we've reached the target
        float distance = Vector2.Distance(transform.position, targetPosition);
        if (distance < stopDistance)
        {
            isMoving = false;
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsWalking", false);
            return;
        }

        // Check if fishing is in progress
        if (fishingManager != null && fishingManager.currentState != FishingManager.FishingState.Idle)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsWalking", false);
            isMoving = false;
            return;
        }

        // Calculate direction
        Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;
        currentDirection = direction;

        // Move toward target
        rb.linearVelocity = direction * moveSpeed;

        // Update animator
        animator.SetBool("IsWalking", true);
        animator.SetFloat("InputX", direction.x);
        animator.SetFloat("InputY", direction.y);
    }

    private bool IsPointerOverUI()
    {
        var eventSystem = UnityEngine.EventSystems.EventSystem.current;
        return eventSystem.IsPointerOverGameObject(-1);
    }

    public void Stop()
    {
        isMoving = false;
        rb.linearVelocity = Vector2.zero;
        animator.SetBool("IsWalking", false);
    }
}