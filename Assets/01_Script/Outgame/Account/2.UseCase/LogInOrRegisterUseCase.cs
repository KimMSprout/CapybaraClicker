// 이메일과 비밀번호로 가입을 해 보고, 이미 가입한 이메일이면 로그인하는 일반 클래스.
public class LogInOrRegisterUseCase
{
    public AuthResult Execute(string email, string password)
    {
        // 입력한 글자로 계정을 만든다
        Account account = new Account(email, password);

        // 먼저 가입을 해 본다
        AuthResult result = AccountManager.Instance.Register(account);

        // 이미 가입한 이메일이면 로그인한다
        if (!result.IsSuccess && result.FailReason == AuthFailReason.EmailAlreadyExists)
        {
            result = AccountManager.Instance.LogIn(account);
        }

        // 가입이나 로그인 결과를 돌려준다
        return result;
    }
}
