using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호를 입력받고 로그인 버튼 누름을 받는 UI
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField, FormerlySerializedAs("_noticePopup")] private UI_ErrorPopup _errorPopup;

    private const string GameSceneName = "GameScene";
    private const int MaxRetry = 3;

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;

    // 입력한 이메일과 비밀번호가 규칙을 지키는지 답하는 명세.
    private readonly EmailSpecification _emailSpecification = new EmailSpecification();
    private readonly PasswordSpecification _passwordSpecification = new PasswordSpecification();

    // 게임 씬을 불러오는 중이면 true다. 두 번 불러오지 않게 막는다.
    private bool _isLoading;

    private void Start()
    {
        // 가입 또는 로그인을 맡을 유스케이스를 만든다.
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

        // 처음에는 안내 글을 비워 두고, 로그인 칸만 보이게 한다.
        _messageText.text = string.Empty;
        _loginPanel.SetActive(true);
        _loadingPanel.SetActive(false);

        // 로그인 버튼 누름과 두 입력 칸의 글자 바뀜을 구독한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
        _emailInputField.onValueChanged.AddListener(OnInputChanged);
        _passwordInputField.onValueChanged.AddListener(OnInputChanged);

        // 처음 입력 상태로 로그인 버튼을 켜거나 끈다.
        ValidateInputs();
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }

        // 입력 칸이 남아 있으면 구독을 해제한다.
        if (_emailInputField != null)
        {
            _emailInputField.onValueChanged.RemoveListener(OnInputChanged);
        }

        if (_passwordInputField != null)
        {
            _passwordInputField.onValueChanged.RemoveListener(OnInputChanged);
        }
    }

    private void OnInputChanged(string text)
    {
        // 글자가 바뀔 때마다 두 칸을 다시 검사한다.
        ValidateInputs();
    }

    private void ValidateInputs()
    {
        // 두 칸이 각각 명세를 지키는지 본다.
        bool isEmailValid = _emailSpecification.IsSatisfiedBy(_emailInputField.text);
        bool isPasswordValid = _passwordSpecification.IsSatisfiedBy(_passwordInputField.text);

        // 둘 다 지켜야 로그인 버튼을 켠다.
        _loginButton.interactable = isEmailValid && isPasswordValid;

        // 글자를 쓴 칸 중 틀린 칸의 이유를 이메일부터 보여 준다. 아직 비어 있는 칸은 탓하지 않는다.
        if (!isEmailValid && _emailInputField.text.Length > 0)
        {
            _messageText.text = _emailSpecification.ErrorMessage;
        }
        else if (!isPasswordValid && _passwordInputField.text.Length > 0)
        {
            _messageText.text = _passwordSpecification.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }
    }

    private async void OnLoginButtonClicked()
    {
        // 게임 씬을 불러오는 중이면 다시 누르지 못하게 한다.
        if (_isLoading)
        {
            return;
        }

        // 두 칸의 글자를 유스케이스에 넘겨 가입 또는 로그인을 한다.
        AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInputField.text, _passwordInputField.text);

        // 실패하면 이유를 한국어로 보여 준다.
        if (!result.IsSuccess)
        {
            _messageText.text = GetFailMessage(result.FailReason);
            return;
        }

        // 성공하면 로그인한 이메일과 함께 안내 글과 Console에 남긴다.
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;

        _isLoading = true;

        bool isLoaded = await TryLoadPlayerData();

        if (isLoaded)
        {
            StartCoroutine(LoadGameScene());
        }
        else
        {
            _isLoading = false;
            _errorPopup.Open("서버에서 데이터를 불러오지 못했습니다.\n다시 시도하거나 게임을 종료해주세요.", OnLoginButtonClicked);
        }
    }

    private IEnumerator LoadGameScene()
    {
        // 불러오는 중임을 표시해 두 번 불러오지 않게 한다.
        _isLoading = true;

        // 로그인 칸을 끄고 로딩 화면을 켠다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        ShowProgress(0f);

        // 게임 씬을 비동기로 불러오기 시작한다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 다 불러올 때까지 매 프레임 진행률을 보인다.
        while (!operation.isDone)
        {
            // 불러오기는 0.9에서 멈췄다가 씬을 켜며 끝나므로 0.9를 100%로 본다.
            ShowProgress(Mathf.Clamp01(operation.progress / 0.9f));
            yield return null;
        }
    }

    private void ShowProgress(float progress)
    {
        // 슬라이더와 「72%」 같은 글자로 진행률을 보인다.
        _progressSlider.normalizedValue = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";
    }

    private string GetFailMessage(AuthFailReason? failReason)
    {
        // 실패 이유마다 보여 줄 글을 고른다.
        switch (failReason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            default:
                return "로그인할 수 없습니다. 잠시 후 다시 시도해 주세요.";
        }
    }

    private async UniTask<bool> TryLoadPlayerData()
    {
        for (int attempt = 1; attempt <= MaxRetry; attempt++)
        {
            try
            {
                await PlayerDataManager.Instance.LoadAsync();
                return true;
            }
            catch (Exception e)
            {
                Debug.LogException(e); // 실패

                if (attempt < MaxRetry)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(attempt));
                }
            }
        }

        return false;
    }
}