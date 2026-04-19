using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject menuCanvas;

    void Start()
    {
        menuCanvas.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            bool opening = !menuCanvas.activeSelf;
            menuCanvas.SetActive(opening);

            if (PauseManager.Instance != null)
            {
                if (opening)
                    PauseManager.Instance.Pause();
                else
                    PauseManager.Instance.Resume();
            }
        }
    }
}