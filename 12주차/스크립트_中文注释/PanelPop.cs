using UnityEngine;

// 面板打开时“啪”地一下放大出现（很适合结果画面）
// 挂在：ResultPanel 里的卡片（中间的框）或 ResultPanel 本身
// 没有 Canvas Group 组件会自动添加（用于调透明度）
public class PanelPop : MonoBehaviour
{
    // 出现所需的时间（秒）
    public float duration = 0.35f;
    // 起始大小（0.8 = 从 80% 开始）
    public float startScale = 0.8f;
    // 打开后等待的时间（秒）— 比结果文字晚一点
    public float delay = 0f;

    CanvasGroup group;
    Vector3 baseScale;
    float t0;

    void Awake()
    {
        baseScale = transform.localScale;
        group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        t0 = Time.unscaledTime + delay;
        transform.localScale = baseScale * startScale;
        if (group != null) group.alpha = 0f;
    }

    void Update()
    {
        float p = Mathf.Clamp01((Time.unscaledTime - t0) / Mathf.Max(0.01f, duration));
        // 结尾稍微超出再回来的动作（Back Out）
        float c = 1.70158f;
        float e = 1f + (c + 1f) * Mathf.Pow(p - 1f, 3f) + c * Mathf.Pow(p - 1f, 2f);
        transform.localScale = baseScale * Mathf.LerpUnclamped(startScale, 1f, e);
        if (group != null) group.alpha = p;
    }

    void OnDisable()
    {
        transform.localScale = baseScale;
        if (group != null) group.alpha = 1f;
    }
}
