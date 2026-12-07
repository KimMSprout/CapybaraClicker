public interface IAuthService
{
    AuthResult LogIn(Account account);

    AuthResult Register(Account account);

    void LogOut();
}
