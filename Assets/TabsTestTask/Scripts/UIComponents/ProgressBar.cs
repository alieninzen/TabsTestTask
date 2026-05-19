using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private RectTransform fillRect; // Сюда перетаскиваем объект Fill
    [SerializeField] private Text valueText; // Сюда перетаскиваем TextAmount

    [Header("Editor Preview Settings")]
    [Tooltip("Максимальное значение (например, 1000 для энергии)")]
    [SerializeField] private int maxValuesConfig = 1000;

    [Tooltip("Ползунок для проверки работы прогресс-бара прямо в инспекторе")]
    [Range(0, 1000)] // Диапазон обновится динамически в OnValidate, но изначально зададим стандартный
    [SerializeField] private int currentPreviewValue = 1000;

    // Смещение Right, которое высчитывается автоматически на основе ширины родителя
    private float maxRightOffset;

    private void Awake()
    {
        CalculateMaxOffset();
    }

    /// <summary>
    /// Основной метод для обновления прогресса из кода игры (ClickerView)
    /// </summary>
    public void UpdateProgress(int currentValue, int maxValue)
    {
        CalculateMaxOffset();
        SetProgressVisual(currentValue, maxValue);
    }

    /// <summary>
    /// Внутренний метод, который занимается исключительно математикой и отрисовкой
    /// </summary>
    private void SetProgressVisual(int current, int max)
    {
        if (fillRect == null) return;

        if (max <= 0) max = 1;
        current = Mathf.Clamp(current, 0, max);

        float progressNormalized = (float)current / max;

        // Высчитываем смещение Right на основе автоматически полученного maxRightOffset
        float targetRight = (1f - progressNormalized) * maxRightOffset;

        Vector2 offsetMax = fillRect.offsetMax;
        offsetMax.x = -targetRight;
        fillRect.offsetMax = offsetMax;

        if (valueText != null)
        {
            valueText.text = current.ToString();
        }
    }

    /// <summary>
    /// Автоматически вычисляет максимальное смещение по ширине родительского контейнера
    /// </summary>
    private void CalculateMaxOffset()
    {
        if (fillRect != null && fillRect.parent != null)
        {
            RectTransform parentRect = fillRect.parent as RectTransform;
            if (parentRect != null)
            {
                // Ширина родителя (например, Fill Area или Energy Background)
                maxRightOffset = parentRect.rect.width;
            }
        }
    }

    /// <summary>
    /// Вызывается Unity при изменении значений в инспекторе (работает только в редакторе)
    /// </summary>
    private void OnValidate()
    {
        // Безопасная проверка, чтобы не сыпать ошибками, если префаб еще не настроен в инспекторе
        if (fillRect == null) return;

        // Защита от отрицательного максимума
        if (maxValuesConfig < 1) maxValuesConfig = 1;

        // Ограничиваем превью-значение в рамках установленного максимума
        currentPreviewValue = Mathf.Clamp(currentPreviewValue, 0, maxValuesConfig);

        // Считаем офсет в редакторе
        CalculateMaxOffset();

        // Обновляем визуал прямо в Scene View
        SetProgressVisual(currentPreviewValue, maxValuesConfig);
    }
}