using System;
using System.Collections.Generic;
using UnityEngine;
using DogInfo;

public class DogApiService
{
    private const string BaseUrl = "https://dogapi.dog/api/v2";
    private readonly IWebRequestQueue _requestQueue;

    public DogApiService(IWebRequestQueue requestQueue)
    {
        _requestQueue = requestQueue;
    }

    public void GetDogBreeds(Action<List<BreedData>> onSuccess, Action<string> onError)
    {
        string url = $"{BaseUrl}/breeds?page[size]=10";

        // Используем фабрику CreateText
        NetworkRequest request = NetworkRequest.CreateText(
            url,
            onSuccessStr: (response) =>
            {
                try
                {
                    var breedList = JsonUtility.FromJson<BreedListResponse>(response);
                    onSuccess?.Invoke(breedList.data);
                }
                catch (Exception ex)
                {
                    onError?.Invoke($"Breed parsing error: {ex.Message}");
                }
            },
            onError: (error) => onError?.Invoke(error)
        );

        _requestQueue.EnqueueRequest(request);
    }

    public void GetDogFact(Action<string> onSuccess, Action<string> onError)
    {
        string url = $"{BaseUrl}/facts?limit=1";

        // Используем фабрику CreateText
        NetworkRequest request = NetworkRequest.CreateText(
            url,
            onSuccessStr: (response) =>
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
                    onError?.Invoke($"Fact parsing error: {ex.Message}");
                }
            },
            onError: (error) => onError?.Invoke(error)
        );

        _requestQueue.EnqueueRequest(request);
    }
}