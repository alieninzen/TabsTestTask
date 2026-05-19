using System;
using UnityEngine;
using WeatherInfo;

public class WeatherApiService
{
    private const string BaseUrl = "https://api.weather.gov/gridpoints/TOP/32,81/forecast";
    private readonly IWebRequestQueue _requestQueue;

    public WeatherApiService(IWebRequestQueue requestQueue)
    {
        _requestQueue = requestQueue;
    }

    // 1. Запрос JSON-а (Используем фабрику CreateText)
    public void GetWeatherForecast(Action<WeatherPeriod> onSuccess, Action<string> onError)
    {
        NetworkRequest request = NetworkRequest.CreateText(
            BaseUrl,
            onSuccessStr: (response) =>
            {
                try
                {
                    var weatherData = JsonUtility.FromJson<WeatherResponse>(response);
                    if (weatherData?.properties?.periods != null && weatherData.properties.periods.Count > 0)
                    {
                        onSuccess?.Invoke(weatherData.properties.periods[0]);
                    }
                    else
                    {
                        onError?.Invoke("Weather periods are empty.");
                    }
                }
                catch (Exception ex)
                {
                    onError?.Invoke($"Weather parsing error: {ex.Message}");
                }
            },
            onError: (error) => onError?.Invoke(error)
        );

        _requestQueue.EnqueueRequest(request);
    }

    // 2. Запрос картинки (Используем обычный конструктор на байтах)
    public void DownloadWeatherIcon(string url, Action<Sprite> onSuccess, Action<string> onError)
    {
        if (string.IsNullOrEmpty(url))
        {
            onError?.Invoke("Icon URL is null or empty.");
            return;
        }

        NetworkRequest request = new NetworkRequest(
            url,
            onSuccess: (byteData) =>
            {
                try
                {
                    Texture2D texture = new Texture2D(2, 2);
                    if (texture.LoadImage(byteData))
                    {
                        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                        onSuccess?.Invoke(sprite);
                    }
                    else
                    {
                        onError?.Invoke("Failed to load texture from raw bytes.");
                    }
                }
                catch (Exception ex)
                {
                    onError?.Invoke($"Icon conversion error: {ex.Message}");
                }
            },
            onError: (error) => onError?.Invoke(error)
        );

        _requestQueue.EnqueueRequest(request);
    }
}