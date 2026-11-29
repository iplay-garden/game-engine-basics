using UnityEngine;
using TMPro;

// 文字缓慢闪烁（"PRESS ANY KEY" · "按任意键开始"）
// 挂在：Text (TMP) 文字上
public class BlinkText : MonoBehaviour
{
    // 闪烁一次的时间（秒）
    public float period = 1.2f;
    // 最淡时的透明度（0 = 完全消失）
    public float minAlpha = 0.15f;

    TMP_Text label;
    float baseAlpha = 1f;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
        if (label != null) baseAlpha = label.alpha;
    }

    void Update()
    {
        if (label == null) return;
        // 平滑地重复 0 → 1 → 0
        float k = (Mathf.Sin(Time.unscaledTime * Mathf.PI * 2f / Mathf.Max(0.1f, period)) + 1f) * 0.5f;
        label.alpha = Mathf.Lerp(minAlpha, baseAlpha, k);
    }

    void OnDisable()
    {
        if (label != null) label.alpha = baseAlpha;
    }
}
