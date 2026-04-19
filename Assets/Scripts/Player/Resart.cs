using UnityEngine;
using UnityEngine.SceneManagement;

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
    /// Restart the game by reloading the current scene
    /// </summary>
    public void RestartGame()
    {
        // Unpause the game first
        PauseManager pauseManager = PauseManager.Instance;
        if (pauseManager != null && pauseManager.IsPaused)
        {
            pauseManager.Resume();
        }

        // Reset time scale to normal
        Time.timeScale = 1f;

        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
        Debug.Log("Game restarted!");
    }

    /// <summary>
    /// Restart and load from save file
    /// </summary>
    public void RestartGameFromSave()
    {
        // Unpause the game first
        PauseManager pauseManager = PauseManager.Instance;
        if (pauseManager != null && pauseManager.IsPaused)
        {
            pauseManager.Resume();
        }

        // Reset time scale to normal
        Time.timeScale = 1f;

        // Reload scene (SaveController will automatically load the save file)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
        Debug.Log("Game restarted from save!");
    }

    /// <summary>
    /// Delete save file and start fresh
    /// </summary>
    public void DeleteSaveAndRestart()
    {
        string saveLocation = System.IO.Path.Combine(Application.persistentDataPath, "savefile.json");
        
        if (System.IO.File.Exists(saveLocation))
        {
            System.IO.File.Delete(saveLocation);
            Debug.Log("Save file deleted!");
        }

        RestartGame();
    }

    /// <summary>
    /// Load main menu (if you have one)
    /// </summary>
    public void LoadMainMenu()
    {
        // Unpause the game first
        PauseManager pauseManager = PauseManager.Instance;
        if (pauseManager != null && pauseManager.IsPaused)
        {
            pauseManager.Resume();
        }

        // Reset time scale to normal
        Time.timeScale = 1f;

        // Load main menu scene (adjust scene name as needed)
        SceneManager.LoadScene("MainMenu");
        
        Debug.Log("Loading main menu...");
    }
}