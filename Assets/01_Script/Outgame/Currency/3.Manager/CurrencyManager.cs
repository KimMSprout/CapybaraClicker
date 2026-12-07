using System;
using UnityEngine;

// 재화 잔액을 보관하고, 바뀌면 저장한 뒤 이벤트로 알린다.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];
    private readonly ICurrencyRepository _repository = new PlayerPrefsCurrencyRepository();

    // 골드나 젬이 바뀌면 알린다. 매니저는 누가 듣는지 모른다.
    public event Action OnCurrencyChanged;

    public Currency Get(CurrencyType type) => _balances[(int)type];

    protected override void Awake()
    {
        base.Awake();

        // 칸마다 저장된 자기 종류의 잔액을 불러온다. 저장된 값이 없으면 0이다
        for (int i = 0; i < _balances.Length; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    public void Add(Currency amount)
    {
        // 같은 종류의 잔액에 더한다
        int index = (int)amount.Type;
        _balances[index] += amount;

        // 바뀐 잔액을 저장한다
        _repository.Save(_balances[index]);

        // 현재 잔액을 로그로 남긴다
        Debug.Log($"{amount.Type} : {_balances[index].ToFormattedString()}");

        // 재화가 바뀌었다고 구독자에게 알린다
        OnCurrencyChanged?.Invoke();
    }

    // 재화를 쓴다. 잔액이 모자라면 빼지 않고 false를 돌려준다.
    public bool TrySpend(Currency cost)
    {
        // 잔액이 모자라면 빼지 않는다
        int index = (int)cost.Type;
        if (_balances[index] < cost)
        {
            return false;
        }

        // 쓴 만큼 뺀다
        _balances[index] -= cost;

        // 바뀐 잔액을 저장한다
        _repository.Save(_balances[index]);

        // 현재 잔액을 로그로 남긴다
        Debug.Log($"{cost.Type} : {_balances[index].ToFormattedString()}");

        // 재화가 바뀌었다고 구독자에게 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
