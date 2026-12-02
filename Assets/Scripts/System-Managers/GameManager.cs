using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [HideInInspector] public bool gameOver;
    
    [SerializeField] PlayerHealthBar healthBar;

    new AudioManager audio;

    void Awake()
    {
        audio = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }

    private void Update()
    {
        if (gameOver)
        {
            if (healthBar.currHealth <= 0)
            {
                print("Game Over with Health");
                // audio.PlaySound("");
            }
            else
            {
                audio.PlaySound("Yell");
            }
        }
    }
}
