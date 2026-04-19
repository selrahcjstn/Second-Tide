using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public GameObject menuCanvas;
    private PauseManager pauseManager;
    
    [SerializeField] private Button restartButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button quitButton;

    void Start()
    {
        menuCanvas.SetActive(false);
        pauseManager = PauseManager.Instance;

        // Setup restart button (fresh start - deletes save)
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartButtonClicked);
        }
        else
        {
            Debug.LogWarning("Restart button not assigned in MenuController!");
        }

        // Setup continue button (loads from save)
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(OnContinueButtonClicked);
        }
        else
        {
            Debug.LogWarning("Continue button not assigned in MenuController!");
        }

        // Setup quit button
        if (quitButton != null)
        {
            quitButton.onClick.AddListener(OnQuitButtonClicked);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            bool isOpen = menuCanvas.activeSelf;
            menuCanvas.SetActive(!isOpen);
            
            if (!isOpen)
            {
                // Menu is opening
                if (pauseManager != null)
                    pauseManager.Pause();
            }
            else
            {
                // Menu is closing
                if (pauseManager != null)
                    pauseManager.Resume();
            }
        }
    }

    private void OnRestartButtonClicked()
    {
        Debug.Log("Restart button clicked - Fresh start!");
        
        if (RestartGameManager.Instance != null)
        {
            RestartGameManager.Instance.RestartGame();  // Fresh start (deletes save)
        }
        else
        {
            Debug.LogError("RestartGameManager not found!");
        }
    }

    private void OnContinueButtonClicked()
    {
        Debug.Log("Continue button clicked!");
        
        if (RestartGameManager.Instance != null)
        {
            RestartGameManager.Instance.ContinueGame();  // Continue from save
        }
        else
        {
            Debug.LogError("RestartGameManager not found!");
        }
    }

    private void OnQuitButtonClicked()
    {
        Debug.Log("Quit button clicked!");
        
        if (RestartGameManager.Instance != null)
        {
            RestartGameManager.Instance.LoadMainMenu();
        }

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}