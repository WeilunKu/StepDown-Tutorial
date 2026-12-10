using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [HideInInspector] public bool gameOver;
    [SerializeField] PlayerHealthBar healthBar;
    new AudioManager audio;

    public GameState currentState;
    
    [SerializeField] PauseUI pausePanel;
    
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
        pausePanel.Show();
        
        audio.StopSound("BGM");
    }

    public void ResumeGame()
    {
        SwitchState(GameState.Gameplay);
        pausePanel.Hide();
        
        audio.PlaySound("BGM");
    }

    public void ExitGame()
    {
        Application.Quit();
        print("Exit Game");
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
