using UnityEngine;

// 用按钮结束游戏 — 连接到标题 · 结果画面的 EXIT 按钮
// 挂在哪里：GameManager 物体（任何物体都可以）
// 连接：按钮 → On Click () → + → 拖入 GameManager → QuitButton → Quit ()
// 参考：键盘 ESC 退出已经写在第 9 周的 GameManager 里
public class QuitButton : MonoBehaviour
{
    public void Quit()
    {
#if UNITY_EDITOR
        // 在编辑器里停止 Play（Application.Quit 在编辑器里不起作用）
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // 在打包版（.exe）里关闭游戏窗口
        Application.Quit();
#endif
    }
}
