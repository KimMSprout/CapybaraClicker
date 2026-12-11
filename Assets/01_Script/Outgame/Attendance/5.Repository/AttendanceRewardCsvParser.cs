using System;
using System.Collections.Generic;
using System.Globalization;

// 서버가 주는 출석 보상 CSV(day,type,amount)를 1~7일차 보상 목록으로 바꾼다. 형식이 틀리면 FormatException을 던진다.
public static class AttendanceRewardCsvParser
{
    private static readonly string[] Header = { "day", "type", "amount" };

    // CSV 텍스트를 읽어 0번 칸이 1일차인 보상 목록을 돌려준다
    public static IReadOnlyList<AttendanceReward> Parse(string csvText)
    {
        // 텍스트가 없으면 읽을 수 없다
        if (csvText == null)
        {
            throw new ArgumentNullException(nameof(csvText));
        }

        // 행으로 나누고, 헤더가 정해진 형식인지 확인한다
        List<string[]> rows = CsvHelper.Parse(csvText);
        if (rows.Count == 0 || !IsHeader(rows[0]))
        {
            throw new FormatException($"출석 보상 CSV의 첫 줄은 '{string.Join(",", Header)}'이어야 합니다.");
        }

        AttendanceReward[] rewards = new AttendanceReward[Attendance.DaysPerCycle];

        for (int i = 1; i < rows.Count; i++)
        {
            string[] row = rows[i];

            // 칸 수가 헤더와 같아야 한다
            if (row.Length != Header.Length)
            {
                throw new FormatException($"출석 보상 CSV {i}번째 데이터 줄의 칸 수가 {Header.Length}개가 아닙니다. (지금 {row.Length}개)");
            }

            // 일차는 1~7 정수이고 한 번씩만 나와야 한다
            if (!int.TryParse(row[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int day)
                || day < 1 || day > Attendance.DaysPerCycle)
            {
                throw new FormatException($"출석 보상 CSV {i}번째 데이터 줄의 일차 '{row[0]}'는 1~{Attendance.DaysPerCycle} 정수여야 합니다.");
            }

            if (rewards[day - 1] != null)
            {
                throw new FormatException($"출석 보상 CSV에 {day}일차가 두 번 있습니다.");
            }

            // 재화 종류는 이름으로만 받는다. 숫자나 Count는 받지 않는다
            if (!TryParseCurrencyType(row[1], out CurrencyType currencyType))
            {
                throw new FormatException($"출석 보상 CSV {day}일차의 재화 종류 '{row[1]}'를 알 수 없습니다.");
            }

            // 금액은 0보다 큰 유한한 숫자여야 한다
            if (!double.TryParse(row[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double amount)
                || double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0)
            {
                throw new FormatException($"출석 보상 CSV {day}일차의 금액 '{row[2]}'는 0보다 큰 숫자여야 합니다.");
            }

            rewards[day - 1] = new AttendanceReward(currencyType, amount);
        }

        // 빠진 일차가 없어야 한다
        for (int i = 0; i < rewards.Length; i++)
        {
            if (rewards[i] == null)
            {
                throw new FormatException($"출석 보상 CSV에 {i + 1}일차가 없습니다.");
            }
        }

        return rewards;
    }

    // 헤더 이름은 대소문자를 가리지 않고 비교한다
    private static bool IsHeader(string[] row)
    {
        if (row.Length != Header.Length)
        {
            return false;
        }

        for (int i = 0; i < Header.Length; i++)
        {
            if (!string.Equals(row[i], Header[i], StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }

    // 재화 이름(대소문자 무시)을 CurrencyType으로 바꾼다. Count는 재화가 아니므로 막는다.
    private static bool TryParseCurrencyType(string text, out CurrencyType currencyType)
    {
        for (CurrencyType type = 0; type < CurrencyType.Count; type++)
        {
            if (string.Equals(text, type.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                currencyType = type;
                return true;
            }
        }

        currencyType = default;
        return false;
    }
}
