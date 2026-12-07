using System;
using NUnit.Framework;

// 재화 값 객체가 정해 둔 규칙대로 동작하는지 확인하는 테스트.
public class CurrencyTests
{
    [Test]
    public void 음수_금액이면_만들_수_없다()
    {
        // 준비와 실행: 음수 금액으로 재화를 만든다.
        TestDelegate create = () => new Currency(CurrencyType.Gold, -1);

        // 확인: 예외로 막아야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 같은_종류끼리_더하면_금액이_합쳐진다()
    {
        // 준비: 같은 종류의 재화 두 개를 만든다.
        Currency left = new Currency(CurrencyType.Gold, 100);
        Currency right = new Currency(CurrencyType.Gold, 50);

        // 실행: 더한다.
        Currency result = left + right;

        // 확인: 금액이 합쳐진 골드여야 한다.
        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 150)));
    }

    [Test]
    public void 같은_종류끼리_빼면_금액이_줄어든다()
    {
        // 준비: 같은 종류의 재화 두 개를 만든다.
        Currency left = new Currency(CurrencyType.Gold, 100);
        Currency right = new Currency(CurrencyType.Gold, 30);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 금액이 줄어든 골드여야 한다.
        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 70)));
    }

    [Test]
    public void 빼서_0보다_작아지면_0에서_멈춘다()
    {
        // 준비: 가진 것보다 큰 금액을 준비한다.
        Currency left = new Currency(CurrencyType.Gold, 30);
        Currency right = new Currency(CurrencyType.Gold, 100);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 음수가 아니라 0이어야 한다.
        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 0)));
    }

    [Test]
    public void 종류가_다르면_더할_수_없다()
    {
        // 준비: 종류가 다른 재화 두 개를 만든다.
        Currency gold = new Currency(CurrencyType.Gold, 100);
        Currency gem = new Currency(CurrencyType.Gem, 100);

        // 실행: 더한다.
        TestDelegate add = () => { Currency result = gold + gem; };

        // 확인: 예외로 막아야 한다.
        Assert.Throws<InvalidOperationException>(add);
    }

    [Test]
    public void 종류와_금액이_같으면_같은_값이다()
    {
        // 준비: 따로 만든, 종류와 금액이 같은 재화 두 개.
        Currency first = new Currency(CurrencyType.Gold, 100);
        Currency second = new Currency(CurrencyType.Gold, 100);

        // 실행: == 로 비교한다.
        bool result = first == second;

        // 확인: 같은 값이어야 한다.
        Assert.That(result, Is.True);
    }
}
