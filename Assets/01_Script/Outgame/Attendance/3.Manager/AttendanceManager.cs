using System;
using UnityEngine;

// 보상 테이블을 들고 칸별 보상을 알려 주는 매니저. 이슈 1은 뼈대만 둔다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    protected override void Awake()
    {
        // 구현 전: 테스트가 컴파일되도록 둔 빈 껍데기다.
        throw new NotImplementedException();
    }

    public AttendanceReward GetReward(int day)
    {
        // 구현 전: 테스트가 컴파일되도록 둔 빈 껍데기다.
        throw new NotImplementedException();
    }
}
