using System;

// 받은 칸 수와 마지막 수령 날짜로 오늘의 일차, 받을 수 있는지, 칸마다의 상태를 계산하는 출석 엔티티.
// 오늘 날짜는 밖에서 받는다. 날짜 차이가 0 이하면 이미 받음, 1이면 다음 일차, 2 이상이면 1일차다.
public class Attendance : IReadOnlyAttendance
{
    public const int DaysPerCycle = 7;

    // 받은 적이 없으면 null이다. 시각 없이 날짜만 들고 있는다.
    public DateTime? LastClaimDate { get; private set; }

    // 이번 주기에 받은 칸 수(1~7). 연속 출석이라 1일차부터 이 칸까지 받았다. 받은 적이 없으면 0이다.
    public int ClaimedCount { get; private set; }

    public Attendance(DateTime? lastClaimDate, int claimedCount)
    {
        // 받은 적이 없으면 받은 칸 수도 0이어야 한다
        if (lastClaimDate == null && claimedCount != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, "받은 날짜가 없으면 받은 칸 수는 0이어야 합니다.");
        }

        // 받은 적이 있으면 받은 칸 수는 1~7이어야 한다
        if (lastClaimDate != null && (claimedCount < 1 || claimedCount > DaysPerCycle))
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 1~{DaysPerCycle}이어야 합니다.");
        }

        // 시각은 버리고 날짜만 남긴다
        LastClaimDate = lastClaimDate?.Date;
        ClaimedCount = claimedCount;
    }

    public bool CanClaim(DateTime today)
    {
        // 받은 적이 없으면 받을 수 있다
        if (LastClaimDate == null)
        {
            return true;
        }

        // 마지막으로 받은 날보다 뒤의 날짜일 때만 받을 수 있다. 같은 날이나 과거 날짜는 막는다
        return GetDaysSinceLastClaim(today) >= 1;
    }

    public int GetCurrentDay(DateTime today)
    {
        // 받은 적이 없으면 1일차다
        if (LastClaimDate == null)
        {
            return 1;
        }

        // 오늘 이미 받았거나 날짜가 과거로 돌아갔으면 받은 칸 수만큼의 일차에 머문다
        int days = GetDaysSinceLastClaim(today);
        if (days <= 0)
        {
            return ClaimedCount;
        }

        // 바로 다음 날이면 다음 일차다. 7일차 다음은 1일차다
        if (days == 1)
        {
            return ClaimedCount % DaysPerCycle + 1;
        }

        // 하루라도 빠뜨렸으면 1일차로 돌아간다
        return 1;
    }

    public AttendanceSlotState GetSlotState(int day, DateTime today)
    {
        // 1~7 밖의 칸은 없다
        if (day < 1 || day > DaysPerCycle)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{DaysPerCycle}이어야 합니다.");
        }

        // 받을 수 있는 날이면 오늘 일차 앞은 받음, 오늘 일차는 받을 수 있음, 뒤는 대기다
        if (CanClaim(today))
        {
            int currentDay = GetCurrentDay(today);
            if (day < currentDay)
            {
                return AttendanceSlotState.Done;
            }

            return day == currentDay ? AttendanceSlotState.Ready : AttendanceSlotState.Wait;
        }

        // 받을 수 없는 날이면 받은 칸까지 받음, 나머지는 대기다
        return day <= ClaimedCount ? AttendanceSlotState.Done : AttendanceSlotState.Wait;
    }

    // 오늘 일차의 보상을 받은 것으로 기록하고, 받은 일차를 돌려준다. 받은 칸 수는 그 일차가 된다.
    public int Claim(DateTime today)
    {
        // 받을 수 없는 날이면 기록하지 않는다
        if (!CanClaim(today))
        {
            throw new InvalidOperationException("오늘은 이미 출석 보상을 받았습니다.");
        }

        // 오늘 일차를 구해 오늘 날짜와 함께 기록한다
        int day = GetCurrentDay(today);
        LastClaimDate = today.Date;
        ClaimedCount = day;
        return day;
    }

    private int GetDaysSinceLastClaim(DateTime today)
    {
        // 날짜끼리만 빼서 시각과 상관없이 며칠 차이인지 구한다
        return (today.Date - LastClaimDate.Value).Days;
    }
}
