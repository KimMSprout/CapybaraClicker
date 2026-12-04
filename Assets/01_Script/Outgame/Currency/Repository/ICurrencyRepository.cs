using UnityEngine;

// 재화 잔액을 어디에 저장하고 불러올지 정하는 약속.
public interface ICurrencyRepository
{
    void Save(CurrencyType type, double balance);
    double Load(CurrencyType type);
}
