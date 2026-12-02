using UnityEngine;

public class PlatformManager : MonoBehaviour
{
    // Platform Manager

    // Component
    GameManager GM;
    
    TimerMachine timer;
    PlatformSpawner spawner;

    // Private Values
    float spawnInterval;

    // === Life Cycle === \\
    void Awake()
    {
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
        
        timer = GetComponent<TimerMachine>();
        spawner = GetComponentInChildren<PlatformSpawner>();
    }

    void Start()
    {
        spawnInterval = (float)(100 - spawner.frequency) / 100;
    }

    void Update()
    {
        if (GM.gameOver) return;
        
        if (timer.Tip(spawnInterval))
            spawner.Spawn();
    }

}
