using UnityEngine;

// 这个特效出现时让画面（摄像机）短暂晃动
// 挂在：特效预制体（FX_Lose · FX_Hit 等）— 由 GameManager.SpawnFx 生成时晃动
// 摄像机上会自动加上 CameraShaker（不用自己挂）
public class FxShake : MonoBehaviour
{
    // 晃动强度（米）。0.05 = 轻微 · 0.3 = 很大
    public float strength = 0.15f;
    // 晃动时间（秒）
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
