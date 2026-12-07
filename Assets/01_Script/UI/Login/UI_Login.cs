using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호를 입력받고 로그인 버튼 누름을 받는 UI
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;

    private void Start()
    {
        // 가입 또는 로그인을 맡을 유스케이스를 만든다.
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 로그인 버튼 누름을 구독한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }
    }

    private void OnLoginButtonClicked()
    {
        // 두 칸의 글자를 유스케이스에 넘겨 가입 또는 로그인을 한다.
        AuthResult result = _logInOrRegisterUseCase.Execute(_emailInputField.text, _passwordInputField.text);

        // 실패하면 이유를 한국어로 보여 준다.
        if (!result.IsSuccess)
        {
            _messageText.text = GetFailMessage(result.FailReason);
            return;
        }

        // 성공하면 로그인한 이메일과 함께 안내 글과 Console에 남긴다.
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);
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
}
