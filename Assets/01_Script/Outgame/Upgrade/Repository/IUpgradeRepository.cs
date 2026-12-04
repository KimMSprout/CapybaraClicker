// 업그레이드 레벨을 어디에 저장하고 불러올지 정하는 약속.
public interface IUpgradeRepository
{
    void Save(Upgrade upgrade);
    int Load(UpgradeType type);
}
