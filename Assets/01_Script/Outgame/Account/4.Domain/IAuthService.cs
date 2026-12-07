public interface IAuthService
{
    AuthResult SignIn(Account account);

    AuthResult SignUp(Account account);

    void SignOut();
}
