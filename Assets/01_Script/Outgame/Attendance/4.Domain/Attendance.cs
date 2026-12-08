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
        // 받은 적이 없으면 받을 수 있다.
        if (!LastClaimDate.HasValue)
        {
            return true;
        }

        // 오늘이 마지막으로 받은 날보다 뒤일 때만 받을 수 있다(같은 날과 시계 되돌림은 못 받는다).
        return today.Date > LastClaimDate.Value;
    }

    public int GetClaimedCountInCycle(DateTime today)
    {
        // 7칸을 다 받았고 그 뒤 날이 되었으면 새 주기라 0이다.
        if (ClaimedCount == MaxClaimedCount && today.Date > LastClaimDate.Value)
        {
            return 0;
        }

        // 나머지는 지금 받은 칸 수다.
        return ClaimedCount;
    }

    public int GetNextDay(DateTime today)
    {
        // 다음에 받을 일차는 이번 주기에서 받은 칸 수 다음이다.
        return GetClaimedCountInCycle(today) + 1;
    }

    public bool TryClaim(DateTime today)
    {
        // 오늘 받을 수 없으면 상태를 그대로 두고 실패를 알린다.
        if (!CanClaim(today))
        {
            return false;
        }

        // 이번 주기 기준으로 한 칸 늘리고(주기가 끝났으면 1부터) 오늘 날짜(시각 없이)를 마지막으로 받은 날로 기록한다.
        ClaimedCount = GetClaimedCountInCycle(today) + 1;
        LastClaimDate = today.Date;
        return true;
    }

    // now에서 다음 자정(now.Date의 다음 날 00:00:00)까지 남은 시간. now가 정확히 자정이면 0이 아니라 24시간이다.
    public static TimeSpan GetTimeUntilNextMidnight(DateTime now)
    {
        // now의 날짜 다음 날 00:00:00을 다음 자정으로 잡는다(범위 밖이면 AddDays가 ArgumentOutOfRangeException을 던진다)
        DateTime nextMidnight = now.Date.AddDays(1);

        // 다음 자정에서 now를 빼 남은 시간을 돌려준다
        return nextMidnight - now;
    }
}
