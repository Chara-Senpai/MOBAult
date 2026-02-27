using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stunnable : MonoBehaviour
{
     public bool IsStunned { get; private set; }

    private Coroutine stunRoutine;

    public void Stun(float duration)
    {
        // Restart stun instead of stacking forever
        if (stunRoutine != null)
            StopCoroutine(stunRoutine);

        stunRoutine = StartCoroutine(StunCoroutine(duration));
    }

    private IEnumerator StunCoroutine(float duration)
    {
        IsStunned = true;

        yield return new WaitForSeconds(duration);

        IsStunned = false;
        stunRoutine = null;
    }
}
