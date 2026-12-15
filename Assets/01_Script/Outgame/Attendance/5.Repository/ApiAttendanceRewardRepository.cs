using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

// 게임 서버에서 출석 보상 JSON을 받아 PlayerPrefs에 저장해 두고, 저장해 둔 JSON을 DTO로 읽어 보상표로 불러온다.
public class ApiAttendanceRewardRepository : IAttendanceRewardRepository
{
    private const string Url = "http://127.0.0.1:8000/tables/attendance_reward";
    private const string CacheKey = "AttendanceRewardTable_Json";
    private const int TimeoutSeconds = 10;

    public IEnumerator Download(Action<bool> onComplete)
    {
        // 요청을 만들고 끝나면 해제되도록 using으로 감싼다
        using (UnityWebRequest request = UnityWebRequest.Get(Url))
        {
            // 서버가 응답하지 않아도 로딩이 멈추지 않게 시간 제한을 둔다
            request.timeout = TimeoutSeconds;
            yield return request.SendWebRequest();

            // 받지 못했으면 이유를 남기고 실패를 알린다
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"출석 보상표를 받지 못했습니다. : {request.error}");
                onComplete?.Invoke(false);
                yield break;
            }

            // 형식이 틀린 표는 저장하지 않는다. 전에 받아 둔 표를 덮어쓰지 않기 위해서다
            string jsonText = request.downloadHandler.text;
            bool isValid = true;
            try
            {
                AttendanceRewardJsonParser.Parse(jsonText);
            }
            catch (FormatException exception)
            {
                Debug.LogWarning($"받은 출석 보상표의 형식이 잘못되었습니다. : {exception.Message}");
                isValid = false;
            }

            if (!isValid)
            {
                onComplete?.Invoke(false);
                yield break;
            }

            // 검사를 통과한 JSON을 그대로 저장한다
            PlayerPrefs.SetString(CacheKey, jsonText);
            PlayerPrefs.Save();
            onComplete?.Invoke(true);
        }
    }

    public bool TryLoad(out IReadOnlyList<AttendanceReward> rewards)
    {
        // 저장해 둔 JSON이 없으면 불러올 수 없다
        rewards = null;
        string jsonText = PlayerPrefs.GetString(CacheKey, string.Empty);
        if (string.IsNullOrEmpty(jsonText))
        {
            return false;
        }

        // 저장해 둔 JSON을 DTO로 읽어 보상표로 바꾼다. 잘못됐으면 없는 것으로 본다
        try
        {
            rewards = AttendanceRewardJsonParser.Parse(jsonText);
            return true;
        }
        catch (FormatException exception)
        {
            Debug.LogWarning($"저장해 둔 출석 보상표가 잘못되었습니다. : {exception.Message}");
            return false;
        }
    }
}
