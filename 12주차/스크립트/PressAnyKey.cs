using UnityEngine;
using UnityEngine.InputSystem;

// 타이틀에서 아무 키(ESC 제외)나 누르면 게임 시작 — START 버튼과 함께 써도 된다
// 붙일 곳: TitlePanel (패널이 켜져 있을 때만 작동)
// 필요한 것: 9주차 GameManager (StartGame 함수)
public class PressAnyKey : MonoBehaviour
{
    // 체크하면 마우스 왼쪽 클릭으로도 시작 (버튼을 눌러도 시작되니 보통은 끔)
    public bool mouseClickToo = false;
    // 패널이 켜진 뒤 이 시간(초) 동안은 무시 — RETRY 직후 키가 겹쳐 눌리는 것 방지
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
        // ESC는 GameManager에서 '게임 종료'로 쓰므로 뺀다
        if (kb != null && kb.anyKey.wasPressedThisFrame && !kb.escapeKey.wasPressedThisFrame)
            pressed = true;

        Mouse mouse = Mouse.current;
        if (mouseClickToo && mouse != null && mouse.leftButton.wasPressedThisFrame)
            pressed = true;

        if (pressed) GameManager.Instance.StartGame();
    }
}
