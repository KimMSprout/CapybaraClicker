using System;
using System.Globalization;
using UnityEngine;

// 재화 잔액을 계정(이메일)마다 PlayerPrefs에 문자열로 저장하고 불러온다.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    // 모든 키 앞에 붙는 계정 이메일. 예: {이메일}_Currency_Gold
    private readonly string _accountPrefix;

    public PlayerPrefsCurrencyRepository(string email)
    {
        // 이메일이 없으면 계정마다 나눠 저장할 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장할 계정의 이메일이 비어 있습니다.", nameof(email));
        }

        // 이메일을 키 앞부분으로 들고 있는다
        _accountPrefix = email + "_";
    }

    public void Save(Currency balance)
    {
        // PlayerPrefs에는 double이 없으므로 정밀도를 잃지 않는 문자열로 바꿔 계정·종류별 키에 저장한다
        PlayerPrefs.SetString(_accountPrefix + KeyPrefix + balance.Type, balance.Amount.ToString("R", CultureInfo.InvariantCulture));
    }

    public Currency Load(CurrencyType type)
    {
        // 저장할 때와 같은 문화권으로 읽는다
        string saved = PlayerPrefs.GetString(_accountPrefix + KeyPrefix + type, string.Empty);
        bool parsed = double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount);

        // 값이 없거나 재화로 만들 수 없는 숫자면 0을 돌려준다
        if (!parsed || double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0)
        {
            return new Currency(type, 0);
        }

        return new Currency(type, amount);
    }
}
