using System;
using System.Collections.Generic;
using DogInfo;

public class DogListController
{
    private readonly DogApiService apiService;

    public event Action<List<BreedData>> OnBreedsLoaded;
    public event Action<string, DogBreedElement> OnFactReceived;
    public event Action<string> OnGlobalError;
    public event Action<string, DogBreedElement> OnLocalError;

    public DogListController(DogApiService apiService)
    {
        this.apiService = apiService;
    }

    /// <summary>
    /// Загрузка всей вкладки (использует общий прелоадер)
    /// </summary>
    public void HandleTabOpened()
    {
        apiService.GetDogBreeds(
            onSuccess: (breeds) => OnBreedsLoaded?.Invoke(breeds),
            onError: (error) => OnGlobalError?.Invoke(error)
        );
    }

    /// <summary>
    /// Загрузка факта для конкретной собаки (включает локальный прелоадер)
    /// </summary>
    public void HandleBreedSelected(BreedData breed, DogBreedElement element)
    {
        apiService.GetDogFact(
            onSuccess: (fact) =>
            {
                string fullMessage = $"<b>{breed.attributes.name}</b>\n\n{fact}";
                OnFactReceived?.Invoke(fullMessage, element);
            },
            onError: (error) => OnLocalError?.Invoke(error, element)
        );
    }
}