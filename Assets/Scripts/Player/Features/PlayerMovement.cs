using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Component
    GameManager GM;
    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sprite;

    // Inspector Values
    [Header("Speed")]
    [SerializeField, Range(0f, 25f)] float speed = 1f;

    // Private Values
    Vector2 moveDir; // Direction
    bool isMoving;


    // === Life Cycle === //
    void Awake()
    {
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();
    }
    
    // === Methods === //
    void AnimationUpdates()
    {
        bool moving = moveDir != Vector2.zero;
        
        if (moving == isMoving) return;
        isMoving = moving;
        
        anim.SetTrigger(moving ? "Move" : "Idle");
        FlipSprite();
    }

    void FlipSprite()
    {
        if (moveDir != Vector2.zero)
            sprite.flipX = moveDir.x < 0;
    }
    
    // === API === //
    public void Movement()
    {
        if (GM.gameOver)
        {
            rb.bodyType = RigidbodyType2D.Static;
            return;
        }
        
        Vector2 movement =
            (moveDir * speed) + (Vector2.up * rb.linearVelocityY);
        
        rb.linearVelocity = movement;
        
        AnimationUpdates();
    }

    public void SetMoveDirection(Vector2 dir)
        => moveDir = dir;
}