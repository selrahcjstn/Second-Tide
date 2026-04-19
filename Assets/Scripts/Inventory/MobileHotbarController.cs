using UnityEngine;
using UnityEngine.InputSystem;

public class MobileHotbarController : MonoBehaviour
{
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private float tapDetectionRadius = 0.1f;
    
    private Camera mainCamera;
    private CanvasGroup canvasGroup;

    void Start()
    {
        mainCamera = Camera.main;
        
        if (inventoryController == null)
        {
            inventoryController = GetComponent<InventoryController>();
        }
    }

    void Update()
    {
        // Only handle touch input on mobile
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            HandleHotbarTap();
        }
    }

    private void HandleHotbarTap()
    {
        var touch = Touchscreen.current.primaryTouch;
        Vector2 touchPosition = touch.position.ReadValue();

        // Check if we're over UI (hotbar)
        if (!IsPointerOverHotbar(touchPosition))
        {
            return; // Touch is not on hotbar
        }

        // Find which hotbar slot was tapped
        int slotIndex = GetHotbarSlotAtPosition(touchPosition);
        
        if (slotIndex >= 0 && slotIndex < 5)
        {
            inventoryController.SelectHotbarSlot(slotIndex);
            Debug.Log($"Selected hotbar slot: {slotIndex}");
        }
    }

    private bool IsPointerOverHotbar(Vector2 screenPosition)
    {
        var eventSystem = UnityEngine.EventSystems.EventSystem.current;
        
        // Check if pointer is over any UI element
        var pointerData = new UnityEngine.EventSystems.PointerEventData(eventSystem)
        {
            position = screenPosition
        };

        var raycastResults = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
        eventSystem.RaycastAll(pointerData, raycastResults);

        // Check if any of the hit UI elements are hotbar slots
        foreach (var result in raycastResults)
        {
            if (result.gameObject.GetComponent<Slot>() != null)
            {
                return true;
            }
        }

        return false;
    }

    private int GetHotbarSlotAtPosition(Vector2 screenPosition)
    {
        var eventSystem = UnityEngine.EventSystems.EventSystem.current;
        
        var pointerData = new UnityEngine.EventSystems.PointerEventData(eventSystem)
        {
            position = screenPosition
        };

        var raycastResults = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
        eventSystem.RaycastAll(pointerData, raycastResults);

        // Find the first hotbar slot that was hit
        foreach (var result in raycastResults)
        {
            Slot slot = result.gameObject.GetComponent<Slot>();
            if (slot == null)
            {
                slot = result.gameObject.GetComponentInParent<Slot>();
            }

            if (slot != null)
            {
                // Find which slot index this is (only check first 5 slots for hotbar)
                for (int i = 0; i < 5 && i < inventoryController.allSlots.Count; i++)
                {
                    if (inventoryController.allSlots[i] == slot)
                    {
                        return i;
                    }
                }
            }
        }

        return -1;
    }
}