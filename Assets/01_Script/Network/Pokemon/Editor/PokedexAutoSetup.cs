#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// PokedexScene이 열려 있으면 이름 사전 연결과 기술 퀴즈 UI 배치를 한 번만 자동으로 해 주는 에디터 전용 도구
[InitializeOnLoad]
public static class PokedexAutoSetup
{
    private const string SceneName = "PokedexScene";
    private const string NameTablePath = "Assets/07_Data/PokemonKoreanNames.json";
    private const string QuizRootName = "UI_MoveQuiz";
    private const string DoneKey = "CapybaraClicker.PokedexAutoSetup.Done";

    static PokedexAutoSetup()
    {
        // 1. 컴파일이 끝난 직후와, 씬을 열 때마다 확인한다
        EditorApplication.delayCall += Run;
        EditorSceneManager.sceneOpened += (scene, mode) => EditorApplication.delayCall += Run;
    }

    // 다시 실행하고 싶을 때 쓰는 메뉴 (완료 표시를 지우고 바로 실행한다)
    [MenuItem("Tools/Pokedex/Run Auto Setup Again")]
    private static void RunAgain()
    {
        // 1. 완료 표시를 지우고 실행한다
        EditorPrefs.DeleteKey(DoneKey);
        Run();
    }

    private static void Run()
    {
        // 1. 이미 끝냈거나, 플레이 중이거나, 도감 씬이 열려 있지 않으면 아무것도 하지 않는다
        Scene scene = SceneManager.GetActiveScene();
        if (EditorPrefs.GetBool(DoneKey) || EditorApplication.isPlayingOrWillChangePlaymode || scene.name != SceneName)
        {
            return;
        }

        // 2. 매니저와 이름 사전 파일을 찾는다 (하나라도 없으면 완료로 표시하지 않고 다음 기회에 다시 한다)
        PokedexManager manager = Object.FindFirstObjectByType<PokedexManager>();
        TextAsset nameTable = AssetDatabase.LoadAssetAtPath<TextAsset>(NameTablePath);
        if (manager == null || nameTable == null)
        {
            Debug.LogWarning($"[PokedexAutoSetup] 매니저({manager != null}) 또는 이름 사전({nameTable != null})을 찾지 못해 연결하지 못했어요.");
            return;
        }

        // 3. 매니저의 Name Table Json 칸에 이름 사전을 연결한다
        SerializedObject serialized = new SerializedObject(manager);
        serialized.FindProperty("_nameTableJson").objectReferenceValue = nameTable;
        serialized.ApplyModifiedProperties();

        // 4. 기술 퀴즈 UI가 없으면 배치한다 (인스펙터 연결과 프리팹 저장까지 함께 된다)
        if (GameObject.Find(QuizRootName) == null)
        {
            MoveQuizUIBuilder.Build();
        }

        // 5. 씬을 저장하고 완료로 표시한다
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorPrefs.SetBool(DoneKey, true);
        Debug.Log("[PokedexAutoSetup] 이름 사전 연결, 기술 퀴즈 UI 배치, 씬 저장을 마쳤어요.");
    }
}
#endif
