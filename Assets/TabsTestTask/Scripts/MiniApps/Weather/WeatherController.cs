using System;
using System.Collections;
using UnityEngine;
using WeatherInfo; 
using Zenject;

public class WeatherController : IInitializable, IDisposable
{
    private readonly WeatherApiService _apiService;
    private readonly NavigationController _navigationController;
    private readonly ICoroutineRunner _coroutineRunner;

    private Coroutine _pollingCoroutine;

    // События для UI представления (WeatherView)
    public event Action<WeatherPeriod> OnWeatherUpdated;
    public event Action<string> OnWeatherLoadError;

    // Инжектим зависимости через конструктор
    public WeatherController(
        WeatherApiService apiService,
        NavigationController navigationController,
        ICoroutineRunner coroutineRunner)
    {
        _apiService = apiService;
        _navigationController = navigationController;
        _coroutineRunner = coroutineRunner;
    }

    public void Initialize()
    {
        // Подписываемся на смену вкладок в системе навигации
        _navigationController.OnTabChanged += HandleTabChanged;
    }

    public void Dispose()
    {
        // Обязательно отписываемся при уничтожении контекста, чтобы избежать утечек памяти
        _navigationController.OnTabChanged -= HandleTabChanged;
        StopPolling();
    }

    /// <summary>
    /// Реагирует на переключение вкладок в игре.
    /// </summary>
    private void HandleTabChanged(TabType activeTab)
    {
        if (activeTab == TabType.Weather)
        {
            StartPolling();
        }
        else
        {
            StopPolling();
        }
    }

    /// <summary>
    /// Запускает бесконечный цикл запросов погоды.
    /// </summary>
    private void StartPolling()
    {
        StopPolling(); // На всякий случай гасим старый запуск перед новым
        _pollingCoroutine = _coroutineRunner.StartExtensionCoroutine(WeatherPollingRoutine());
    }

    /// <summary>
    /// Останавливает генерацию новых запросов погоды.
    /// </summary>
    private void StopPolling()
    {
        if (_pollingCoroutine != null)
        {
            _coroutineRunner.StopExtensionCoroutine(_pollingCoroutine);
            _pollingCoroutine = null;
        }
    }

    /// <summary>
    /// Корутина-таймер, которая пушит запросы в очередь раз в 5 секунд.
    /// </summary>
    private IEnumerator WeatherPollingRoutine()
    {
        while (true)
        {
            // Отправляем запрос в общую очередь
            _apiService.GetWeatherForecast(
                onSuccess: (period) => OnWeatherUpdated?.Invoke(period),
                onError: (error) => OnWeatherLoadError?.Invoke(error)
            );

            // Ждем строго 5 секунд реального времени перед следующей итерацией
            yield return new WaitForSeconds(5f);
        }
    }
}