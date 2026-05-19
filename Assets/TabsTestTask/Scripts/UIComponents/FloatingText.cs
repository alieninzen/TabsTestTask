using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FloatingText : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float jumpDistance = 150f;
    [SerializeField] private float animationDuration = 0.8f;
    [SerializeField] private Ease moveEase = Ease.OutQuad;
    [SerializeField] private Ease scaleEase = Ease.OutBack;
    [SerializeField] private Text textLabel;

    private Action<FloatingText> onAnimationComplete;
    private Sequence animationSequence;

    public void Play(string text, Action<FloatingText> returnToPoolCallback)
    {
        this.onAnimationComplete = returnToPoolCallback;
        textLabel.text = text;

        // Полный сброс перед анимацией
        animationSequence?.Kill();
        transform.DOKill();
        textLabel.DOKill();

        transform.localScale = Vector3.zero;
        textLabel.color = new Color(textLabel.color.r, textLabel.color.g, textLabel.color.b, 1f);

        // Запуск анимации
        animationSequence = DOTween.Sequence();
        animationSequence
            .Join(transform.DOScale(1f, animationDuration * 0.2f).SetEase(scaleEase))
            .Join(transform.DOMoveY(transform.position.y + jumpDistance, animationDuration).SetEase(moveEase))
            .Join(textLabel.DOFade(0f, animationDuration))
            .OnComplete(() => onAnimationComplete?.Invoke(this)); // Возвращаем в пул через экшен
    }

    private void OnDestroy()
    {
        animationSequence?.Kill();
    }
}