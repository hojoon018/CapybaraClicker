using System;
using NUnit.Framework;
using UnityEngine;

// 룰렛 저장소가 계정마다 PlayerPrefs에 저장하고, 깨진 값은 기본값으로 불러오는지 확인하는 테스트.
public class PlayerPrefsRouletteRepositoryTests
{
    // 테스트 전용 계정 A
    private const string EmailA = "roulette-test-a@test.local";

    // 테스트 전용 계정 B
    private const string EmailB = "roulette-test-b@test.local";

    private const string RemainingCountSuffix = "_Roulette_RemainingCount";
    private const string LastSpinDateSuffix = "_Roulette_LastSpinDate";

    private static readonly DateTime Dec09 = new DateTime(2026, 12, 9);

    [SetUp]
    public void SetUp()
    {
        // 테스트 전에 두 계정의 룰렛 키를 지운다.
        DeleteTestKeys();
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트 뒤에 두 계정의 룰렛 키를 지운다.
        DeleteTestKeys();
    }

    private static void DeleteTestKeys()
    {
        // 두 계정의 두 키를 모두 지운다.
        foreach (string email in new[] { EmailA, EmailB })
        {
            PlayerPrefs.DeleteKey(email + RemainingCountSuffix);
            PlayerPrefs.DeleteKey(email + LastSpinDateSuffix);
        }
    }

    [Test]
    public void 저장된_값이_없으면_남은_횟수_3_날짜_없음이다()
    {
        // 실행: 아무것도 저장하지 않고 불러온다.
        Roulette loaded = new PlayerPrefsRouletteRepository(EmailA).Load();

        // 확인: 기본값이어야 한다.
        Assert.That(loaded.RemainingCount, Is.EqualTo(3));
        Assert.That(loaded.LastSpinDate, Is.Null);
    }

    [Test]
    public void 저장된_남은_횟수가_5이면_기본값이다()
    {
        // 준비: 범위 밖 남은 횟수와 올바른 날짜를 직접 적는다.
        PlayerPrefs.SetInt(EmailA + RemainingCountSuffix, 5);
        PlayerPrefs.SetString(EmailA + LastSpinDateSuffix, "2026-12-09");

        // 실행: 불러온다.
        Roulette loaded = new PlayerPrefsRouletteRepository(EmailA).Load();

        // 확인: 기본값이어야 한다.
        Assert.That(loaded.RemainingCount, Is.EqualTo(3));
        Assert.That(loaded.LastSpinDate, Is.Null);
    }

    [Test]
    public void 저장된_날짜_글자가_abc이면_기본값이다()
    {
        // 준비: 올바른 남은 횟수와 읽을 수 없는 날짜를 직접 적는다.
        PlayerPrefs.SetInt(EmailA + RemainingCountSuffix, 1);
        PlayerPrefs.SetString(EmailA + LastSpinDateSuffix, "abc");

        // 실행: 불러온다.
        Roulette loaded = new PlayerPrefsRouletteRepository(EmailA).Load();

        // 확인: 기본값이어야 한다.
        Assert.That(loaded.RemainingCount, Is.EqualTo(3));
        Assert.That(loaded.LastSpinDate, Is.Null);
    }

    [Test]
    public void 남은_횟수_1_날짜_2026_12_09를_저장하고_같은_계정으로_불러오면_그대로다()
    {
        // 준비: 계정 A로 저장한다.
        new PlayerPrefsRouletteRepository(EmailA).Save(new Roulette(1, Dec09));

        // 실행: 계정 A로 불러온다.
        Roulette loaded = new PlayerPrefsRouletteRepository(EmailA).Load();

        // 확인: 저장한 값이어야 한다.
        Assert.That(loaded.RemainingCount, Is.EqualTo(1));
        Assert.That(loaded.LastSpinDate, Is.EqualTo(Dec09));
    }

    [Test]
    public void 계정_A로_0을_저장해도_계정_B는_3이다()
    {
        // 준비: 계정 A로 다 쓴 룰렛을 저장한다.
        new PlayerPrefsRouletteRepository(EmailA).Save(new Roulette(0, Dec09));

        // 실행: 계정 B로 불러온다.
        Roulette loaded = new PlayerPrefsRouletteRepository(EmailB).Load();

        // 확인: 계정 B는 3이어야 한다.
        Assert.That(loaded.RemainingCount, Is.EqualTo(3));
    }
}
