using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 게임 서버에 요청을 보내고 응답이 올 때까지 기다렸다가 결과를 돌려준다.
public class ServerApi
{
    // 서버의 주소
    private const string BaseUrl = "http://127.0.0.1:8000";

    // 서버가 응답하지 않을 때 기다리는 최대 시간(초)
    private const int TimeoutSeconds = 10;

    public static async Task<ServerResponse> GetAsync(string path)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만든다.
        string finalUrl = BaseUrl + path;

        // 2. Get 요청을 만든다. 응답을 다 읽은 뒤에 해제된다.
        using (UnityWebRequest request = UnityWebRequest.Get(finalUrl))
        {
            // 3. 서버가 응답하지 않아도 계속 기다리지 않게 시간 제한을 둔다.
            request.timeout = TimeoutSeconds;

            // 4. 요청을 보내고 응답이 올 때까지 기다린다. 기다리는 동안 게임은 멈추지 않는다.
            await request.SendWebRequest();

            // 5. 실패했으면 이유를 남긴다.
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"서버 요청에 실패 했습니다. : {path}, {request.error}");
            }

            // 6. 상태 코드와 본문을 담아 돌려준다.
            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }
}
