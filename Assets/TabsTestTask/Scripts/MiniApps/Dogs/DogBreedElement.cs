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
        SetLoading(false);
    }

    public void Setup(int dogIndex, BreedData data, Action<BreedData, DogBreedElement> onClick)
    {
        breedData = data;
        onClickCallback = onClick;
        breedNameText.text = $"<color=#00D1E4>{dogIndex + 1}</color>   <color=white>{data.attributes.name}</color>";
    }

    public void SetLoading(bool isLoading)
    {
        if (localPreloader != null)
        {
            localPreloader.SetActive(isLoading);
        }
        actionButton.interactable = !isLoading;
    }

    private void HandleClick()
    {
        onClickCallback?.Invoke(breedData, this);
    }
}