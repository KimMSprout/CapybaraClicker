using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 문자열로 저장하고 불러온다.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public void Save(Currency balance)
    {
        // PlayerPrefs에는 double이 없으므로 정밀도를 잃지 않는 문자열로 바꿔 종류별 키에 저장한다
        PlayerPrefs.SetString(KeyPrefix + balance.Type, balance.Amount.ToString("R", CultureInfo.InvariantCulture));
    }

    public Currency Load(CurrencyType type)
    {
        // 저장할 때와 같은 문화권으로 읽는다
        string saved = PlayerPrefs.GetString(KeyPrefix + type, string.Empty);
        bool parsed = double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount);

        // 값이 없거나 재화로 만들 수 없는 숫자면 0을 돌려준다
        if (!parsed || double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0)
        {
            return new Currency(type, 0);
        }

        return new Currency(type, amount);
    }
}
