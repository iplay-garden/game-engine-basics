#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// 演示前检查窗口 — 菜单 Tools → 演示前检查 (GE14)
// 放在哪里：Assets 里任意位置（推荐 Assets/Editor 文件夹）。不要挂到游戏物体上
// 什么都不改，只“读取”。修改由自己动手
public class DemoCheck : EditorWindow
{
    // level: 0 = 通过, 1 = 要确认, 2 = 必须修改, 3 = 参考
    struct Item
    {
        public int level;
        public string text;
        public Object target;
    }

    readonly List<Item> items = new List<Item>();
    Vector2 scroll;

    [MenuItem("Tools/演示前检查 (GE14)")]
    static void Open()
    {
        DemoCheck w = GetWindow<DemoCheck>("演示前检查");
        w.minSize = new Vector2(440, 380);
        w.Run();
    }

    void OnEnable()
    {
        Run();
    }

    void Add(int level, string text, Object target = null)
    {
        items.Add(new Item { level = level, text = text, target = target });
    }

    void Run()
    {
        items.Clear();
        Scene scene = SceneManager.GetActiveScene();

        // 1. 脚本错误
        if (EditorUtility.scriptCompilationFailed)
            Add(2, "有脚本错误。先改 Console 窗口里的红色行。有错误就无法打包。");
        else
            Add(0, "没有脚本错误");

        // 2. 保存场景
        if (string.IsNullOrEmpty(scene.path))
            Add(2, "场景还没有保存成文件。按 Ctrl+S 保存。");
        else if (scene.isDirty)
            Add(1, "场景有未保存的修改（Ctrl+S）。打包使用的是已保存的场景。");
        else
            Add(0, "场景已保存：" + scene.name);

        // 3. Build Profiles 的 Scene List
        EditorBuildSettingsScene[] list = EditorBuildSettings.scenes;
        int enabledCount = 0;
        int firstIndex = -1;
        bool inList = false;
        for (int i = 0; i < list.Length; i++)
        {
            if (!list[i].enabled) continue;
            enabledCount++;
            if (firstIndex < 0) firstIndex = i;
            if (list[i].path == scene.path) inList = true;
        }
        if (enabledCount == 0)
            Add(2, "Scene List 是空的。File → Build Profiles → Scene List → Add Open Scenes");
        else if (!inList)
            Add(2, "当前打开的场景（" + scene.name + "）不在 Scene List 里，或者没有勾选。");
        else
        {
            Add(0, "当前场景在 Scene List 里（已勾选场景 " + enabledCount + " 个）");
            if (list[firstIndex].path != scene.path)
                Add(1, "打包后从 Scene List 最上面的场景（" + System.IO.Path.GetFileNameWithoutExtension(list[firstIndex].path)
                    + "）开始。确认要演示的场景在最上面。");
        }

        // 4. GameManager 的空栏
        MonoBehaviour gm = FindByTypeName("GameManager");
        if (gm == null)
            Add(2, "场景里没有 GameManager。");
        else
        {
            int before = items.Count;
            CheckEmpty(gm, new[] { "titlePanel", "hudPanel", "resultPanel", "resultTitle" }, 2);
            CheckEmpty(gm, new[] { "scoreText", "sfxSource", "winClip", "loseClip" }, 1);
            if (items.Count == before) Add(0, "GameManager 的画面 · 文字 · 声音栏都已填好");
        }

        // 5. PlaytestLog（第 13 周的试玩记录部件）
        MonoBehaviour log = FindByTypeName("PlaytestLog");
        if (log != null)
        {
            SerializedProperty p = new SerializedObject(log).FindProperty("showOverlay");
            if (p != null && p.boolValue)
                Add(1, "PlaytestLog 方框（Show Overlay）开着，在 .exe 画面里也会显示。演示前请删除 PlaytestLog（组件菜单 → Remove Component）。", log);
            else
                Add(1, "挂着 PlaytestLog。方框虽然关了，但在 .exe 里也会在打包文件夹里生成 Playtest 文件夹（记录文件）。建议演示前删除。", log);
        }
        else
            Add(0, "没有 PlaytestLog（已为演示整理好）");

        // 6. EventSystem（按钮能被点击需要它）
        EventSystem es = Object.FindFirstObjectByType<EventSystem>(FindObjectsInactive.Include);
        if (es == null)
            Add(2, "没有 EventSystem。按钮点不了。（GameObject → UI → Event System）");
        else
            Add(0, "有 EventSystem");

        // 7. Audio Listener（听声音的耳朵 — 只要一个）
        AudioListener[] ears = Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        if (ears.Length == 0)
            Add(1, "没有 Audio Listener。听不到声音（一般在 Main Camera 上）。");
        else if (ears.Length > 1)
            Add(1, "Audio Listener 有 " + ears.Length + " 个。只在一个摄像机上保留。", ears[1].gameObject);

        // 8. 丢失的脚本（Missing Script）
        int missing = 0;
        GameObject firstMissing = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                int c = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
                if (c > 0)
                {
                    missing += c;
                    if (firstMissing == null) firstMissing = t.gameObject;
                }
            }
        }
        if (missing > 0)
            Add(1, "丢失脚本的组件（Missing）" + missing + " 个 — 删除或重新放入脚本。", firstMissing);

        // 9. Player Settings
        if (PlayerSettings.companyName == "DefaultCompany")
            Add(1, "Company Name 还是默认值（DefaultCompany）。改成自己的名字。（Edit → Project Settings → Player）");
        Add(3, "Product Name: " + PlayerSettings.productName + " — 会成为游戏窗口标题和 .exe 名称。");
        Add(3, "Fullscreen Mode: " + PlayerSettings.fullScreenMode);
    }

    void CheckEmpty(MonoBehaviour target, string[] fields, int level)
    {
        SerializedObject so = new SerializedObject(target);
        foreach (string f in fields)
        {
            SerializedProperty p = so.FindProperty(f);
            if (p == null || p.propertyType != SerializedPropertyType.ObjectReference) continue;
            if (p.objectReferenceValue == null)
                Add(level, target.GetType().Name + " 的“" + ObjectNames.NicifyVariableName(f) + "”栏是空的。", target);
        }
    }

    static MonoBehaviour FindByTypeName(string typeName)
    {
        MonoBehaviour[] all = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (MonoBehaviour mb in all)
        {
            if (mb != null && mb.GetType().Name == typeName) return mb;
        }
        return null;
    }

    void OnGUI()
    {
        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("当前场景：" + SceneManager.GetActiveScene().name, EditorStyles.boldLabel);
        if (GUILayout.Button("重新检查", GUILayout.Height(26))) Run();

        int must = 0;
        int check = 0;
        foreach (Item it in items)
        {
            if (it.level == 2) must++;
            else if (it.level == 1) check++;
        }
        if (must == 0 && check == 0)
            EditorGUILayout.HelpBox("全部通过。不过一定要用打包好的 .exe 亲自玩一局。", MessageType.Info);
        else
            EditorGUILayout.HelpBox("必须修改 " + must + " 个 · 要确认 " + check + " 个", must > 0 ? MessageType.Error : MessageType.Warning);

        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (Item it in items)
        {
            EditorGUILayout.BeginHorizontal();
            string head = it.level == 2 ? "[必须改] " : it.level == 1 ? "[确认] " : it.level == 0 ? "[OK] " : "[参考] ";
            MessageType mt = it.level == 2 ? MessageType.Error : it.level == 1 ? MessageType.Warning : MessageType.None;
            EditorGUILayout.HelpBox(head + it.text, mt);
            if (it.target != null && GUILayout.Button("选中", GUILayout.Width(44), GUILayout.Height(38)))
            {
                Selection.activeObject = it.target;
                EditorGUIUtility.PingObject(it.target);
            }
            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.EndScrollView();
    }
}
#endif
