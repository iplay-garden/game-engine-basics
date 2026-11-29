using UnityEngine;
using UnityEngine.EventSystems;

// 鼠标移到按钮上会稍微变大，按下时稍微变小（可选：加音效）
// 挂在：按钮上（StartButton · RetryButton 等）— 每个按钮挂一个
// 标题画面 Time.timeScale = 0，所以用 unscaledDeltaTime
public class ButtonJuice : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    // 鼠标移上去时的大小（1 = 原始大小）
    public float hoverScale = 1.06f;
    // 按下时的大小
    public float pressScale = 0.94f;
    // 大小变化的速度
    public float speed = 14f;

    [Header("Sound (optional)")]
    // 留空则没有声音。也可以把 GameManager 的 Audio Source 拖进来
    public AudioSource sfxSource;
    public AudioClip hoverClip;
    public AudioClip clickClip;

    Vector3 baseScale;
    float target = 1f;
    bool over;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    void OnEnable()
    {
        // 面板重新打开时恢复原始大小
        target = 1f;
        over = false;
        if (baseScale != Vector3.zero) transform.localScale = baseScale;
    }

    void Update()
    {
        Vector3 goal = baseScale * target;
        float t = 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, goal, t);
    }

    public void OnPointerEnter(PointerEventData e)
    {
        over = true;
        target = hoverScale;
        Play(hoverClip);
    }

    public void OnPointerExit(PointerEventData e)
    {
        over = false;
        target = 1f;
    }

    public void OnPointerDown(PointerEventData e)
    {
        target = pressScale;
        Play(clickClip);
    }

    public void OnPointerUp(PointerEventData e)
    {
        target = over ? hoverScale : 1f;
    }

    void Play(AudioClip clip)
    {
        if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip);
    }
}
