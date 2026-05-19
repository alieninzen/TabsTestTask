using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DogInfo; 
using Zenject;

public class DogManager : MonoBehaviour
{
    [Header("Layout")]
    [SerializeField] private Transform listContainer;
    [SerializeField] private GameObject breedElementPrefab; // Префаб с компонентом DogBreedElement

    [Header("Preloaders")]
    [SerializeField] private GameObject globalPreloader; // Общий прелоадер на всю вкладку

    [Header("Popup UI")]
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private Text popupText;
    [SerializeField] private Button closePopupButton;

    private DogListController controller;
    private readonly List<DogBreedElement> spawnedElements = new List<DogBreedElement>();

    [Inject]
    public void Construct(DogListController controller)
    {
        this.controller = controller;
    }

    private void Awake()
    {
    //    closePopupButton.onClick.AddListener(HidePopup);
       // popupPanel.SetActive(false);
        if (globalPreloader != null) globalPreloader.SetActive(false);
    }

    private void OnEnable()
    {
        // 1. Включаем ОБЩИЙ прелоадер, так как пошла загрузка списка
        if (globalPreloader != null) globalPreloader.SetActive(true);

        controller.OnBreedsLoaded += DisplayBreeds;
        controller.OnFactReceived += ShowPopup;
        controller.OnGlobalError += HandleGlobalError;
        controller.OnLocalError += HandleLocalError;

        controller.HandleTabOpened();
    }

    private void OnDisable()
    {
        controller.OnBreedsLoaded -= DisplayBreeds;
        controller.OnFactReceived -= ShowPopup;
        controller.OnGlobalError -= HandleGlobalError;
        controller.OnLocalError -= HandleLocalError;

        ClearList();
    }

    private void DisplayBreeds(List<BreedData> breeds)
    {
        // Выключаем ОБЩИЙ прелоадер — список успешно прилетел
        if (globalPreloader != null) globalPreloader.SetActive(false);
        ClearList();
        var dogIndex = 0;
        foreach (var breed in breeds)
        {
            GameObject obj = Instantiate(breedElementPrefab, listContainer);
            DogBreedElement element = obj.GetComponent<DogBreedElement>();

            if (element != null)
            {
                element.Setup(dogIndex, breed, OnElementClicked);
                spawnedElements.Add(element);
                dogIndex++;
            }
        }
    }

    private void OnElementClicked(BreedData breed, DogBreedElement element)
    {
      
        // 2. Включаем ЛОКАЛЬНЫЙ прелоадер только у той кнопки, на которую нажали
        element.SetLoading(true);
        controller.HandleBreedSelected(breed, element);
    }

    private void ShowPopup(string message, DogBreedElement element)
    {
    
        // Выключаем локальный прелоадер, так как запрос завершился
        if (element != null) element.SetLoading(false);
        return;
        popupText.text = message;
        popupPanel.SetActive(true);
    }

    private void HidePopup()
    {
        popupPanel.SetActive(false);
    }

    private void HandleGlobalError(string error)
    {
        if (globalPreloader != null) globalPreloader.SetActive(false);
        Debug.LogError($"[Global Load Error]: {error}");
    }

    private void HandleLocalError(string error, DogBreedElement element)
    {
        if (element != null) element.SetLoading(false);
        Debug.LogError($"[Local Fact Error]: {error}");
    }

    private void ClearList()
    {
        foreach (var element in spawnedElements)
        {
            if (element != null) Destroy(element.gameObject);
        }
        spawnedElements.Clear();
    }
}