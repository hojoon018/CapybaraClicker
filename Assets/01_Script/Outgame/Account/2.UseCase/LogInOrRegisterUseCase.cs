// 이메일과 비밀번호로 가입을 먼저 해 보고, 이미 가입된 이메일이면 로그인하는 시나리오

using Cysharp.Threading.Tasks;

public class LogInOrRegisterUseCase
{
    public async UniTask<AuthResult> Execute(string email, string password)
    {
        // 입력한 글자로 계정 값을 만든다.
        Account account = new Account(email, password);

        // 먼저 가입을 해 본다. 처음 쓰는 이메일이면 여기서 가입과 로그인이 함께 끝난다.
        AuthResult result = await AccountManager.Instance.Register(account);

        // 이미 가입된 이메일이면 로그인한다.
        if (result.FailReason == AuthFailReason.EmailAlreadyExists)
        {
            result = await AccountManager.Instance.LogIn(account);
        }

        return result;
    }
}
