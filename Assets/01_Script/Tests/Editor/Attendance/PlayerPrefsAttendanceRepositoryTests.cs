using System;
using NUnit.Framework;
using UnityEngine;

// 출석 저장소가 계정마다 PlayerPrefs에 정해 둔 규칙대로 저장하고 불러오는지 확인하는 테스트.
public class PlayerPrefsAttendanceRepositoryTests
{
    // 테스트 전용 계정 A
    private const string EmailA = "attendance-test-a@test.local";

    // 테스트 전용 계정 B
    private const string EmailB = "attendance-test-b@test.local";

    private const string ClaimedCountSuffix = "_Attendance_ClaimedCount";
    private const string LastClaimDateSuffix = "_Attendance_LastClaimDate";

    // 시나리오의 "2026-12-08"
    private static readonly DateTime Today = new DateTime(2026, 12, 8);

    // 시나리오의 "2026-12-07"
    private static readonly DateTime Yesterday = new DateTime(2026, 12, 7);

    [SetUp]
    public void SetUp()
    {
        // 테스트 전에 두 계정의 출석 키를 지운다.
        DeleteTestKeys();
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트 뒤에 두 계정의 출석 키를 지운다.
        DeleteTestKeys();
    }

    // ---- 정상 ----

    [Test]
    public void 계정_A로_칸_수_3_날짜_2026_12_08인_출석을_Save한_뒤_계정_A로_불러오면_ClaimedCount는_3이다()
    {
        // 준비: 계정 A로 칸 수 3, 날짜 2026-12-08인 출석을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(3, Today));

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 받은 칸 수가 3이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(3));
    }

    [Test]
    public void 계정_A로_칸_수_3_날짜_2026_12_08인_출석을_Save한_뒤_계정_A로_불러오면_LastClaimDate는_2026_12_08이다()
    {
        // 준비: 계정 A로 칸 수 3, 날짜 2026-12-08인 출석을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(3, Today));

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 마지막으로 받은 날짜가 2026-12-08이어야 한다.
        Assert.That(loaded.LastClaimDate, Is.EqualTo(new DateTime(2026, 12, 8)));
    }

    [Test]
    public void 계정_A로_칸_수_3_날짜_2026_12_08인_출석을_저장하면_ClaimedCount_키의_정수가_3이다()
    {
        // 준비: 계정 A의 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 칸 수 3, 날짜 2026-12-08인 출석을 저장한다.
        repository.Save(new Attendance(3, Today));

        // 확인: attendance-test-a@test.local_Attendance_ClaimedCount 키의 정수가 3이어야 한다.
        Assert.That(PlayerPrefs.GetInt("attendance-test-a@test.local_Attendance_ClaimedCount", -100), Is.EqualTo(3));
    }

    [Test]
    public void 계정_A로_칸_수_3_날짜_2026_12_08인_출석을_저장하면_LastClaimDate_키의_글자가_2026_12_08이다()
    {
        // 준비: 계정 A의 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 칸 수 3, 날짜 2026-12-08인 출석을 저장한다.
        repository.Save(new Attendance(3, Today));

        // 확인: attendance-test-a@test.local_Attendance_LastClaimDate 키의 글자가 "2026-12-08"이어야 한다.
        Assert.That(PlayerPrefs.GetString("attendance-test-a@test.local_Attendance_LastClaimDate", "없음"), Is.EqualTo("2026-12-08"));
    }

    [Test]
    public void 계정_A로_칸_수_2_날짜_2026_12_08인_출석을_저장한_뒤_계정_B로_불러오면_ClaimedCount는_0이다()
    {
        // 준비: 계정 A로 칸 수 2, 날짜 2026-12-08인 출석을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(2, Today));

        // 실행: 계정 B로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailB).Load();

        // 확인: 계정 B는 받은 칸이 없어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 계정_A로_칸_수_3_날짜_2026_12_07을_저장한_뒤_칸_수_4_날짜_2026_12_08을_다시_저장하고_불러오면_ClaimedCount는_4다()
    {
        // 준비: 계정 A로 칸 수 3, 날짜 2026-12-07을 저장한 뒤 칸 수 4, 날짜 2026-12-08을 다시 저장한다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance(3, Yesterday));
        repository.Save(new Attendance(4, Today));

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 나중에 저장한 칸 수 4여야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(4));
    }

    // ---- 경계 ----

    [Test]
    public void 아무것도_저장하지_않은_계정_A로_불러오면_ClaimedCount는_0이다()
    {
        // 준비와 실행: 저장값이 없는 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 받은 칸 수가 0이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 아무것도_저장하지_않은_계정_A로_불러오면_LastClaimDate는_null이다()
    {
        // 준비와 실행: 저장값이 없는 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 마지막으로 받은 날짜가 없어야 한다.
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 계정_A로_칸_수_7_날짜_2026_12_08을_저장한_뒤_불러오면_ClaimedCount는_7이다()
    {
        // 준비: 계정 A로 칸 수 7(가장 큰 값), 날짜 2026-12-08을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(7, Today));

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 받은 칸 수가 7이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void 계정_A로_칸_수_0_날짜_없는_출석을_저장한_뒤_불러오면_LastClaimDate는_null이다()
    {
        // 준비: 계정 A로 칸 수 0, 날짜 없는 출석을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(0, null));

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 마지막으로 받은 날짜가 없어야 한다.
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 계정_A의_저장값이_칸_수_8_날짜_2026_12_08이면_ClaimedCount는_0이다()
    {
        // 준비: 계정 A에 칸 수 8(하나 많음), 날짜 "2026-12-08"을 직접 넣는다.
        PlayerPrefs.SetInt(EmailA + ClaimedCountSuffix, 8);
        PlayerPrefs.SetString(EmailA + LastClaimDateSuffix, "2026-12-08");

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 기본값 0칸이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 계정_A의_저장값이_칸_수_8_날짜_2026_12_08이면_LastClaimDate는_null이다()
    {
        // 준비: 계정 A에 칸 수 8, 날짜 "2026-12-08"을 직접 넣는다.
        PlayerPrefs.SetInt(EmailA + ClaimedCountSuffix, 8);
        PlayerPrefs.SetString(EmailA + LastClaimDateSuffix, "2026-12-08");

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 기본값으로 날짜가 없어야 한다.
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 계정_A의_저장값이_칸_수_음수_1_날짜_없음이면_ClaimedCount는_0이다()
    {
        // 준비: 계정 A에 칸 수 -1(하나 모자람)만 직접 넣고 날짜는 넣지 않는다.
        PlayerPrefs.SetInt(EmailA + ClaimedCountSuffix, -1);

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 기본값 0칸이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 계정_A의_저장값이_칸_수_3_날짜_2026_13_45이면_ClaimedCount는_0이다()
    {
        // 준비: 계정 A에 칸 수 3, 형식은 맞지만 없는 날짜 "2026-13-45"를 직접 넣는다.
        PlayerPrefs.SetInt(EmailA + ClaimedCountSuffix, 3);
        PlayerPrefs.SetString(EmailA + LastClaimDateSuffix, "2026-13-45");

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 기본값 0칸이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
    }

    // ---- 예외 ----

    [Test]
    public void 계정_A의_저장값이_칸_수_3_날짜_abc면_ClaimedCount는_0이다()
    {
        // 준비: 계정 A에 칸 수 3, 날짜 "abc"를 직접 넣는다.
        PlayerPrefs.SetInt(EmailA + ClaimedCountSuffix, 3);
        PlayerPrefs.SetString(EmailA + LastClaimDateSuffix, "abc");

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 기본값 0칸이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 계정_A의_저장값이_칸_수_3_날짜_abc면_LastClaimDate는_null이다()
    {
        // 준비: 계정 A에 칸 수 3, 날짜 "abc"를 직접 넣는다.
        PlayerPrefs.SetInt(EmailA + ClaimedCountSuffix, 3);
        PlayerPrefs.SetString(EmailA + LastClaimDateSuffix, "abc");

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 기본값으로 날짜가 없어야 한다.
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 계정_A의_저장값이_칸_수_3_날짜_2026슬래시12슬래시08이면_ClaimedCount는_0이다()
    {
        // 준비: 계정 A에 칸 수 3, 다른 형식의 날짜 "2026/12/08"을 직접 넣는다.
        PlayerPrefs.SetInt(EmailA + ClaimedCountSuffix, 3);
        PlayerPrefs.SetString(EmailA + LastClaimDateSuffix, "2026/12/08");

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 기본값 0칸이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 계정_A의_저장값이_칸_수_3이고_날짜_키가_없으면_ClaimedCount는_0이다()
    {
        // 준비: 계정 A에 칸 수 3만 직접 넣고 날짜 키는 넣지 않는다.
        PlayerPrefs.SetInt(EmailA + ClaimedCountSuffix, 3);

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 칸 수와 날짜가 어긋났으므로 기본값 0칸이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 계정_A의_저장값이_칸_수_0_날짜_2026_12_08이면_LastClaimDate는_null이다()
    {
        // 준비: 계정 A에 칸 수 0, 날짜 "2026-12-08"을 직접 넣는다.
        PlayerPrefs.SetInt(EmailA + ClaimedCountSuffix, 0);
        PlayerPrefs.SetString(EmailA + LastClaimDateSuffix, "2026-12-08");

        // 실행: 계정 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 칸 수와 날짜가 어긋났으므로 기본값으로 날짜가 없어야 한다.
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 이메일이_빈_문자열이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 빈 이메일로 저장소를 만든다.
        TestDelegate create = () => new PlayerPrefsAttendanceRepository(string.Empty);

        // 확인: ArgumentException으로 막아야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 이메일이_null이면_ArgumentException을_던진다()
    {
        // 준비와 실행: null 이메일로 저장소를 만든다.
        TestDelegate create = () => new PlayerPrefsAttendanceRepository(null);

        // 확인: ArgumentException으로 막아야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 이메일이_빈_문자열이면_ArgumentException의_메시지에_이메일이_비어_있다는_말이_담긴다()
    {
        // 준비와 실행: 빈 이메일로 저장소를 만든다.
        var exception = Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(string.Empty));

        // 확인: 메시지에 이메일이 비어 있다는 말이 담겨야 한다.
        Assert.That(exception.Message, Does.Contain("출석을 저장할 계정의 이메일이 비어 있습니다."));
    }

    private static void DeleteTestKeys()
    {
        // 두 테스트 계정의 칸 수와 날짜 키를 모두 지운다.
        PlayerPrefs.DeleteKey(EmailA + ClaimedCountSuffix);
        PlayerPrefs.DeleteKey(EmailA + LastClaimDateSuffix);
        PlayerPrefs.DeleteKey(EmailB + ClaimedCountSuffix);
        PlayerPrefs.DeleteKey(EmailB + LastClaimDateSuffix);
    }
}
