using System.Collections;
using UnityEngine;

public class CoroutineRunner : MonoBehaviour, ICoroutineRunner
{
    public Coroutine StartExtensionCoroutine(IEnumerator routine)
    {
        return StartCoroutine(routine);
    }

    public void StopExtensionCoroutine(Coroutine routine)
    {
        if (routine != null)
        {
            StopCoroutine(routine);
        }
    }
}