using System;
using UnityEngine;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{

    private readonly double[] _balances = new double[(int)CurrencyType.Count];

    // 골드나 젬이 바뀌면 알린다. 매니저는 누가 듣는지 모른다.
    public event Action OnCurrencyChanged;

    public double Get(CurrencyType type) => _balances[(int)type];

    public void AddGold(double amount)
    {
        // 음수가 들어오면 골드를 바꾸지 않는다
        if (amount < 0)
        {
            return;
        }

        // 받은 만큼 골드를 더한다
        _balances[(int)CurrencyType.Gold] += amount;

        // 현재 골드를 로그로 남긴다
        Debug.Log($"Gold : {CurrencyManager.Instance._balances[(int)CurrencyType.Gold].ToFormattedString()}");

        // 재화가 바뀌었다고 구독자에게 알린다
        OnCurrencyChanged?.Invoke();
    }

    public void SpendGold(double amount)
    {
        if (amount < 0)
        {
            return;
        }

        _balances[(int)CurrencyType.Gold] -= amount;

        // 현재 골드를 로그로 남긴다
        Debug.Log($"Gold : {CurrencyManager.Instance._balances[(int)CurrencyType.Gold].ToFormattedString()}");

        // 재화가 바뀌었다고 구독자에게 알린다
        OnCurrencyChanged?.Invoke();
    }
}
