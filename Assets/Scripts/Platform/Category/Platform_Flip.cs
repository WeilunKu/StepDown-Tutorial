using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform_Flip : Platform
{
    [SerializeField, Range(0f, 1f)] float delayTime = 0.1f;

    // === Inheritance === //
    protected override void Features()
    {
        base.Features();
        
        audio.PlaySound("Land");
        StartCoroutine(Flip());
        // Invoke(nameof(Flip), delayTime);
    }

    // === Methods === //
    IEnumerator Flip()
    {
        yield return new WaitForSeconds(delayTime);
        player.FallDown();
        audio.PlaySound("Flip");
    }

    void Flip_Invoke()
    {
        player.FallDown();
    }
}
