using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DogInfo;
using Zenject;

public class DogManager : MonoBehaviour
{
    [Header("Layout")]
    [SerializeField] private Transform listContainer;
    [SerializeField] private GameObject breedElementPrefab;

    [Header("Popup UI")]
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private Text popupText;
    [SerializeField] private Button closePopupButton;

    private DogListController _controller;
    private GlobalPreloader _globalPreloader;
    private readonly List<DogBreedElement> _spawnedElements = new List<DogBreedElement>();

    [Inject]
    public void Construct(DogListController controller, GlobalPreloader globalPreloader)
    {
        _controller = controller;
        _globalPreloader = globalPreloader;
    }

    private void Awake()
    {
        closePopupButton.onClick.AddListener(HidePopup);
        popupPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (_globalPreloader != null)
        {
            _globalPreloader.Show(transform);
        }

        _controller.OnBreedsLoaded += DisplayBreeds;
        _controller.OnFactReceived += ShowPopup;
        _controller.OnGlobalError += HandleGlobalError;
        _controller.OnLocalError += HandleLocalError;

        _controller.HandleTabOpened();
    }

    private void OnDisable()
    {
        _controller.OnBreedsLoaded -= DisplayBreeds;
        _controller.OnFactReceived -= ShowPopup;
        _controller.OnGlobalError -= HandleGlobalError;
        _controller.OnLocalError -= HandleLocalError;

        if (_globalPreloader != null && _globalPreloader.transform.parent == transform)
        {
            _globalPreloader.Hide();
        }

        ClearList();
    }

    private void DisplayBreeds(List<BreedData> breeds)
    {

        if (_globalPreloader != null && _globalPreloader.transform.parent == transform)
        {
            _globalPreloader.Hide();
        }

        ClearList();
        var dogIndex = 0;
        foreach (var breed in breeds)
        {
            GameObject obj = Instantiate(breedElementPrefab, listContainer);
            DogBreedElement element = obj.GetComponent<DogBreedElement>();

            if (element != null)
            {
                element.Setup(dogIndex, breed, OnElementClicked);
                _spawnedElements.Add(element);
                dogIndex++;
            }
        }
    }

    private void OnElementClicked(BreedData breed, DogBreedElement element)
    {
        element.SetLoading(true);
        _controller.HandleBreedSelected(breed, element);
    }

    private void ShowPopup(string message, DogBreedElement element)
    {
        if (element != null) element.SetLoading(false);
        popupText.text = message;
        popupPanel.SetActive(true);
    }

    private void HidePopup()
    {
        popupPanel.SetActive(false);
    }

    private void HandleGlobalError(string error)
    {
        if (_globalPreloader != null && _globalPreloader.transform.parent == transform)
        {
            _globalPreloader.Hide();
        }
        Debug.LogError($"[Global Load Error]: {error}");
    }

    private void HandleLocalError(string error, DogBreedElement element)
    {
        if (element != null) element.SetLoading(false);
        Debug.LogError($"[Local Fact Error]: {error}");
    }

    private void ClearList()
    {
        foreach (var element in _spawnedElements)
        {
            if (element != null) Destroy(element.gameObject);
        }
        _spawnedElements.Clear();
    }
}