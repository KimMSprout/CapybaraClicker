using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    public async UniTask LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync("/player");

        if (response.IsSuccess)
        {
            _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
        }
        else
        {
            throw new Exception("서버 데이터 로드에 실패했습니다.");
        }
    }

    public async UniTask SaveAsync()
    {
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json);

        if (response.IsSuccess)
        {
            Debug.Log("서버 저장 완료");
        }
        else
        {
            Debug.Log("서버 저장 실패");
        }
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