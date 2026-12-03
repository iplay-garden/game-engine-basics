using UnityEngine;
using TMPro;

// 톡 커졌다가 위로 떠오르며 사라진다 — "+10" · "NICE!" 같은 글자에
// 붙일 곳: 이펙트 프리팹 안의 글자 (3D Object > Text - TextMeshPro)
public class FloatUpFade : MonoBehaviour
{
    // 떠오르는 빠르기 (초당 미터)
    public float riseSpeed = 1.5f;
    // 사라질 때까지 시간 (초)
    public float lifeTime = 0.8f;
    // 처음에 톡 커지는 정도 (1 = 안 커짐)
    public float popScale = 1.3f;
    // 항상 카메라 쪽을 보게 (글자가 뒤집히지 않게)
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

        // 앞 15%: 커지기 · 그다음 15%: 제 크기로
        float s = k < 0.15f ? Mathf.Lerp(0.5f, popScale, k / 0.15f)
                            : Mathf.Lerp(popScale, 1f, Mathf.Clamp01((k - 0.15f) / 0.15f));
        transform.localScale = baseScale * s;

        // 뒤 절반: 점점 투명하게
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
