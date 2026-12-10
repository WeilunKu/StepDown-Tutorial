using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Component
    new AudioManager audio;
    
    // Hiding
    [HideInInspector] public bool gameOver;
    [HideInInspector] public GameState currentState;
    
    // Inspector Values
    [SerializeField] PlayerHealthBar healthBar;
    [SerializeField] UI_Manager UI;
    
    void Awake()
    {
        audio = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        
        currentState = GameState.Gameplay;
        Time.timeScale = 1f;
    }
    
    
    // === API === //
    public void PauseGame()
    {
        SwitchState(GameState.Pause);
        UI.ShowPausePanel();
        
        audio.StopSound("BGM");
    }

    public void ResumeGame()
    {
        SwitchState(GameState.Gameplay);
        UI.HidePausePanel();
        
        audio.PlaySound("BGM");
    }

    public void ExitGame()
    {
        Application.Quit();
        print("Exit Game");
    }


    public void GameOverUI()
    {
        UI.ShowGameOverPanel();
    }

    public void RestartGameUI()
    {
        UI.HideGameOverPanel();
    }
    
    
    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }
    
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
    
    
    // === Method === //
    void SwitchState(GameState newState)
    {
        currentState = newState;

        switch (currentState)
        {
            case GameState.Gameplay:
                Time.timeScale = 1f;
                break;
            
            case GameState.Pause:
                Time.timeScale = 0f;
                break;
        }
    }
}
