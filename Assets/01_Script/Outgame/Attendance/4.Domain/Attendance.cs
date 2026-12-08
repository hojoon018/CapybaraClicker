using System;

// 한 계정의 출석 상태(받은 칸 수, 마지막으로 받은 날짜)와 하루 한 번 받기 규칙을 가진 엔티티. 시계를 모른다.
public class Attendance : IReadOnlyAttendance
{
    // AttendanceRewardTableSO.DayCount와 같은 값을 쓴다.
    public const int MaxClaimedCount = 7;

    public Attendance(int claimedCount, DateTime? lastClaimDate)
    {
        // 칸 수가 0~7 밖이면 그 값과 함께 막는다.
        if (claimedCount < 0 || claimedCount > MaxClaimedCount)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0~{MaxClaimedCount}여야 합니다: {claimedCount}");
        }

        // 받은 칸이 있는데 날짜가 없거나, 받은 칸이 없는데 날짜가 있으면 어긋난 것으로 막는다.
        if ((claimedCount > 0) != lastClaimDate.HasValue)
        {
            string dateText = lastClaimDate?.ToString("yyyy-MM-dd") ?? "없음";
            throw new ArgumentException($"받은 칸 수와 마지막으로 받은 날짜가 어긋났습니다. 칸 수: {claimedCount}, 날짜: {dateText}");
        }

        // 값을 담는다. 날짜는 시각을 버리고 날짜만 둔다.
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate?.Date;
    }

    public int ClaimedCount { get; private set; }

    // 날짜만(시각 00:00). 받은 적 없으면 null
    public DateTime? LastClaimDate { get; private set; }

    public bool CanClaim(DateTime today)
    {
        // 받은 적이 없거나 마지막으로 받은 날이 오늘과 다르면 받을 수 있다.
        return LastClaimDate != today.Date;
    }

    public int GetClaimedCountInCycle(DateTime today)
    {
        // 이번 주기에서 받은 칸 수는 지금 받은 칸 수다.
        return ClaimedCount;
    }

    public int GetNextDay(DateTime today)
    {
        // 다음에 받을 일차는 받은 칸 수 다음이다.
        return ClaimedCount + 1;
    }

    public bool TryClaim(DateTime today)
    {
        // 오늘 받을 수 없으면 상태를 그대로 두고 실패를 알린다.
        if (!CanClaim(today))
        {
            return false;
        }

        // 한 칸 늘리고 오늘 날짜(시각 없이)를 마지막으로 받은 날로 기록한다.
        ClaimedCount++;
        LastClaimDate = today.Date;
        return true;
    }
}
