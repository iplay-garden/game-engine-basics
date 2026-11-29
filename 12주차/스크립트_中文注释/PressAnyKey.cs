using UnityEngine;
using UnityEngine.InputSystem;

// 在标题画面按任意键（ESC 除外）开始游戏 — 可以和 START 按钮一起用
// 挂在：TitlePanel（只有面板打开时才生效）
// 需要：第 9 周的 GameManager（StartGame 函数）
public class PressAnyKey : MonoBehaviour
{
    // 勾选后鼠标左键也能开始（点按钮也会开始，一般不勾）
    public bool mouseClickToo = false;
    // 面板打开后这段时间（秒）内忽略输入 — 防止刚 RETRY 时按键重复
    public float ignoreSeconds = 0.3f;

    float shownAt;

    void OnEnable()
    {
        shownAt = Time.unscaledTime;
    }

    void Update()
    {
        if (Time.unscaledTime - shownAt < ignoreSeconds) return;
        if (GameManager.Instance == null || GameManager.IsPlaying) return;

        bool pressed = false;
        Keyboard kb = Keyboard.current;
        // ESC 在 GameManager 里用作“退出游戏”，所以排除
        if (kb != null && kb.anyKey.wasPressedThisFrame && !kb.escapeKey.wasPressedThisFrame)
            pressed = true;

        Mouse mouse = Mouse.current;
        if (mouseClickToo && mouse != null && mouse.leftButton.wasPressedThisFrame)
            pressed = true;

        if (pressed) GameManager.Instance.StartGame();
    }
}
