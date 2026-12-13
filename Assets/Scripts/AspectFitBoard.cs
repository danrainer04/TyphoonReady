using UnityEngine;

/// <summary>
/// Keeps the portrait board at its design size and scales it uniformly so the
/// whole layout always fits the screen, whatever aspect the window has.
/// In portrait the scale is 1, so the authored layout is untouched.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class AspectFitBoard : MonoBehaviour
{
    public Vector2 designSize = new Vector2(1080f, 1920f);

    private RectTransform rect;
    private RectTransform parentRect;

    void OnEnable()
    {
        Cache();
        Apply();
    }

    void OnValidate()
    {
        Cache();
        Apply();
    }

    void OnRectTransformDimensionsChange()
    {
        Apply();
    }

    void Update()
    {
        if (!Application.isPlaying)
            Apply();
    }

    void Cache()
    {
        rect = (RectTransform)transform;
        parentRect = transform.parent as RectTransform;
    }

    void Apply()
    {
        if (rect == null || parentRect == null)
            Cache();

        if (rect == null || parentRect == null)
            return;

        if (designSize.x <= 0f || designSize.y <= 0f)
            return;

        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = designSize;

        Vector2 parentSize = parentRect.rect.size;

        if (parentSize.x <= 0f || parentSize.y <= 0f)
            return;

        float scale = Mathf.Min(parentSize.x / designSize.x, parentSize.y / designSize.y);

        if (scale <= 0f)
            return;

        rect.localScale = new Vector3(scale, scale, 1f);
    }
}
