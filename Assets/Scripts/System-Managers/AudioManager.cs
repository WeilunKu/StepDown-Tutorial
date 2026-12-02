using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public Sound[] sounds;

    void Awake()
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

    void Start()
    {
        PlaySound("BGM");
    }
    
    // === API === //
    public void PlaySound(string name)
    {
        Sound snd = Array.Find(sounds, sound => sound.name.Equals(name));
        
        if (snd.source is null)
            Debug.LogWarning($"sound: {name} was not found");

        if (snd?.source is not null)
            snd?.source.Play();
    }
}
