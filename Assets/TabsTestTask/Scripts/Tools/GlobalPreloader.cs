using UnityEngine;

public class GlobalPreloader : MonoBehaviour
{

    public void Show(Transform tabContainer)
    {
        if (tabContainer == null) return;
        transform.SetParent(tabContainer, false);

        transform.SetAsLastSibling();

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}