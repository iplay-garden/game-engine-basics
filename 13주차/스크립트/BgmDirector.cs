using UnityEngine;

// 화면에 맞춰 배경음을 바꾼다: 타이틀 음악 · 플레이 음악 · 결과에서는 작게
// 붙일 곳: 빈 오브젝트 BGM (Audio Source는 자동으로 붙는다)
// 9주차 GameManager의 패널(TitlePanel · ResultPanel)이 켜져 있는지 보고 판단한다
[RequireComponent(typeof(AudioSource))]
public class BgmDirector : MonoBehaviour
{
    // 타이틀에서 틀 음악 (비워 두면 플레이 음악을 그대로)
    public AudioClip titleMusic;
    // 플레이 중 음악
    public AudioClip playMusic;
    // 음악 크기 — 효과음보다 작게 (0.2~0.4)
    [Range(0f, 1f)] public float volume = 0.3f;
    // 결과 화면에서의 크기 — 성공 · 실패 소리가 잘 들리게 작게
    [Range(0f, 1f)] public float resultVolume = 0.08f;
    // 음악이 바뀔 때 줄었다 커지는 시간 (초)
    public float fadeTime = 0.6f;

    AudioSource src;

    void Awake()
    {
        src = GetComponent<AudioSource>();
        src.loop = true;
        src.playOnAwake = false;
        // 0 = 2D 소리 (카메라와 거리에 상관없이 같은 크기)
        src.spatialBlend = 0f;
        src.volume = 0f;
    }

    void Update()
    {
        AudioClip clip = playMusic;
        float vol = volume;

        GameManager gm = GameManager.Instance;
        if (gm != null)
        {
            if (gm.titlePanel != null && gm.titlePanel.activeInHierarchy)
                clip = titleMusic != null ? titleMusic : playMusic;
            else if (gm.resultPanel != null && gm.resultPanel.activeInHierarchy)
                vol = resultVolume;
        }

        // 타이틀은 시간이 멈춰 있으므로(timeScale 0) unscaledDeltaTime 을 쓴다
        float step = fadeTime > 0f ? Time.unscaledDeltaTime / fadeTime : 1f;

        if (src.clip != clip)
        {
            // 다른 음악으로 바꿀 때: 작아진 뒤 바꾸고 다시 커진다
            src.volume = Mathf.MoveTowards(src.volume, 0f, step);
            if (src.volume <= 0.001f || !src.isPlaying)
            {
                src.clip = clip;
                if (clip != null) src.Play();
                else src.Stop();
            }
        }
        else
        {
            if (clip != null && !src.isPlaying) src.Play();
            src.volume = Mathf.MoveTowards(src.volume, vol, step);
        }
    }
}
