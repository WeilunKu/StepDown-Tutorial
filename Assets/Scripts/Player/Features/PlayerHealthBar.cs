using System;
using UnityEngine;

public class PlayerHealthBar : MonoBehaviour
{
    // inspector Values
    public GameObject[] healthPoints;
    
    // Hiding
    [HideInInspector]
    public int maxHealth, currHealth;

    // Components
    GameManager GM;
    
    
    // === Life Cycle === //
    void Awake()
    {
        Initialize();
        
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        if (currHealth <= 0)
        {
            GM.gameOver = true;
        }
    }


    // === Methods === //
    void Initialize()
    {
        currHealth = healthPoints.Length;
        maxHealth = healthPoints.Length;
    }
}
