// 룰렛을 한 번 돌린다. 횟수를 먼저 쓰고, 성공했을 때만 결과 칸의 재화를 지급한다.
public class SpinRouletteUseCase
{
    public bool CanExecute()
    {
        // 룰렛 매니저가 없으면 돌릴 수 없다.
        RouletteManager manager = RouletteManager.Instance;
        if (manager == null)
        {
            return false;
        }

        // 오늘 돌릴 수 있는지 룰렛에 묻는다.
        return manager.Get().CanSpin(manager.Today);
    }

    public bool Execute(out int slotIndex)
    {
        // 결과 칸을 비운 채로 시작한다.
        slotIndex = -1;

        // 실행 직전에 돌릴 수 있는지 다시 확인한다.
        if (!CanExecute())
        {
            return false;
        }

        // 결과를 정하고 횟수를 먼저 쓴다. 실패하면 재화를 주지 않는다.
        if (!RouletteManager.Instance.TrySpin(out slotIndex, out RouletteReward reward))
        {
            return false;
        }

        // 횟수를 쓰는 데 성공했을 때만 결과 칸의 재화를 지급한다.
        CurrencyManager.Instance.Add(reward.ToCurrency());
        return true;
    }
}
