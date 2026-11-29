using UnityEngine;
using TMPro;

// 결과 화면의 점수가 0부터 '촤라락' 올라간다
// 붙일 곳: ResultScore 글자 (9주차 GameManager가 쓰는 그 글자)
// GameManager가 넣은 글자를 이 스크립트가 덮어쓴다. 앞 글자(prefix)만 맞춰 주면 된다
public class CountUpText : MonoBehaviour
{
    // 숫자 앞에 붙는 글자
    public string prefix = "SCORE ";
    // 다 올라가는 데 걸리는 시간 (초)
    public float duration = 0.8f;
    // 올라가는 동안 숫자가 바뀔 때 나는 소리 (선택)
    public AudioSource sfxSource;
    public AudioClip tickClip;

    TMP_Text label;
    float t0;
    int shown = -1;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        t0 = Time.unscaledTime;
        shown = -1;
    }

    void Update()
    {
        if (label == null || GameManager.Instance == null) return;
        int target = GameManager.Instance.Score;
        float p = Mathf.Clamp01((Time.unscaledTime - t0) / Mathf.Max(0.01f, duration));
        // 처음엔 빠르게, 끝에서 천천히
        float e = 1f - (1f - p) * (1f - p);
        int value = Mathf.RoundToInt(target * e);
        if (value != shown)
        {
            shown = value;
            label.text = prefix + value;
            if (sfxSource != null && tickClip != null && value > 0) sfxSource.PlayOneShot(tickClip, 0.4f);
        }
    }
}
