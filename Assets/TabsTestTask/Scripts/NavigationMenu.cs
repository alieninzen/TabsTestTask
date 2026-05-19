using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class NavigationMenu : MonoBehaviour
{
    [Serializable]
    public class TabConfig
    {
        [SerializeField] private TabType tabType;
        [SerializeField] private GameObject tabContent;

        public TabType TabType => tabType;
        public GameObject TabContent => tabContent;
    }

    [Header("UI Elements")]
    [SerializeField] private Transform container;
    [SerializeField] private TabButton tabButtonPrefab;

    [Header("Tabs Configuration")]
    [SerializeField] private List<TabConfig> tabs;

    private NavigationController navigationController;

    private Dictionary<TabType, TabButton> spawnedButtons = new Dictionary<TabType, TabButton>();

    [Inject]
    public void Construct(NavigationController navigationController)
    {
        this.navigationController = navigationController;
    }

    private void Start()
    {
        navigationController.OnTabChanged += UpdateTabsVisual;

        GenerateTabsAndButtons();
        UpdateTabsVisual(navigationController.CurrentTab);
    }

    private void GenerateTabsAndButtons()
    {
        foreach (TabConfig tab in tabs)
        {
            if (tab.TabContent == null) continue;
            TabButton buttonInstance = Instantiate(tabButtonPrefab, container);

            buttonInstance.Initialize(tab.TabType, (selectedTab) =>
            {
                navigationController.SelectTab(selectedTab);
            });
            spawnedButtons.Add(tab.TabType, buttonInstance);
        }
    }

    private void UpdateTabsVisual(TabType activeTab)
    {
        foreach (TabConfig tab in tabs)
        {
            if (tab.TabContent != null)
            {
                bool isContentActive = tab.TabType == activeTab;
                tab.TabContent.SetActive(isContentActive);
            }

            if (spawnedButtons.TryGetValue(tab.TabType, out TabButton tabButton))
            {
                bool isButtonActive = tab.TabType == activeTab;
                tabButton.SetState(isButtonActive);
            }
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