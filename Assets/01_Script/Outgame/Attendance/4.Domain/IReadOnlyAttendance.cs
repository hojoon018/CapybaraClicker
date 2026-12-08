using System;

// 출석을 읽기만 하는 약속. 상태는 AttendanceManager.TryClaim으로만 바뀐다.
public interface IReadOnlyAttendance
{
    int ClaimedCount { get; }

    DateTime? LastClaimDate { get; }

    bool CanClaim(DateTime today);

    int GetClaimedCountInCycle(DateTime today);

    int GetNextDay(DateTime today);
}
