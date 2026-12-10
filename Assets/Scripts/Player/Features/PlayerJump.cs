using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    // Components
    Rigidbody2D rb;
    Animator anim;

    // Inspector
    [SerializeField, Range(1f, 20f)]
    float speed = 1f;

    // === Life cycle === //
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
    }

    // === API === \\
    public void Jump()
    {
        rb.linearVelocity = Vector2.up * speed;
        // rb.AddForceY(speed, ForceMode2D.Impulse);
        
        anim.SetTrigger("Jump");
    }
}
