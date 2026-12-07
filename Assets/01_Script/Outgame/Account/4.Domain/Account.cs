using System;

// 가입이나 로그인에 쓰는 이메일과 비밀번호를 한 값으로 묶은, 만든 뒤에는 바뀌지 않는 객체.
public sealed class Account
{
    // 이메일과 비밀번호 규칙은 각 명세가 정한다.
    private static readonly EmailSpecification EmailSpec = new EmailSpecification();
    private static readonly PasswordSpecification PasswordSpec = new PasswordSpecification();

    public string Email { get; }

    public string Password { get; }

    public Account(string email, string password)
    {
        // 이메일이 명세를 지키지 않으면 만들 수 없다.
        if (!EmailSpec.IsSatisfiedBy(email))
        {
            throw new ArgumentException(EmailSpec.ErrorMessage, nameof(email));
        }

        // 비밀번호가 명세를 지키지 않으면 만들 수 없다.
        if (!PasswordSpec.IsSatisfiedBy(password))
        {
            throw new ArgumentException(PasswordSpec.ErrorMessage, nameof(password));
        }

        // 이메일은 앞뒤 공백을 지우고 소문자로 맞춰 둔다.
        Email = EmailSpecification.Normalize(email);
        Password = password;
    }
}
