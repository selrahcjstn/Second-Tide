using UnityEngine;
using UnityEngine.UI;

public class MenuButtonClickHandler : MonoBehaviour
{
    [SerializeField] private MenuController menuController;
    private Button menuButton;

    void Start()
    {
        menuButton = GetComponent<Button>();
        
        if (menuButton == null)
        {
            Debug.LogError("MenuButton: Button component not found!");
            return;
        }

        if (menuController == null)
        {
            menuController = Object.FindFirstObjectByType<MenuController>();
        }

        // Add click listener
        menuButton.onClick.AddListener(OnMenuButtonClicked);
    }

    private void OnMenuButtonClicked()
    {
        if (menuController != null)
        {
            // Toggle menu
            bool isOpen = menuController.menuCanvas.activeSelf;
            menuController.menuCanvas.SetActive(!isOpen);
            
            // Pause/Resume game
            PauseManager pauseManager = PauseManager.Instance;
            if (pauseManager != null)
            {
                if (!isOpen)
                    pauseManager.Pause();
                else
                    pauseManager.Resume();
            }

            Debug.Log("Menu toggled: " + !isOpen);
        }
    }
}