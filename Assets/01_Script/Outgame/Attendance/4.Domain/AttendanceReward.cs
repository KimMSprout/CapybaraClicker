using System;
using UnityEngine;

// 출석 한 칸의 보상 기획 값. Inspector나 서버 CSV에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    // Unity 직렬화가 빈 칸을 만들 때 쓴다
    public AttendanceReward()
    {
    }

    // CSV처럼 코드에서 읽은 기획 값으로 한 칸을 만든다. 값 검사는 ToCurrency와 매니저가 맡는다.
    public AttendanceReward(CurrencyType currencyType, double amount)
    {
        _currencyType = currencyType;
        _amount = amount;
    }

    public CurrencyType CurrencyType => _currencyType;
    public double Amount => _amount;

    // 기획 값을 재화 값 객체로 바꾼다. 잘못된 종류나 금액은 Currency 생성자가 막는다.
    public Currency ToCurrency()
    {
        return new Currency(_currencyType, _amount);
    }
}
