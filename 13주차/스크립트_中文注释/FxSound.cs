using UnityEngine;

// 这个特效出现时也播放声音 — 从几个声音里随机选一个，并稍微改变音高
// 挂在：特效预制体（FX_Score 等）
// 用了这个，规则部件的 Clip 栏就留空 — 否则会响两次
public class FxSound : MonoBehaviour
{
    // 候选声音（1 个以上）。放 2~3 个相似的声音，重复也不容易腻
    public AudioClip[] clips;
    [Range(0f, 1f)] public float volume = 0.8f;
    // 音高范围（1 = 原来的音高）。0.92~1.08 比较稳妥
    public float minPitch = 0.92f;
    public float maxPitch = 1.08f;

    void Start()
    {
        if (clips == null || clips.Length == 0) return;
        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip == null) return;

        // 为了特效先消失时声音不被切断，用另外新建的物体来播放
        GameObject go = new GameObject("FxSound_" + clip.name);
        AudioSource s = go.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.spatialBlend = 0f;
        s.clip = clip;
        s.volume = volume;
        s.pitch = Random.Range(minPitch, maxPitch);
        s.Play();
        Destroy(go, clip.length / Mathf.Max(0.05f, s.pitch) + 0.1f);
    }
}
