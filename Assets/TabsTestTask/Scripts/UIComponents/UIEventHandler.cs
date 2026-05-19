using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIEventHandler : MonoBehaviour, IPointerClickHandler
{
    public event Action<PointerEventData> OnElementClick;

    public void OnPointerClick(PointerEventData eventData)
    {
        // ѕробрасываем событие дальше всем, кому интересно
        OnElementClick?.Invoke(eventData);
    }
}