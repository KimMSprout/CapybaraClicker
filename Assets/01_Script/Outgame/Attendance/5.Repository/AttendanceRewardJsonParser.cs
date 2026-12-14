using System;
using System.Collections.Generic;
using UnityEngine;

// 서버가 주는 출석 보상표 JSON을 DTO로 받아 1~7일차 보상 목록으로 바꾼다. 형식이 틀리면 FormatException을 던진다.
public static class AttendanceRewardJsonParser
{
    // JSON 텍스트를 읽어 0번 칸이 1일차인 보상 목록을 돌려준다
    public static IReadOnlyList<AttendanceReward> Parse(string jsonText)
    {
        // 텍스트가 없으면 읽을 수 없다
        if (jsonText == null)
        {
            throw new ArgumentNullException(nameof(jsonText));
        }

        // JSON을 DTO로 바꾼다. JSON 문법이 틀리면 JsonUtility가 ArgumentException을 던진다
        AttendanceRewardTableDto table;
        try
        {
            table = JsonUtility.FromJson<AttendanceRewardTableDto>(jsonText);
        }
        catch (ArgumentException exception)
        {
            throw new FormatException($"출석 보상 JSON을 읽을 수 없습니다. : {exception.Message}");
        }

        // rewards 목록이 있어야 한다
        if (table == null || table.rewards == null)
        {
            throw new FormatException("출석 보상 JSON에 rewards 목록이 없습니다.");
        }

        AttendanceReward[] rewards = new AttendanceReward[Attendance.DaysPerCycle];

        foreach (AttendanceRewardDto dto in table.rewards)
        {
            // 빈 칸은 받지 않는다
            if (dto == null)
            {
                throw new FormatException("출석 보상 JSON에 빈 칸이 있습니다.");
            }

            // 일차는 1~7이고 한 번씩만 나와야 한다
            if (dto.day < 1 || dto.day > Attendance.DaysPerCycle)
            {
                throw new FormatException($"출석 보상 JSON의 일차 {dto.day}는 1~{Attendance.DaysPerCycle}이어야 합니다.");
            }

            if (rewards[dto.day - 1] != null)
            {
                throw new FormatException($"출석 보상 JSON에 {dto.day}일차가 두 번 있습니다.");
            }

            // 재화 종류는 이름으로만 받는다. 숫자나 Count는 받지 않는다
            if (!TryParseCurrencyType(dto.type, out CurrencyType currencyType))
            {
                throw new FormatException($"출석 보상 JSON {dto.day}일차의 재화 종류 '{dto.type}'를 알 수 없습니다.");
            }

            // 금액은 0보다 큰 유한한 숫자여야 한다
            if (double.IsNaN(dto.amount) || double.IsInfinity(dto.amount) || dto.amount <= 0)
            {
                throw new FormatException($"출석 보상 JSON {dto.day}일차의 금액 {dto.amount}는 0보다 커야 합니다.");
            }

            rewards[dto.day - 1] = new AttendanceReward(currencyType, dto.amount);
        }

        // 빠진 일차가 없어야 한다
        for (int i = 0; i < rewards.Length; i++)
        {
            if (rewards[i] == null)
            {
                throw new FormatException($"출석 보상 JSON에 {i + 1}일차가 없습니다.");
            }
        }

        return rewards;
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
