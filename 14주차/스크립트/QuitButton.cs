using UnityEngine;

// 버튼으로 게임 끝내기 — 타이틀 · 결과 화면의 EXIT 버튼에 연결
// 붙일 곳: GameManager 오브젝트 (아무 오브젝트나 됨)
// 연결: 버튼 → On Click () → + → GameManager를 끌어 넣기 → QuitButton → Quit ()
// 참고: 키보드 ESC 종료는 9주차 GameManager에 이미 들어 있다
public class QuitButton : MonoBehaviour
{
    public void Quit()
    {
#if UNITY_EDITOR
        // 에디터에서는 Play를 멈춘다 (Application.Quit은 에디터에서는 아무 일도 하지 않는다)
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // 빌드(.exe)에서는 게임 창을 닫는다
        Application.Quit();
#endif
    }
}
