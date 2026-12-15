using System;
using System.Security.Cryptography;
using System.Text;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 계정을 PlayerPrefs에 저장해 기기 안에서 가입·로그인·로그아웃을 처리하는 인증 서비스
public class LocalAuthService : IAuthService
{
    private const string PasswordKeyPrefix = "Account_Password_";
    private const string LoggedInEmailKey = "Account_LoggedInEmail";

    public UniTask<AuthResult> LogIn(Account account)
    {
        // 가입된 이메일이 아니면 실패한다.
        string passwordKey = GetPasswordKey(account.Email);
        if (!PlayerPrefs.HasKey(passwordKey))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.AccountNotFound));
        }

        // 저장된 비밀번호 해시와 다르면 실패한다.
        if (PlayerPrefs.GetString(passwordKey) != HashPassword(account))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.WrongPassword));
        }

        // 로그인한 이메일을 기억한다.
        PlayerPrefs.SetString(LoggedInEmailKey, account.Email);
        PlayerPrefs.Save();

        return UniTask.FromResult(new AuthResult(true, null));
    }

    public UniTask<AuthResult> Register(Account account)
    {
        // 이미 가입된 이메일이면 실패한다.
        string passwordKey = GetPasswordKey(account.Email);
        if (PlayerPrefs.HasKey(passwordKey))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.EmailAlreadyExists));
        }

        // 비밀번호는 그대로 두지 않고 해시로 바꿔 저장한다.
        PlayerPrefs.SetString(passwordKey, HashPassword(account));
        PlayerPrefs.Save();

        return UniTask.FromResult(new AuthResult(true, null));
    }

    public void LogOut()
    {
        // 로그인한 이메일 기록을 지운다.
        PlayerPrefs.DeleteKey(LoggedInEmailKey);
        PlayerPrefs.Save();
    }

    private string GetPasswordKey(string email)
    {
        // 이메일마다 다른 키를 쓴다. 예: Account_Password_a@b.com
        return PasswordKeyPrefix + email;
    }

    private string HashPassword(Account account)
    {
        // 같은 비밀번호라도 계정마다 다른 값이 되도록 이메일을 붙여 SHA-256으로 바꾼다.
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(account.Email + ":" + account.Password));
            return Convert.ToBase64String(bytes);
        }
    }
}
