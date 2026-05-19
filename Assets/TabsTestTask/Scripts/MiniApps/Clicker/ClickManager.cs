using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

public class ClickManager : MonoBehaviour
{
    [Header("UI Counters")]
    [SerializeField] private Text currencyText;
    [SerializeField] private ProgressBar energyProgressBar;

    [Header("Click Button")]
    [SerializeField] private Button clickButton;

    [Header("VFX & Audio")]
    [SerializeField] private AudioSource audioSource;

    private ClickerController clickerController;
    private ClickerConfig config;
    private EffectsPoolManager effectsPoolManager;
    private Vector3? clickPosition = null;
    [Inject]
    public void Construct(
            ClickerController clickerController,
            ClickerConfig config,
            EffectsPoolManager effectsPoolManager)
    {
        this.clickerController = clickerController;
        this.config = config;
        this.effectsPoolManager = effectsPoolManager;
    }

    private void Start()
    {
        // Подписки на контроллер
        clickerController.OnCurrencyChanged += UpdateCurrencyUI;
        clickerController.OnEnergyChanged += UpdateEnergyUI;
        clickerController.OnAutoClickTriggered += PlayVFX; // Автоклик вызывает тот же VFX

        var eventHandler = clickButton.GetComponent<UIEventHandler>();
        if (eventHandler == null)
        {
            eventHandler = clickButton.gameObject.AddComponent<UIEventHandler>();
        }
        eventHandler.OnElementClick += OnButtonPointerClick;
        // Инициализируем стартовый интерфейс
        UpdateCurrencyUI(clickerController.Currency);
        UpdateEnergyUI(clickerController.Energy, config.MaxEnergy);
    }
    private void OnButtonPointerClick(PointerEventData eventData)
    {
        Debug.Log("click");
        if (clickButton != null && !clickButton.interactable) return;
        clickPosition = Helpers.GetClickWorldPositionViaCamera(eventData);
        OnButtonClick();
    }
    private void OnButtonClick()
    {
        // Передаем клик в контроллер
        bool isSuccess = clickerController.HandleClick();
        if (isSuccess)
        {
            PlayVFX();
        }
    }

    private void UpdateCurrencyUI(int currentCurrency)
    {
        currencyText.text = currentCurrency.ToString();
    }

    private void UpdateEnergyUI(int currentEnergy, int maxEnergy)
    {
        energyProgressBar.UpdateProgress(currentEnergy, maxEnergy);
    }

    private void PlayVFX()
    {
        // 4.3 Визуальный отыгрыш самой кнопки (сжатие и возврат масштаба туда-обратно)
        if (clickButton != null)
        {
            clickButton.transform.DOKill();
            clickButton.transform.localScale = Vector3.one;
            // Сжимаем до 0.9 за 0.05 сек, затем возвращаем в 1.0 с легким отскоком
            clickButton.transform.DOScale(0.9f, 0.05f).OnComplete(() =>
            {
                clickButton.transform.DOScale(1.0f, 0.1f).SetEase(Ease.OutBack);
            });
        }
        if (clickPosition != null)
        {
            effectsPoolManager.SpawnClickParticles(clickPosition);
            clickPosition = null;
        }
        // 4.4 Звуковое сопровождение
        if (audioSource != null)
        {
            audioSource.PlayOneShot(config.ClickSound);
        }

        // 4.2 Анимация полета единицы валюты наверх
        SpawnFloatingText();
    }

    private void SpawnFloatingText()
    {
        Vector3 spawnPosition = Helpers.GetRandomPointInRectTransform(clickButton.GetComponent<RectTransform>());
        effectsPoolManager.SpawnFloatingText($"+{config.RewardPerAction}", spawnPosition);
    }

    private void OnDestroy()
    {
        if (clickerController != null)
        {
            clickerController.OnCurrencyChanged -= UpdateCurrencyUI;
            clickerController.OnEnergyChanged -= UpdateEnergyUI;
            clickerController.OnAutoClickTriggered -= PlayVFX;
        }
        clickButton.onClick.RemoveListener(OnButtonClick);
    }
}