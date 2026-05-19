using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIEventHandler : MonoBehaviour, IPointerClickHandler
{
    public event Action<PointerEventData> OnElementClick;

    public void OnPointerClick(PointerEventData eventData)
    {
        OnElementClick?.Invoke(eventData);
    }
}