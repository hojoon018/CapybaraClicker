using System;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 매니저의 역할은 재화 데이터들을 관리(BREAD)

    private readonly double[] _balances = new double[(int)CurrencyType.Count];

    public double Get(CurrencyType type) => _balances[(int)type];

    // 골드나 젬이 바뀌었을 때 알린다. 구독자가 누구인지는 모른다
    public event Action<CurrencyType> OnCurrencyChanged;

    // 규칙 1. 매니저는 UI를 모른다

    public void Add(CurrencyType type, double amount)
    {
        // 음수는 받지 않는다
        if (amount <= 0)
        {
            return;
        }

        // 골드를 늘린다
        _balances[(int)type] += amount;

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke(type);
    }

    public bool TrySpend(CurrencyType type, double amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않고 실패로 돌려준다.
        if (_balances[(int)type] < amount)
        {
            return false;
        }

        // 해당 종류의 잔액을 뺀다.
        _balances[(int)type] -= amount;

        // 바뀐 종류를 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(type);

        return true;
    }
}
