using System;

// 출석 상태(받은 칸 수와 마지막 수령 날짜)를 읽기만 하는 약속. 기록은 AttendanceManager.TryClaim으로만 바꾼다.
public interface IReadOnlyAttendance
{
    DateTime? LastClaimDate { get; }
    int ClaimedCount { get; }
    bool CanClaim(DateTime today);
    int GetCurrentDay(DateTime today);
    AttendanceSlotState GetSlotState(int day, DateTime today);
}
