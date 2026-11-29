using UnityEngine;

// 타이틀 로고가 위아래로 천천히 떠다니고, 살짝 숨 쉬듯 커졌다 작아진다
// 붙일 곳: TitleText (또는 로고 그림)
// 타이틀에서는 시간이 멈춰 있어서(Time.timeScale = 0) unscaledTime 을 쓴다
public class UIFloat : MonoBehaviour
{
    // 위아래로 움직이는 거리 (픽셀)
    public float floatHeight = 12f;
    // 한 번 오르내리는 데 걸리는 시간 (초)
    public float floatPeriod = 2.4f;
    // 숨 쉬기 크기 (0 = 끄기, 0.03 = 3%)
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
        // 꺼질 때 원래 자리로 (에디터에서 위치가 어긋나지 않게)
        if (rect != null) rect.anchoredPosition = basePos;
        transform.localScale = baseScale;
    }
}
