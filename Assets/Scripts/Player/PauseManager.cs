using UnityEngine;
using System;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }
    
    private bool isPaused = false;
    
    public event Action<bool> OnPauseStateChanged;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    
    public bool IsPaused => isPaused;
    
    public void Pause()
    {
        if (isPaused) return;
        
        isPaused = true;
        Time.timeScale = 0f;
        OnPauseStateChanged?.Invoke(true);
    }
    
    public void Resume()
    {
        if (!isPaused) return;
        
        isPaused = false;
        Time.timeScale = 1f;
        OnPauseStateChanged?.Invoke(false);
    }
    
    public void TogglePause()
    {
        if (isPaused)
            Resume();
        else
            Pause();
    }
}