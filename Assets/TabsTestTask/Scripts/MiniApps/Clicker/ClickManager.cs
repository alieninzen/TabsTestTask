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

    [Header("Audio")]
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
        clickerController.OnCurrencyChanged += UpdateCurrencyUI;
        clickerController.OnEnergyChanged += UpdateEnergyUI;
        clickerController.OnAutoClickTriggered += PlayVFX;

        var eventHandler = clickButton.GetComponent<UIEventHandler>();
        if (eventHandler == null)
        {
            eventHandler = clickButton.gameObject.AddComponent<UIEventHandler>();
        }
        eventHandler.OnElementClick += OnButtonPointerClick;
        UpdateCurrencyUI(clickerController.Currency);
        UpdateEnergyUI(clickerController.Energy, config.MaxEnergy);
    }
    private void OnButtonPointerClick(PointerEventData eventData)
    {
        if (clickButton != null && !clickButton.interactable) return;
        clickPosition = Helpers.GetClickWorldPositionViaCamera(eventData);
        OnButtonClick();
    }
    private void OnButtonClick()
    {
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
        if (clickButton != null)
        {
            clickButton.transform.DOKill();
            clickButton.transform.localScale = Vector3.one;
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

        if (audioSource != null&&audioSource.gameObject.activeInHierarchy)
        {
            audioSource.PlayOneShot(config.ClickSound);
        }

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