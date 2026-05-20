using UnityEngine;
using UnityEngine.UI;
using WeatherInfo; 
using Zenject;

public class WeatherView : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Image weatherIcon;
    [SerializeField] private Text weatherInfoText;

    private WeatherController _controller;
    private GlobalPreloader _globalPreloader;

    [Inject]
    public void Construct(WeatherController controller, GlobalPreloader globalPreloader)
    {
        _controller = controller;
        _globalPreloader = globalPreloader;
    }


    private void OnEnable()
    {
        if(weatherIcon != null)
        {
            weatherIcon.gameObject.SetActive(false);
        }

        _controller.OnWeatherUpdated += UpdateWeatherUI;
        _controller.OnWeatherLoadError += HandleError;

        if (_globalPreloader != null)
        {
            _globalPreloader.Show(transform);
        }

        if (weatherInfoText != null)
        {
            weatherInfoText.text = "Loading weather...";
        }
    }

    private void OnDisable()
    {
        _controller.OnWeatherUpdated -= UpdateWeatherUI;
        _controller.OnWeatherLoadError -= HandleError;

        if (_globalPreloader != null && _globalPreloader.transform.parent == transform)
        {
            _globalPreloader.Hide();
        }
    }


    private void UpdateWeatherUI(WeatherPeriod period, Sprite iconSprite)
    {
        if (_globalPreloader != null && _globalPreloader.transform.parent == transform)
        {
            _globalPreloader.Hide();
        }

        if (weatherInfoText != null)
        {
            string dayName = period.name.ToUpper();
            string temperature = $"{period.temperature}{period.temperatureUnit}".ToUpper();
            weatherInfoText.text = $"<color=white>{dayName}</color>\n<color=#00D2FF>{temperature}</color>";
        }

        if (weatherIcon != null && iconSprite != null)
        {
            weatherIcon.sprite = iconSprite;
            weatherIcon.gameObject.SetActive(true);
        }
        Debug.Log("weather updated");
    }

    private void HandleError(string error)
    {
        if (_globalPreloader != null && _globalPreloader.transform.parent == transform)
        {
            _globalPreloader.Hide();
        }

        if (weatherInfoText != null)
        {
            weatherInfoText.text = "Failed to load weather.";
        }

        Debug.LogError($"[Weather UI Error]: {error}");
    }
}