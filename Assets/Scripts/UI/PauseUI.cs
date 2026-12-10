using System;
using UnityEngine;

public class PauseUI : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;
    
    
    // === Life Cycle === //
    void Start()
    {
        
    }
    
    
    // === API ===//
    public void Show()
    {
        pausePanel.SetActive(true);
    }
    
    public void Hide()
    {
        pausePanel.SetActive(false);
    }

    public void ExitGame()
    {
        Application.Quit();
        print("Exit Game");
    }
}
