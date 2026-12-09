using System;

// 하루 단위 규칙(출석, 룰렛)에 넘길 오늘 날짜를 주는 약속. 매니저가 묻고, 엔티티는 날짜 값만 받는다.
public interface IDateProvider
{
    DateTime Today { get; }
}
