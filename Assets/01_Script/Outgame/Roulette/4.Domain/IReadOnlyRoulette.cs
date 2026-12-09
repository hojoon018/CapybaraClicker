using System;

// 룰렛을 읽기만 하는 약속. 상태는 RouletteManager.TrySpin으로만 바뀐다.
public interface IReadOnlyRoulette
{
    int RemainingCount { get; }

    DateTime? LastSpinDate { get; }

    int GetRemainingCount(DateTime today);

    bool CanSpin(DateTime today);
}
