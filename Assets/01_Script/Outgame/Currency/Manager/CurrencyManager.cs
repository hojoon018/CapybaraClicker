using System;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 매니저의 역할은 재화 데이터들을 관리(BREAD)

    private readonly double[] _balances = new double[(int)CurrencyType.Count];

    // 잔액을 어디에 저장할지는 저장소가 정한다. 매니저는 약속(ICurrencyRepository)만 안다
    private ICurrencyRepository _repository;

    public double Get(CurrencyType type) => _balances[(int)type];

    // 골드나 젬이 바뀌었을 때 알린다. 구독자가 누구인지는 모른다
    public event Action<CurrencyType> OnCurrencyChanged;

    // 규칙 1. 매니저는 UI를 모른다

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 파괴될 인스턴스면 불러오지 않는다
        if (Instance != this)
        {
            return;
        }

        // PlayerPrefs 저장소를 쓴다
        _repository = new PlayerPrefsCurrencyRepository();

        // 모든 재화의 잔액을 저장소에서 불러온다
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    public void Add(CurrencyType type, double amount)
    {
        // 음수는 받지 않는다
        if (amount <= 0)
        {
            return;
        }

        // 골드를 늘린다
        _balances[(int)type] += amount;

        // 바뀐 잔액을 저장한다
        _repository.Save(type, _balances[(int)type]);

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

        // 바뀐 잔액을 저장한다
        _repository.Save(type, _balances[(int)type]);

        // 바뀐 종류를 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(type);

        return true;
    }
}
