using System;
using System.Collections;
using UnityEngine;
using Zenject;

public class ClickerController : IInitializable, IDisposable
{
    private readonly ClickerConfig config;
    private readonly ICoroutineRunner coroutineRunner;
    private readonly NavigationController navigationController;

    private Coroutine autoClickCoroutine;
    private Coroutine energyRecoveryCoroutine;

    // Состояние (бывшая Модель)
    public int Currency { get; private set; }
    public int Energy { get; private set; }

    // События для View
    public event Action<int> OnCurrencyChanged;
    public event Action<int, int> OnEnergyChanged; // Передает current и max
    public event Action OnAutoClickTriggered; // Сигнал для View, чтобы запустить VFX при автоклике

    public ClickerController(
        ClickerConfig config,
        ICoroutineRunner coroutineRunner,
        NavigationController navigationController)
    {
        this.config = config;
        this.coroutineRunner = coroutineRunner;
        this.navigationController = navigationController;

        Energy = config.MaxEnergy; // Изначально максимум энергии
    }

    public void Initialize()
    {
        // Подписываемся на навигацию, чтобы автоклик работал ТОЛЬКО на вкладке кликера
        navigationController.OnTabChanged += HandleTabChanged;

        // Запускаем корутины
        StartLoop();
    }

    public bool HandleClick()
    {
        if (ConsumeEnergy(config.CostPerAction))
        {
            AddCurrency(config.RewardPerAction);
            return true; // Успешный клик
        }
        return false; // Не хватило энергии
    }

    private void AddCurrency(int amount)
    {
        Currency += amount;
        OnCurrencyChanged?.Invoke(Currency);
    }

    private bool ConsumeEnergy(int amount)
    {
        if (Energy >= amount)
        {
            Energy -= amount;
            OnEnergyChanged?.Invoke(Energy, config.MaxEnergy);
            return true;
        }
        return false;
    }

    private void RestoreEnergy(int amount)
    {
        Energy = Math.Min(Energy + amount, config.MaxEnergy);
        OnEnergyChanged?.Invoke(Energy, config.MaxEnergy);
    }

    private void HandleTabChanged(TabType activeTab)
    {
        if (activeTab == TabType.Clicker)
        {
            StartLoop();
        }
        else
        {
            if (config.PassiveIncomeOnlyIfTabActive)
            {
                StopLoop();
            } 
        }
    }

    private void StartLoop()
    {
        if (autoClickCoroutine == null)
            autoClickCoroutine = coroutineRunner.StartExtensionCoroutine(AutoClickRoutine());

        if (energyRecoveryCoroutine == null)
            energyRecoveryCoroutine = coroutineRunner.StartExtensionCoroutine(EnergyRecoveryRoutine());
    }

    private void StopLoop()
    {
        if (coroutineRunner == null || (coroutineRunner is MonoBehaviour monoBehavior && monoBehavior == null))
        {
            autoClickCoroutine = null;
            energyRecoveryCoroutine = null;
            return;
        }

        if (autoClickCoroutine != null)
        {
            coroutineRunner.StopExtensionCoroutine(autoClickCoroutine);
            autoClickCoroutine = null;
        }

        if (energyRecoveryCoroutine != null)
        {
            coroutineRunner.StopExtensionCoroutine(energyRecoveryCoroutine);
            energyRecoveryCoroutine = null;
        }
    }

    private IEnumerator AutoClickRoutine()
    {
        var wait = new WaitForSeconds(config.AutoClickInterval);
        while (true)
        {
            yield return wait;

            if (ConsumeEnergy(config.CostPerAction))
            {
                AddCurrency(config.RewardPerAction);
                OnAutoClickTriggered?.Invoke(); // Говорим View: "Проиграй анимацию тапа"
            }
        }
    }

    private IEnumerator EnergyRecoveryRoutine()
    {
        var wait = new WaitForSeconds(config.EnergyRecoveryInterval);
        while (true)
        {
            yield return wait;
            RestoreEnergy(config.EnergyRecoveryAmount);
        }
    }

    public void Dispose()
    {
        navigationController.OnTabChanged -= HandleTabChanged;
        StopLoop();
    }
}