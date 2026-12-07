using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 종류별 정수로 저장하고 불러온다.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    public void Save(Upgrade upgrade)
    {
        // 종류별 키에 지금 레벨을 저장한다
        PlayerPrefs.SetInt(KeyPrefix + upgrade.Type, upgrade.Level);
    }

    public int Load(UpgradeType type)
    {
        // 저장된 레벨이 없으면 0을 돌려준다
        return PlayerPrefs.GetInt(KeyPrefix + type, 0);
    }
}
