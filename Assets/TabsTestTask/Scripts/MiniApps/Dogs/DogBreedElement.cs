using System;
using DogInfo;
using UnityEngine;
using UnityEngine.UI;

public class DogBreedElement : MonoBehaviour
{
    [SerializeField] private Text breedNameText;
    [SerializeField] private GameObject localPreloader;
    [SerializeField] private Button actionButton;

    private BreedData breedData;
    private Action<BreedData, DogBreedElement> onClickCallback;

    private void Awake()
    {
        actionButton.onClick.AddListener(HandleClick);
        SetLoading(false); // По умолчанию прелоадер скрыт
    }

    public void Setup(int dogIndex, BreedData data, Action<BreedData, DogBreedElement> onClick)
    {
        breedData = data;
        onClickCallback = onClick;
        breedNameText.text = (dogIndex+1).ToString()+"-"+data.attributes.name;
    }

    public void SetLoading(bool isLoading)
    {
        if (localPreloader != null)
        {
            localPreloader.SetActive(isLoading);
        }
        // Отключаем кнопку во время загрузки, чтобы нельзя было спамить кликами
        actionButton.interactable = !isLoading;
    }

    private void HandleClick()
    {
        onClickCallback?.Invoke(breedData, this);
    }
}