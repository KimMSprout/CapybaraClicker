using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    private string _token;

    public PlayerDataRepository(string token)
    {
        _token = token;
    }

    // 마지막으로 서버에 보낸 뒤 캐시가 바뀌었는지
    private bool _isDirty;

    // 캐시가 마지막으로 바뀐 시각(게임 시작 후 실제 흐른 초)
    private float _lastChangedTime;

    // 기다리지 않고 바로 저장해야 하는 변경(하드 커렌시)이 있는지
    private bool _isUrgent;

    // 실패했을 때 처음 요청을 포함해 최대 몇 번 보낼지
    private const int MaxAttempts = 3;

    // 다시 보내기 전에 기다리는 시간(밀리초)
    private const int RetryDelayMilliseconds = 1000;

    public async UniTask LoadAsync()
    {
        for (int attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            // 서버에서 플레이어 데이터를 받는다
            ServerResponse response = await ServerApi.GetAsync("/player", _token);

            // 받으면 캐시를 바꾸고 끝낸다
            if (response.IsSuccess)
            {
                _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
                return;
            }

            // 실패를 남기고, 다시 보내도 소용없는 실패면 그만둔다
            Debug.LogWarning($"서버 데이터 로드 실패 ({attempt}/{MaxAttempts}) : {response.StatusCode}");
            if (!CanRetry(response.StatusCode))
            {
                break;
            }

            // 남은 시도가 있으면 조금 기다렸다 다시 보낸다
            if (attempt < MaxAttempts)
            {
                await UniTask.Delay(RetryDelayMilliseconds);
            }
        }

        // 끝내 받지 못하면 부른 쪽이 안내하도록 예외를 던진다
        throw new Exception("서버 데이터 로드에 실패했습니다.");

        Application.Quit();
    }

    public async UniTask SaveAsync()
    {
        for (int attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            // 시도할 때마다 지금 캐시를 바꿔 보내서 기다리는 사이에 바뀐 값도 담는다
            string json = JsonConvert.SerializeObject(_data);
            ServerResponse response = await ServerApi.PostAsync("/player", json, _token);

            // 저장되면 끝낸다
            if (response.IsSuccess)
            {
                Debug.Log("서버 저장 완료");
                return;
            }

            // 실패를 남기고, 다시 보내도 소용없는 실패면 그만둔다
            Debug.LogWarning($"서버 저장 실패 ({attempt}/{MaxAttempts}) : {response.StatusCode}");
            if (!CanRetry(response.StatusCode))
            {
                break;
            }

            // 남은 시도가 있으면 조금 기다렸다 다시 보낸다
            if (attempt < MaxAttempts)
            {
                await UniTask.Delay(RetryDelayMilliseconds);
            }
        }

        // 끝내 저장하지 못하면 Console에 남긴다
        Debug.LogError("서버 저장에 실패했습니다.");

        Application.Quit();
    }

    // 마지막으로 바뀐 뒤 idleSeconds 동안 더 바뀌지 않았을 때 서버에 저장한다. 하드 커렌시가 바뀌었으면 기다리지 않는다
    public async UniTask SaveIfIdleAsync(float idleSeconds)
    {
        // 바뀐 것이 없으면 보내지 않는다
        if (!_isDirty)
        {
            return;
        }

        // 바로 저장할 변경이 없고 마지막 변경 뒤 아직 시간이 덜 지났으면 기다린다
        if (!_isUrgent && Time.realtimeSinceStartup - _lastChangedTime < idleSeconds)
        {
            return;
        }

        // 보내기 전에 표시를 지운다. 보내는 사이에 바뀌면 다시 표시되어 다음 차례에 보낸다
        _isDirty = false;
        _isUrgent = false;
        await SaveAsync();
    }

    private static bool IsHardCurrency(CurrencyType type)
    {
        // 돈으로 사는 재화는 잃으면 안 되므로 바로 저장한다
        return type == CurrencyType.Gem;
    }

    private static bool CanRetry(long statusCode)
    {
        // 연결 실패·시간 초과(0)와 서버 오류(5xx)만 다시 보낸다. 4xx는 요청이 잘못되어 다시 보내도 같다
        return statusCode == 0 || statusCode >= 500;
    }

    // 재화 저장/불러오기
    // 업그레이드 레벨 저장/불러오기
    public void Save(Currency balance)
    {
        // 캐시만 바꾸고 바뀌었다고 표시한다. 서버에는 자동 저장이 보낸다
        _data.currencies[balance.Type] = balance.Amount;
        _isDirty = true;
        _lastChangedTime = Time.realtimeSinceStartup;

        // 하드 커렌시면 3초를 기다리지 않고 다음 프레임에 바로 저장하게 표시한다
        if (IsHardCurrency(balance.Type))
        {
            _isUrgent = true;
        }
    }

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault((type)));
    }

    public void Save(Upgrade upgrade)
    {
        // 캐시만 바꾸고 바뀌었다고 표시한다. 서버에는 자동 저장이 보낸다
        _data.upgrades[upgrade.Type] = upgrade.Level;
        _isDirty = true;
        _lastChangedTime = Time.realtimeSinceStartup;
    }

    public int Load(UpgradeType type)
    {
        // 저장된 레벨이 없으면 0을 돌려준다
        return _data.upgrades.GetValueOrDefault(type);
    }
}