using System;
using UnityEngine;

public class Platform_Spike : Platform
{
    // Components
    PlayerHurt hurt;
    
    // Inspector Values
    [SerializeField, Range(1, 10)] int damage = 1;

    // === Inheritance === //
    protected override void Features()
    {
        // Components
        hurt = player.GetComponent<PlayerHurt>();
        
        // Logics
        hurt.Hurt(damage);
        // audio.PlayEffect(audio.hurtOnSpikeClip);
    }
}

