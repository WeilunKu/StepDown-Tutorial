using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerInputHandler : MonoBehaviour
{
    // Components
    GameManager GM;
    
    PlayerMovement movement;
    
    // === Life Cycle === //
    void Awake()
    {
        GM = GameObject.FindWithTag("GameManager").GetComponent<GameManager>();
        
        movement = GetComponentInParent<PlayerMovement>();
    }

    
    // === API === //
    public void OnMove(InputAction.CallbackContext ctx)
    {
        Vector2 dir = ctx.ReadValue<Vector2>();
        movement.SetMoveDirection(dir);
    }

    public void OnPause(InputAction.CallbackContext ctx)
    {
        print("OnPause");
        
        switch (GM.currentState)
        {
            case GameState.Pause:
                GM.ResumeGame();
                break;
            
            case GameState.Gameplay:
                GM.PauseGame();
                break;
        }
    }
}
