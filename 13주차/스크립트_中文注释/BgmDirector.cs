using UnityEngine;

// 按画面切换背景音乐：标题音乐 · 游戏音乐 · 结果画面变小声
// 挂在：空物体 BGM（Audio Source 会自动加上）
// 根据第 9 周 GameManager 的面板（TitlePanel · ResultPanel）是否打开来判断
[RequireComponent(typeof(AudioSource))]
public class BgmDirector : MonoBehaviour
{
    // 标题画面播放的音乐（留空则沿用游戏音乐）
    public AudioClip titleMusic;
    // 游戏中的音乐
    public AudioClip playMusic;
    // 音乐音量 — 比音效小（0.2~0.4）
    [Range(0f, 1f)] public float volume = 0.3f;
    // 结果画面的音量 — 调小，让成功 · 失败的声音听得清
    [Range(0f, 1f)] public float resultVolume = 0.08f;
    // 换音乐时淡出淡入的时间（秒）
    public float fadeTime = 0.6f;

    AudioSource src;

    void Awake()
    {
        src = GetComponent<AudioSource>();
        src.loop = true;
        src.playOnAwake = false;
        // 0 = 2D 声音（和摄像机距离无关，音量不变）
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

        // 标题画面时间停止（timeScale 0），所以用 unscaledDeltaTime
        float step = fadeTime > 0f ? Time.unscaledDeltaTime / fadeTime : 1f;

        if (src.clip != clip)
        {
            // 换音乐时：先变小，再换，再变大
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
