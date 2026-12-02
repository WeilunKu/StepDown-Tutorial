using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerInputHandler : MonoBehaviour
{
    // Components
    GameManager GM;
    Animator anim;
    
    PlayerMovement movement;
    
    // === Life Cycle === //
    void Awake()
    {
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
        anim = GetComponentInParent<PlayerController>()
            .GetComponentInChildren<Animator>();
        
        movement = GetComponentInParent<PlayerMovement>();
    }

    
    // === API === //
    public void OnMove(InputAction.CallbackContext ctx)
    {
        Vector2 dir = ctx.ReadValue<Vector2>();
        movement.SetMoveDirection(dir);

        if (ctx.performed)
        {
            anim.SetTrigger("Move");
        }
        else if (ctx.canceled)
        {
            anim.SetTrigger("Idle");
        }
    }
}
