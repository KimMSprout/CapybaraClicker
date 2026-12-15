using Cysharp.Threading.Tasks;

public interface IAuthService
{
    UniTask<AuthResult> LogIn(Account account);

    UniTask<AuthResult> Register(Account account);

    void LogOut();
}
