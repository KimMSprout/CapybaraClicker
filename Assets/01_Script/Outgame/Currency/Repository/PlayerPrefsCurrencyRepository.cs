using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 문자열로 저장하고 불러온다.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public void Save(CurrencyType type, double balance)
    {
        // PlayerPrefs에는 double이 없으므로 정밀도를 잃지 않는 문자열로 바꿔 저장한다
        PlayerPrefs.SetString(KeyPrefix + type, balance.ToString("R", CultureInfo.InvariantCulture));
    }

    public double Load(CurrencyType type)
    {
        // 저장된 값이 없으면 0을 돌려준다
        string saved = PlayerPrefs.GetString(KeyPrefix + type, string.Empty);
        if (string.IsNullOrEmpty(saved))
        {
            return 0;
        }

        // 저장할 때와 같은 문화권으로 읽고, 읽지 못하면 0을 돌려준다
        if (double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double balance))
        {
            return balance;
        }

        return 0;
    }
}
