using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

// 试玩记录器：每玩完一局，把测试者 · 结果 · 分数 · 用时写进文件
// 挂在：GameManager 物体（或空物体）— 场景里要有第 9 周的 GameManager
// 文件：项目文件夹/Playtest/playtest_log.csv（在 Assets 外面 · 可用 Excel 打开）
// 画面左下角的小表：按 F1 开关。期末演示前取消勾选 Show Overlay
public class PlaytestLog : MonoBehaviour
{
    // 现在在玩的人（换测试者时改这里：A · B · C）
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
        // 结果文字和 Win Message 相同就是成功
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
            // 只在第一次新建时写标题行（UTF-8 BOM，Excel 里中文不乱码）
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
