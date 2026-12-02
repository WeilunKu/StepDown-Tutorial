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
}
