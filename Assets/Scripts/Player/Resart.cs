using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class RestartGameManager : MonoBehaviour
{
    public static RestartGameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Restart the game fresh (delete save)
    /// </summary>
    public void RestartGame()
    {
        // Delete the save file for fresh start
        string saveLocation = Path.Combine(Application.persistentDataPath, "savefile.json");
        if (File.Exists(saveLocation))
        {
            File.Delete(saveLocation);
            Debug.Log("Save file deleted for fresh restart!");
        }

        // Unpause the game
        PauseManager pauseManager = PauseManager.Instance;
        if (pauseManager != null && pauseManager.IsPaused)
        {
            pauseManager.Resume();
        }

        // Reset time scale
        Time.timeScale = 1f;

        // Reload scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
        Debug.Log("Game restarted fresh!");
    }

    /// <summary>
    /// Continue from save file
    /// </summary>
    public void ContinueGame()
    {
        // Unpause the game
        PauseManager pauseManager = PauseManager.Instance;
        if (pauseManager != null && pauseManager.IsPaused)
        {
            pauseManager.Resume();
        }

        // Reset time scale
        Time.timeScale = 1f;

        // Reload scene (will load from save automatically)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
        Debug.Log("Game continued from save!");
    }

    /// <summary>
    /// Load main menu
    /// </summary>
    public void LoadMainMenu()
    {
        PauseManager pauseManager = PauseManager.Instance;
        if (pauseManager != null && pauseManager.IsPaused)
        {
            pauseManager.Resume();
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
        
        Debug.Log("Loading main menu...");
    }
}