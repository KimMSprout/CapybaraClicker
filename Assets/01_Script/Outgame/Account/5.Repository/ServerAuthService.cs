using Cysharp.Threading.Tasks;
using UnityEditor.PackageManager;
using UnityEngine;
using Progress = UnityEditor.Progress;

public class ServerAuthService : IAuthService
{
    private const string Root = "/auth";

    public async UniTask<AuthResult> LogIn(Account account)
    {
        AccountRequest requestData = new AccountRequest(account.Email, account.Password);
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync(Root + "/login", data);

        return new AuthResult(response.IsSuccess, null);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        AccountRequest requestData = new AccountRequest(account.Email, account.Password);
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync(Root + "/register", data);

        if (response.IsSuccess == false)
        {
            if (response.StatusCode == 401)
            {
                return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
            }
        }

        return new AuthResult(true, null);
    }

    public void LogOut()
    {
        return;
    }
}