using System;
using System.Globalization;
using UnityEngine;

// 룰렛 상태를 계정(이메일)마다 따로 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsRouletteRepository : IRouletteRepository
{
    private const string KeyPrefix = "Roulette_";
    private const string DateFormat = "yyyy-MM-dd";
    private const string RemainingCountKey = "RemainingCount";
    private const string LastSpinDateKey = "LastSpinDate";

    // 이 저장소가 맡은 계정의 이메일. 모든 키 앞에 붙인다
    private readonly string _email;

    public PlayerPrefsRouletteRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 룰렛인지 알 수 없으니 막는다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("룰렛을 저장할 계정의 이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public void Save(Roulette roulette)
    {
        // 남은 횟수를 정수로 저장한다
        PlayerPrefs.SetInt(GetKey(RemainingCountKey), roulette.RemainingCount);

        // 마지막으로 돌린 날짜를 yyyy-MM-dd 글자로 저장한다. 날짜가 없으면 빈 문자열이다
        string dateText = roulette.LastSpinDate?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? string.Empty;
        PlayerPrefs.SetString(GetKey(LastSpinDateKey), dateText);
    }

    public Roulette Load()
    {
        // 저장된 남은 횟수와 날짜 글자를 읽는다. 없으면 3과 빈 문자열이다
        int remainingCount = PlayerPrefs.GetInt(GetKey(RemainingCountKey), Roulette.DailySpinCount);
        string dateText = PlayerPrefs.GetString(GetKey(LastSpinDateKey), string.Empty);

        // 남은 횟수가 0~3 밖이면 기본값으로 시작한다
        if (remainingCount < 0 || remainingCount > Roulette.DailySpinCount)
        {
            return CreateDefault();
        }

        // 날짜가 비어 있으면 돌린 적 없는 기본값으로 시작한다
        if (dateText.Length == 0)
        {
            return CreateDefault();
        }

        // yyyy-MM-dd로 읽을 수 없으면 기본값으로 시작한다
        if (!DateTime.TryParseExact(dateText, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastSpinDate))
        {
            return CreateDefault();
        }

        // 모두 맞으면 저장된 값으로 룰렛을 만든다
        return new Roulette(remainingCount, lastSpinDate);
    }

    private static Roulette CreateDefault()
    {
        // 남은 3회, 돌린 날짜 없음
        return new Roulette(Roulette.DailySpinCount, null);
    }

    private string GetKey(string name)
    {
        // 계정마다 다른 키를 쓴다. 예: a@b.com_Roulette_RemainingCount
        return $"{_email}_{KeyPrefix}{name}";
    }
}
