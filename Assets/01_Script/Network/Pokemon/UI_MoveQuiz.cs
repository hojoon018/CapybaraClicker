using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 기술 퀴즈 화면: 매니저에게 문제를 받아 그리고, O/X 답을 채점한다
public class UI_MoveQuiz : MonoBehaviour
{
    private const string LoadingMessage = "문제를 준비하는 중...";
    private const string FailedMessage = "문제를 만들지 못했어요.\n다음 문제를 눌러 다시 시도해 주세요.";

    private static readonly Color CorrectColor = new Color(0.45f, 0.9f, 0.55f);
    private static readonly Color WrongColor = new Color(1f, 0.5f, 0.5f);

    [SerializeField] private Button _openButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private GameObject _panel;
    [SerializeField] private RawImage _pokemonImage;
    [SerializeField] private TMP_Text _pokemonNameText;
    [SerializeField] private TMP_Text _questionText;
    [SerializeField] private Button _oButton;
    [SerializeField] private Button _xButton;
    [SerializeField] private TMP_Text _resultText;
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private Button _nextButton;

    private PokedexManager _manager;
    private MoveQuizQuestion _question;
    private bool _isAnswered;
    private bool _isLoading;
    private int _correctCount;
    private int _totalCount;

    private void Start()
    {
        // 1. 매니저를 기억한다
        _manager = PokedexManager.Instance;

        // 2. 버튼에 할 일을 연결한다
        _openButton.onClick.AddListener(Open);
        _closeButton.onClick.AddListener(Close);
        _oButton.onClick.AddListener(() => Answer(true));
        _xButton.onClick.AddListener(() => Answer(false));
        _nextButton.onClick.AddListener(OnClickNext);

        // 3. 처음에는 패널을 닫아 두고 점수를 그린다
        _panel.SetActive(false);
        DrawScore();
    }

    // 버튼: 퀴즈 열기 (아직 문제가 없으면 첫 문제를 받는다)
    private async void Open()
    {
        // 1. 패널을 켜고, 처음이면 첫 문제를 받는다
        _panel.SetActive(true);
        if (_question == null && !_isLoading)
        {
            await LoadQuestionAsync();
        }
    }

    // 버튼: 퀴즈 닫기 (점수와 지금 문제는 그대로 남는다)
    private void Close()
    {
        // 1. 패널만 끈다
        _panel.SetActive(false);
    }

    // 버튼: 다음 문제
    private async void OnClickNext()
    {
        await LoadQuestionAsync();
    }

    // 매니저에게 새 문제를 받아 화면에 그린다
    private async Task LoadQuestionAsync()
    {
        // 1. 불러오는 동안 모든 답 버튼을 잠그고 안내 문구를 띄운다
        _isLoading = true;
        SetButtons(false, false);
        _questionText.text = LoadingMessage;
        _resultText.text = string.Empty;

        // 2. 문제를 받는다 (예외가 나도 버튼이 잠긴 채로 남지 않게 실패로 처리한다)
        MoveQuizQuestion question;
        try
        {
            question = await _manager.CreateMoveQuizAsync();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            question = null;
        }

        // 3. 기다리는 동안 화면이 파괴됐으면 아무것도 하지 않는다
        if (this == null)
        {
            return;
        }

        _isLoading = false;

        // 4. 실패하면 안내하고 다음 문제 버튼만 열어 둔다
        if (question == null)
        {
            _questionText.text = FailedMessage;
            SetButtons(false, true);
            return;
        }

        // 5. 새 문제를 그리고 O/X만 누를 수 있게 한다
        _question = question;
        _isAnswered = false;
        DrawQuestion(question);
        SetButtons(true, false);
    }

    // O/X 답을 채점하고 해설을 보여준다
    private void Answer(bool guessCanLearn)
    {
        // 1. 문제가 없거나 이미 답했으면 무시한다
        if (_question == null || _isAnswered)
        {
            return;
        }

        _isAnswered = true;

        // 2. 채점하고 점수를 올린다
        bool isCorrect = guessCanLearn == _question.CanLearn;
        _totalCount++;
        if (isCorrect)
        {
            _correctCount++;
        }

        // 3. 결과와 해설을 보여준다
        _resultText.text = $"{(isCorrect ? "정답!" : "아쉬워요!")}\n{_question.Explanation}";
        _resultText.color = isCorrect ? CorrectColor : WrongColor;
        DrawScore();

        // 4. 이제 다음 문제만 누를 수 있게 한다
        SetButtons(false, true);
    }

    // 문제 포켓몬과 질문을 화면에 그린다
    private void DrawQuestion(MoveQuizQuestion question)
    {
        // 1. 포켓몬 이미지 (없으면 끈다)
        _pokemonImage.texture = question.Texture;
        _pokemonImage.enabled = question.Texture != null;

        // 2. 번호와 이름 (한글 이름이 없으면 영어 이름)
        PokemonData pokemon = question.Pokemon;
        string pokemonName = string.IsNullOrEmpty(pokemon.koreanName) ? pokemon.name : pokemon.koreanName;
        _pokemonNameText.text = $"No.{pokemon.id:D3} {pokemonName}";

        // 3. 질문 (기술 이름은 노란색으로 강조)
        _questionText.text = $"<color=#FFD54A>{question.MoveDisplayName}</color>\n배울 수 있을까?";
    }

    // 점수를 그린다
    private void DrawScore()
    {
        // 1. 맞힌 수 / 푼 수
        _scoreText.text = $"점수 {_correctCount} / {_totalCount}";
    }

    // O/X 버튼과 다음 문제 버튼을 잠그거나 푼다
    private void SetButtons(bool canAnswer, bool canGoNext)
    {
        // 1. 답 버튼과 다음 문제 버튼의 잠금 상태를 정한다
        _oButton.interactable = canAnswer;
        _xButton.interactable = canAnswer;
        _nextButton.interactable = canGoNext;
    }
}
