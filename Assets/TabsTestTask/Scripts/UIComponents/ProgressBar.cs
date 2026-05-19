using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private RectTransform fillRect;
    [SerializeField] private Text valueText;

    [Header("Editor Preview Settings")]
    [SerializeField] private int maxValuesConfig = 1000;

    [Range(0, 1000)]
    [SerializeField] private int currentPreviewValue = 1000;

    private float maxRightOffset;

    private void Awake()
    {
        CalculateMaxOffset();
    }

    public void UpdateProgress(int currentValue, int maxValue)
    {
        CalculateMaxOffset();
        SetProgressVisual(currentValue, maxValue);
    }

    private void SetProgressVisual(int current, int max)
    {
        if (fillRect == null) return;

        if (max <= 0) max = 1;
        current = Mathf.Clamp(current, 0, max);

        float progressNormalized = (float)current / max;
        float targetRight = (1f - progressNormalized) * maxRightOffset;

        Vector2 offsetMax = fillRect.offsetMax;
        offsetMax.x = -targetRight;
        fillRect.offsetMax = offsetMax;

        if (valueText != null)
        {
            valueText.text = current.ToString();
        }
    }

    private void CalculateMaxOffset()
    {
        if (fillRect != null && fillRect.parent != null)
        {
            RectTransform parentRect = fillRect.parent as RectTransform;
            if (parentRect != null)
            {
                maxRightOffset = parentRect.rect.width;
            }
        }
    }

    private void OnValidate()
    {
        if (fillRect == null) return;

        if (maxValuesConfig < 1) maxValuesConfig = 1;
        currentPreviewValue = Mathf.Clamp(currentPreviewValue, 0, maxValuesConfig);

        CalculateMaxOffset();
        SetProgressVisual(currentPreviewValue, maxValuesConfig);
    }
}