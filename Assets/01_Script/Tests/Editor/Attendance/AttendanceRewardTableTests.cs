using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// 출석 보상과 보상 테이블이 정해 둔 검사·조회 규칙대로 동작하는지 확인하는 테스트.
public class AttendanceRewardTableTests
{
    // 확정 보상 7칸: 젬 10, 젬 20, 골드 1,000,000, 젬 50, 젬 100, 젬 500, 젬 1000
    private static readonly (CurrencyType Type, double Amount)[] FixedRewards =
    {
        (CurrencyType.Gem, 10),
        (CurrencyType.Gem, 20),
        (CurrencyType.Gold, 1000000),
        (CurrencyType.Gem, 50),
        (CurrencyType.Gem, 100),
        (CurrencyType.Gem, 500),
        (CurrencyType.Gem, 1000),
    };

    // 테스트마다 만든 테이블. TearDown에서 지운다.
    private readonly List<AttendanceRewardTableSO> _createdTables = new List<AttendanceRewardTableSO>();

    [TearDown]
    public void TearDown()
    {
        // 만든 테이블을 모두 지운다.
        foreach (AttendanceRewardTableSO table in _createdTables)
        {
            UnityEngine.Object.DestroyImmediate(table);
        }

        _createdTables.Clear();
    }

    private static string ToJsonNumber(double value)
    {
        // 문화권과 상관없이 같은 글자로 적는다(NaN, Infinity 포함).
        return value.ToString("R", CultureInfo.InvariantCulture);
    }

    private static string ToRewardJson(CurrencyType type, double amount)
    {
        // 보상 하나의 직렬화 필드를 JSON 조각으로 적는다.
        return $"{{\"_currencyType\":{(int)type},\"_amount\":{ToJsonNumber(amount)}}}";
    }

    private static AttendanceReward CreateReward(CurrencyType type, double amount)
    {
        // 직렬화 필드를 JSON으로 채워 보상 하나를 만든다.
        return JsonUtility.FromJson<AttendanceReward>(ToRewardJson(type, amount));
    }

    private AttendanceRewardTableSO CreateTable(IEnumerable<(CurrencyType Type, double Amount)> rewards)
    {
        // 칸마다 JSON 조각을 만든다.
        var items = new List<string>();
        foreach ((CurrencyType type, double amount) in rewards)
        {
            items.Add(ToRewardJson(type, amount));
        }

        // 테이블을 만들고 직렬화 필드 _rewards를 JSON으로 채운다.
        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        JsonUtility.FromJsonOverwrite($"{{\"_rewards\":[{string.Join(",", items)}]}}", table);

        // TearDown에서 지우도록 기억한다.
        _createdTables.Add(table);
        return table;
    }

    private AttendanceRewardTableSO CreateFixedTableWith(int day, CurrencyType type, double amount)
    {
        // 확정 보상 7칸에서 한 일차만 바꾼 테이블을 만든다.
        var rewards = new List<(CurrencyType Type, double Amount)>(FixedRewards);
        rewards[day - 1] = (type, amount);
        return CreateTable(rewards);
    }

    // ===== 정상 =====

    [Test]
    public void currencyType이_젬_amount가_10인_보상이면_CurrencyTypeGem이다()
    {
        // 준비: 젬 10 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gem, 10);

        // 실행: 재화 종류를 읽는다.
        CurrencyType type = reward.CurrencyType;

        // 확인: 젬이어야 한다.
        Assert.That(type, Is.EqualTo(CurrencyType.Gem));
    }

    [Test]
    public void currencyType이_젬_amount가_10인_보상이면_10이다()
    {
        // 준비: 젬 10 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gem, 10);

        // 실행: 양을 읽는다.
        double amount = reward.Amount;

        // 확인: 10이어야 한다.
        Assert.That(amount, Is.EqualTo(10).Within(1e-9));
    }

    [Test]
    public void 젬_10_보상이면_젬_10_Currency와_같은_값을_돌려준다()
    {
        // 준비: 젬 10 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gem, 10);

        // 실행: 재화 값으로 바꾼다.
        Currency currency = reward.ToCurrency();

        // 확인: 젬 10과 같은 값이어야 한다.
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 확정_보상_7칸_테이블이면_예외_없이_통과한다()
    {
        // 준비: 확정 보상 7칸 테이블을 만든다.
        AttendanceRewardTableSO table = CreateTable(FixedRewards);

        // 실행과 확인: 검사가 예외 없이 끝나야 한다.
        Assert.DoesNotThrow(() => new AttendanceRewardTable(table));
    }

    [Test]
    public void 확정_보상_7칸_테이블이면_개수가_7이다()
    {
        // 준비: 확정 보상 7칸 테이블을 만든다.
        AttendanceRewardTableSO table = CreateTable(FixedRewards);

        // 실행: 보상 목록의 개수를 센다.
        int count = table.Rewards.Count;

        // 확인: 7이어야 한다.
        Assert.That(count, Is.EqualTo(7));
    }

    [Test]
    public void 확정_보상_7칸_테이블에_3일차를_물으면_골드_1000000을_돌려준다()
    {
        // 준비: 확정 보상 7칸 테이블을 만든다.
        AttendanceRewardTableSO table = CreateTable(FixedRewards);

        // 실행: 3일차 보상을 묻는다.
        AttendanceReward reward = new AttendanceRewardTable(table).GetReward(3);

        // 확인: 골드 1,000,000이어야 한다.
        Assert.That(reward.ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gold, 1000000)));
    }

    // ===== 경계 =====

    [Test]
    public void 확정_보상_7칸_테이블에_1일차를_물으면_젬_10을_돌려준다()
    {
        // 준비: 확정 보상 7칸 테이블을 만든다.
        AttendanceRewardTableSO table = CreateTable(FixedRewards);

        // 실행: 첫 칸(1일차) 보상을 묻는다.
        AttendanceReward reward = new AttendanceRewardTable(table).GetReward(1);

        // 확인: 젬 10이어야 한다.
        Assert.That(reward.ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 확정_보상_7칸_테이블에_7일차를_물으면_젬_1000을_돌려준다()
    {
        // 준비: 확정 보상 7칸 테이블을 만든다.
        AttendanceRewardTableSO table = CreateTable(FixedRewards);

        // 실행: 마지막 칸(7일차) 보상을 묻는다.
        AttendanceReward reward = new AttendanceRewardTable(table).GetReward(7);

        // 확인: 젬 1000이어야 한다.
        Assert.That(reward.ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 1000)));
    }

    [Test]
    public void 칸이_6개면_InvalidOperationException을_던지고_메시지에_7칸과_6이_담긴다()
    {
        // 준비: 확정 보상에서 마지막 칸을 뺀 6칸 테이블을 만든다.
        AttendanceRewardTableSO table = CreateTable(new List<(CurrencyType Type, double Amount)>(FixedRewards).GetRange(0, 6));

        // 실행: 검사한다.
        var exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(table));

        // 확인: 메시지에 7칸과 지금 칸 수 6이 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("7칸").And.Contain("6"));
    }

    [Test]
    public void 칸이_8개면_InvalidOperationException을_던지고_메시지에_7칸과_8이_담긴다()
    {
        // 준비: 확정 보상 7칸 뒤에 젬 10을 하나 더한 8칸 테이블을 만든다.
        var rewards = new List<(CurrencyType Type, double Amount)>(FixedRewards) { (CurrencyType.Gem, 10) };
        AttendanceRewardTableSO table = CreateTable(rewards);

        // 실행: 검사한다.
        var exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(table));

        // 확인: 메시지에 7칸과 지금 칸 수 8이 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("7칸").And.Contain("8"));
    }

    [Test]
    public void 칸이_0개면_InvalidOperationException을_던진다()
    {
        // 준비: 빈 테이블을 만든다.
        AttendanceRewardTableSO table = CreateTable(new List<(CurrencyType Type, double Amount)>());

        // 실행과 확인: 검사가 예외를 던져야 한다.
        Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(table));
    }

    [Test]
    public void Validate_1일차_양이_0이고_나머지는_확정_보상이면_InvalidOperationException을_던지고_메시지에_1일차가_담긴다()
    {
        // 준비: 1일차 양만 0으로 바꾼 테이블을 만든다.
        AttendanceRewardTableSO table = CreateFixedTableWith(1, CurrencyType.Gem, 0);

        // 실행: 검사한다.
        var exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(table));

        // 확인: 메시지에 1일차가 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("1일차"));
    }

    [Test]
    public void Validate_7일차_양이_0점01이고_나머지는_확정_보상이면_예외_없이_통과한다()
    {
        // 준비: 7일차 양만 0.01로 바꾼 테이블을 만든다.
        AttendanceRewardTableSO table = CreateFixedTableWith(7, CurrencyType.Gem, 0.01);

        // 실행과 확인: 검사가 예외 없이 끝나야 한다.
        Assert.DoesNotThrow(() => new AttendanceRewardTable(table));
    }

    [Test]
    public void Validate_7일차_양이_0이고_나머지는_확정_보상이면_InvalidOperationException을_던지고_메시지에_7일차가_담긴다()
    {
        // 준비: 마지막 칸인 7일차 양만 0으로 바꾼 테이블을 만든다.
        AttendanceRewardTableSO table = CreateFixedTableWith(7, CurrencyType.Gem, 0);

        // 실행: 검사한다.
        var exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(table));

        // 확인: 메시지에 7일차가 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("7일차"));
    }

    // ===== 예외 =====

    [Test]
    public void Validate_2일차_양이_음수_10이고_나머지는_확정_보상이면_InvalidOperationException을_던지고_메시지에_2일차가_담긴다()
    {
        // 준비: 2일차 양만 -10으로 바꾼 테이블을 만든다.
        AttendanceRewardTableSO table = CreateFixedTableWith(2, CurrencyType.Gem, -10);

        // 실행: 검사한다.
        var exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(table));

        // 확인: 메시지에 2일차가 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("2일차"));
    }

    [Test]
    public void Validate_3일차_양이_음수_10이고_나머지는_확정_보상이면_InvalidOperationException을_던지고_메시지에_3일차와_음수_10이_담긴다()
    {
        // 준비: 3일차 양만 -10으로 바꾼 테이블을 만든다.
        AttendanceRewardTableSO table = CreateFixedTableWith(3, CurrencyType.Gold, -10);

        // 실행: 검사한다.
        var exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(table));

        // 확인: 메시지에 3일차와 그 양 -10이 함께 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("3일차").And.Contain("-10"));
    }

    [Test]
    public void Validate_2일차와_5일차_양이_모두_0이고_나머지는_확정_보상이면_InvalidOperationException을_던지고_메시지에_앞_칸인_2일차가_담긴다()
    {
        // 준비: 확정 보상 7칸에서 2일차와 5일차 양을 0으로 바꾼 테이블을 만든다.
        var rewards = new List<(CurrencyType Type, double Amount)>(FixedRewards);
        rewards[1] = (CurrencyType.Gem, 0);
        rewards[4] = (CurrencyType.Gem, 0);
        AttendanceRewardTableSO table = CreateTable(rewards);

        // 실행: 검사한다.
        var exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(table));

        // 확인: 메시지에 앞 칸인 2일차가 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("2일차"));
    }

    [Test]
    public void Validate_5일차_양이_NaN이고_나머지는_확정_보상이면_InvalidOperationException을_던지고_메시지에_5일차가_담긴다()
    {
        // 준비: 5일차 양만 NaN으로 바꾼 테이블을 만든다.
        AttendanceRewardTableSO table = CreateFixedTableWith(5, CurrencyType.Gem, double.NaN);

        // 실행: 검사한다.
        var exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(table));

        // 확인: 메시지에 5일차가 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("5일차"));
    }

    [Test]
    public void Validate_6일차_양이_무한대이고_나머지는_확정_보상이면_InvalidOperationException을_던지고_메시지에_6일차가_담긴다()
    {
        // 준비: 6일차 양만 무한대로 바꾼 테이블을 만든다.
        AttendanceRewardTableSO table = CreateFixedTableWith(6, CurrencyType.Gem, double.PositiveInfinity);

        // 실행: 검사한다.
        var exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(table));

        // 확인: 메시지에 6일차가 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("6일차"));
    }

    [Test]
    public void Validate_7일차_재화_종류가_CurrencyTypeCount이고_나머지는_확정_보상이면_InvalidOperationException을_던지고_메시지에_7일차가_담긴다()
    {
        // 준비: 7일차 재화 종류만 Count로 바꾼 테이블을 만든다.
        AttendanceRewardTableSO table = CreateFixedTableWith(7, CurrencyType.Count, 1000);

        // 실행: 검사한다.
        var exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(table));

        // 확인: 메시지에 7일차가 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("7일차"));
    }

    [Test]
    public void Validate_4일차_칸을_리플렉션으로_null로_바꾼_테이블이면_InvalidOperationException을_던지고_메시지에_4일차가_담긴다()
    {
        // 준비: 확정 보상 7칸 테이블을 만들고, 직렬화로는 만들 수 없는 null 칸을 리플렉션으로 넣는다.
        AttendanceRewardTableSO table = CreateTable(FixedRewards);
        FieldInfo field = typeof(AttendanceRewardTableSO).GetField("_rewards", BindingFlags.NonPublic | BindingFlags.Instance);
        var rewards = (List<AttendanceReward>)field.GetValue(table);
        rewards[3] = null;

        // 실행: 검사한다.
        var exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(table));

        // 확인: 메시지에 4일차가 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("4일차"));
    }

    [Test]
    public void 확정_보상_7칸_테이블에_0일차를_물으면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 확정 보상 7칸 테이블을 만든다.
        AttendanceRewardTableSO table = CreateTable(FixedRewards);

        // 실행과 확인: 0일차를 물으면 예외를 던져야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new AttendanceRewardTable(table).GetReward(0));
    }

    [Test]
    public void 확정_보상_7칸_테이블에_8일차를_물으면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 확정 보상 7칸 테이블을 만든다.
        AttendanceRewardTableSO table = CreateTable(FixedRewards);

        // 실행과 확인: 8일차를 물으면 예외를 던져야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new AttendanceRewardTable(table).GetReward(8));
    }

    [Test]
    public void amount가_음수_1인_보상이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 양이 -1인 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gem, -1);

        // 실행과 확인: 재화 값으로 바꾸면 예외를 던져야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    // ===== 서버 DTO =====

    // 서버가 주는 것과 같은 7칸: 젬 999, 999, 3000, 4000, 5000, 5000, 9999
    private const string ServerJson =
        "{\"rewards\":[" +
        "{\"day\":1,\"type\":\"Gem\",\"amount\":999}," +
        "{\"day\":2,\"type\":\"Gem\",\"amount\":999}," +
        "{\"day\":3,\"type\":\"Gem\",\"amount\":3000}," +
        "{\"day\":4,\"type\":\"Gem\",\"amount\":4000}," +
        "{\"day\":5,\"type\":\"Gem\",\"amount\":5000}," +
        "{\"day\":6,\"type\":\"Gem\",\"amount\":5000}," +
        "{\"day\":7,\"type\":\"Gem\",\"amount\":9999}]}";

    private static AttendanceRewardTableDTO CreateServerDto()
    {
        // 서버 형식의 JSON으로 DTO를 만든다.
        return JsonUtility.FromJson<AttendanceRewardTableDTO>(ServerJson);
    }

    [Test]
    public void 서버_7칸_DTO로_만들면_3일차는_젬_3000이다()
    {
        // 준비: 서버 형식의 DTO를 만든다.
        AttendanceRewardTableDTO dto = CreateServerDto();

        // 실행: DTO로 테이블을 만들고 3일차 보상을 묻는다.
        AttendanceReward reward = new AttendanceRewardTable(dto).GetReward(3);

        // 확인: 젬 3000이어야 한다.
        Assert.That(reward.ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 3000)));
    }

    [Test]
    public void DTO_4일차_type이_Diamond이면_InvalidOperationException을_던지고_메시지에_4일차가_담긴다()
    {
        // 준비: 4일차 재화 이름만 모르는 이름으로 바꾼다.
        AttendanceRewardTableDTO dto = CreateServerDto();
        dto.rewards[3].type = "Diamond";

        // 실행: DTO로 테이블을 만든다.
        var exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(dto));

        // 확인: 메시지에 4일차와 그 이름이 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("4일차").And.Contain("Diamond"));
    }

    [Test]
    public void DTO_2번째_칸의_day가_3이면_InvalidOperationException을_던진다()
    {
        // 준비: 2번째 칸의 day를 3으로 바꿔 순서를 어긋나게 한다.
        AttendanceRewardTableDTO dto = CreateServerDto();
        dto.rewards[1].day = 3;

        // 실행과 확인: DTO로 테이블을 만들면 예외를 던져야 한다.
        Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(dto));
    }

    [Test]
    public void DTO_칸이_6개면_InvalidOperationException을_던지고_메시지에_7칸이_담긴다()
    {
        // 준비: 마지막 칸을 뺀 6칸 DTO를 만든다.
        AttendanceRewardTableDTO dto = CreateServerDto();
        dto.rewards.RemoveAt(6);

        // 실행: DTO로 테이블을 만든다.
        var exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(dto));

        // 확인: 메시지에 7칸이 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("7칸"));
    }
}
