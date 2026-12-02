using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [HideInInspector] public bool gameOver;

    void Update()
    {
        if (gameOver)
            print("Game Over");
    }
}
