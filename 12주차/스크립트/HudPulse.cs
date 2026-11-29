using UnityEngine;
using TMPro;

// 점수 글자가 바뀔 때마다 '통' 하고 커졌다 돌아온다
// 붙일 곳: ScoreText (HUD의 점수 글자) — 스크립트 수정 없이 글자 변화만 감지
public class HudPulse : MonoBehaviour
{
    // 커지는 정도 (1.25 = 125%)
    public float punchScale = 1.25f;
    // 돌아오는 빠르기
    public float speed = 10f;
    // 바뀔 때 잠깐 바뀌는 색 (흰색이면 색 변화 없음)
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
