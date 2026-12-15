using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class AttendanceRewardTest
{
    public string day;
    public string type;
    public int amount;
}

[System.Serializable]
public class AttendacneRewardTableDTO
{
    public List<AttendanceRewardTest> rewards;
}

// 서버에서 출석 보상표를 받아 콘솔에 찍어 보는 테스트.
public class RewardTableTest : MonoBehaviour
{
    private async void Start()
    {
        // 서버 응답이 올 때까지 기다린다
        ServerResponse response = await ServerApi.PostAsync("/tables/attendance_reward", "email: , password:");

        // 받지 못했으면 읽지 않는다
        if (!response.IsSuccess)
        {
            return;
        }

        // 받은 JSON을 DTO로 바꾼다
        AttendacneRewardTableDTO table = JsonUtility.FromJson<AttendacneRewardTableDTO>(response.Body);

        // 보상을 하나씩 찍는다
        foreach (AttendanceRewardTest reward in table.rewards)
        {
            Debug.Log("---------------------------");
            Debug.Log($"{reward.type}: {reward.amount}");
        }
    }
}
