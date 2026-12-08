using System;
using UnityEngine;

// 보상 테이블을 들고 칸별 보상을 알려 주는 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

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
    }

    public AttendanceReward GetReward(int day)
    {
        // 테이블에서 그 일차의 보상을 찾는다. 1~7일차 밖이면 테이블이 막는다.
        return _rewardTable.GetReward(day);
    }

    public event Action OnAttendanceChanged;

    // 구현 전: 테스트가 컴파일되도록 둔 빈 껍데기다.
    public DateTime Today => throw new NotImplementedException();

    public IReadOnlyAttendance Get()
    {
        // 구현 전: 테스트가 컴파일되도록 둔 빈 껍데기다.
        throw new NotImplementedException();
    }

    public bool TryClaim(out AttendanceReward reward)
    {
        // 구현 전: 테스트가 컴파일되도록 둔 빈 껍데기다.
        throw new NotImplementedException();
    }
}
