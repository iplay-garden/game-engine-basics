using System.Collections;
using UnityEngine;

// 打中的瞬间让游戏极短暂地停一下（约 0.05 秒）— “咔”一下顿住的感觉
// 挂在：得分 · 击中的特效预制体（FX_Score · FX_Hit）
// 只在游戏进行中生效 — 挂在失败特效上，结果画面也不会停
public class HitStop : MonoBehaviour
{
    // 停顿时间（秒）。0.03~0.1 — 太长会像卡顿
    public float stopTime = 0.06f;
    // 停顿期间的速度（0 = 完全停止 · 0.1 = 非常慢）
    [Range(0f, 1f)] public float slowScale = 0f;

    static float until;

    // 每次按 Play 都恢复初始值
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { until = 0f; }

    void Start()
    {
        if (!GameManager.IsPlaying) return;
        // 由 GameManager 来执行，这样特效先消失也没关系
        GameManager.Instance.StartCoroutine(Stop(stopTime, slowScale));
    }

    static IEnumerator Stop(float t, float scale)
    {
        until = Mathf.Max(until, Time.unscaledTime + t);
        Time.timeScale = scale;
        while (Time.unscaledTime < until) yield return null;
        // 只有还是自己改的值时才恢复（期间被 RETRY 等改过就不动）
        if (Mathf.Approximately(Time.timeScale, scale)) Time.timeScale = 1f;
    }
}
