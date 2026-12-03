using UnityEngine;

// 이 이펙트가 나올 때 화면(카메라)을 잠깐 흔든다
// 붙일 곳: 이펙트 프리팹 (FX_Lose · FX_Hit 등) — GameManager.SpawnFx 로 생길 때 흔들린다
// 카메라에는 CameraShaker 가 자동으로 붙는다 (직접 붙이지 않아도 됨)
public class FxShake : MonoBehaviour
{
    // 흔들리는 세기 (미터). 0.05 = 살짝 · 0.3 = 크게
    public float strength = 0.15f;
    // 흔들리는 시간 (초)
    public float duration = 0.25f;

    void Start()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        CameraShaker shaker = cam.GetComponent<CameraShaker>();
        if (shaker == null) shaker = cam.gameObject.AddComponent<CameraShaker>();
        shaker.Shake(strength, duration);
    }
}
