using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Platform_Flip : Platform
{
    [SerializeField, Range(0f, 1f)] float delayTime = 0.1f;

    protected override void Features()
    {
        base.Features();
        
        Invoke(nameof(Flip), delayTime);
    }

    void Flip()
    {
        player.FallDown();
    }
}
