using System;

// 한 계정의 룰렛 상태(남은 횟수, 마지막으로 돌린 날짜)와 하루 3회 규칙을 가진 엔티티. 시계를 모른다.
public class Roulette : IReadOnlyRoulette
{
    public const int DailySpinCount = 3;

    public Roulette(int remainingCount, DateTime? lastSpinDate)
    {
        // 남은 횟수가 0~3 밖이면 그 값과 함께 막는다.
        if (remainingCount < 0 || remainingCount > DailySpinCount)
        {
            throw new ArgumentOutOfRangeException(nameof(remainingCount), remainingCount, $"남은 횟수는 0~{DailySpinCount}여야 합니다: {remainingCount}");
        }

        // 돌린 적이 없는데 남은 횟수가 3이 아니면 어긋난 것으로 막는다.
        if (!lastSpinDate.HasValue && remainingCount != DailySpinCount)
        {
            throw new ArgumentException($"돌린 날짜가 없으면 남은 횟수는 {DailySpinCount}여야 합니다: {remainingCount}");
        }

        // 값을 담는다. 날짜는 시각을 버리고 날짜만 둔다.
        RemainingCount = remainingCount;
        LastSpinDate = lastSpinDate?.Date;
    }

    // 마지막으로 돌린 날의 남은 횟수. 오늘 기준 남은 횟수는 GetRemainingCount(today)로 읽는다.
    public int RemainingCount { get; private set; }

    // 날짜만(시각 00:00). 돌린 적 없으면 null
    public DateTime? LastSpinDate { get; private set; }

    public int GetRemainingCount(DateTime today)
    {
        // 돌린 적이 없거나 오늘이 마지막으로 돌린 날보다 뒤면 하루 횟수로 돌아간다.
        if (!LastSpinDate.HasValue || today.Date > LastSpinDate.Value)
        {
            return DailySpinCount;
        }

        // 같은 날이거나 시계를 되돌린 경우는 초기화하지 않고 남은 횟수를 그대로 쓴다.
        return RemainingCount;
    }

    public bool CanSpin(DateTime today)
    {
        // 오늘 기준으로 1회 이상 남아 있어야 돌릴 수 있다.
        return GetRemainingCount(today) > 0;
    }

    public bool TrySpin(DateTime today)
    {
        // 돌릴 수 없으면 상태를 그대로 두고 실패를 알린다.
        if (!CanSpin(today))
        {
            return false;
        }

        // 오늘 기준 남은 횟수에서 1을 뺀다.
        RemainingCount = GetRemainingCount(today) - 1;

        // 마지막으로 돌린 날짜는 앞당기지 않는다. 시계를 되돌린 채 돌려도 늦은 날을 남긴다.
        DateTime date = today.Date;
        if (!LastSpinDate.HasValue || date > LastSpinDate.Value)
        {
            LastSpinDate = date;
        }

        return true;
    }
}
