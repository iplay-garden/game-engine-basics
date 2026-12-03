using UnityEngine;

// 이 이펙트가 나올 때 소리도 낸다 — 여러 소리 중 하나를 골라, 높낮이(피치)를 살짝 바꿔서
// 붙일 곳: 이펙트 프리팹 (FX_Score 등)
// 이것을 쓰면 규칙 부품의 Clip 칸은 비워 둔다 — 안 그러면 소리가 두 번 난다
public class FxSound : MonoBehaviour
{
    // 소리 후보 (1개 이상). 비슷한 소리 2~3개를 넣으면 반복해도 덜 지루하다
    public AudioClip[] clips;
    [Range(0f, 1f)] public float volume = 0.8f;
    // 높낮이 범위 (1 = 원래 높이). 0.92~1.08 이 무난
    public float minPitch = 0.92f;
    public float maxPitch = 1.08f;

    void Start()
    {
        if (clips == null || clips.Length == 0) return;
        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip == null) return;

        // 이펙트가 먼저 사라져도 소리가 끊기지 않게, 따로 만든 오브젝트에서 낸다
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
