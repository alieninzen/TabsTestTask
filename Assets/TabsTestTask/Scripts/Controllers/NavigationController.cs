using System;

public class NavigationController
{
    public TabType CurrentTab { get; private set; } = TabType.Clicker;

    public event Action<TabType> OnTabChanged;

    public void SelectTab(TabType newTab)
    {
        if (CurrentTab == newTab) return;

        CurrentTab = newTab;
        OnTabChanged?.Invoke(CurrentTab);
    }
}