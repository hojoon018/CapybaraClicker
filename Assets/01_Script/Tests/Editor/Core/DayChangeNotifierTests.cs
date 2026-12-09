using System;
using NUnit.Framework;

// 공용 날짜 바뀜 알림의 다음 자정까지 남은 시간 계산을 확인하는 테스트. 출석 테스트에서 옮겨 왔다.
public class DayChangeNotifierTests
{
    [Test]
    public void now가_2026_12_08_23시59분30초이면_30초를_돌려준다()
    {
        // 준비와 실행: 자정 30초 전으로 남은 시간을 묻는다.
        TimeSpan result = DayChangeNotifier.GetTimeUntilNextMidnight(new DateTime(2026, 12, 8, 23, 59, 30));

        // 확인: 30초여야 한다.
        Assert.That(result, Is.EqualTo(TimeSpan.FromSeconds(30)));
    }

    [Test]
    public void now가_2026_12_08_12시00분00초이면_12시간을_돌려준다()
    {
        // 준비와 실행: 정오로 남은 시간을 묻는다.
        TimeSpan result = DayChangeNotifier.GetTimeUntilNextMidnight(new DateTime(2026, 12, 8, 12, 0, 0));

        // 확인: 12시간이어야 한다.
        Assert.That(result, Is.EqualTo(TimeSpan.FromHours(12)));
    }

    [Test]
    public void now가_2026_12_08_00시00분01초이면_23시간_59분_59초를_돌려준다()
    {
        // 준비와 실행: 자정 1초 뒤로 남은 시간을 묻는다.
        TimeSpan result = DayChangeNotifier.GetTimeUntilNextMidnight(new DateTime(2026, 12, 8, 0, 0, 1));

        // 확인: 23시간 59분 59초여야 한다.
        Assert.That(result, Is.EqualTo(new TimeSpan(23, 59, 59)));
    }

    [Test]
    public void now가_정확히_자정_2026_12_09_00시00분00초이면_24시간을_돌려준다()
    {
        // 준비와 실행: 정확히 자정으로 남은 시간을 묻는다.
        TimeSpan result = DayChangeNotifier.GetTimeUntilNextMidnight(new DateTime(2026, 12, 9, 0, 0, 0));

        // 확인: 0이 아니라 24시간이어야 한다.
        Assert.That(result, Is.EqualTo(TimeSpan.FromHours(24)));
    }

    [Test]
    public void now가_2026_12_08_23시59분59초이면_1초를_돌려준다()
    {
        // 준비와 실행: 자정 1초 전으로 남은 시간을 묻는다.
        TimeSpan result = DayChangeNotifier.GetTimeUntilNextMidnight(new DateTime(2026, 12, 8, 23, 59, 59));

        // 확인: 1초여야 한다.
        Assert.That(result, Is.EqualTo(TimeSpan.FromSeconds(1)));
    }

    [Test]
    public void now가_해가_바뀌기_직전_2026_12_31_23시00분00초이면_1시간을_돌려준다()
    {
        // 준비와 실행: 해가 바뀌기 1시간 전으로 남은 시간을 묻는다.
        TimeSpan result = DayChangeNotifier.GetTimeUntilNextMidnight(new DateTime(2026, 12, 31, 23, 0, 0));

        // 확인: 1시간이어야 한다.
        Assert.That(result, Is.EqualTo(TimeSpan.FromHours(1)));
    }

    [Test]
    public void now가_9999_12_31_23시00분00초라_다음_자정이_DateTime_범위_밖이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행: DateTime의 마지막 날로 남은 시간을 묻는다.
        TestDelegate act = () => DayChangeNotifier.GetTimeUntilNextMidnight(new DateTime(9999, 12, 31, 23, 0, 0));

        // 확인: 다음 자정을 담을 수 없으므로 ArgumentOutOfRangeException을 던져야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}
