using UnityEngine;

public class AccountRequest
{
    public string email;
    public string password;

    public AccountRequest(string email, string password)
    {
        this.email = email;
        this.password = password;
    }
}

public class AccountRequestTest : MonoBehaviour
{
    private async void Start()
    {
        AccountRequest requestData = new AccountRequest("fse@fewfe.com", "qeuwef1231!");
        string data = JsonUtility.ToJson(requestData);

        ServerResponse response = await ServerApi.PostAsync("/auth/register", data);

        if (response.IsSuccess)
        {
            Debug.Log(response.Body);
        }
        else
        {
            Debug.LogError($"{response.StatusCode} : {response.Body}");
        }
    }
}