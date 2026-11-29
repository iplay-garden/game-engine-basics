using UnityEngine;
using TMPro;

// 结果画面的分数从 0 开始“哗啦啦”往上涨
// 挂在：ResultScore 文字（第 9 周 GameManager 用的那个文字）
// 这个脚本会覆盖 GameManager 写入的文字。只要设好前缀（prefix）即可
public class CountUpText : MonoBehaviour
{
    // 数字前面的文字
    public string prefix = "SCORE ";
    // 涨到最终分数所需的时间（秒）
    public float duration = 0.8f;
    // 上涨过程中数字变化时的声音（可选）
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
        // 开始快，结尾慢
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
