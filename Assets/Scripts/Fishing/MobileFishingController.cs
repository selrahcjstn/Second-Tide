using UnityEngine;
using UnityEngine.InputSystem;

public class MobileFishingController : MonoBehaviour
{
    [SerializeField] private FishingManager fishingManager;
    [SerializeField] private float tapDetectionRadius = 0.1f;
    
    private Camera mainCamera;
    private bool isFishingActive = false;

    void Start()
    {
        mainCamera = Camera.main;
        
        if (fishingManager == null)
        {
            fishingManager = GetComponent<FishingManager>();
        }
    }

    void Update()
    {
        // Handle touch input on mobile
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            HandleFishingTap();
        }
    }

    private void HandleFishingTap()
    {
        Vector2 touchPosition = Touchscreen.current.primaryTouch.position.ReadValue();

        // Ignore if touching UI
        if (IsPointerOverUI()) return;

        // If currently fishing and waiting for catch
        if (fishingManager.currentState == FishingManager.FishingState.Reacting)
        {
            AttemptCatch(touchPosition);
        }
        // If idle, try to start fishing
        else if (fishingManager.currentState == FishingManager.FishingState.Idle)
        {
            AttemptCast(touchPosition);
        }
    }

    private void AttemptCast(Vector2 touchPosition)
    {
        Vector2 touchWorldPos = mainCamera.ScreenToWorldPoint(touchPosition);
        
        // Check if tapped on a pond or water area
        Collider2D[] hits = Physics2D.OverlapPointAll(touchWorldPos);
        if (hits.Length == 0)
        {
            hits = Physics2D.OverlapCircleAll(touchWorldPos, 0.25f);
        }

        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D hit = hits[i];
            if (hit == null) continue;

            // Check for pond
            Pond pond = hit.GetComponent<Pond>();
            if (pond == null) pond = hit.GetComponentInParent<Pond>();

            if (pond != null)
            {
                fishingManager.SetDynamicLocation(pond);
                fishingManager.TryStartFishing();
                isFishingActive = true;
                return;
            }

            // Check for water edge
            PondWaterEdge edge = hit.GetComponent<PondWaterEdge>();
            if (edge == null) edge = hit.GetComponentInParent<PondWaterEdge>();

            if (edge != null && edge.pond != null)
            {
                fishingManager.SetDynamicLocation(edge.pond);
                fishingManager.TryStartFishing();
                isFishingActive = true;
                return;
            }
        }

        // If no pond found, try ocean fishing
        if (fishingManager.oceanLocation != null)
        {
            fishingManager.SetDynamicLocation(null); // null = ocean
            fishingManager.TryStartFishing();
            isFishingActive = true;
        }
    }

    private void AttemptCatch(Vector2 touchPosition)
    {
        // Simply register the tap as a catch attempt
        // The FishingManager will check hasClickedToCatch
        fishingManager.GetType()
            .GetField("hasClickedToCatch", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(fishingManager, true);
        
        Debug.Log("Catch attempt registered!");
    }

    private bool IsPointerOverUI()
    {
        var eventSystem = UnityEngine.EventSystems.EventSystem.current;
        return eventSystem.IsPointerOverGameObject(-1);
    }
}