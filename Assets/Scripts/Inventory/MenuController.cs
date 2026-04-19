using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject menuCanvas;
    private PauseManager pauseManager;

    void Start()
    {
        menuCanvas.SetActive(false);
        pauseManager = PauseManager.Instance;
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
}