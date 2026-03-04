using UnityEngine;
using UnityEngine.InputSystem;
using static FishingManager;

public class DebugFisher : MonoBehaviour
{
    public FishingManager fishingManager;

    public float holdDuration = 1f;
    private bool isHolding = false;
    private float holdTimer = 0f;

    void Update()
    {
        if (fishingManager.currentState != FishingState.Idle)
        {
            isHolding = false;
            holdTimer = 0f;
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame && !isHolding)
        {
            isHolding = true;
            holdTimer = 0f;
        }

        if (isHolding && Mouse.current.leftButton.isPressed)
        {
            holdTimer += Time.deltaTime;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (isHolding)
            {
                if (holdTimer >= holdDuration)
                {
                    // Pass 'false' here for the Rod, or 'true' if you want it to be a Net
                    fishingManager.TryStartFishing();
                }
                else
                {
                    Debug.Log("Hold longer to start fishing!");
                }
            }

            isHolding = false;
            holdTimer = 0f;
        }
    }
}