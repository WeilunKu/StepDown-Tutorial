using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerInputHandler : MonoBehaviour
{
    // Components
    GameManager GM;
    
    // Inspector Values
    [Header("Player Components")]
    [SerializeField] PlayerMovement movement;

    
    // === Life Cycle === //
    void Awake()
    {
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    
    // === API === //
    public void OnMove(InputAction.CallbackContext ctx)
    {
        Vector2 dir = ctx.ReadValue<Vector2>();
        movement.SetMoveDirection(dir);
    }

    public void OnRestart(InputAction.CallbackContext ctx)
    {
        if (GM.gameOver)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            print("Restart");
        }
    }
}
