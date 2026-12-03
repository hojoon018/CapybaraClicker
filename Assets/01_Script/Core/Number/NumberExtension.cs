using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 단위를 붙여 줄여 적는 확장 메서드
public static class NumberExtension
{
    private static readonly string[] Units = { "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

    public static string ToFormattedString(this double value)
    {
        // 부호는 따로 떼어 두고 절댓값으로 계산한다
        string sign = value < 0 ? "-" : "";
        double abs = Math.Abs(value);

        // 반올림해도 1,000 미만이면 소수 없이 그대로 적는다
        double whole = Math.Round(abs, MidpointRounding.AwayFromZero);
        if (whole < 1000)
        {
            return sign + whole.ToString("0", CultureInfo.InvariantCulture);
        }

        // 1,000 미만이 될 때까지 나누며 단위를 고른다
        double scaled = abs / 1000;
        int unitIndex = 0;
        while (scaled >= 1000 && unitIndex < Units.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
        }

        // 크기에 맞는 소수 자릿수로 반올림한다
        double rounded = Math.Round(scaled, GetDecimals(scaled), MidpointRounding.AwayFromZero);

        // 반올림해서 1000이 되면 다음 단위로 올린다
        if (rounded >= 1000 && unitIndex < Units.Length - 1)
        {
            rounded /= 1000;
            unitIndex++;
        }

        // 반올림한 값 기준으로 자릿수를 다시 정해 마침표 소수점으로 적는다
        string format = "F" + GetDecimals(rounded);
        return sign + rounded.ToString(format, CultureInfo.InvariantCulture) + Units[unitIndex];
    }

    private static int GetDecimals(double scaled)
    {
        // 100 이상은 0자리, 10 이상은 1자리, 그 아래는 2자리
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
