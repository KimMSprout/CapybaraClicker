using System.Diagnostics.CodeAnalysis;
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

        if (response.StatusCode == 401)
        {
            return new AuthResult(false, AuthFailReason.AccountNotFound);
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

        LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response.Body);

        return new AuthResult(true, null, loginResponse.email, loginResponse.access_token);
    }

    public void LogOut()
    {
        return;
    }
}