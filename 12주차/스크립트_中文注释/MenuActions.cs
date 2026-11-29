using UnityEngine;
using UnityEngine.UI;

// 可连接到标题 · 结果按钮的小功能：退出游戏 · 声音开/关
// 挂在：空物体 MenuActions（或 GameManager 物体上）
// 连接：按钮 On Click () → + → 这个物体 → MenuActions → Quit () 或 ToggleSound ()
public class MenuActions : MonoBehaviour
{
    [Header("Sound button (optional)")]
    // 声音按钮的图标 Image（在 Icon_SoundOn / Icon_SoundOff 之间切换）
    public Image soundIcon;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    // 退出游戏 — 只在打包后（.exe）才会关闭。编辑器里只在 Console 显示文字
    public void Quit()
    {
        Debug.Log("Quit (build only)");
        Application.Quit();
    }

    // 全部声音开 / 关（AudioListener 音量）
    public void ToggleSound()
    {
        AudioListener.volume = AudioListener.volume > 0f ? 0f : 1f;
        RefreshIcon();
    }

    void Start()
    {
        RefreshIcon();
    }

    void RefreshIcon()
    {
        if (soundIcon == null) return;
        bool on = AudioListener.volume > 0f;
        Sprite s = on ? soundOnSprite : soundOffSprite;
        if (s != null) soundIcon.sprite = s;
    }
}
