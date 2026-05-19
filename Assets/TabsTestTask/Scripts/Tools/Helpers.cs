using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public static class Helpers
{
    public static Vector3 GetRandomPointInRectTransform(RectTransform rectTransform)
    {
        if (rectTransform == null) return Vector3.zero;

        Vector2 size = rectTransform.rect.size;

        float randomX = Random.Range(-size.x * 0.5f, size.x * 0.5f);
        float randomY = Random.Range(-size.y * 0.5f, size.y * 0.5f);

        Vector2 randomAnchoredPos = new Vector2(randomX, randomY);

        Vector3 localSpawnPos = rectTransform.localPosition;

        localSpawnPos += (Vector3)randomAnchoredPos;
        return rectTransform.parent.TransformPoint(localSpawnPos);
    }

    public static Vector3 GetClickWorldPositionViaCamera(PointerEventData eventData)
    {
        Camera uiCamera = eventData.pressEventCamera != null ? eventData.pressEventCamera : Camera.main;

        if (uiCamera == null) return eventData.position;
        Vector3 screenPoint = new Vector3(eventData.position.x, eventData.position.y, 10f);
        return uiCamera.ScreenToWorldPoint(screenPoint);
    }
}
