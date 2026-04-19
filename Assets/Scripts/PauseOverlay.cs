using UnityEngine;

public class PauseOverlay : MonoBehaviour
{
    [SerializeField] private GameObject overlayPanel;

    private void Awake()
    {
        if (overlayPanel != null)
            overlayPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (PauseManager.Instance != null)
            PauseManager.Instance.OnPauseStateChanged += OnPauseStateChanged;
    }

    private void OnDisable()
    {
        if (PauseManager.Instance != null)
            PauseManager.Instance.OnPauseStateChanged -= OnPauseStateChanged;
    }

    private void OnPauseStateChanged(bool isPaused)
    {
        if (overlayPanel != null)
            overlayPanel.SetActive(isPaused);
    }
}
