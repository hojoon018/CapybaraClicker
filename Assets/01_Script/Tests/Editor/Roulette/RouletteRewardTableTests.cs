using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;

// 룰렛 보상 테이블이 검사와 뽑기 규칙대로 동작하는지 확인하는 테스트.
public class RouletteRewardTableTests
{
    // 확정 값 6칸: 젬 1/2/3/5/10/30, 확률 35/25/20/12/6/2
    private static readonly (CurrencyType Type, double Amount, int Weight)[] FixedRewards =
    {
        (CurrencyType.Gem, 1, 35),
        (CurrencyType.Gem, 2, 25),
        (CurrencyType.Gem, 3, 20),
        (CurrencyType.Gem, 5, 12),
        (CurrencyType.Gem, 10, 6),
        (CurrencyType.Gem, 30, 2),
    };

    // 테스트마다 만든 테이블. TearDown에서 지운다.
    private readonly List<RouletteRewardTableSO> _createdTables = new List<RouletteRewardTableSO>();

    [TearDown]
    public void TearDown()
    {
        // 만든 테이블을 모두 지운다.
        foreach (RouletteRewardTableSO table in _createdTables)
        {
            UnityEngine.Object.DestroyImmediate(table);
        }

        _createdTables.Clear();
    }

    private RouletteRewardTableSO CreateTable(IEnumerable<(CurrencyType Type, double Amount, int Weight)> rewards)
    {
        // 칸마다 직렬화 필드를 JSON 조각으로 적는다(문화권과 상관없이 NaN도 적는다).
        var items = new List<string>();
        foreach ((CurrencyType type, double amount, int weight) in rewards)
        {
            string amountText = amount.ToString("R", CultureInfo.InvariantCulture);
            items.Add($"{{\"_currencyType\":{(int)type},\"_amount\":{amountText},\"_weight\":{weight}}}");
        }

        // 테이블을 만들고 직렬화 필드 _rewards를 JSON으로 채운다.
        RouletteRewardTableSO table = ScriptableObject.CreateInstance<RouletteRewardTableSO>();
        JsonUtility.FromJsonOverwrite($"{{\"_rewards\":[{string.Join(",", items)}]}}", table);

        // TearDown에서 지우도록 기억한다.
        _createdTables.Add(table);
        return table;
    }

    private RouletteRewardTableSO CreateFixedTableWith(int index, CurrencyType type, double amount, int weight)
    {
        // 확정 값 6칸에서 한 칸만 바꾼 테이블을 만든다.
        var rewards = new List<(CurrencyType Type, double Amount, int Weight)>(FixedRewards);
        rewards[index] = (type, amount, weight);
        return CreateTable(rewards);
    }

    // ===== 검사 =====

    [Test]
    public void 확정_값_6칸_테이블이면_예외_없이_통과한다()
    {
        // 준비: 확정 값 테이블을 만든다.
        RouletteRewardTableSO table = CreateTable(FixedRewards);

        // 실행과 확인: 검사가 예외 없이 끝나야 한다.
        Assert.DoesNotThrow(() => table.Validate());
    }

    [TestCase(5)]
    [TestCase(7)]
    public void 칸이_6개가_아니면_지금_칸_수를_담은_예외가_난다(int count)
    {
        // 준비: 칸 수가 count인 테이블을 만든다(확률 합은 신경 쓰지 않는다).
        var rewards = new List<(CurrencyType Type, double Amount, int Weight)>();
        for (int i = 0; i < count; i++)
        {
            rewards.Add((CurrencyType.Gem, 1, 10));
        }

        RouletteRewardTableSO table = CreateTable(rewards);

        // 실행과 확인: 지금 칸 수가 담긴 예외가 나야 한다.
        var exception = Assert.Throws<InvalidOperationException>(() => table.Validate());
        Assert.That(exception.Message, Does.Contain($"지금 칸 수: {count}"));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(double.NaN)]
    public void 어느_칸의_양이_0_음수_NaN이면_그_칸_번호를_담은_예외가_난다(double amount)
    {
        // 준비: 3번 칸의 양만 바꾼 테이블을 만든다.
        RouletteRewardTableSO table = CreateFixedTableWith(3, CurrencyType.Gem, amount, 12);

        // 실행과 확인: 3번 칸이 담긴 예외가 나야 한다.
        var exception = Assert.Throws<InvalidOperationException>(() => table.Validate());
        Assert.That(exception.Message, Does.Contain("3번 칸의 양"));
    }

    [TestCase(0)]
    [TestCase(-5)]
    public void 어느_칸의_확률이_0_이하이면_그_칸_번호를_담은_예외가_난다(int weight)
    {
        // 준비: 2번 칸의 확률만 바꾼 테이블을 만든다.
        RouletteRewardTableSO table = CreateFixedTableWith(2, CurrencyType.Gem, 3, weight);

        // 실행과 확인: 2번 칸이 담긴 예외가 나야 한다.
        var exception = Assert.Throws<InvalidOperationException>(() => table.Validate());
        Assert.That(exception.Message, Does.Contain("2번 칸의 확률"));
    }

    [TestCase(1, 99)]
    [TestCase(3, 101)]
    public void 확률_합이_100이_아니면_지금_합을_담은_예외가_난다(int lastWeight, int expectedSum)
    {
        // 준비: 마지막 칸의 확률을 바꿔 합이 expectedSum인 테이블을 만든다.
        RouletteRewardTableSO table = CreateFixedTableWith(5, CurrencyType.Gem, 30, lastWeight);

        // 실행과 확인: 지금 합이 담긴 예외가 나야 한다.
        var exception = Assert.Throws<InvalidOperationException>(() => table.Validate());
        Assert.That(exception.Message, Does.Contain($"지금 합: {expectedSum}"));
    }

    // ===== 뽑기 =====

    [TestCase(0, 0)]
    [TestCase(34, 0)]
    [TestCase(35, 1)]
    [TestCase(59, 1)]
    [TestCase(60, 2)]
    [TestCase(79, 2)]
    [TestCase(80, 3)]
    [TestCase(91, 3)]
    [TestCase(92, 4)]
    [TestCase(97, 4)]
    [TestCase(98, 5)]
    [TestCase(99, 5)]
    public void 확정_값_테이블에서_굴림값이_경계면_정해진_칸이_나온다(int roll, int expectedIndex)
    {
        // 준비: 확정 값 테이블을 만든다.
        RouletteRewardTableSO table = CreateTable(FixedRewards);

        // 실행: 굴림값으로 칸을 고른다.
        int index = table.PickIndex(roll);

        // 확인: 정해진 칸이어야 한다.
        Assert.That(index, Is.EqualTo(expectedIndex));
    }

    [Test]
    public void 확정_값_테이블에서_굴림값_0부터_99까지_넣으면_칸별_개수가_확률과_같다()
    {
        // 준비: 확정 값 테이블과 칸별 개수 칸을 만든다.
        RouletteRewardTableSO table = CreateTable(FixedRewards);
        int[] counts = new int[RouletteRewardTableSO.SlotCount];

        // 실행: 0~99를 모두 넣어 칸별로 센다.
        for (int roll = 0; roll < RouletteRewardTableSO.TotalWeight; roll++)
        {
            counts[table.PickIndex(roll)]++;
        }

        // 확인: 35, 25, 20, 12, 6, 2개여야 한다.
        Assert.That(counts, Is.EqualTo(new[] { 35, 25, 20, 12, 6, 2 }));
    }

    [TestCase(-1)]
    [TestCase(100)]
    public void 굴림값이_0부터_99_밖이면_예외가_난다(int roll)
    {
        // 준비: 확정 값 테이블을 만든다.
        RouletteRewardTableSO table = CreateTable(FixedRewards);

        // 실행과 확인: 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.PickIndex(roll));
    }
}
