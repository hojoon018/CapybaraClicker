using System;
using System.Collections.Generic;
using UnityEngine;

// 룰렛 6칸의 보상과 확률을 담고, 굴림값으로 결과 칸을 고르는 ScriptableObject 테이블.
[CreateAssetMenu(fileName = "RouletteRewardTable", menuName = "Data/Roulette Reward Table")]
public class RouletteRewardTableSO : ScriptableObject
{
    public const int SlotCount = 6;

    // 확률(퍼센트)의 합. 굴림값은 0 이상 이 값 미만이다.
    public const int TotalWeight = 100;

    [SerializeField] private List<RouletteReward> _rewards = new List<RouletteReward>();

    public IReadOnlyList<RouletteReward> Rewards => _rewards;

    public void Validate()
    {
        // 칸 수가 정확히 6이 아니면 지금 칸 수와 함께 알린다.
        if (_rewards.Count != SlotCount)
        {
            throw new InvalidOperationException($"룰렛 보상 테이블에는 {SlotCount}칸이 있어야 합니다. 지금 칸 수: {_rewards.Count}");
        }

        // 칸마다 차례로 검사하고, 틀린 칸은 몇 번 칸인지 알린다. 확률 합도 함께 센다.
        int weightSum = 0;
        for (int i = 0; i < _rewards.Count; i++)
        {
            // 비어 있는 칸이면 몇 번 칸인지 알린다.
            RouletteReward reward = _rewards[i];
            if (reward == null)
            {
                throw new InvalidOperationException($"{i}번 칸이 비어 있습니다.");
            }

            // 재화 종류가 정의된 것인지 보고, 아니면 그 종류를 알린다.
            if (reward.CurrencyType < 0 || reward.CurrencyType >= CurrencyType.Count)
            {
                throw new InvalidOperationException($"{i}번 칸의 재화 종류가 올바르지 않습니다: {reward.CurrencyType}");
            }

            // 양이 0보다 크고 유한한지 보고, 아니면 그 양을 알린다. NaN도 여기서 걸린다.
            if (!(reward.Amount > 0) || double.IsInfinity(reward.Amount))
            {
                throw new InvalidOperationException($"{i}번 칸의 양은 0보다 커야 합니다: {reward.Amount}");
            }

            // 확률이 0보다 큰지 보고, 아니면 그 확률을 알린다.
            if (reward.Weight <= 0)
            {
                throw new InvalidOperationException($"{i}번 칸의 확률은 0보다 커야 합니다: {reward.Weight}");
            }

            weightSum += reward.Weight;
        }

        // 확률 합이 100이 아니면 지금 합을 알린다.
        if (weightSum != TotalWeight)
        {
            throw new InvalidOperationException($"룰렛 확률의 합은 {TotalWeight}이어야 합니다. 지금 합: {weightSum}");
        }
    }

    public RouletteReward GetReward(int slotIndex)
    {
        // 0~5번 칸 밖이면 어느 칸을 물었는지 담아 막는다.
        if (slotIndex < 0 || slotIndex >= _rewards.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(slotIndex), slotIndex, $"칸 번호는 0부터 {_rewards.Count - 1}까지여야 합니다.");
        }

        return _rewards[slotIndex];
    }

    public int PickIndex(int roll)
    {
        // 굴림값이 0~99 밖이면 그 값을 담아 막는다.
        if (roll < 0 || roll >= TotalWeight)
        {
            throw new ArgumentOutOfRangeException(nameof(roll), roll, $"굴림값은 0 이상 {TotalWeight} 미만이어야 합니다.");
        }

        // 칸의 확률을 차례로 더해, 굴림값이 처음으로 누적 합보다 작아지는 칸을 고른다.
        int cumulative = 0;
        for (int i = 0; i < _rewards.Count; i++)
        {
            cumulative += _rewards[i].Weight;
            if (roll < cumulative)
            {
                return i;
            }
        }

        // 확률 합이 100보다 작은 잘못된 테이블이면 고를 칸이 없다. Validate가 먼저 막는다.
        throw new InvalidOperationException($"굴림값 {roll}에 맞는 칸이 없습니다. 확률 합이 {TotalWeight}인지 확인하세요.");
    }
}
