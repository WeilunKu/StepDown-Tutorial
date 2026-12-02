using System;
using UnityEngine;

public class PlatformController : MonoBehaviour
{
    // Components
    GameManager GM;
    
    PlatformRise rise;
    Destroyer destroyer;
    
    // === Life Cycle === //
    void Awake()
    {
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
        
        rise = GetComponent<PlatformRise>();
        destroyer = GetComponent<Destroyer>();
    }

    void Update()
    {
        // platform rise
        if (!GM.gameOver)
        {
            rise.Rising();
        }
        
        // platform destroyed
        destroyer.DestroyAtHeight(isPositive: true);
    }
}
