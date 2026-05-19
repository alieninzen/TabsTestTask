using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Zenject;

public class EffectsPoolManager : MonoBehaviour
{
    [Header("Pool Containers")]
    [SerializeField] private Transform textPoolContainer;
    [SerializeField] private Transform particlePoolContainer;

    private ClickerConfig config;

    private ObjectPool<FloatingText> floatingTextPool;
    private ObjectPool<ParticleSystem> particlePool;

    private readonly List<FloatingText> activeTexts = new List<FloatingText>();
    private readonly List<ParticleSystem> activeParticles = new List<ParticleSystem>();

    [Inject]
    public void Construct(ClickerConfig config)
    {
        this.config = config;
    }

    private void Awake()
    {
        floatingTextPool = new ObjectPool<FloatingText>(
            createFunc: CreateFloatingTextInstance,
            actionOnGet: OnTakeTextFromPool,
            actionOnRelease: OnReturnTextToPool,
            actionOnDestroy: OnDestroyTextObject,
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 30
        );

        particlePool = new ObjectPool<ParticleSystem>(
            createFunc: CreateParticleInstance,
            actionOnGet: OnTakeParticleFromPool,
            actionOnRelease: OnReturnParticleToPool,
            actionOnDestroy: OnDestroyParticleObject,
            collectionCheck: true,
            defaultCapacity: 5,
            maxSize: 15
        );
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        for (int i = activeTexts.Count - 1; i >= 0; i--)
        {
            if (activeTexts[i] != null)
            {
                floatingTextPool.Release(activeTexts[i]);
            }
        }
        activeTexts.Clear();

        for (int i = activeParticles.Count - 1; i >= 0; i--)
        {
            if (activeParticles[i] != null)
            {
                particlePool.Release(activeParticles[i]);
            }
        }
        activeParticles.Clear();
    }

    public void SpawnFloatingText(string text, Vector3 worldPosition)
    {
        if (config.FloatingTextPrefab == null) return;

        FloatingText fxInstance = floatingTextPool.Get();
        fxInstance.transform.position = worldPosition;

        fxInstance.Play(text, ReleaseFloatingText);
    }

    public void SpawnClickParticles(Vector3? worldPosition)
    {
        if (config.ClickParticles == null || worldPosition == null) return;

        ParticleSystem particleInstance = particlePool.Get();
        particleInstance.transform.position = (Vector3)worldPosition;

        particleInstance.Play(true);

        StartCoroutine(ReturnParticleToPoolWhenFinished(particleInstance));
    }

    private FloatingText CreateFloatingTextInstance()
    {
        Transform parent = textPoolContainer != null ? textPoolContainer : transform;
        return Instantiate(config.FloatingTextPrefab, parent);
    }

    private void OnTakeTextFromPool(FloatingText fx)
    {
        fx.gameObject.SetActive(true);
        activeTexts.Add(fx);
    }

    private void OnReturnTextToPool(FloatingText fx)
    {
        fx.gameObject.SetActive(false);
        activeTexts.Remove(fx);
    }

    private void OnDestroyTextObject(FloatingText fx)
    {
        if (fx != null) Destroy(fx.gameObject);
    }

    private void ReleaseFloatingText(FloatingText fx)
    {
        if (activeTexts.Contains(fx))
        {
            floatingTextPool.Release(fx);
        }
    }

    private ParticleSystem CreateParticleInstance()
    {
        Transform parent = particlePoolContainer != null ? particlePoolContainer : transform;
        return Instantiate(config.ClickParticles, parent);
    }

    private void OnTakeParticleFromPool(ParticleSystem ps)
    {
        ps.gameObject.SetActive(true);
        activeParticles.Add(ps);
    }

    private void OnReturnParticleToPool(ParticleSystem ps)
    {
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.gameObject.SetActive(false);
        activeParticles.Remove(ps);
    }

    private void OnDestroyParticleObject(ParticleSystem ps)
    {
        if (ps != null) Destroy(ps.gameObject);
    }

    private IEnumerator ReturnParticleToPoolWhenFinished(ParticleSystem ps)
    {
        while (ps != null && ps.gameObject.activeInHierarchy && ps.IsAlive(true))
        {
            yield return new WaitForSeconds(0.2f);
        }

        if (ps != null && activeParticles.Contains(ps))
        {
            particlePool.Release(ps);
        }
    }
}