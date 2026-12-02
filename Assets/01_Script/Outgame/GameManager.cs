using System;
using UnityEngine;

// 클릭 파워와 자동 파워, 골드와 젬 같은 게임 전역 값을 들고 있는 매니저
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    private double _gold;
    private double _gem;

    public double Gold => _gold;
    public double Gem => _gem;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    // 골드나 젬이 바뀌었을 때 알린다. 구독자가 누구인지는 모른다
    public event Action OnCurrencyChanged;

    // 규칙 1. 매니저는 UI를 모른다

    public void AddGold(double amount)
    {
        // 음수는 받지 않는다
        if (amount <= 0)
        {
            return;
        }

        // 골드를 늘린다
        _gold += amount;

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
    }

    public void AddGem(double amount)
    {
        // 음수는 받지 않는다
        if (amount <= 0)
        {
            return;
        }

        // 젬을 늘린다
        _gem += amount;

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
    }

    public void TrySpendGold(double amount)
    {
        // 음수이거나 골드가 모자라면 쓰지 않는다
        if (amount <= 0 || _gold < amount)
        {
            return;
        }

        // 골드를 줄인다
        _gold -= amount;

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
    }

    public void TrySpendGem(double amount)
    {
        // 음수이거나 젬이 모자라면 쓰지 않는다
        if (amount <= 0 || _gem < amount)
        {
            return;
        }

        // 젬을 줄인다
        _gem -= amount;

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
    }
}
