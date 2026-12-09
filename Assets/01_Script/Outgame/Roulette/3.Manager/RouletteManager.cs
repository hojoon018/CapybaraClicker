using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 보상 테이블, 룰렛 엔티티, 시계, 저장소를 들고 돌리기를 받아 저장하고 알리는 매니저. 자정은 DayChangeNotifier로 안다.
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    // 로그인한 이메일이 없을 때 여는 씬 이름이다.
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private RouletteRewardTableSO _rewardTable;

    private Roulette _roulette;
    private IClock _clock;

    // 룰렛을 어디에 저장할지는 저장소가 정한다. 매니저는 약속(IRouletteRepository)만 안다
    private IRouletteRepository _repository;

    public event Action OnRouletteChanged;

    // 시계의 지금 시각에서 시각을 버린 오늘 날짜다.
    public DateTime Today => _clock.Now.Date;

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다.
        base.Awake();

        // 중복으로 파괴될 인스턴스면 아무것도 하지 않는다.
        if (Instance != this)
        {
            return;
        }

        // 테이블이 연결되지 않았으면 쓸 수 없다.
        if (_rewardTable == null)
        {
            throw new InvalidOperationException($"{nameof(RouletteManager)}에 {nameof(RouletteRewardTableSO)}가 연결되지 않았습니다.");
        }

        // 테이블이 6칸·확률 규칙을 지키는지 검사한다. 틀리면 무엇이 틀렸는지 예외로 알린다.
        _rewardTable.Validate();

        // 기기 시계를 쓴다.
        _clock = new SystemClock();

        // 로그인한 이메일이 없으면 경고를 남기고 로그인 씬을 연다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning($"로그인한 이메일이 없어 {LoginSceneName}을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);

            // 씬이 바뀌기 전까지 다른 곳에서 읽어도 괜찮게 돌린 적 없는 룰렛을 든다.
            _roulette = new Roulette(Roulette.DailySpinCount, null);
            return;
        }

        // 로그인한 계정의 PlayerPrefs 저장소에서 룰렛을 불러온다.
        _repository = new PlayerPrefsRouletteRepository(email);
        _roulette = _repository.Load();
    }

    private void Start()
    {
        // 로그인한 계정이 없어 로그인 씬으로 가는 중이면 구독하지 않는다.
        if (_repository == null)
        {
            return;
        }

        // 날짜 바뀜 알림이 없으면 경고만 남기고 자정 알림 없이 동작한다.
        if (DayChangeNotifier.Instance == null)
        {
            Debug.LogWarning($"{nameof(DayChangeNotifier)}가 씬에 없어 {nameof(RouletteManager)}가 자정을 알 수 없습니다.");
            return;
        }

        // 날짜가 바뀌었을 수 있으면 룰렛이 바뀐 것으로 알리도록 구독한다.
        DayChangeNotifier.Instance.OnDayChanged += NotifyChanged;
    }

    protected override void OnDestroy()
    {
        // 싱글톤 해제를 먼저 마친다.
        base.OnDestroy();

        // 날짜 바뀜 알림이 남아 있으면 구독을 해제한다.
        if (DayChangeNotifier.Instance != null)
        {
            DayChangeNotifier.Instance.OnDayChanged -= NotifyChanged;
        }
    }

    private void NotifyChanged()
    {
        // 팝업은 열지 않고, 구독한 UI가 오늘 날짜로 스스로 다시 그린다.
        OnRouletteChanged?.Invoke();
    }

    public RouletteReward GetReward(int slotIndex)
    {
        // 테이블에서 그 칸의 보상을 찾는다. 칸 번호가 범위 밖이면 테이블이 막는다.
        return _rewardTable.GetReward(slotIndex);
    }

    public IReadOnlyRoulette Get()
    {
        // 밖에는 읽기 전용 약속으로만 넘긴다.
        return _roulette;
    }

    public bool TrySpin(out int slotIndex, out RouletteReward reward)
    {
        // 결과를 비운 채로 시작한다.
        slotIndex = -1;
        reward = null;

        // 로그인한 계정이 없으면 저장할 곳이 없어 돌릴 수 없다.
        if (_repository == null)
        {
            return false;
        }

        // 오늘 날짜를 한 번만 읽어 판정과 기록에 같이 쓴다.
        DateTime today = Today;

        // 오늘 돌릴 수 없으면 실패를 알린다.
        if (!_roulette.CanSpin(today))
        {
            return false;
        }

        // 확률대로 결과 칸을 정한다. 굴림값은 0 이상 100 미만이다.
        int pickedIndex = _rewardTable.PickIndex(UnityEngine.Random.Range(0, RouletteRewardTableSO.TotalWeight));

        // 횟수를 먼저 쓴다. 실패하면 결과 없이 실패를 알린다.
        if (!_roulette.TrySpin(today))
        {
            return false;
        }

        // 횟수를 쓴 룰렛을 저장한다.
        _repository.Save(_roulette);

        // 결과를 넘기고 바뀐 것을 알린다.
        slotIndex = pickedIndex;
        reward = _rewardTable.GetReward(pickedIndex);
        OnRouletteChanged?.Invoke();
        return true;
    }
}
