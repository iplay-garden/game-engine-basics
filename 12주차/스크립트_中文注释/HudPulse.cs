using UnityEngine;
using TMPro;

// 分数文字每次变化时“咚”地放大再恢复
// 挂在：ScoreText（HUD 的分数文字）— 不改其他脚本，只检测文字变化
public class HudPulse : MonoBehaviour
{
    // 放大程度（1.25 = 125%）
    public float punchScale = 1.25f;
    // 恢复的速度
    public float speed = 10f;
    // 变化时短暂变成的颜色（白色则不变色）
    public Color flashColor = new Color(1f, 0.85f, 0.3f);

    TMP_Text label;
    string last;
    Vector3 baseScale;
    Color baseColor;
    float k;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
        baseScale = transform.localScale;
        if (label != null)
        {
            last = label.text;
            baseColor = label.color;
        }
    }

    void Update()
    {
        if (label == null) return;
        if (label.text != last)
        {
            last = label.text;
            k = 1f;
        }
        k = Mathf.MoveTowards(k, 0f, speed * Time.unscaledDeltaTime * 0.25f);
        transform.localScale = baseScale * Mathf.Lerp(1f, punchScale, k);
        label.color = Color.Lerp(baseColor, flashColor, k);
    }

    void OnDisable()
    {
        transform.localScale = baseScale;
        if (label != null) label.color = baseColor;
    }
}
