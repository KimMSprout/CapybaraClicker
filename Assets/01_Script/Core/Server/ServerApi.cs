using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;

// 게임 서버에 요청을 보내고 응답이 올 때까지 기다렸다가 결과를 돌려준다.
public class ServerApi
{
    // 서버의 주소
    private const string BaseUrl = "http://127.0.0.1:8000";

    // 서버가 응답하지 않을 때 기다리는 최대 시간(초)
    private const int TimeoutSeconds = 10;

    // 유니태스크란 기존 C# 테스크를 좀 더 유니티에 맞게 개조한 외부 라이브러리
    // - 클래스 대신 구조체를 씀으로써 매번 메모리 힙 할당 x
    // - 유니티 이벤트 사이클에 맞춘 여러 추가 비동기 함수들이 있음
    public static async UniTask<ServerResponse> PostAsync(string path, string json, string token = null)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만든다.
        string finalUrl = BaseUrl + path;

        // 2. 본문이 JSON이라고 알리는 Post 요청을 만든다. 응답을 다 읽은 뒤에 해제된다.
        using (UnityWebRequest request = UnityWebRequest.Post(finalUrl, json, "application/json"))
        {
            // 3. 서버가 응답하지 않아도 계속 기다리지 않게 시간 제한을 둔다.
            request.timeout = TimeoutSeconds;

            // 4. 요청을 보내고 응답이 올 때까지 기다린다. 기다리는 동안 게임은 멈추지 않는다.
            //    UniTask는 4xx·5xx 응답이면 예외를 던지므로, 잡아서 아래에서 상태 코드와 본문을 그대로 돌려준다.
            try
            {
                if (!string.IsNullOrEmpty(token))
                {
                    request.SetRequestHeader("Authorization", "Bearer " + token);
                }

                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception e)
            {
                Debug.LogError($"서버 요청에 실패했습니다. {e.Message}");
            }

            // 5. 실패했으면 이유를 남긴다.
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"서버 요청에 실패 했습니다. : {path}, {request.error}");
            }

            // 6. 상태 코드와 본문을 담아 돌려준다.
            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    public static async UniTask<ServerResponse> GetAsync(string path, string token = null)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만든다.
        string finalUrl = BaseUrl + path;

        // 2. 본문 없는 Get 요청을 만든다. 보낼 값은 path에 쿼리로 붙인다. 응답을 다 읽은 뒤에 해제된다.
        using (UnityWebRequest request = UnityWebRequest.Get(finalUrl))
        {
            // 3. 서버가 응답하지 않아도 계속 기다리지 않게 시간 제한을 둔다.
            request.timeout = TimeoutSeconds;

            // 4. 요청을 보내고 응답이 올 때까지 기다린다. 기다리는 동안 게임은 멈추지 않는다.
            //    UniTask는 4xx·5xx 응답이면 예외를 던지므로, 잡아서 아래에서 상태 코드와 본문을 그대로 돌려준다.
            try
            {
                if (!string.IsNullOrEmpty(token))
                {
                    request.SetRequestHeader("Authorization", "Bearer " + token);
                }

                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception e)
            {
                Debug.LogError($"서버 요청에 실패했습니다. {e.Message}");
            }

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
