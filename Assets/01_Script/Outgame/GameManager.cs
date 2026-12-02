using UnityEngine;

// 클릭 파워와 자동 파워 같은 게임 전역 값을 들고 있는 매니저
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    [SerializeField] private double _gold;
    [SerializeField] private double _gem;

    public double Gold => _gold;
    public double Gem => _gem;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    public void AddGold(double amount)
    {
        // 음수는 받지 않는다
        if (amount < 0)
        {
            return;
        }

        // 골드를 늘린다
        _gold += amount;
        Debug.Log($"골드: {_gold}");
    }

    public void AddGem(double amount)
    {
        // 음수는 받지 않는다
        if (amount < 0)
        {
            return;
        }

        // 젬을 늘린다
        _gem += amount;
    }

    public void TrySpendGold(double amount)
    {
        // 음수이거나 골드가 모자라면 쓰지 않는다
        if (amount < 0 || _gold < amount)
        {
            return;
        }

        // 골드를 줄인다
        _gold -= amount;
    }

    public void TrySpendGem(double amount)
    {
        // 음수이거나 젬이 모자라면 쓰지 않는다
        if (amount < 0 || _gem < amount)
        {
            return;
        }

        // 젬을 줄인다
        _gem -= amount;
    }
}
