using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class NavigationMenu : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private TabButton tabButtonPrefab;

    private NavigationController navigationController;
    private List<TabButton> spawnedButtons = new List<TabButton>();

    [Inject]
    public void Construct(NavigationController navigationController)
    {
        this.navigationController = navigationController;
    }

    private void Start()
    {
        // Подписываемся напрямую на объединенный контроллер
        navigationController.OnTabChanged += UpdateTabsVisual;

        GenerateTabs();
        UpdateTabsVisual(navigationController.CurrentTab);
    }

    private void GenerateTabs()
    {
        Array tabValues = Enum.GetValues(typeof(TabType));

        foreach (TabType tabType in tabValues)
        {
            TabButton buttonInstance = Instantiate(tabButtonPrefab, container);

            buttonInstance.Initialize(tabType, (selectedTab) =>
            {
                navigationController.SelectTab(selectedTab);
            });

            spawnedButtons.Add(buttonInstance);
        }
    }

    private void UpdateTabsVisual(TabType activeTab)
    {
        Array tabValues = Enum.GetValues(typeof(TabType));

        for (int i = 0; i < spawnedButtons.Count; i++)
        {
            TabType currentButtonType = (TabType)tabValues.GetValue(i);
            bool isActive = currentButtonType == activeTab;

            spawnedButtons[i].SetState(isActive);
        }
    }

    private void OnDestroy()
    {
        if (navigationController != null)
        {
            navigationController.OnTabChanged -= UpdateTabsVisual;
        }
    }
}