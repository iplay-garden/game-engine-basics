using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

// 플레이테스트 기록기: 한 판이 끝날 때마다 테스터 · 결과 · 점수 · 걸린 시간을 파일에 적는다
// 붙일 곳: GameManager 오브젝트 (또는 빈 오브젝트) — 9주차 GameManager 가 씬에 있어야 한다
// 파일: 프로젝트 폴더/Playtest/playtest_log.csv (Assets 바깥 · 엑셀로 열림)
// 화면 왼쪽 아래 작은 표: F1 로 켜고 끄기. 기말 시연 전에는 Show Overlay 체크를 끄기
public class PlaytestLog : MonoBehaviour
{
    // 지금 해 보는 사람 (테스터가 바뀌면 여기를 바꾸기: A · B · C)
    public string tester = "A";
    public bool showOverlay = true;

    static int rounds;
    static int wins;
    static float totalSeconds;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { rounds = 0; wins = 0; totalSeconds = 0f; }

    bool wasPlaying;
    float startTime;
    string lastLine = "";

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null && kb.f1Key.wasPressedThisFrame) showOverlay = !showOverlay;

        bool now = GameManager.IsPlaying;
        if (now && !wasPlaying) startTime = Time.time;
        if (!now && wasPlaying) RoundEnded();
        wasPlaying = now;
    }

    void RoundEnded()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        float seconds = Time.time - startTime;
        // 결과 글자가 Win Message 와 같으면 성공
        bool win = gm.resultTitle != null && gm.resultTitle.text == gm.winMessage;
        rounds++;
        if (win) wins++;
        totalSeconds += seconds;

        string line = string.Format("{0},{1},{2},{3},{4},{5:0.0},{6:0}",
            System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), tester, rounds,
            win ? "WIN" : "LOSE", gm.Score, seconds, gm.TimeLeft);
        lastLine = (win ? "WIN" : "LOSE") + "  score " + gm.Score + "  " + seconds.ToString("0.0") + "s";
        Debug.Log("[Playtest] " + line);

        try
        {
            string dir = Path.Combine(Application.dataPath, "..", "Playtest");
            Directory.CreateDirectory(dir);
            string file = Path.Combine(dir, "playtest_log.csv");
            // 처음 만들 때만 제목 줄 (엑셀에서 한글이 깨지지 않게 UTF-8 BOM)
            if (!File.Exists(file))
                File.WriteAllText(file, "time,tester,round,result,score,seconds,time_left\n", new UTF8Encoding(true));
            File.AppendAllText(file, line + "\n", new UTF8Encoding(false));
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[Playtest] could not write file: " + e.Message);
        }
    }

    void OnGUI()
    {
        if (!showOverlay) return;
        float s = Screen.height / 1080f;
        GUIStyle st = new GUIStyle(GUI.skin.box);
        st.fontSize = Mathf.RoundToInt(22 * s);
        st.alignment = TextAnchor.UpperLeft;
        st.padding = new RectOffset(12, 12, 8, 8);
        float avg = rounds > 0 ? totalSeconds / rounds : 0f;
        string text = "PLAYTEST  tester " + tester + "   (F1)\n"
                    + "rounds " + rounds + "   win " + wins + "   lose " + (rounds - wins) + "\n"
                    + "avg " + avg.ToString("0.0") + "s   last: " + lastLine;
        GUI.Box(new Rect(16 * s, Screen.height - 130 * s, 620 * s, 112 * s), text, st);
    }
}
