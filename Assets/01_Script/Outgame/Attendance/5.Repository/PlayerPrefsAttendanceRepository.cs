using System;
using System.Globalization;
using UnityEngine;

// 출석 상태(받은 칸 수와 마지막 수령 날짜)을 계정(이메일)마다 PlayerPrefs에 저장하고 불러온다.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string LastClaimDateKey = "Attendance_LastClaimDate";
    private const string ClaimedCountKey = "Attendance_ClaimedCount";
    private const string DateFormat = "yyyy-MM-dd";

    // 모든 키 앞에 붙는 계정 이메일. 예: {이메일}_Attendance_LastClaimDate
    private readonly string _accountPrefix;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 없으면 계정마다 나눠 저장할 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장할 계정의 이메일이 비어 있습니다.", nameof(email));
        }

        // 이메일을 키 앞부분으로 들고 있는다
        _accountPrefix = email + "_";
    }

    public void Save(IReadOnlyAttendance attendance)
    {
        // 받은 적이 없으면 저장된 기록을 지운다
        if (attendance.LastClaimDate == null)
        {
            PlayerPrefs.DeleteKey(_accountPrefix + LastClaimDateKey);
            PlayerPrefs.DeleteKey(_accountPrefix + ClaimedCountKey);
        }
        else
        {
            // 날짜는 시각 없이 문화권과 상관없는 문자열로, 받은 칸 수는 정수로 저장한다
            PlayerPrefs.SetString(_accountPrefix + LastClaimDateKey, attendance.LastClaimDate.Value.ToString(DateFormat, CultureInfo.InvariantCulture));
            PlayerPrefs.SetInt(_accountPrefix + ClaimedCountKey, attendance.ClaimedCount);
        }

        // 보상을 두 번 받지 않도록 재화를 주기 전에 디스크에 바로 기록한다
        PlayerPrefs.Save();
    }

    public Attendance Load()
    {
        // 저장할 때와 같은 형식으로 날짜를 읽는다
        string savedDate = PlayerPrefs.GetString(_accountPrefix + LastClaimDateKey, string.Empty);
        bool parsed = DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastClaimDate);
        int claimedCount = PlayerPrefs.GetInt(_accountPrefix + ClaimedCountKey, 0);

        // 날짜가 없거나 깨졌거나 받은 칸 수가 1~7 밖이면 받은 적이 없는 것으로 본다
        if (!parsed || claimedCount < 1 || claimedCount > Attendance.DaysPerCycle)
        {
            // 저장된 값이 있는데 읽을 수 없으면 깨진 것이므로 경고 로그만 남긴다
            if (PlayerPrefs.HasKey(_accountPrefix + LastClaimDateKey) || PlayerPrefs.HasKey(_accountPrefix + ClaimedCountKey))
            {
                Debug.LogWarning($"출석 저장 값이 깨져 1일차부터 시작합니다. (날짜 = '{savedDate}', 받은 칸 수 = {claimedCount})");
            }

            return new Attendance(null, 0);
        }

        return new Attendance(lastClaimDate, claimedCount);
    }
}
