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
        [SerializeField] private TabButton tabButton;
        [SerializeField] private GameObject tabContent;

        public TabType TabType => tabType;
        public TabButton TabButton => tabButton;
        public GameObject TabContent => tabContent;
    }

    [Header("Tabs Configuration")]
    [SerializeField] private List<TabConfig> tabs;

    private NavigationController navigationController;

    [Inject]
    public void Construct(NavigationController navigationController)
    {
        this.navigationController = navigationController;
    }

    private void Start()
    {
        navigationController.OnTabChanged += UpdateTabsVisual;
        SetupStaticButtons();
        UpdateTabsVisual(navigationController.CurrentTab);
    }

    private void SetupStaticButtons()
    {
        foreach (TabConfig tab in tabs)
        {
            if (tab.TabButton == null)
            {
                Debug.LogWarning($"[NavigationMenu] there is no tab button for tab: {tab.TabType}");
                continue;
            }

            tab.TabButton.Initialize(tab.TabType, (selectedTab) =>
            {
                navigationController.SelectTab(selectedTab);
            });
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

            if (tab.TabButton != null)
            {
                bool isButtonActive = tab.TabType == activeTab;
                tab.TabButton.SetState(isButtonActive);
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