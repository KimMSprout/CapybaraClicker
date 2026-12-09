using System;
using System.Globalization;
using UnityEngine;

// 룰렛 기록(마지막으로 돌린 날짜와 그날 쓴 횟수)을 계정(이메일)마다 PlayerPrefs에 저장하고 불러온다.
public class PlayerPrefsRouletteRepository : IRouletteRepository
{
    private const string LastSpinDateKey = "Roulette_LastSpinDate";
    private const string UsedCountKey = "Roulette_UsedCount";
    private const string DateFormat = "yyyy-MM-dd";

    // 모든 키 앞에 붙는 계정 이메일. 예: {이메일}_Roulette_LastSpinDate
    private readonly string _accountPrefix;

    public PlayerPrefsRouletteRepository(string email)
    {
        // 이메일이 없으면 계정마다 나눠 저장할 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장할 계정의 이메일이 비어 있습니다.", nameof(email));
        }

        // 이메일을 키 앞부분으로 들고 있는다
        _accountPrefix = email + "_";
    }

    public void Save(IReadOnlyRoulette roulette)
    {
        // 돌린 적이 없으면 저장된 기록을 지운다
        if (roulette.LastSpinDate == null)
        {
            PlayerPrefs.DeleteKey(_accountPrefix + LastSpinDateKey);
            PlayerPrefs.DeleteKey(_accountPrefix + UsedCountKey);
        }
        else
        {
            // 날짜는 시각 없이 문화권과 상관없는 문자열로, 쓴 횟수는 정수로 저장한다
            PlayerPrefs.SetString(_accountPrefix + LastSpinDateKey, roulette.LastSpinDate.Value.ToString(DateFormat, CultureInfo.InvariantCulture));
            PlayerPrefs.SetInt(_accountPrefix + UsedCountKey, roulette.UsedCount);
        }

        // 젬을 주기 전에 디스크에 바로 기록해, 앱을 꺼서 결과를 되돌릴 수 없게 한다
        PlayerPrefs.Save();
    }

    public Roulette Load()
    {
        // 저장할 때와 같은 형식으로 날짜를 읽는다
        bool hasDate = PlayerPrefs.HasKey(_accountPrefix + LastSpinDateKey);
        string savedDate = PlayerPrefs.GetString(_accountPrefix + LastSpinDateKey, string.Empty);
        bool parsed = DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastSpinDate);

        // 날짜가 없거나 읽을 수 없으면 돌린 적 없는 것(3/3)으로 본다
        if (!parsed)
        {
            // 저장된 값이 있는데 읽을 수 없으면 깨진 것이므로 경고 로그만 남긴다
            if (hasDate)
            {
                Debug.LogWarning($"룰렛 저장 날짜가 깨져 처음부터 시작합니다. (날짜 = '{savedDate}')");
            }

            return new Roulette(null, 0);
        }

        // 쓴 횟수가 0~3 밖이면 범위 안으로 맞춘다
        int usedCount = PlayerPrefs.GetInt(_accountPrefix + UsedCountKey, 0);
        if (usedCount < 0 || usedCount > Roulette.SpinsPerDay)
        {
            Debug.LogWarning($"룰렛 저장 횟수가 범위 밖이라 0~{Roulette.SpinsPerDay} 안으로 맞춥니다. (쓴 횟수 = {usedCount})");
            usedCount = Mathf.Clamp(usedCount, 0, Roulette.SpinsPerDay);
        }

        return new Roulette(lastSpinDate, usedCount);
    }
}
