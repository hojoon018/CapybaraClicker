using System;
using System.Collections.Generic;
using UnityEngine;

// 출석 보상 7칸을 담는 ScriptableObject 테이블.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "Data/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    public const int DayCount = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    public void Validate()
    {
        // 칸 수가 정확히 7이 아니면 지금 칸 수와 함께 알린다.
        if (_rewards.Count != DayCount)
        {
            throw new InvalidOperationException($"출석 보상 테이블에는 {DayCount}칸이 있어야 합니다. 지금 칸 수: {_rewards.Count}");
        }

        // 칸마다 차례로 검사하고, 틀린 칸은 몇 일차인지 알린다.
        for (int i = 0; i < _rewards.Count; i++)
        {
            int day = i + 1;

            // 비어 있는 칸이면 몇 일차인지 알린다.
            if (_rewards[i] == null)
            {
                throw new InvalidOperationException($"{day}일차 칸이 비어 있습니다.");
            }

            // 재화 종류가 정의된 것인지 보고, 아니면 몇 일차인지와 그 종류를 알린다.
            CurrencyType type = _rewards[i].CurrencyType;
            if (type < 0 || type >= CurrencyType.Count)
            {
                throw new InvalidOperationException($"{day}일차 보상의 재화 종류가 올바르지 않습니다: {type}");
            }

            // 양이 0보다 크고 유한한지 보고, 아니면 그 양을 알린다. NaN도 여기서 걸린다.
            double amount = _rewards[i].Amount;
            if (!(amount > 0) || double.IsInfinity(amount))
            {
                throw new InvalidOperationException($"{day}일차 보상의 양은 0보다 커야 합니다: {amount}");
            }
        }
    }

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
}
