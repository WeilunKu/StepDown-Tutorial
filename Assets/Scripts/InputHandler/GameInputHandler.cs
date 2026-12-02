using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameInputHandler : MonoBehaviour
{
    // Components
    GameManager GM;

    void Awake()
    {
        GM = GetComponentInParent<GameManager>();
    }

    public void OnRestart(InputAction.CallbackContext ctx)
    {
        if (!GM.gameOver) return;
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        print("Restart");
        
    }
}
