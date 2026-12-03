using System.Collections;
using UnityEngine;

// 맞힌 순간 게임을 아주 잠깐 멈춘다 (0.05초 정도) — '탁' 하고 걸리는 느낌
// 붙일 곳: 득점 · 맞히기 이펙트 프리팹 (FX_Score · FX_Hit)
// 플레이 중에만 동작한다 — 실패 이펙트에 붙여도 결과 화면에서는 멈추지 않음
public class HitStop : MonoBehaviour
{
    // 멈추는 시간 (초). 0.03~0.1 — 길면 렉처럼 느껴진다
    public float stopTime = 0.06f;
    // 멈추는 동안의 빠르기 (0 = 완전히 멈춤 · 0.1 = 아주 느리게)
    [Range(0f, 1f)] public float slowScale = 0f;

    static float until;

    // Play를 누를 때마다 처음 값으로
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { until = 0f; }

    void Start()
    {
        if (!GameManager.IsPlaying) return;
        // 이펙트가 먼저 사라져도 되도록 GameManager 에서 돌린다
        GameManager.Instance.StartCoroutine(Stop(stopTime, slowScale));
    }

    static IEnumerator Stop(float t, float scale)
    {
        until = Mathf.Max(until, Time.unscaledTime + t);
        Time.timeScale = scale;
        while (Time.unscaledTime < until) yield return null;
        // 내가 바꾼 값 그대로일 때만 되돌린다 (그사이 RETRY 등으로 바뀌었으면 그대로 둠)
        if (Mathf.Approximately(Time.timeScale, scale)) Time.timeScale = 1f;
    }
}
