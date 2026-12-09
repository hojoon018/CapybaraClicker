using System;
using NUnit.Framework;

// 룰렛 엔티티가 하루 3회, 자정 초기화, 시계 되돌림 규칙대로 동작하는지 확인하는 테스트.
public class RouletteTests
{
    // 시나리오의 "오늘"
    private static readonly DateTime Dec09 = new DateTime(2026, 12, 9);

    private static readonly DateTime Dec08 = new DateTime(2026, 12, 8);
    private static readonly DateTime Dec10 = new DateTime(2026, 12, 10);
    private static readonly DateTime Dec15 = new DateTime(2026, 12, 15);

    // ===== 남은 횟수 판정 =====

    [Test]
    public void 기록이_없으면_오늘_남은_횟수는_3이다()
    {
        // 준비: 돌린 적 없는 룰렛을 만든다.
        Roulette roulette = new Roulette(3, null);

        // 실행과 확인: 오늘 남은 횟수가 3이어야 한다.
        Assert.That(roulette.GetRemainingCount(Dec09), Is.EqualTo(3));
    }

    [Test]
    public void 같은_날_남은_횟수가_1인_기록이면_그날_남은_횟수는_1이다()
    {
        // 준비: 12-09에 1회 남은 룰렛을 만든다.
        Roulette roulette = new Roulette(1, Dec09);

        // 실행과 확인: 같은 날 남은 횟수가 1이어야 한다.
        Assert.That(roulette.GetRemainingCount(Dec09), Is.EqualTo(1));
    }

    [Test]
    public void 남은_횟수가_0인_다음_날이면_3으로_돌아간다()
    {
        // 준비: 12-09에 다 쓴 룰렛을 만든다.
        Roulette roulette = new Roulette(0, Dec09);

        // 실행과 확인: 12-10에는 3이어야 한다.
        Assert.That(roulette.GetRemainingCount(Dec10), Is.EqualTo(3));
    }

    [Test]
    public void 며칠_빠진_뒤에도_3이다_쌓이지_않는다()
    {
        // 준비: 12-09에 다 쓴 룰렛을 만든다.
        Roulette roulette = new Roulette(0, Dec09);

        // 실행과 확인: 12-15에도 3이어야 한다.
        Assert.That(roulette.GetRemainingCount(Dec15), Is.EqualTo(3));
    }

    [Test]
    public void 시계를_되돌리면_초기화하지_않고_남은_횟수를_그대로_쓴다()
    {
        // 준비: 12-09에 1회 남은 룰렛을 만든다.
        Roulette roulette = new Roulette(1, Dec09);

        // 실행과 확인: 12-08로 되돌려도 1이어야 한다.
        Assert.That(roulette.GetRemainingCount(Dec08), Is.EqualTo(1));
    }

    [Test]
    public void 오늘_남은_횟수가_0이면_돌릴_수_없다()
    {
        // 준비: 오늘 다 쓴 룰렛을 만든다.
        Roulette roulette = new Roulette(0, Dec09);

        // 실행과 확인: 돌릴 수 없어야 한다.
        Assert.That(roulette.CanSpin(Dec09), Is.False);
    }

    [TestCase(-1)]
    [TestCase(4)]
    public void 남은_횟수가_0부터_3_밖이면_만들_때_예외가_난다(int remainingCount)
    {
        // 실행과 확인: 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Roulette(remainingCount, Dec09));
    }

    // ===== 돌리기 =====

    [Test]
    public void 기록이_없을_때_돌리면_남은_횟수는_2이고_날짜는_오늘이다()
    {
        // 준비: 돌린 적 없는 룰렛을 만든다.
        Roulette roulette = new Roulette(3, null);

        // 실행: 12-09에 돌린다.
        bool result = roulette.TrySpin(Dec09);

        // 확인: 성공하고, 남은 횟수 2, 날짜 12-09여야 한다.
        Assert.That(result, Is.True);
        Assert.That(roulette.GetRemainingCount(Dec09), Is.EqualTo(2));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Dec09));
    }

    [Test]
    public void 같은_날_3번_돌린_뒤_한_번_더_돌리면_실패하고_0_그대로다()
    {
        // 준비: 12-09에 3번 돌린다.
        Roulette roulette = new Roulette(3, null);
        roulette.TrySpin(Dec09);
        roulette.TrySpin(Dec09);
        roulette.TrySpin(Dec09);

        // 실행: 한 번 더 돌린다.
        bool result = roulette.TrySpin(Dec09);

        // 확인: 실패하고 남은 횟수는 0이어야 한다.
        Assert.That(result, Is.False);
        Assert.That(roulette.GetRemainingCount(Dec09), Is.EqualTo(0));
    }

    [Test]
    public void 다_쓴_다음_날_돌리면_3에서_시작해_2가_된다()
    {
        // 준비: 12-09에 다 쓴 룰렛을 만든다.
        Roulette roulette = new Roulette(0, Dec09);

        // 실행: 12-10에 돌린다.
        bool result = roulette.TrySpin(Dec10);

        // 확인: 성공하고 12-10 남은 횟수가 2여야 한다.
        Assert.That(result, Is.True);
        Assert.That(roulette.GetRemainingCount(Dec10), Is.EqualTo(2));
    }

    [Test]
    public void 시계를_되돌린_채_돌리면_남은_횟수는_0이고_날짜는_앞당겨지지_않는다()
    {
        // 준비: 12-09에 1회 남은 룰렛을 만든다.
        Roulette roulette = new Roulette(1, Dec09);

        // 실행: 12-08로 되돌린 채 돌린다.
        bool result = roulette.TrySpin(Dec08);

        // 확인: 성공하고, 남은 횟수 0, 날짜는 12-09 그대로여야 한다.
        Assert.That(result, Is.True);
        Assert.That(roulette.RemainingCount, Is.EqualTo(0));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Dec09));
    }

    [Test]
    public void 시계를_되돌려_마지막_1회를_쓰고_원래_날짜로_돌아오면_0이다()
    {
        // 준비: 12-09에 1회 남은 룰렛을 12-08로 되돌린 채 돌린다.
        Roulette roulette = new Roulette(1, Dec09);
        roulette.TrySpin(Dec08);

        // 실행과 확인: 12-09로 돌아와도 남은 횟수가 0이어야 한다.
        Assert.That(roulette.GetRemainingCount(Dec09), Is.EqualTo(0));
    }

    [Test]
    public void 남은_횟수가_1일_때_연속_두_번_돌리면_첫째만_성공한다()
    {
        // 준비: 12-09에 1회 남은 룰렛을 만든다.
        Roulette roulette = new Roulette(1, Dec09);

        // 실행: 연속 두 번 돌린다.
        bool first = roulette.TrySpin(Dec09);
        bool second = roulette.TrySpin(Dec09);

        // 확인: 첫째는 성공, 둘째는 실패여야 한다.
        Assert.That(first, Is.True);
        Assert.That(second, Is.False);
    }
}
