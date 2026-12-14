using System;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

// 보상 테이블, 출석 엔티티, 시계, 저장소를 들고 수령을 받아 저장하고 알리는 매니저. 자정은 DayChangeNotifier로 안다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 로그인한 이메일이 없을 때 여는 씬 이름이다.
    private const string LoginSceneName = "LoginScene";

    // 출석 보상 테이블을 받아 오는 서버 주소다.
    private const string RewardTableUrl = "http://localhost:8000/tables/attendance_reward";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 지금 쓰는 보상 테이블. SO로 시작하고 서버에서 받으면 바뀐다.
    private AttendanceRewardTable _table;

    private Attendance _attendance;
    private IClock _clock;

    // 출석을 어디에 저장할지는 저장소가 정한다. 매니저는 약속(IAttendanceRepository)만 안다
    private IAttendanceRepository _repository;

    public event Action OnAttendanceChanged;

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
            throw new InvalidOperationException($"{nameof(AttendanceManager)}에 {nameof(AttendanceRewardTableSO)}가 연결되지 않았습니다.");
        }

        // SO로 테이블을 만들어 바로 쓴다. 7칸 규칙이 틀리면 몇 일차가 틀렸는지 예외로 알린다.
        _table = new AttendanceRewardTable(_rewardTable);

        // 기기 시계를 쓴다.
        _clock = new SystemClock();

        // 로그인한 이메일이 없으면 경고를 남기고 로그인 씬을 연다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning($"로그인한 이메일이 없어 {LoginSceneName}을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);

            // 씬이 바뀌기 전까지 다른 곳에서 읽어도 괜찮게 받은 기록이 없는 출석을 든다.
            _attendance = new Attendance(0, null);
            return;
        }

        // 로그인한 계정의 PlayerPrefs 저장소에서 출석을 불러온다.
        _repository = new PlayerPrefsAttendanceRepository(email);
        _attendance = _repository.Load();

        // 서버 테이블을 받아 오면 SO 테이블 대신 쓴다.
        LoadServerTableAsync();
    }

    private async void LoadServerTableAsync()
    {
        // 서버에 출석 보상 테이블을 요청하고 끝날 때까지 기다린다.
        using UnityWebRequest request = UnityWebRequest.Get(RewardTableUrl);
        await request.SendWebRequest();

        // 기다리는 동안 매니저가 파괴됐으면 아무것도 하지 않는다.
        if (this == null)
        {
            return;
        }

        // 요청이 실패하면 경고만 남기고 SO 테이블을 계속 쓴다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning($"서버 출석 보상 테이블을 받지 못해 SO 테이블을 씁니다: {request.error}");
            return;
        }

        // 받은 JSON을 DTO로 읽고 테이블로 바꾼다. 형식이나 규칙이 틀리면 경고만 남기고 SO 테이블을 계속 쓴다.
        AttendanceRewardTable serverTable;
        try
        {
            AttendanceRewardTableDTO dto = JsonUtility.FromJson<AttendanceRewardTableDTO>(request.downloadHandler.text);
            serverTable = new AttendanceRewardTable(dto);
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"서버 출석 보상 테이블이 올바르지 않아 SO 테이블을 씁니다: {exception.Message}");
            return;
        }

        // 서버 테이블로 바꾸고, 구독한 UI가 새 보상으로 다시 그리도록 알린다.
        _table = serverTable;
        OnAttendanceChanged?.Invoke();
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
            Debug.LogWarning($"{nameof(DayChangeNotifier)}가 씬에 없어 {nameof(AttendanceManager)}가 자정을 알 수 없습니다.");
            return;
        }

        // 날짜가 바뀌었을 수 있으면 출석이 바뀐 것으로 알리도록 구독한다.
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
        OnAttendanceChanged?.Invoke();
    }

    public AttendanceReward GetReward(int day)
    {
        // 테이블에서 그 일차의 보상을 찾는다. 1~7일차 밖이면 테이블이 막는다.
        return _table.GetReward(day);
    }

    public IReadOnlyAttendance Get()
    {
        // 밖에는 읽기 전용 약속으로만 넘긴다.
        return _attendance;
    }

    public bool TryClaim(out AttendanceReward reward)
    {
        // 오늘 날짜를 한 번만 읽어 판정과 기록에 같이 쓴다.
        DateTime today = Today;

        // 오늘 받을 수 없으면 보상 없이 실패를 알린다.
        if (!_attendance.CanClaim(today))
        {
            reward = null;
            return false;
        }

        // 받을 일차의 보상을 테이블에서 찾는다.
        AttendanceReward nextReward = _table.GetReward(_attendance.GetNextDay(today));

        // 출석을 기록한다. 실패하면 보상 없이 실패를 알린다.
        if (!_attendance.TryClaim(today))
        {
            reward = null;
            return false;
        }

        // 기록에 성공했으면 바뀐 출석을 저장한다.
        _repository.Save(_attendance);

        // 보상을 넘기고 바뀐 것을 알린다.
        reward = nextReward;
        OnAttendanceChanged?.Invoke();
        return true;
    }
}
