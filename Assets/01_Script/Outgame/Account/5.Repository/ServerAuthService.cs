using Cysharp.Threading.Tasks;
using UnityEngine;


public class ServerAuthService : IAuthService
{
    public async UniTask<AuthResult> LogIn(Account account)
    {
        // Todo. 내 서버를 이용한 로그인
        AccountRequest requestData = new AccountRequest(account.Email, account.Password);
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync("/auth/login", data);

        if (response.StatusCode == 401)
        {
            return new AuthResult(false, AuthFailReason.WrongPassword);
        }

        if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }

        LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response.Body);

        return new AuthResult(true, null, loginResponse.email, loginResponse.access_token);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        // Todo. 내 서버를 이용한 회원가입
        AccountRequest requestData = new AccountRequest(account.Email, account.Password);
        ServerResponse response = await ServerApi.PostAsync("/auth/register", JsonUtility.ToJson(requestData));

        if (response.StatusCode == 400)
        {
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }

        if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }

        LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response.Body);

        return new AuthResult(true, null, loginResponse.email, loginResponse.access_token);
    }

    public void LogOut()
    {
        return;
    }
}