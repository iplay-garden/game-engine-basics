using UnityEngine;
using UnityEngine.EventSystems;

// 버튼에 마우스를 올리면 살짝 커지고, 누르면 살짝 작아진다 (+ 소리 선택)
// 붙일 곳: 버튼 (StartButton · RetryButton 등) — 버튼마다 하나씩
// 타이틀에서는 Time.timeScale = 0 이라서 unscaledDeltaTime 을 쓴다
public class ButtonJuice : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    // 마우스를 올렸을 때 크기 (1 = 원래 크기)
    public float hoverScale = 1.06f;
    // 눌렀을 때 크기
    public float pressScale = 0.94f;
    // 크기가 바뀌는 빠르기
    public float speed = 14f;

    [Header("Sound (optional)")]
    // 비워 두면 소리 없음. GameManager의 Audio Source를 끌어 놓아도 된다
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
        // 패널이 다시 켜질 때 원래 크기로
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
