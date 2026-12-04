using System;
using UnityEngine;

// 재화 잔액을 보관하고, 바뀌면 저장한 뒤 이벤트로 알린다.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly double[] _balances = new double[(int)CurrencyType.Count];
    private readonly ICurrencyRepository _repository = new PlayerPrefsCurrencyRepository();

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

        // 바뀐 골드를 저장한다
        _repository.Save(CurrencyType.Gold, _balances[(int)CurrencyType.Gold]);

        // 현재 골드를 로그로 남긴다
        Debug.Log($"Gold : {CurrencyManager.Instance._balances[(int)CurrencyType.Gold].ToFormattedString()}");

        // 재화가 바뀌었다고 구독자에게 알린다
        OnCurrencyChanged?.Invoke();
    }

    // 골드를 쓴다. 잔액이 모자라면 빼지 않고 false를 돌려준다.
    public bool SpendGold(double amount)
    {
        // 음수가 들어오면 골드를 바꾸지 않는다
        if (amount < 0)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않는다
        if (_balances[(int)CurrencyType.Gold] < amount)
        {
            return false;
        }

        // 쓴 만큼 골드를 뺀다
        _balances[(int)CurrencyType.Gold] -= amount;

        // 바뀐 골드를 저장한다
        _repository.Save(CurrencyType.Gold, _balances[(int)CurrencyType.Gold]);

        // 현재 골드를 로그로 남긴다
        Debug.Log($"Gold : {CurrencyManager.Instance._balances[(int)CurrencyType.Gold].ToFormattedString()}");

        // 재화가 바뀌었다고 구독자에게 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
