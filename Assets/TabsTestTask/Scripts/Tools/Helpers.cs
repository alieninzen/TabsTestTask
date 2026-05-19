using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Helpers
{
    public static Vector3 GetRandomPointInRectTransform(RectTransform rectTransform)
    {
        if (rectTransform == null) return Vector3.zero;

        Vector2 size = rectTransform.rect.size;

        // Pick a random anchored position relative to the rect's center
        float randomX = Random.Range(-size.x * 0.5f, size.x * 0.5f);
        float randomY = Random.Range(-size.y * 0.5f, size.y * 0.5f);

        Vector2 randomAnchoredPos = new Vector2(randomX, randomY);

        // Convert anchored position to local position based on rect settings
        Vector3 localSpawnPos = rectTransform.localPosition;

        // Account for anchor preset offset if needed (standard stretch usually gives local 0,0)
        localSpawnPos += (Vector3)randomAnchoredPos;

        // Convert the local position to a world position using the parent's transformation
        return rectTransform.parent.TransformPoint(localSpawnPos);
    }
}
