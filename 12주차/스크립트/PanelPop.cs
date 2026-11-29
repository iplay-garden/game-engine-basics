using UnityEngine;

// 패널이 켜질 때 '톡' 하고 커지면서 나타난다 (결과 화면에 잘 어울림)
// 붙일 곳: ResultPanel 안의 카드(가운데 상자) 또는 ResultPanel 자체
// Canvas Group 컴포넌트가 없으면 자동으로 붙인다 (투명도 조절용)
public class PanelPop : MonoBehaviour
{
    // 나타나는 데 걸리는 시간 (초)
    public float duration = 0.35f;
    // 처음 크기 (0.8 = 80%에서 시작)
    public float startScale = 0.8f;
    // 켜지고 나서 기다리는 시간 (초) — 결과 글자보다 조금 늦게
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
        // 끝에서 살짝 넘쳤다 돌아오는 움직임 (Back Out)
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
