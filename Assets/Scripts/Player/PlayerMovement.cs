using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;

    public FishingManager fishingManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (fishingManager == null)
        {
            fishingManager = Object.FindFirstObjectByType<FishingManager>();
        }
    }

    void Update()
    {
        if (fishingManager != null && fishingManager.currentState != FishingManager.FishingState.Idle)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = moveInput * moveSpeed;
    }

    public void Move(InputAction.CallbackContext context)
    {
        if (fishingManager != null && fishingManager.currentState != FishingManager.FishingState.Idle)
        {
            moveInput = Vector2.zero;
            animator.SetBool("IsWalking", false);
            return;
        }

        if (context.canceled)
        {
            animator.SetBool("IsWalking", false);
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
            moveInput = Vector2.zero;
        }
        else
        {
            animator.SetBool("IsWalking", true);
            moveInput = context.ReadValue<Vector2>();
        }

        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);
    }
}