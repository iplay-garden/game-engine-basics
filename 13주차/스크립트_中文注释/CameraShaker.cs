using UnityEngine;

// FxShake 自动挂到摄像机上的部件 — 不用自己挂
// 为了能和 CameraFollow 一起用：下一帧 Update 里先把晃动的量还原，LateUpdate 最后再晃
[DefaultExecutionOrder(10000)]
public class CameraShaker : MonoBehaviour
{
    float strength;
    float timeLeft;
    float total;
    Vector3 applied;

    public void Shake(float newStrength, float duration)
    {
        // 来了比现在更强的晃动就换成它
        float now = total > 0f ? strength * Mathf.Clamp01(timeLeft / total) : 0f;
        if (newStrength < now) return;
        strength = newStrength;
        total = Mathf.Max(0.01f, duration);
        timeLeft = total;
    }

    void Update()
    {
        // 把上一帧晃动的量还原
        if (applied != Vector3.zero)
        {
            transform.position -= applied;
            applied = Vector3.zero;
        }
    }

    void LateUpdate()
    {
        if (timeLeft <= 0f) return;
        timeLeft -= Time.unscaledDeltaTime;
        // 开始强，逐渐变弱
        float k = Mathf.Clamp01(timeLeft / total);
        applied = Random.insideUnitSphere * strength * k;
        transform.position += applied;
    }
}
