using UnityEngine;

public class UI_Manager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject gameOverPanel;
    
    // === API === //
    public void ShowPausePanel()
    {
        pausePanel.SetActive(true);
    }

    public void ShowGameOverPanel()
    {
        gameOverPanel.SetActive(true);
    }


    public void HidePausePanel()
    {
        pausePanel.SetActive(false);
    }

    public void HideGameOverPanel()
    {
        gameOverPanel.SetActive(false);
    }
}
