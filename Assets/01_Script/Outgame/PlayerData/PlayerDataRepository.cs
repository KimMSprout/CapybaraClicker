using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    // 실패했을 때 처음 요청을 포함해 최대 몇 번 보낼지
    private const int MaxAttempts = 3;

    // 다시 보내기 전에 기다리는 시간(밀리초)
    private const int RetryDelayMilliseconds = 1000;

    public async UniTask LoadAsync()
    {
        for (int attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            // 서버에서 플레이어 데이터를 받는다
            ServerResponse response = await ServerApi.GetAsync("/player");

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
    }

    public async UniTask SaveAsync()
    {
        for (int attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            // 시도할 때마다 지금 캐시를 바꿔 보내서 기다리는 사이에 바뀐 값도 담는다
            string json = JsonConvert.SerializeObject(_data);
            ServerResponse response = await ServerApi.PostAsync("/player", json);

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
        Debug.Log("저장");

        _data.currencies[balance.Type] = balance.Amount;

        SaveAsync().Forget();
    }

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault((type)));
    }

    public void Save(Upgrade upgrade)
    {
        Debug.Log("저장");

        _data.upgrades[upgrade.Type] = upgrade.Level;

        SaveAsync().Forget();
    }

    public int Load(UpgradeType type)
    {
        // 저장된 레벨이 없으면 0을 돌려준다
        return _data.upgrades.GetValueOrDefault(type);
    }
}