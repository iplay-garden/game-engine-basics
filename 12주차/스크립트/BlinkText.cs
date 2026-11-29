using UnityEngine;
using TMPro;

// 글자가 천천히 깜빡인다 ("PRESS ANY KEY" · "아무 키나 누르세요")
// 붙일 곳: Text (TMP) 글자
public class BlinkText : MonoBehaviour
{
    // 한 번 깜빡이는 시간 (초)
    public float period = 1.2f;
    // 가장 흐릴 때의 투명도 (0 = 완전히 사라짐)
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
        // 0 → 1 → 0 을 부드럽게 반복
        float k = (Mathf.Sin(Time.unscaledTime * Mathf.PI * 2f / Mathf.Max(0.1f, period)) + 1f) * 0.5f;
        label.alpha = Mathf.Lerp(minAlpha, baseAlpha, k);
    }

    void OnDisable()
    {
        if (label != null) label.alpha = baseAlpha;
    }
}
