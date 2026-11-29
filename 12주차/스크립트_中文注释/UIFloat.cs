using UnityEngine;

// 标题 Logo 上下缓慢浮动，并像呼吸一样微微变大变小
// 挂在：TitleText（或 Logo 图片）
// 标题画面时间是停止的（Time.timeScale = 0），所以用 unscaledTime
public class UIFloat : MonoBehaviour
{
    // 上下移动的距离（像素）
    public float floatHeight = 12f;
    // 上下一次所需的时间（秒）
    public float floatPeriod = 2.4f;
    // 呼吸的幅度（0 = 关闭，0.03 = 3%）
    public float breathe = 0.03f;

    RectTransform rect;
    Vector2 basePos;
    Vector3 baseScale;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        if (rect != null) basePos = rect.anchoredPosition;
        baseScale = transform.localScale;
    }

    void Update()
    {
        float t = Time.unscaledTime * Mathf.PI * 2f / Mathf.Max(0.1f, floatPeriod);
        if (rect != null)
            rect.anchoredPosition = basePos + new Vector2(0f, Mathf.Sin(t) * floatHeight);
        transform.localScale = baseScale * (1f + Mathf.Sin(t * 0.5f) * breathe);
    }

    void OnDisable()
    {
        // 关闭时回到原位（避免编辑器里位置错乱）
        if (rect != null) rect.anchoredPosition = basePos;
        transform.localScale = baseScale;
    }
}
