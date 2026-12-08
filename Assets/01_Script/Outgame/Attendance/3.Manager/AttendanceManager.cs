using System;
using UnityEngine;

// 보상 테이블, 출석 엔티티, 시계를 들고 수령을 받아 알리는 매니저. 저장은 이슈 3.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private Attendance _attendance;
    private IClock _clock;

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

        // 기기 시계와 받은 기록이 없는 출석으로 시작한다. 저장된 값 불러오기는 이슈 3에서 한다.
        _clock = new SystemClock();
        _attendance = new Attendance(0, null);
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

        // 기록에 성공했으면 보상을 넘기고 바뀐 것을 알린다.
        reward = nextReward;
        OnAttendanceChanged?.Invoke();
        return true;
    }
}
