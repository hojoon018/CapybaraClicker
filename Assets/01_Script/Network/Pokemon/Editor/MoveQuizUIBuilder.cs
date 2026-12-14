#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// 기술 퀴즈 UI를 지금 열린 씬에 한 번 배치하고, 인스펙터 연결과 프리팹 저장까지 해 주는 에디터 전용 도구
public static class MoveQuizUIBuilder
{
    private const string RootName = "UI_MoveQuiz";
    private const string GroupName = "--- UI ---";
    private const string PrefabFolder = "Assets/02_Prefab/UI";
    private const string PrefabPath = PrefabFolder + "/UI_MoveQuiz.prefab";
    private const string EnglishFontName = "LilitaOne SDF";
    private const string KoreanFontName = "ONE-Mobile-POP SDF";
    private const string EnglishOutlinePath = "Assets/06_Font/LilitaOne SDF Outline.mat";
    private const string KoreanOutlinePath = "Assets/06_Font/ONE-Mobile-POP_Outline_BlackThin_Material.mat";
    private const string SpriteFolder = "Assets/03_Sprite/UI/";

    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    // 잠긴 버튼도 반투명해지지 않고 회색으로만 어두워지게 한다
    private static readonly Color DisabledColor = new Color(0.55f, 0.55f, 0.55f, 1f);

    [MenuItem("Tools/Pokedex/Build Move Quiz UI")]
    internal static void Build()
    {
        // 1. 이미 배치되어 있으면 중복으로 만들지 않는다
        if (GameObject.Find(RootName) != null)
        {
            EditorUtility.DisplayDialog("기술 퀴즈 UI", $"씬에 {RootName}이(가) 이미 있어요.\n지우고 다시 실행해 주세요.", "확인");
            return;
        }

        // 2. 도감 화면과 같은 글꼴·외곽선 머티리얼·스프라이트를 찾는다
        TMP_FontAsset englishFont = FindFont(EnglishFontName);
        TMP_FontAsset koreanFont = FindFont(KoreanFontName);
        Material englishOutline = AssetDatabase.LoadAssetAtPath<Material>(EnglishOutlinePath);
        Material koreanOutline = AssetDatabase.LoadAssetAtPath<Material>(KoreanOutlinePath);
        Sprite background = LoadSprite("Login/Login_Background");
        Sprite card = LoadSprite("Main/Main_PanelBg");
        Sprite iconBox = LoadSprite("Main/Main_SlotIconBox");
        Sprite yellowButton = LoadSprite("Login/Login_Button_Yellow");

        // 3. 캔버스 루트를 만든다 (도감 화면과 같은 기준 해상도, 도감보다 위에 그려지도록 정렬 순서를 높인다)
        GameObject root = new GameObject(RootName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.layer = LayerMask.NameToLayer("UI");
        GameObject group = GameObject.Find(GroupName);
        if (group != null)
        {
            root.transform.SetParent(group.transform, false);
        }

        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 2400f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        UI_MoveQuiz quiz = root.AddComponent<UI_MoveQuiz>();

        // 4. 도감 제목 오른쪽, 검색 버튼 바로 위에 같은 모양의 퀴즈 열기 버튼을 둔다
        Button openButton = CreateButton("OpenButton", root.transform, new Vector2(440f, 1020f), new Vector2(140f, 140f), iconBox, "퀴즈", koreanFont, koreanOutline, 44f);

        // 5. 화면 전체를 덮는 불투명 패널을 만든다 (뒤의 도감 화면과 버튼을 가린다)
        RectTransform panel = CreateRect("Panel", root.transform, Vector2.zero, Vector2.zero);
        panel.anchorMin = Vector2.zero;
        panel.anchorMax = Vector2.one;
        panel.gameObject.AddComponent<Image>().sprite = background;

        // 6. 패널 안 요소를 도감 화면과 같은 자리 구성으로 배치한다
        CreateText("TitleText", panel, new Vector2(0f, 1020f), new Vector2(700f, 160f), "기술 퀴즈", koreanFont, koreanOutline, 110f);
        Button closeButton = CreateButton("CloseButton", panel, new Vector2(440f, 1020f), new Vector2(140f, 140f), iconBox, "닫기", koreanFont, koreanOutline, 44f);
        TMP_Text scoreText = CreateText("ScoreText", panel, new Vector2(0f, 850f), new Vector2(900f, 120f), "점수 0 / 0", koreanFont, koreanOutline, 70f);

        RectTransform cardRect = CreateRect("Card", panel, new Vector2(0f, 310f), new Vector2(1000f, 872f));
        Image cardImage = cardRect.gameObject.AddComponent<Image>();
        cardImage.sprite = card;
        cardImage.raycastTarget = false;
        TMP_Text pokemonNameText = CreateText("PokemonNameText", cardRect, new Vector2(0f, 340f), new Vector2(900f, 110f), "No.---", koreanFont, koreanOutline, 72f);
        RectTransform imageRect = CreateRect("PokemonImage", cardRect, new Vector2(0f, -50f), new Vector2(620f, 620f));
        RawImage pokemonImage = imageRect.gameObject.AddComponent<RawImage>();
        pokemonImage.raycastTarget = false;

        TMP_Text questionText = CreateText("QuestionText", panel, new Vector2(0f, -270f), new Vector2(1000f, 220f), "기술 이름\n배울 수 있을까?", koreanFont, koreanOutline, 72f);
        Button oButton = CreateButton("OButton", panel, new Vector2(-250f, -500f), new Vector2(460f, 150f), yellowButton, "O", englishFont, englishOutline, 100f);
        Button xButton = CreateButton("XButton", panel, new Vector2(250f, -500f), new Vector2(460f, 150f), yellowButton, "X", englishFont, englishOutline, 100f);
        TMP_Text resultText = CreateText("ResultText", panel, new Vector2(0f, -680f), new Vector2(1000f, 140f), string.Empty, koreanFont, koreanOutline, 52f);
        Button nextButton = CreateButton("NextButton", panel, new Vector2(0f, -860f), new Vector2(560f, 125f), yellowButton, "다음 문제", koreanFont, koreanOutline, 60f);

        // 7. UI_MoveQuiz의 [SerializeField] 칸에 만든 오브젝트를 연결한다
        SerializedObject serialized = new SerializedObject(quiz);
        serialized.FindProperty("_openButton").objectReferenceValue = openButton;
        serialized.FindProperty("_closeButton").objectReferenceValue = closeButton;
        serialized.FindProperty("_panel").objectReferenceValue = panel.gameObject;
        serialized.FindProperty("_pokemonImage").objectReferenceValue = pokemonImage;
        serialized.FindProperty("_pokemonNameText").objectReferenceValue = pokemonNameText;
        serialized.FindProperty("_questionText").objectReferenceValue = questionText;
        serialized.FindProperty("_oButton").objectReferenceValue = oButton;
        serialized.FindProperty("_xButton").objectReferenceValue = xButton;
        serialized.FindProperty("_resultText").objectReferenceValue = resultText;
        serialized.FindProperty("_scoreText").objectReferenceValue = scoreText;
        serialized.FindProperty("_nextButton").objectReferenceValue = nextButton;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        // 8. 편집할 때 도감 화면을 가리지 않게 패널을 꺼 두고, Ctrl+Z로 되돌릴 수 있게 등록한다
        panel.gameObject.SetActive(false);
        Undo.RegisterCreatedObjectUndo(root, "Build Move Quiz UI");

        // 9. 프리팹으로 저장하고 씬을 저장 필요 상태로 표시한다
        Directory.CreateDirectory(PrefabFolder);
        PrefabUtility.SaveAsPrefabAssetAndConnect(root, PrefabPath, InteractionMode.UserAction);
        EditorSceneManager.MarkSceneDirty(root.scene);
        Selection.activeGameObject = root;
        Debug.Log($"[MoveQuizUIBuilder] 배치 완료, 프리팹 저장: {PrefabPath} (씬을 Ctrl+S로 저장하세요)");
    }

    // 이름이 정확히 같은 TMP 글꼴 에셋을 찾는다. 없으면 null (TMP 기본 글꼴이 쓰인다)
    private static TMP_FontAsset FindFont(string fontName)
    {
        // 1. 이름이 들어간 TMP 글꼴 에셋 중 정확히 같은 것을 고른다
        foreach (string guid in AssetDatabase.FindAssets($"t:TMP_FontAsset {fontName}"))
        {
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guid));
            if (font != null && font.name == fontName)
            {
                return font;
            }
        }

        // 2. 못 찾으면 경고만 남긴다
        Debug.LogWarning($"[MoveQuizUIBuilder] 글꼴을 찾지 못했어요: {fontName}");
        return null;
    }

    // UI 스프라이트 폴더에서 스프라이트를 불러온다. 없으면 경고를 남긴다
    private static Sprite LoadSprite(string name)
    {
        // 1. 경로로 불러오고, 없으면 경고만 남긴다 (색만 있는 사각형으로 그려진다)
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpriteFolder}{name}.png");
        if (sprite == null)
        {
            Debug.LogWarning($"[MoveQuizUIBuilder] 스프라이트를 찾지 못했어요: {name}");
        }

        return sprite;
    }

    // 부모 가운데를 기준으로 위치와 크기를 정한 빈 UI 오브젝트를 만든다
    private static RectTransform CreateRect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        // 1. RectTransform이 달린 오브젝트를 부모 아래에 만든다
        GameObject gameObject = new GameObject(name, typeof(RectTransform));
        gameObject.layer = LayerMask.NameToLayer("UI");
        gameObject.transform.SetParent(parent, false);

        // 2. 앵커, 위치, 크기를 정한다
        RectTransform rect = (RectTransform)gameObject.transform;
        rect.anchorMin = Center;
        rect.anchorMax = Center;
        rect.pivot = Center;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    // 외곽선이 있는 가운데 정렬 TMP 텍스트를 만든다
    private static TextMeshProUGUI CreateText(string name, Transform parent, Vector2 position, Vector2 size, string text, TMP_FontAsset font, Material outline, float fontSize)
    {
        // 1. 자리를 만들고 텍스트 컴포넌트를 붙인다
        RectTransform rect = CreateRect(name, parent, position, size);
        TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();

        // 2. 글꼴과 외곽선을 정한다 (외곽선 머티리얼은 글꼴을 정한 뒤에 넣어야 남는다)
        if (font != null)
        {
            label.font = font;
        }

        if (outline != null)
        {
            label.fontSharedMaterial = outline;
        }

        // 3. 모양을 정한다 (글자는 클릭을 가로채지 않게 한다)
        label.text = text;
        label.fontSize = fontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;
        return label;
    }

    // 스프라이트 배경과 외곽선 글자가 있는 버튼을 만든다
    private static Button CreateButton(string name, Transform parent, Vector2 position, Vector2 size, Sprite sprite, string label, TMP_FontAsset font, Material outline, float fontSize)
    {
        // 1. 자리를 만들고 배경 이미지를 붙인다
        RectTransform rect = CreateRect(name, parent, position, size);
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;

        // 2. 버튼을 붙이고, 잠겼을 때 반투명 대신 회색이 되게 한다
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.disabledColor = DisabledColor;
        button.colors = colors;

        // 3. 가운데에 글자를 넣는다
        CreateText("Text", rect, Vector2.zero, size, label, font, outline, fontSize);
        return button;
    }
}
#endif
