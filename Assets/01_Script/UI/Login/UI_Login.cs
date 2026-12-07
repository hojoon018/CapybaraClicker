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

    private void Start()
    {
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
        string email = _emailInputField.text;
        string password = _passwordInputField.text;

        Account account = new Account(email, password);

        // 먼저 가입을 해본다. 처음 쓰는 이메일이면 여기서 가입과 로그인이 함께 끝난다.
        AuthResult result = AccountManager.Instance.Register(account);
        if (result.FailReason == AuthFailReason.EmailAlreadyExists)
        {
            result = AccountManager.Instance.LogIn(account);
        }

        if (result.IsSuccess)
        {
            Debug.Log("로그인 성공!");
        }
        else
        {
            {
                Debug.Log($"로그인 실패 : {result.FailReason}");
            }
        }
    }
}
