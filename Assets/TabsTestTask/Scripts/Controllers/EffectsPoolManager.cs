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

    // Кеш для быстрого поиска активных эффектов, если понадобится
    private readonly List<FloatingText> activeTexts = new List<FloatingText>();

    [Inject]
    public void Construct(ClickerConfig config)
    {
        this.config = config;
    }

    private void Awake()
    {
        // Инициализируем пул для взлетающего текста
        floatingTextPool = new ObjectPool<FloatingText>(
            createFunc: CreateFloatingTextInstance,
            actionOnGet: OnTakeTextFromPool,
            actionOnRelease: OnReturnTextToPool,
            actionOnDestroy: OnDestroyTextObject,
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 30
        );
    }

    // --- ПУБЛИЧНЫЙ ИНТЕРФЕЙС ДЛЯ СПАВНА ЭФФЕКТОВ ---

    /// <summary>
    /// Спавнит взлетающий текст в указанной мировой позиции
    /// </summary>
    public void SpawnFloatingText(string text, Vector3 worldPosition)
    {
        if (config.FloatingTextPrefab == null) return;

        FloatingText fxInstance = floatingTextPool.Get();
        fxInstance.transform.position = worldPosition;

        // Передаем текст и колбэк возврата в этот менеджер
        fxInstance.Play(text, ReleaseFloatingText);
    }

    // --- ВНУТРЕННИЕ МЕТОДЫ УПРАВЛЕНИЯ ПУЛОМ ТЕКСТА ---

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
        if (fx != null)
        {
            Destroy(fx.gameObject);
        }
    }

    private void ReleaseFloatingText(FloatingText fx)
    {
        floatingTextPool.Release(fx);
    }
}