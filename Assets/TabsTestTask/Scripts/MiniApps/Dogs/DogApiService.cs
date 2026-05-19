using System;
using System.Collections.Generic;
using UnityEngine;
using DogInfo;

public class DogApiService
{
    private const string BaseUrl = "https://dogapi.dog/api/v2";
    private readonly IWebRequestQueue _requestQueue;

    // Инжектим нашу очередь запросов через конструктор
    public DogApiService(IWebRequestQueue requestQueue)
    {
        _requestQueue = requestQueue;
    }

    /// <summary>
    /// Запрашивает список из 10 пород (страница 1, лимит 10)
    /// </summary>
    public void GetDogBreeds(Action<List<BreedData>> onSuccess, Action<string> onError)
    {
        string url = $"{BaseUrl}/breeds?page[size]=10";

        // Создаем объект NetworkRequest в соответствии с твоим классом
        NetworkRequest request = new NetworkRequest(
            url,
            onSuccess: (response) =>
            {
                try
                {
                    var breedList = JsonUtility.FromJson<BreedListResponse>(response);
                    onSuccess?.Invoke(breedList.data);
                }
                catch (Exception ex)
                {
                    onError?.Invoke($"Parsing error: {ex.Message}");
                }
            },
            onError: (error) => onError?.Invoke(error)
        );

        // Передаем его в очередь
        _requestQueue.EnqueueRequest(request);
    }

    /// <summary>
    /// Запрашивает случайный факт. 
    /// </summary>
    public void GetDogFact(Action<string> onSuccess, Action<string> onError)
    {
        string url = $"{BaseUrl}/facts?limit=1";

        // Создаем объект NetworkRequest в соответствии с твоим классом
        NetworkRequest request = new NetworkRequest(
            url,
            onSuccess: (response) =>
            {
                try
                {
                    var factResponse = JsonUtility.FromJson<FactResponse>(response);
                    if (factResponse.data != null && factResponse.data.Count > 0)
                    {
                        onSuccess?.Invoke(factResponse.data[0].attributes.body);
                    }
                    else
                    {
                        onError?.Invoke("No facts found in response.");
                    }
                }
                catch (Exception ex)
                {
                    onError?.Invoke($"Parsing error: {ex.Message}");
                }
            },
            onError: (error) => onError?.Invoke(error)
        );

        // Передаем его в очередь
        _requestQueue.EnqueueRequest(request);
    }
}