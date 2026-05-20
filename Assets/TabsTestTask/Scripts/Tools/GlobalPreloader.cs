using UnityEngine;
using DG.Tweening;

public class GlobalPreloader : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotateSpeed = 2f;

    private Tween rotationTween;

    public void Show(Transform tabContainer)
    {
        if (tabContainer == null) return;
        transform.SetParent(tabContainer, false);
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
        StartRotation();
    }

    public void Hide()
    {
        StopRotation();
        gameObject.SetActive(false);
    }

    private void StartRotation()
    {
        StopRotation();
        transform.localRotation = Quaternion.identity;
        rotationTween = transform.DOLocalRotate(new Vector3(0, 0, -360), rotateSpeed, RotateMode.FastBeyond360)
            .SetLoops(-1, LoopType.Incremental)
            .SetEase(Ease.Linear);
    }

    private void StopRotation()
    {
        if (rotationTween != null)
        {
            rotationTween.Kill();
            rotationTween = null;
        }
    }

    private void OnDestroy()
    {
        StopRotation();
    }
}