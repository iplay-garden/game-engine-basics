using UnityEngine;

// FxShake 가 카메라에 자동으로 붙이는 부품 — 직접 붙이지 않아도 된다
// CameraFollow 와 같이 써도 되도록: 다음 프레임 Update 에서 흔든 만큼 되돌리고, LateUpdate 맨 마지막에 다시 흔든다
[DefaultExecutionOrder(10000)]
public class CameraShaker : MonoBehaviour
{
    float strength;
    float timeLeft;
    float total;
    Vector3 applied;

    public void Shake(float newStrength, float duration)
    {
        // 지금 흔들림보다 센 것이 오면 그것으로 바꾼다
        float now = total > 0f ? strength * Mathf.Clamp01(timeLeft / total) : 0f;
        if (newStrength < now) return;
        strength = newStrength;
        total = Mathf.Max(0.01f, duration);
        timeLeft = total;
    }

    void Update()
    {
        // 지난 프레임에 흔든 만큼 원래 자리로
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
        // 처음에 세게, 점점 약하게
        float k = Mathf.Clamp01(timeLeft / total);
        applied = Random.insideUnitSphere * strength * k;
        transform.position += applied;
    }
}
