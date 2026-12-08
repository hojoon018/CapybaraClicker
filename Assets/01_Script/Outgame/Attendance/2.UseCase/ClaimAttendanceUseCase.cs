// 오늘 출석 보상을 받는다. 출석 기록을 먼저 하고, 성공했을 때만 재화를 지급한다.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 출석 매니저가 없으면 받을 수 없다.
        AttendanceManager manager = AttendanceManager.Instance;
        if (manager == null)
        {
            return false;
        }

        // 오늘 받을 수 있는지 출석에 묻는다.
        return manager.Get().CanClaim(manager.Today);
    }

    public bool Execute()
    {
        // 실행 직전에 받을 수 있는지 다시 확인한다.
        if (!CanExecute())
        {
            return false;
        }

        // 출석을 먼저 기록한다. 실패하면 재화를 주지 않는다.
        if (!AttendanceManager.Instance.TryClaim(out AttendanceReward reward))
        {
            return false;
        }

        // 기록에 성공했을 때만 그 칸의 재화를 지급한다.
        CurrencyManager.Instance.Add(reward.ToCurrency());
        return true;
    }
}
