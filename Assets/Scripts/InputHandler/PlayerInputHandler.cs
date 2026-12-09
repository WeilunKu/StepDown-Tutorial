using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerInputHandler : MonoBehaviour
{
    // Components
    PlayerMovement movement;
    
    // === Life Cycle === //
    void Awake()
    {
        movement = GetComponentInParent<PlayerMovement>();
    }

    
    // === API === //
    public void OnMove(InputAction.CallbackContext ctx)
    {
        Vector2 dir = ctx.ReadValue<Vector2>();
        movement.SetMoveDirection(dir);
    }
}
