using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 로그인한 계정의 재화 잔액을 보관하고, 바뀌면 저장한 뒤 이벤트로 알린다.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private const string LoginSceneName = "LoginScene";

    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];

    // 로그인한 계정의 이메일을 알아야 만들 수 있으므로 Awake에서 만든다
    private ICurrencyRepository _repository;

    // 골드나 젬이 바뀌면 알린다. 매니저는 누가 듣는지 모른다.
    public event Action OnCurrencyChanged;

    public Currency Get(CurrencyType type) => _balances[(int)type];

    protected override void Awake()
    {
        base.Awake();

        // 중복이라 지워질 오브젝트면 불러오지 않는다
        if (Instance != this)
        {
            return;
        }

        // 로그인한 계정이 없으면 잔액을 0으로 두고 로그인 씬을 연다
        if (AccountManager.Instance == null || !AccountManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning($"로그인한 계정이 없어 {LoginSceneName}을 엽니다.");
            for (int i = 0; i < _balances.Length; i++)
            {
                _balances[i] = new Currency((CurrencyType)i, 0);
            }

            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인한 이메일로 계정 전용 저장소를 만든다
        _repository = new PlayerPrefsCurrencyRepository(AccountManager.Instance.Email);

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
