using UnityEngine;
using UnityEngine.InputSystem;

public class TouchIndicator : MonoBehaviour
{
    [SerializeField] private GameObject indicatorPrefab;
    [SerializeField] private Color moveColor = Color.green;
    [SerializeField] private float indicatorScale = 0.5f;
    
    private GameObject currentIndicator;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            var touch = Touchscreen.current.primaryTouch;
            Vector2 touchWorldPos = mainCamera.ScreenToWorldPoint(touch.position.ReadValue());
            
            if (currentIndicator == null)
            {
                currentIndicator = Instantiate(indicatorPrefab);
                currentIndicator.SetActive(true);
            }
            
            currentIndicator.transform.position = touchWorldPos;
        }
        else
        {
            if (currentIndicator != null)
            {
                Destroy(currentIndicator);
            }
        }
    }
}