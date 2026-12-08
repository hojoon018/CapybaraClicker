using System;
using NUnit.Framework;

// 출석 엔티티와 시스템 시계가 정해 둔 규칙대로 동작하는지 확인하는 테스트.
public class AttendanceTests
{
    // 시나리오의 "오늘"
    private static readonly DateTime Today = new DateTime(2026, 12, 8);

    // 시나리오의 "어제"
    private static readonly DateTime Yesterday = new DateTime(2026, 12, 7);

    // ---- 정상 ----

    [Test]
    public void 칸_수_3_날짜_2026_12_07이면_ClaimedCount는_3이다()
    {
        // 준비와 실행: 칸 수 3, 날짜 2026-12-07로 출석을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 확인: 받은 칸 수가 3이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
    }

    [Test]
    public void 칸_수_3_날짜_2026_12_07이면_LastClaimDate는_2026_12_07이다()
    {
        // 준비와 실행: 칸 수 3, 날짜 2026-12-07로 출석을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 확인: 마지막으로 받은 날짜가 2026-12-07이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(new DateTime(2026, 12, 7)));
    }

    [Test]
    public void 칸_수_0_날짜_없는_출석에_2026_12_08로_물으면_true다()
    {
        // 준비: 받은 적 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 칸_수_0_날짜_없는_출석에_2026_12_08로_물으면_다음_일차는_1이다()
    {
        // 준비: 받은 적 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 받을 일차를 묻는다.
        int nextDay = attendance.GetNextDay(Today);

        // 확인: 1일차여야 한다.
        Assert.That(nextDay, Is.EqualTo(1));
    }

    [Test]
    public void 칸_수_0_날짜_없는_출석에_2026_12_08로_받으면_true를_돌려준다()
    {
        // 준비: 받은 적 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 받는다.
        bool claimed = attendance.TryClaim(Today);

        // 확인: 성공해야 한다.
        Assert.That(claimed, Is.True);
    }

    [Test]
    public void 칸_수_0_날짜_없는_출석에_2026_12_08로_받으면_ClaimedCount는_1이_된다()
    {
        // 준비: 받은 적 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 칸_수_0_날짜_없는_출석에_2026_12_08로_받으면_LastClaimDate는_2026_12_08이_된다()
    {
        // 준비: 받은 적 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today);

        // 확인: 마지막으로 받은 날짜가 2026-12-08이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(new DateTime(2026, 12, 8)));
    }

    [Test]
    public void 칸_수_3_날짜_2026_12_08인_출석에_2026_12_08로_물으면_주기_안_받은_칸은_3이다()
    {
        // 준비: 칸 수 3, 날짜 2026-12-08인 출석을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 이번 주기에서 받은 칸 수를 묻는다.
        int count = attendance.GetClaimedCountInCycle(Today);

        // 확인: 3이어야 한다.
        Assert.That(count, Is.EqualTo(3));
    }

    [Test]
    public void SystemClock_Now는_부르기_직전과_직후의_DateTime_Now_사이_값이다()
    {
        // 준비: 시계를 만들고 부르기 직전 시각을 기록한다.
        SystemClock clock = new SystemClock();
        DateTime before = DateTime.Now;

        // 실행: 지금 시각을 묻고 직후 시각을 기록한다.
        DateTime now = clock.Now;
        DateTime after = DateTime.Now;

        // 확인: 직전과 직후 사이 값이어야 한다.
        Assert.That(now, Is.InRange(before, after));
    }

    [Test]
    public void 칸_수_1_날짜_2026_12_07인_출석에_2026_12_08로_받으면_true를_돌려준다()
    {
        // 준비: 어제 1칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 7));

        // 실행: 오늘 받는다.
        bool result = attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 성공해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 칸_수_1_날짜_2026_12_07인_출석에_2026_12_08로_받으면_ClaimedCount는_2가_된다()
    {
        // 준비: 어제 1칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 7));

        // 실행: 오늘 받는다.
        attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 받은 칸 수가 2여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
    }

    [Test]
    public void 칸_수_1_날짜_2026_12_07인_출석에_2026_12_08로_받으면_LastClaimDate는_2026_12_08이_된다()
    {
        // 준비: 어제 1칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 7));

        // 실행: 오늘 받는다.
        attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 마지막으로 받은 날짜가 2026-12-08이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(new DateTime(2026, 12, 8)));
    }

    [Test]
    public void 칸_수_1_날짜_2026_12_07인_출석에_2026_12_08로_물으면_true다()
    {
        // 준비: 어제 1칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 7));

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(new DateTime(2026, 12, 8));

        // 확인: 받을 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 칸_수_2_날짜_2026_12_03인_출석에_2026_12_08로_물으면_다음_일차는_3이다()
    {
        // 준비: 5일 전 2칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(2, new DateTime(2026, 12, 3));

        // 실행: 오늘 받을 일차를 묻는다.
        int result = attendance.GetNextDay(new DateTime(2026, 12, 8));

        // 확인: 3일차여야 한다.
        Assert.That(result, Is.EqualTo(3));
    }

    [Test]
    public void 칸_수_2_날짜_2026_12_03인_출석에_2026_12_08로_받으면_true를_돌려준다()
    {
        // 준비: 5일 전 2칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(2, new DateTime(2026, 12, 3));

        // 실행: 오늘 받는다.
        bool result = attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 성공해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 칸_수_2_날짜_2026_12_03인_출석에_2026_12_08로_받으면_ClaimedCount는_3이_된다()
    {
        // 준비: 5일 전 2칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(2, new DateTime(2026, 12, 3));

        // 실행: 오늘 받는다.
        attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 받은 칸 수가 3이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_08인_출석에_같은_날_2026_12_08로_물으면_주기_안_받은_칸은_7이다()
    {
        // 준비: 오늘 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 8));

        // 실행: 같은 날 이번 주기에서 받은 칸 수를 묻는다.
        int result = attendance.GetClaimedCountInCycle(new DateTime(2026, 12, 8));

        // 확인: 7이어야 한다.
        Assert.That(result, Is.EqualTo(7));
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_08인_출석에_같은_날_2026_12_08로_물으면_false다()
    {
        // 준비: 오늘 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 8));

        // 실행: 같은 날 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(new DateTime(2026, 12, 8));

        // 확인: 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_07인_출석에_2026_12_08로_물으면_주기_안_받은_칸은_0이다()
    {
        // 준비: 어제 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 7));

        // 실행: 오늘 이번 주기에서 받은 칸 수를 묻는다.
        int result = attendance.GetClaimedCountInCycle(new DateTime(2026, 12, 8));

        // 확인: 새 주기이므로 0이어야 한다.
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_07인_출석에_2026_12_08로_물으면_다음_일차는_1이다()
    {
        // 준비: 어제 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 7));

        // 실행: 오늘 받을 일차를 묻는다.
        int result = attendance.GetNextDay(new DateTime(2026, 12, 8));

        // 확인: 1일차여야 한다.
        Assert.That(result, Is.EqualTo(1));
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_07인_출석에_2026_12_08로_물으면_true다()
    {
        // 준비: 어제 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 7));

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(new DateTime(2026, 12, 8));

        // 확인: 받을 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_07인_출석에_2026_12_08로_받으면_true를_돌려준다()
    {
        // 준비: 어제 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 7));

        // 실행: 오늘 받는다.
        bool result = attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 성공해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_07인_출석에_2026_12_08로_받으면_ClaimedCount는_1이_된다()
    {
        // 준비: 어제 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 7));

        // 실행: 오늘 받는다.
        attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 7칸 주기가 끝났으므로 받은 칸 수가 1로 다시 시작해야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_07인_출석에_2026_12_08로_받으면_LastClaimDate는_2026_12_08이_된다()
    {
        // 준비: 어제 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 7));

        // 실행: 오늘 받는다.
        attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 마지막으로 받은 날짜가 2026-12-08이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(new DateTime(2026, 12, 8)));
    }

    // ---- 경계 ----

    [Test]
    public void 칸_수_0_날짜_없음이면_예외_없이_만들어지고_LastClaimDate는_null이다()
    {
        // 준비와 실행: 가장 작은 값(칸 수 0, 날짜 없음)으로 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 확인: 마지막으로 받은 날짜가 없어야 한다.
        Assert.That(attendance.LastClaimDate, Is.Null);
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_08이면_예외_없이_만들어지고_ClaimedCount는_7이다()
    {
        // 준비와 실행: 가장 큰 값(칸 수 7)으로 출석을 만든다.
        Attendance attendance = new Attendance(7, Today);

        // 확인: 받은 칸 수가 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void 칸_수_8_날짜_2026_12_08이면_ArgumentOutOfRangeException을_던지고_메시지에_8이_담긴다()
    {
        // 준비와 실행: 하나 많은 칸 수 8로 출석을 만든다.
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(8, Today));

        // 확인: 메시지에 8이 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("8"));
    }

    [Test]
    public void 칸_수_음수_1_날짜_없음이면_ArgumentOutOfRangeException을_던지고_메시지에_음수_1이_담긴다()
    {
        // 준비와 실행: 하나 모자란 칸 수 -1로 출석을 만든다.
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(-1, null));

        // 확인: 메시지에 -1이 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("-1"));
    }

    [Test]
    public void 칸_수_1_날짜_2026_12_08인_출석에_같은_날_2026_12_08로_물으면_false다()
    {
        // 준비: 오늘 한 칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, Today);

        // 실행: 같은 날 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 8));

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 칸_수_1_날짜_2026_12_08인_출석에_같은_날_늦은_시각_23시59분59초로_물으면_false다()
    {
        // 준비: 오늘 한 칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, Today);

        // 실행: 같은 날 늦은 시각으로 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 8, 23, 59, 59));

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 칸_수_0_날짜_없는_출석에_2026_12_08로_물으면_주기_안_받은_칸은_0이다()
    {
        // 준비: 받은 적 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 이번 주기에서 받은 칸 수를 묻는다.
        int count = attendance.GetClaimedCountInCycle(Today);

        // 확인: 0이어야 한다.
        Assert.That(count, Is.EqualTo(0));
    }

    [Test]
    public void 칸_수_0_날짜_없는_출석에_시각이_있는_2026_12_08_15시30분으로_받으면_LastClaimDate는_시각_없는_2026_12_08이다()
    {
        // 준비: 받은 적 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 시각이 있는 오늘로 받는다.
        attendance.TryClaim(new DateTime(2026, 12, 8, 15, 30, 0));

        // 확인: 마지막으로 받은 날짜는 시각 없는 2026-12-08 00:00:00이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(new DateTime(2026, 12, 8, 0, 0, 0)));
    }

    [Test]
    public void 칸_수_8_날짜_2026_12_08이면_ArgumentOutOfRangeException의_메시지에_0에서7이_담긴다()
    {
        // 준비와 실행: 하나 많은 칸 수 8로 출석을 만든다.
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(8, Today));

        // 확인: 메시지에 허용 범위 "0~7"이 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("0~7"));
    }

    [Test]
    public void 칸_수_음수_1_날짜_없음이면_ArgumentOutOfRangeException의_메시지에_0에서7이_담긴다()
    {
        // 준비와 실행: 하나 모자란 칸 수 -1로 출석을 만든다.
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(-1, null));

        // 확인: 메시지에 허용 범위 "0~7"이 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("0~7"));
    }

    [Test]
    public void 칸_수_1_날짜_2026_12_09인_출석에_2026_12_08로_물으면_false다()
    {
        // 준비: 내일 날짜로 1칸 받은 출석(시계 되돌림)을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 9));

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(new DateTime(2026, 12, 8));

        // 확인: 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 칸_수_1_날짜_2026_12_08인_출석에_전날_늦은_시각_2026_12_07_23시59분59초로_물으면_false다()
    {
        // 준비: 오늘 1칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 8));

        // 실행: 전날 늦은 시각으로 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(new DateTime(2026, 12, 7, 23, 59, 59));

        // 확인: 받을 수 없어야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 칸_수_1_날짜_2026_12_08인_출석에_다음_날_자정_2026_12_09_00시00분00초로_물으면_true다()
    {
        // 준비: 오늘 1칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 8));

        // 실행: 다음 날 자정으로 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(new DateTime(2026, 12, 9, 0, 0, 0));

        // 확인: 받을 수 있어야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_08인_출석에_다음_날_자정_2026_12_09_00시00분00초로_물으면_주기_안_받은_칸은_0이다()
    {
        // 준비: 오늘 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 8));

        // 실행: 다음 날 자정으로 이번 주기에서 받은 칸 수를 묻는다.
        int result = attendance.GetClaimedCountInCycle(new DateTime(2026, 12, 9, 0, 0, 0));

        // 확인: 새 주기이므로 0이어야 한다.
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_08인_출석에_같은_날_늦은_시각_2026_12_08_23시59분59초로_물으면_주기_안_받은_칸은_7이다()
    {
        // 준비: 오늘 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 8));

        // 실행: 같은 날 늦은 시각으로 이번 주기에서 받은 칸 수를 묻는다.
        int result = attendance.GetClaimedCountInCycle(new DateTime(2026, 12, 8, 23, 59, 59));

        // 확인: 7이어야 한다.
        Assert.That(result, Is.EqualTo(7));
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_03인_출석에_2026_12_08로_물으면_주기_안_받은_칸은_0이다()
    {
        // 준비: 5일 전 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 3));

        // 실행: 오늘 이번 주기에서 받은 칸 수를 묻는다.
        int result = attendance.GetClaimedCountInCycle(new DateTime(2026, 12, 8));

        // 확인: 새 주기이므로 0이어야 한다.
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_03인_출석에_2026_12_08로_물으면_다음_일차는_1이다()
    {
        // 준비: 5일 전 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 3));

        // 실행: 오늘 받을 일차를 묻는다.
        int result = attendance.GetNextDay(new DateTime(2026, 12, 8));

        // 확인: 1일차여야 한다.
        Assert.That(result, Is.EqualTo(1));
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_09인_출석에_2026_12_08로_물으면_주기_안_받은_칸은_7이다()
    {
        // 준비: 내일 날짜로 7칸을 받은 출석(시계 되돌림)을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 9));

        // 실행: 오늘 이번 주기에서 받은 칸 수를 묻는다.
        int result = attendance.GetClaimedCountInCycle(new DateTime(2026, 12, 8));

        // 확인: 7이어야 한다.
        Assert.That(result, Is.EqualTo(7));
    }

    [Test]
    public void 칸_수_6_날짜_2026_12_07인_출석에_2026_12_08로_물으면_주기_안_받은_칸은_6이다()
    {
        // 준비: 어제 6칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(6, new DateTime(2026, 12, 7));

        // 실행: 오늘 이번 주기에서 받은 칸 수를 묻는다.
        int result = attendance.GetClaimedCountInCycle(new DateTime(2026, 12, 8));

        // 확인: 6이어야 한다.
        Assert.That(result, Is.EqualTo(6));
    }

    [Test]
    public void 칸_수_6_날짜_2026_12_07인_출석에_2026_12_08로_물으면_다음_일차는_7이다()
    {
        // 준비: 어제 6칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(6, new DateTime(2026, 12, 7));

        // 실행: 오늘 받을 일차를 묻는다.
        int result = attendance.GetNextDay(new DateTime(2026, 12, 8));

        // 확인: 7일차여야 한다.
        Assert.That(result, Is.EqualTo(7));
    }

    [Test]
    public void 칸_수_6_날짜_2026_12_07인_출석에_2026_12_08로_받으면_ClaimedCount는_7이_된다()
    {
        // 준비: 어제 6칸 받은 출석을 만든다.
        Attendance attendance = new Attendance(6, new DateTime(2026, 12, 7));

        // 실행: 오늘 받는다.
        attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 받은 칸 수가 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    // ---- 예외 ----

    [Test]
    public void 칸_수_0_날짜_없는_출석에_2026_12_08로_한_번_받은_뒤_같은_날_다시_받으면_false를_돌려준다()
    {
        // 준비: 받은 적 없는 출석에 오늘 한 번 받는다.
        Attendance attendance = new Attendance(0, null);
        attendance.TryClaim(Today);

        // 실행: 같은 날 다시 받는다.
        bool claimed = attendance.TryClaim(Today);

        // 확인: 실패해야 한다.
        Assert.That(claimed, Is.False);
    }

    [Test]
    public void 칸_수_0_날짜_없는_출석에_2026_12_08로_한_번_받은_뒤_같은_날_다시_받으면_ClaimedCount는_1_그대로다()
    {
        // 준비: 받은 적 없는 출석에 오늘 한 번 받는다.
        Attendance attendance = new Attendance(0, null);
        attendance.TryClaim(Today);

        // 실행: 같은 날 다시 받는다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수는 1 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 칸_수_0_날짜_없는_출석에_2026_12_08로_한_번_받은_뒤_같은_날_다시_받으면_LastClaimDate는_2026_12_08_그대로다()
    {
        // 준비: 받은 적 없는 출석에 오늘 한 번 받는다.
        Attendance attendance = new Attendance(0, null);
        attendance.TryClaim(Today);

        // 실행: 같은 날 다시 받는다.
        attendance.TryClaim(Today);

        // 확인: 마지막으로 받은 날짜는 2026-12-08 그대로여야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(new DateTime(2026, 12, 8)));
    }

    [Test]
    public void 칸_수_1_날짜_없음이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 칸 수는 1인데 날짜가 없는 출석을 만든다.
        TestDelegate create = () => new Attendance(1, null);

        // 확인: 칸 수와 날짜가 어긋났으므로 예외로 막아야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 칸_수_0_날짜_2026_12_08이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 칸 수는 0인데 날짜가 있는 출석을 만든다.
        TestDelegate create = () => new Attendance(0, Today);

        // 확인: 칸 수와 날짜가 어긋났으므로 예외로 막아야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 칸_수_1_날짜_없음이면_ArgumentException의_메시지에_칸_수_1과_날짜_없음이_담긴다()
    {
        // 준비와 실행: 칸 수는 1인데 날짜가 없는 출석을 만든다.
        var exception = Assert.Throws<ArgumentException>(() => new Attendance(1, null));

        // 확인: 메시지에 칸 수 1과 날짜 "없음"이 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("1").And.Contain("없음"));
    }

    [Test]
    public void 칸_수_0_날짜_2026_12_08이면_ArgumentException의_메시지에_칸_수_0과_날짜_2026_12_08이_담긴다()
    {
        // 준비와 실행: 칸 수는 0인데 날짜가 있는 출석을 만든다.
        var exception = Assert.Throws<ArgumentException>(() => new Attendance(0, Today));

        // 확인: 메시지에 칸 수 0과 날짜 2026-12-08이 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("0").And.Contain("2026-12-08"));
    }

    [Test]
    public void 칸_수_1_날짜_2026_12_09인_출석에_2026_12_08로_받으면_false를_돌려준다()
    {
        // 준비: 내일 날짜로 1칸 받은 출석(시계 되돌림)을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 9));

        // 실행: 오늘 받는다.
        bool result = attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 실패해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 칸_수_1_날짜_2026_12_09인_출석에_2026_12_08로_받으면_ClaimedCount는_1_그대로다()
    {
        // 준비: 내일 날짜로 1칸 받은 출석(시계 되돌림)을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 9));

        // 실행: 오늘 받는다.
        attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 받은 칸 수는 1 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 칸_수_1_날짜_2026_12_09인_출석에_2026_12_08로_받으면_LastClaimDate는_2026_12_09_그대로다()
    {
        // 준비: 내일 날짜로 1칸 받은 출석(시계 되돌림)을 만든다.
        Attendance attendance = new Attendance(1, new DateTime(2026, 12, 9));

        // 실행: 오늘 받는다.
        attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 마지막으로 받은 날짜는 2026-12-09 그대로여야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(new DateTime(2026, 12, 9)));
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_09인_출석에_2026_12_08로_받으면_false를_돌려준다()
    {
        // 준비: 내일 날짜로 7칸을 받은 출석(시계 되돌림)을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 9));

        // 실행: 오늘 받는다.
        bool result = attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 실패해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_09인_출석에_2026_12_08로_받으면_ClaimedCount는_7_그대로다()
    {
        // 준비: 내일 날짜로 7칸을 받은 출석(시계 되돌림)을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 9));

        // 실행: 오늘 받는다.
        attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 받은 칸 수는 7 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_08인_출석에_같은_날_2026_12_08로_받으면_false를_돌려준다()
    {
        // 준비: 오늘 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 8));

        // 실행: 같은 날 다시 받는다.
        bool result = attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 실패해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 칸_수_7_날짜_2026_12_08인_출석에_같은_날_2026_12_08로_받으면_ClaimedCount는_7_그대로다()
    {
        // 준비: 오늘 7칸을 다 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, new DateTime(2026, 12, 8));

        // 실행: 같은 날 다시 받는다.
        attendance.TryClaim(new DateTime(2026, 12, 8));

        // 확인: 받은 칸 수는 7 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    // ---- 이슈 6: 다음 자정까지 남은 시간 ----

    [Test]
    public void now가_2026_12_08_23시59분30초이면_30초를_돌려준다()
    {
        // 준비와 실행: 자정 30초 전으로 남은 시간을 묻는다.
        TimeSpan result = Attendance.GetTimeUntilNextMidnight(new DateTime(2026, 12, 8, 23, 59, 30));

        // 확인: 30초여야 한다.
        Assert.That(result, Is.EqualTo(TimeSpan.FromSeconds(30)));
    }

    [Test]
    public void now가_2026_12_08_12시00분00초이면_12시간을_돌려준다()
    {
        // 준비와 실행: 정오로 남은 시간을 묻는다.
        TimeSpan result = Attendance.GetTimeUntilNextMidnight(new DateTime(2026, 12, 8, 12, 0, 0));

        // 확인: 12시간이어야 한다.
        Assert.That(result, Is.EqualTo(TimeSpan.FromHours(12)));
    }

    [Test]
    public void now가_2026_12_08_00시00분01초이면_23시간_59분_59초를_돌려준다()
    {
        // 준비와 실행: 자정 1초 뒤로 남은 시간을 묻는다.
        TimeSpan result = Attendance.GetTimeUntilNextMidnight(new DateTime(2026, 12, 8, 0, 0, 1));

        // 확인: 23시간 59분 59초여야 한다.
        Assert.That(result, Is.EqualTo(new TimeSpan(23, 59, 59)));
    }

    [Test]
    public void now가_정확히_자정_2026_12_09_00시00분00초이면_24시간을_돌려준다()
    {
        // 준비와 실행: 정확히 자정으로 남은 시간을 묻는다.
        TimeSpan result = Attendance.GetTimeUntilNextMidnight(new DateTime(2026, 12, 9, 0, 0, 0));

        // 확인: 0이 아니라 24시간이어야 한다.
        Assert.That(result, Is.EqualTo(TimeSpan.FromHours(24)));
    }

    [Test]
    public void now가_2026_12_08_23시59분59초이면_1초를_돌려준다()
    {
        // 준비와 실행: 자정 1초 전으로 남은 시간을 묻는다.
        TimeSpan result = Attendance.GetTimeUntilNextMidnight(new DateTime(2026, 12, 8, 23, 59, 59));

        // 확인: 1초여야 한다.
        Assert.That(result, Is.EqualTo(TimeSpan.FromSeconds(1)));
    }

    [Test]
    public void now가_해가_바뀌기_직전_2026_12_31_23시00분00초이면_1시간을_돌려준다()
    {
        // 준비와 실행: 해가 바뀌기 1시간 전으로 남은 시간을 묻는다.
        TimeSpan result = Attendance.GetTimeUntilNextMidnight(new DateTime(2026, 12, 31, 23, 0, 0));

        // 확인: 1시간이어야 한다.
        Assert.That(result, Is.EqualTo(TimeSpan.FromHours(1)));
    }

    [Test]
    public void now가_9999_12_31_23시00분00초라_다음_자정이_DateTime_범위_밖이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행: DateTime의 마지막 날로 남은 시간을 묻는다.
        TestDelegate act = () => Attendance.GetTimeUntilNextMidnight(new DateTime(9999, 12, 31, 23, 0, 0));

        // 확인: 다음 자정을 담을 수 없으므로 ArgumentOutOfRangeException을 던져야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}
