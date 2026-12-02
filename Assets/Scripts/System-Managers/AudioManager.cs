using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Inspector
    public Sound[] sounds;

    // Components
    GameManager GM;
    
    // Private Values
    Sound bgm;
    
    // === Life Cycle === //
    void Awake()
    {
        Initialize();
        
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Start()
    {
        // Sounds
        bgm = GetSound("BGM");
        
        // Logics
        PlaySound("BGM");
    }

    void Update()
    {
        if (bgm.source.isPlaying && GM.gameOver)
            StopSound("BGM");
    }
    
    
    // === Methods === //
    void Initialize()
    {
        foreach (Sound snd in sounds)
        {
            snd.source = gameObject.AddComponent<AudioSource>();
            AudioSource source = snd.source;
            
            source.clip = snd.clip;
            source.volume = snd.volume;
            source.pitch = snd.pitch;
            source.loop = snd.loop;
        }
    }
    
    Sound GetSound(string name)
    {
        Sound snd = Array.Find(sounds, sound => sound.name.Equals(name));

        if (snd.source is not null)
            return snd;
        
        print($"Sound {name} not found");
        return null;
    }

    
    // === API === //
    public void PlaySound(string name)
    {
        Sound snd = GetSound(name);
        snd?.source.Play();
    }

    public void StopSound(string name)
    {
        Sound snd = GetSound(name);
        snd?.source.Stop();
    }
}
