using UnityEngine;
using UnityEngine.Pool;

public class PoolableEffect : MonoBehaviour
{
    private IObjectPool<GameObject> originPool;

    public void SetPool(IObjectPool<GameObject> pool) => originPool = pool;

    // Вызывается автоматически, если на объекте есть ParticleSystem 
    // и в настройках системы Stop Action стоит 'Callback'
    private void OnParticleSystemStopped()
    {
        ReturnToPool();
    }

    public void ReturnToPool()
    {
        if (gameObject.activeSelf) originPool.Release(gameObject);
    }
}