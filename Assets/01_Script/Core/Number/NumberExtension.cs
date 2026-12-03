using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 단위를 붙여 줄여 적는 확장 메서드.
public static class NumberExtension
{
    private static readonly string[] Units =
    {
        "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"
    };

    public static string ToFormattedString(this double value)
    {
        // 1000 이상이면 1000으로 나누며 단위를 올린다
        int unitIndex = 0;
        double scaled = value;
        while (scaled >= 1000 && unitIndex < Units.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
        }

        // 크기에 맞는 소수 자리로 반올림한다
        int decimals = GetDecimals(scaled, unitIndex);
        double rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);

        // 반올림해서 1000이 되면 다음 단위로 올려 다시 반올림한다
        if (rounded >= 1000 && unitIndex < Units.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
            decimals = GetDecimals(scaled, unitIndex);
            rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);
        }

        // 반올림으로 10이나 100을 넘었으면 소수 자리를 줄여 다시 반올림한다
        int roundedDecimals = GetDecimals(rounded, unitIndex);
        if (roundedDecimals < decimals)
        {
            decimals = roundedDecimals;
            rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);
        }

        // 기기 언어와 관계없이 마침표 소수점으로 적고 단위를 붙인다
        return rounded.ToString("F" + decimals, CultureInfo.InvariantCulture) + Units[unitIndex];
    }

    // 단위가 없으면 소수 없이, 단위가 있으면 100 이상 0자리, 10 이상 1자리, 그 아래 2자리.
    private static int GetDecimals(double scaled, int unitIndex)
    {
        // 1000 미만은 소수 없이 적는다
        if (unitIndex == 0)
        {
            return 0;
        }

        // 줄인 값의 크기에 따라 소수 자리를 정한다
        if (scaled >= 100)
        {
            return 0;
        }

        if (scaled >= 10)
        {
            return 1;
        }

        return 2;
    }
}
