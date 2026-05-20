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

    public event Action<WeatherPeriod, Sprite> OnWeatherUpdated;
    public event Action<string> OnWeatherLoadError;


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
        _navigationController.OnTabChanged += HandleTabChanged;
    }

    public void Dispose()
    {
        _navigationController.OnTabChanged -= HandleTabChanged;
        StopPolling();
    }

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

    private void StartPolling()
    {
        StopPolling();
        _pollingCoroutine = _coroutineRunner.StartExtensionCoroutine(WeatherPollingRoutine());
    }

    private void StopPolling()
    {
        var runnerComponent = _coroutineRunner as MonoBehaviour;
        if (runnerComponent!=null && _coroutineRunner != null && _pollingCoroutine != null)
        {
            _coroutineRunner.StopExtensionCoroutine(_pollingCoroutine);
            _pollingCoroutine = null;
        }
    }

    private IEnumerator WeatherPollingRoutine()
    {
        while (true)
        {
            _apiService.GetWeatherForecast(
                onSuccess: (period) =>
                {
                    _apiService.DownloadWeatherIcon(
                            period.icon,
                            onSuccess: (sprite) =>
                            {
                                OnWeatherUpdated?.Invoke(period, sprite);
                            },
                            onError: (error) =>
                            {
                                OnWeatherLoadError?.Invoke($"Icon error: {error}");
                            }
                        );
                },
                onError: (error) =>
                {
                    OnWeatherLoadError?.Invoke($"Forecast error: {error}");
                }
            );

            yield return new WaitForSeconds(5f);
        }
    }
}