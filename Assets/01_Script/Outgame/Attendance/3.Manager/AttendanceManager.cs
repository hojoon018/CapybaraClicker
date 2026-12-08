using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// 보상 테이블, 출석 엔티티, 시계, 저장소를 들고 수령을 받아 저장하고 알리는 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 로그인한 이메일이 없을 때 여는 씬 이름이다.
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private Attendance _attendance;
    private IClock _clock;

    // 출석을 어디에 저장할지는 저장소가 정한다. 매니저는 약속(IAttendanceRepository)만 안다
    private IAttendanceRepository _repository;

    // 예약 중인 자정 알림이다. 하나만 돈다.
    private Coroutine _midnightRoutine;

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

        // 테이블이 7칸 규칙을 지키는지 검사한다. 틀리면 몇 일차가 틀렸는지 예외로 알린다.
        _rewardTable.Validate();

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
    }

    private void Start()
    {
        // 로그인한 계정이 없어 로그인 씬으로 가는 중이면 예약하지 않는다.
        if (_repository == null)
        {
            return;
        }

        // 다음 자정 알림을 예약한다.
        ScheduleMidnight();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱을 떠날 때는 아무것도 하지 않는다.
        if (!hasFocus)
        {
            return;
        }

        // 로그인한 계정이 없으면 예약과 알림을 건너뛴다.
        if (_repository == null)
        {
            return;
        }

        // 떠나 있던 사이에 날짜가 바뀌었을 수 있으니 예약을 다시 하고 한 번 알린다.
        ScheduleMidnight();
        OnAttendanceChanged?.Invoke();
    }

    private void ScheduleMidnight()
    {
        // 이미 도는 예약이 있으면 멈춰 예약이 하나만 돌게 한다.
        if (_midnightRoutine != null)
        {
            StopCoroutine(_midnightRoutine);
        }

        // 다음 자정을 기다리는 예약을 새로 시작한다.
        _midnightRoutine = StartCoroutine(NotifyAtMidnight());
    }

    private IEnumerator NotifyAtMidnight()
    {
        while (true)
        {
            // 시계의 지금 시각에서 다음 자정까지 Time.timeScale과 상관없이 기다린다.
            TimeSpan wait = Attendance.GetTimeUntilNextMidnight(_clock.Now);
            yield return new WaitForSecondsRealtime((float)wait.TotalSeconds);

            // 자정이 지났으니 한 번 알린다. 팝업은 열지 않고, 구독한 UI가 스스로 다시 그린다.
            OnAttendanceChanged?.Invoke();
        }
    }

    public AttendanceReward GetReward(int day)
    {
        // 테이블에서 그 일차의 보상을 찾는다. 1~7일차 밖이면 테이블이 막는다.
        return _rewardTable.GetReward(day);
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
        AttendanceReward nextReward = _rewardTable.GetReward(_attendance.GetNextDay(today));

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
