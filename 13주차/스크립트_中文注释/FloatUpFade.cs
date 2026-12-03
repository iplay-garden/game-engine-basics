using UnityEngine;
using TMPro;

// 先“嘭”地变大，再往上飘并消失 — 用在“+10” · “NICE!”这类文字上
// 挂在：特效预制体里的文字（3D Object > Text - TextMeshPro）
public class FloatUpFade : MonoBehaviour
{
    // 上飘速度（每秒米数）
    public float riseSpeed = 1.5f;
    // 到消失为止的时间（秒）
    public float lifeTime = 0.8f;
    // 开始时“嘭”地变大的程度（1 = 不变大）
    public float popScale = 1.3f;
    // 一直朝向摄像机（文字不会反过来）
    public bool faceCamera = true;

    TMP_Text label;
    Color baseColor;
    Vector3 baseScale;
    float t;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
        if (label != null) baseColor = label.color;
        baseScale = transform.localScale;
    }

    void Update()
    {
        t += Time.unscaledDeltaTime;
        float k = Mathf.Clamp01(t / lifeTime);

        transform.position += Vector3.up * riseSpeed * Time.unscaledDeltaTime;

        // 前 15%：变大 · 接下来 15%：回到原大小
        float s = k < 0.15f ? Mathf.Lerp(0.5f, popScale, k / 0.15f)
                            : Mathf.Lerp(popScale, 1f, Mathf.Clamp01((k - 0.15f) / 0.15f));
        transform.localScale = baseScale * s;

        // 后一半：逐渐透明
        if (label != null)
        {
            Color c = baseColor;
            c.a = baseColor.a * (1f - Mathf.Clamp01((k - 0.5f) / 0.5f));
            label.color = c;
        }

        if (faceCamera && Camera.main != null)
            transform.rotation = Camera.main.transform.rotation;

        if (t >= lifeTime) Destroy(gameObject);
    }
}
