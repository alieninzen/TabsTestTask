using System;
using UnityEngine;
using UnityEngine.UI;

public class TabButton : MonoBehaviour
{
    [SerializeField] private Button targetButton;
    [SerializeField] private Text tabLabel;

    [Header("Visual Settings")]
    [SerializeField] private Color activeColor = Color.white;
    [SerializeField] private Color inactiveColor = Color.gray;

    private TabType tabType;
    private Action<TabType> onTabSelectedCallback;

    public void Initialize(TabType type, Action<TabType> onSelected)
    {
        tabType = type;
        onTabSelectedCallback = onSelected;

        tabLabel.text = type.ToString();

        targetButton.onClick.AddListener(HandleClick);
    }

    public void SetState(bool isActive)
    {
        targetButton.interactable = !isActive;
        tabLabel.color = isActive ? activeColor : inactiveColor;
    }

    private void HandleClick()
    {
        onTabSelectedCallback?.Invoke(tabType);
    }

    private void OnDestroy()
    {
        targetButton.onClick.RemoveListener(HandleClick);
    }
}