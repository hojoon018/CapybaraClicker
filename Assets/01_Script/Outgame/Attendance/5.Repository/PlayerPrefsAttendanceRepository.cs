using System;
using System.Globalization;
using UnityEngine;

// 출석 상태를 계정(이메일)마다 따로 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string KeyPrefix = "Attendance_";
    private const string DateFormat = "yyyy-MM-dd";
    private const string ClaimedCountKey = "ClaimedCount";
    private const string LastClaimDateKey = "LastClaimDate";

    // 이 저장소가 맡은 계정의 이메일. 모든 키 앞에 붙인다
    private readonly string _email;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 출석인지 알 수 없으니 막는다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("출석을 저장할 계정의 이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public void Save(Attendance attendance)
    {
        // 받은 칸 수를 정수로 저장한다
        PlayerPrefs.SetInt(GetKey(ClaimedCountKey), attendance.ClaimedCount);

        // 마지막으로 받은 날짜를 yyyy-MM-dd 글자로 저장한다. 날짜가 없으면 빈 문자열이다
        string dateText = attendance.LastClaimDate?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? string.Empty;
        PlayerPrefs.SetString(GetKey(LastClaimDateKey), dateText);
    }

    public Attendance Load()
    {
        // 저장된 칸 수와 날짜 글자를 읽는다. 없으면 0과 빈 문자열이다
        int claimedCount = PlayerPrefs.GetInt(GetKey(ClaimedCountKey), 0);
        string dateText = PlayerPrefs.GetString(GetKey(LastClaimDateKey), string.Empty);

        // 칸 수가 0~7 밖이면 기본값으로 시작한다
        if (claimedCount < 0 || claimedCount > Attendance.MaxClaimedCount)
        {
            return new Attendance(0, null);
        }

        // 빈 문자열은 날짜 없음으로, 그 밖에는 yyyy-MM-dd로 읽는다. 읽을 수 없으면 기본값으로 시작한다
        DateTime? lastClaimDate = null;
        if (dateText.Length > 0)
        {
            if (!DateTime.TryParseExact(dateText, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
            {
                return new Attendance(0, null);
            }

            lastClaimDate = parsed;
        }

        // 칸 수와 날짜가 어긋나면 기본값으로 시작한다
        if ((claimedCount > 0) != lastClaimDate.HasValue)
        {
            return new Attendance(0, null);
        }

        // 모두 맞으면 저장된 값으로 출석을 만든다
        return new Attendance(claimedCount, lastClaimDate);
    }

    private string GetKey(string name)
    {
        // 계정마다 다른 키를 쓴다. 예: a@b.com_Attendance_ClaimedCount
        return $"{_email}_{KeyPrefix}{name}";
    }
}
