using System;

// 출석 규칙에 넘길 오늘 날짜를 주는 약속. AttendanceManager가 묻고, 엔티티는 날짜 값만 받는다.
public interface IDateProvider
{
    DateTime Today { get; }
}
