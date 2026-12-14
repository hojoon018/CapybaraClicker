using System;
using System.Collections.Generic;

// 출석 보상 7칸을 검사해 들고 일차로 찾아 주는 테이블. SO(인스펙터 값)와 DTO(서버 값) 어느 쪽으로도 만든다.
public class AttendanceRewardTable
{
    public const int DayCount = 7;

    private readonly List<AttendanceReward> _rewards;

    public AttendanceRewardTable(AttendanceRewardTableSO table)
    {
        // SO가 없으면 만들 수 없다.
        if (table == null)
        {
            throw new ArgumentNullException(nameof(table));
        }

        // SO의 보상 목록을 복사해 공통 규칙으로 검사한다.
        _rewards = new List<AttendanceReward>(table.Rewards);
        Validate(_rewards);
    }

    public AttendanceRewardTable(AttendanceRewardTableDTO table)
    {
        // DTO나 보상 목록이 없으면 만들 수 없다.
        if (table == null)
        {
            throw new ArgumentNullException(nameof(table));
        }

        if (table.rewards == null)
        {
            throw new InvalidOperationException("서버 출석 보상 테이블에 rewards가 없습니다.");
        }

        // 칸마다 일차와 재화 이름을 확인하고 보상으로 바꾼다.
        _rewards = new List<AttendanceReward>(table.rewards.Count);
        for (int i = 0; i < table.rewards.Count; i++)
        {
            int day = i + 1;
            AttendanceRewardDTO reward = table.rewards[i];

            // 비어 있는 칸이면 몇 일차인지 알린다.
            if (reward == null)
            {
                throw new InvalidOperationException($"{day}일차 칸이 비어 있습니다.");
            }

            // 칸 순서와 day가 다르면 몇 번째 칸인지와 그 day를 알린다.
            if (reward.day != day)
            {
                throw new InvalidOperationException($"{day}번째 칸의 day가 {day}이어야 합니다: {reward.day}");
            }

            // 재화 이름을 재화 종류로 바꾸고, 모르는 이름이면 일차와 그 이름을 알린다.
            if (!Enum.TryParse(reward.type, out CurrencyType type) || !Enum.IsDefined(typeof(CurrencyType), type) || type == CurrencyType.Count)
            {
                throw new InvalidOperationException($"{day}일차 보상의 재화 종류가 올바르지 않습니다: {reward.type}");
            }

            _rewards.Add(new AttendanceReward(type, reward.amount));
        }

        // 바꾼 보상 목록을 공통 규칙으로 검사한다.
        Validate(_rewards);
    }

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    public AttendanceReward GetReward(int day)
    {
        // 1~7일차 밖이면 어느 일차를 물었는지 담아 막는다.
        if (day < 1 || day > DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1부터 {DayCount}까지여야 합니다.");
        }

        // 일차는 1부터, 목록은 0부터 세므로 하나 빼서 찾는다.
        return _rewards[day - 1];
    }

    private static void Validate(List<AttendanceReward> rewards)
    {
        // 칸 수가 정확히 7이 아니면 지금 칸 수와 함께 알린다.
        if (rewards.Count != DayCount)
        {
            throw new InvalidOperationException($"출석 보상 테이블에는 {DayCount}칸이 있어야 합니다. 지금 칸 수: {rewards.Count}");
        }

        // 칸마다 차례로 검사하고, 틀린 칸은 몇 일차인지 알린다.
        for (int i = 0; i < rewards.Count; i++)
        {
            int day = i + 1;

            // 비어 있는 칸이면 몇 일차인지 알린다.
            if (rewards[i] == null)
            {
                throw new InvalidOperationException($"{day}일차 칸이 비어 있습니다.");
            }

            // 재화 종류가 정의된 것인지 보고, 아니면 몇 일차인지와 그 종류를 알린다.
            CurrencyType type = rewards[i].CurrencyType;
            if (type < 0 || type >= CurrencyType.Count)
            {
                throw new InvalidOperationException($"{day}일차 보상의 재화 종류가 올바르지 않습니다: {type}");
            }

            // 양이 0보다 크고 유한한지 보고, 아니면 그 양을 알린다. NaN도 여기서 걸린다.
            double amount = rewards[i].Amount;
            if (!(amount > 0) || double.IsInfinity(amount))
            {
                throw new InvalidOperationException($"{day}일차 보상의 양은 0보다 커야 합니다: {amount}");
            }
        }
    }
}
