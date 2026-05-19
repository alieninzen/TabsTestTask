using System.Collections;
using UnityEngine;

public interface ICoroutineRunner
{
    Coroutine StartExtensionCoroutine(IEnumerator routine);
    void StopExtensionCoroutine(Coroutine routine);
}