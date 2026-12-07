using System;
using UnityEngine;

// 업그레이드 레벨을 계정(이메일)마다 PlayerPrefs에 종류별 정수로 저장하고 불러온다.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    // 모든 키 앞에 붙는 계정 이메일. 예: {이메일}_Upgrade_ClickFlat
    private readonly string _accountPrefix;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 이메일이 없으면 계정마다 나눠 저장할 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장할 계정의 이메일이 비어 있습니다.", nameof(email));
        }

        // 이메일을 키 앞부분으로 들고 있는다
        _accountPrefix = email + "_";
    }

    public void Save(Upgrade upgrade)
    {
        // 계정·종류별 키에 지금 레벨을 저장한다
        PlayerPrefs.SetInt(_accountPrefix + KeyPrefix + upgrade.Type, upgrade.Level);
    }

    public int Load(UpgradeType type)
    {
        // 저장된 레벨이 없으면 0을 돌려준다
        return PlayerPrefs.GetInt(_accountPrefix + KeyPrefix + type, 0);
    }
}
