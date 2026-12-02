using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Components
    new AudioManager audio;
    GameManager GM;
    
    Destroyer destroyer;
    PlayerMovement move;
    PlayerHurt hurt;
    
    // Private Values
    int ceilingDamage;
    
    // Hiding
    [HideInInspector] public GameObject currPlatform;

    
    // === Life Cycle === //
    void Awake()
    {
        audio = GameObject.FindWithTag("AudioManager").GetComponent<AudioManager>();
        GM = GameObject.FindWithTag("GameManager").GetComponent<GameManager>();
        
        destroyer = GetComponent<Destroyer>();
        move = GetComponent<PlayerMovement>();
        hurt = GetComponent<PlayerHurt>();
    }
    
    void Update()
    {
        destroyer.DestroyAtHeight(isPositive: false);
    }
    
    void FixedUpdate()
    {
        move.Movement();
    }

    void OnDisable()
    {
        Losing();
    }

    // void OnDestroy()
    // {
    //     Losing();
    // }

    // Event
    void OnCollisionEnter2D(Collision2D other)
    {
        GameObject otherObject = other.gameObject;
        if (otherObject.CompareTag("Ceiling"))
        {
            ceilingDamage = otherObject.GetComponent<CeilingSpike>().GetDamage();

            // Logics
            hurt.Hurt(ceilingDamage);
            FallDown();
            audio.PlaySound("Hurt-Ceiling");
        }
    }

    // === Methods === //
    void Losing()
    {
        GM.gameOver = true;
        audio?.PlaySound("Yell");
    }
    
    // === API === //
    public void FallDown()
    {
        BoxCollider2D pltCollider
            = currPlatform.GetComponent<BoxCollider2D>();
        
        pltCollider.enabled = false;
    }
}
