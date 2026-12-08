using System;

// 출석 기록을 읽기만 하는 약속. 기록은 AttendanceManager.TryClaim으로만 바꾼다.
public interface IReadOnlyAttendance
{
    DateTime? LastClaimDate { get; }
    int LastClaimedDay { get; }
    bool CanClaim(DateTime today);
    int GetCurrentDay(DateTime today);
    AttendanceSlotState GetSlotState(int day, DateTime today);
}
