using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 재화 종류별 잔액을 들고 있고, 바뀌면 저장소에 저장하고 구독자에게 알리는 매니저
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 매니저의 역할은 재화 데이터들을 관리(BREAD)

    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];

    // 잔액을 어디에 저장할지는 저장소가 정한다. 매니저는 약속(ICurrencyRepository)만 안다
    private ICurrencyRepository _repository;

    public Currency Get(CurrencyType type) => _balances[(int)type];

    // 재화가 바뀌었을 때 바뀐 종류를 알린다. 구독자가 누구인지는 모른다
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

        // 로그인한 이메일이 없으면 경고를 남기고 로그인 씬을 연다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene("LoginScene");

            // 씬이 바뀌기 전까지 다른 곳에서 읽어도 괜찮게 잔액을 0으로 채운다
            for (int i = 0; i < (int)CurrencyType.Count; i++)
            {
                _balances[i] = new Currency((CurrencyType)i, 0);
            }

            return;
        }

        // 로그인한 계정의 PlayerPrefs 저장소를 쓴다
        _repository = new PlayerPrefsCurrencyRepository(email);

        // 모든 재화의 잔액을 저장소에서 불러온다
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    public void Add(Currency amount)
    {
        // 0이면 바뀌는 것이 없으니 무시한다. 음수는 Currency가 만들 때 막는다
        if (amount.IsZero)
        {
            return;
        }

        // 같은 종류의 잔액에 더한다
        int index = (int)amount.Type;
        _balances[index] += amount;

        // 바뀐 잔액을 저장한다
        _repository.Save(_balances[index]);

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke(amount.Type);
    }

    public bool TrySpend(Currency cost)
    {
        // 0은 쓸 것이 없으니 실패로 돌려준다
        if (cost.IsZero)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않고 실패로 돌려준다
        int index = (int)cost.Type;
        if (_balances[index] < cost)
        {
            return false;
        }

        // 해당 종류의 잔액에서 뺀다
        _balances[index] -= cost;

        // 바뀐 잔액을 저장한다
        _repository.Save(_balances[index]);

        // 바뀐 종류를 구독자에게 알린다
        OnCurrencyChanged?.Invoke(cost.Type);

        return true;
    }
}
