using System;
using UnityEngine;

// 클릭 파워와 자동 파워 같은 게임 전체 값을 들고 있는 매니저.
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    private double _gold;
    private double _gem;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;
    public double Gold => _gold;
    public double Gem => _gem;

    // 골드나 젬이 바뀌면 알린다. 매니저는 누가 듣는지 모른다.
    public event Action OnCurrencyChanged;

    public void AddGold(double amount)
    {
        // 음수가 들어오면 골드를 바꾸지 않는다
        if (amount < 0)
        {
            return;
        }

        // 받은 만큼 골드를 더한다
        _gold += amount;

        // 현재 골드를 로그로 남긴다
        Debug.Log($"Gold : {_gold}");

        // 재화가 바뀌었다고 구독자에게 알린다
        OnCurrencyChanged?.Invoke();
    }
}
