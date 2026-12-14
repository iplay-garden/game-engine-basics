#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// 시연 전 점검 창 — 메뉴 Tools → 시연 전 점검 (GE14)
// 넣을 곳: Assets 안 아무 곳 (Assets/Editor 폴더 추천). 게임 오브젝트에 붙이지 않는다
// 아무것도 바꾸지 않고 '읽기만' 한다. 고치는 것은 내가 직접 한다
public class DemoCheck : EditorWindow
{
    // level: 0 = 통과, 1 = 확인할 것, 2 = 꼭 고칠 것, 3 = 참고
    struct Item
    {
        public int level;
        public string text;
        public Object target;
    }

    readonly List<Item> items = new List<Item>();
    Vector2 scroll;

    [MenuItem("Tools/시연 전 점검 (GE14)")]
    static void Open()
    {
        DemoCheck w = GetWindow<DemoCheck>("시연 전 점검");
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

        // 1. 스크립트 에러
        if (EditorUtility.scriptCompilationFailed)
            Add(2, "스크립트 에러가 있습니다. Console 창의 빨간 줄부터 고치세요. 에러가 있으면 빌드가 되지 않습니다.");
        else
            Add(0, "스크립트 에러 없음");

        // 2. 씬 저장
        if (string.IsNullOrEmpty(scene.path))
            Add(2, "씬이 아직 파일로 저장되지 않았습니다. Ctrl+S로 저장하세요.");
        else if (scene.isDirty)
            Add(1, "씬에 저장하지 않은 변경이 있습니다 (Ctrl+S). 빌드는 저장된 씬으로 만들어집니다.");
        else
            Add(0, "씬 저장됨: " + scene.name);

        // 3. Build Profiles의 Scene List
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
            Add(2, "Scene List가 비어 있습니다. File → Build Profiles → Scene List → Add Open Scenes");
        else if (!inList)
            Add(2, "지금 연 씬(" + scene.name + ")이 Scene List에 없거나 체크가 꺼져 있습니다.");
        else
        {
            Add(0, "Scene List에 지금 씬이 들어 있음 (체크된 씬 " + enabledCount + "개)");
            if (list[firstIndex].path != scene.path)
                Add(1, "빌드는 Scene List 맨 위 씬(" + System.IO.Path.GetFileNameWithoutExtension(list[firstIndex].path)
                    + ")부터 시작합니다. 시연할 씬이 맨 위에 있는지 확인하세요.");
        }

        // 4. GameManager의 빈칸
        MonoBehaviour gm = FindByTypeName("GameManager");
        if (gm == null)
            Add(2, "씬에 GameManager가 없습니다.");
        else
        {
            int before = items.Count;
            CheckEmpty(gm, new[] { "titlePanel", "hudPanel", "resultPanel", "resultTitle" }, 2);
            CheckEmpty(gm, new[] { "scoreText", "sfxSource", "winClip", "loseClip" }, 1);
            if (items.Count == before) Add(0, "GameManager의 화면 · 글자 · 소리 칸이 모두 채워짐");
        }

        // 5. PlaytestLog (13주차 테스트 기록 부품)
        MonoBehaviour log = FindByTypeName("PlaytestLog");
        if (log != null)
        {
            SerializedProperty p = new SerializedObject(log).FindProperty("showOverlay");
            if (p != null && p.boolValue)
                Add(1, "PlaytestLog 상자(Show Overlay)가 켜져 있어 .exe 화면에도 보입니다. 시연 전에 PlaytestLog를 지우세요 (컴포넌트 메뉴 → Remove Component).", log);
            else
                Add(1, "PlaytestLog가 붙어 있습니다. 상자는 꺼져 있지만 .exe에서도 빌드 폴더에 Playtest 폴더(기록 파일)가 생깁니다. 시연 전에는 지우는 것을 추천합니다.", log);
        }
        else
            Add(0, "PlaytestLog 없음 (시연용으로 정리됨)");

        // 6. EventSystem (버튼이 눌리려면 필요)
        EventSystem es = Object.FindFirstObjectByType<EventSystem>(FindObjectsInactive.Include);
        if (es == null)
            Add(2, "EventSystem이 없습니다. 버튼이 눌리지 않습니다. (GameObject → UI → Event System)");
        else
            Add(0, "EventSystem 있음");

        // 7. Audio Listener (소리를 듣는 귀 — 하나만)
        AudioListener[] ears = Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        if (ears.Length == 0)
            Add(1, "Audio Listener가 없습니다. 소리가 들리지 않습니다 (보통 Main Camera에 있음).");
        else if (ears.Length > 1)
            Add(1, "Audio Listener가 " + ears.Length + "개입니다. 카메라 하나에만 남기세요.", ears[1].gameObject);

        // 8. 빠진 스크립트 (Missing Script)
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
            Add(1, "스크립트가 빠진 컴포넌트(Missing) " + missing + "개 — 지우거나 스크립트를 다시 넣으세요.", firstMissing);

        // 9. Player Settings
        if (PlayerSettings.companyName == "DefaultCompany")
            Add(1, "Company Name이 기본값(DefaultCompany)입니다. 내 이름으로 바꾸세요. (Edit → Project Settings → Player)");
        Add(3, "Product Name: " + PlayerSettings.productName + " — 게임 창 제목과 .exe 이름이 됩니다.");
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
                Add(level, target.GetType().Name + "의 '" + ObjectNames.NicifyVariableName(f) + "' 칸이 비어 있습니다.", target);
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
        EditorGUILayout.LabelField("지금 씬: " + SceneManager.GetActiveScene().name, EditorStyles.boldLabel);
        if (GUILayout.Button("다시 점검", GUILayout.Height(26))) Run();

        int must = 0;
        int check = 0;
        foreach (Item it in items)
        {
            if (it.level == 2) must++;
            else if (it.level == 1) check++;
        }
        if (must == 0 && check == 0)
            EditorGUILayout.HelpBox("모두 통과. 그래도 빌드한 .exe로 한 판은 꼭 직접 해 보세요.", MessageType.Info);
        else
            EditorGUILayout.HelpBox("꼭 고칠 것 " + must + "개 · 확인할 것 " + check + "개", must > 0 ? MessageType.Error : MessageType.Warning);

        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (Item it in items)
        {
            EditorGUILayout.BeginHorizontal();
            string head = it.level == 2 ? "[고칠 것] " : it.level == 1 ? "[확인] " : it.level == 0 ? "[OK] " : "[참고] ";
            MessageType mt = it.level == 2 ? MessageType.Error : it.level == 1 ? MessageType.Warning : MessageType.None;
            EditorGUILayout.HelpBox(head + it.text, mt);
            if (it.target != null && GUILayout.Button("선택", GUILayout.Width(44), GUILayout.Height(38)))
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
