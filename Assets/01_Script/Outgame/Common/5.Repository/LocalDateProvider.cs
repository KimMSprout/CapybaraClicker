using System;

// 기기의 현지 날짜를 오늘 날짜로 준다. 날짜는 자정에 바뀐다. 출석과 룰렛이 함께 쓴다.
public class LocalDateProvider : IDateProvider
{
    public DateTime Today => DateTime.Today;
}
