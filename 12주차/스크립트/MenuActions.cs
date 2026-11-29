using UnityEngine;
using UnityEngine.UI;

// 타이틀 · 결과 버튼에 연결할 작은 기능 모음: 게임 끄기 · 소리 켜기/끄기
// 붙일 곳: 빈 오브젝트 MenuActions (또는 GameManager 오브젝트)
// 연결: 버튼 On Click () → + → 이 오브젝트 → MenuActions → Quit () 또는 ToggleSound ()
public class MenuActions : MonoBehaviour
{
    [Header("Sound button (optional)")]
    // 소리 버튼의 아이콘 Image (Icon_SoundOn / Icon_SoundOff 를 바꿔 끼움)
    public Image soundIcon;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    // 게임 끄기 — 빌드(.exe)에서만 꺼진다. 에디터에서는 Console에 글자만 나온다
    public void Quit()
    {
        Debug.Log("Quit (build only)");
        Application.Quit();
    }

    // 소리 전체 켜기 / 끄기 (AudioListener 볼륨)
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
