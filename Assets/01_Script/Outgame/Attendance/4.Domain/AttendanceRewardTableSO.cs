using System.Collections.Generic;
using UnityEngine;

// 1~7일차 출석 보상 목록을 담는 에셋. Create 메뉴로 만들어 07_Data에 둔다.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    // 0번 칸이 1일차다
    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;
}
