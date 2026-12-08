using System;
using System.Collections.Generic;
using UnityEngine;

// 출석 보상 7칸을 담는 ScriptableObject 테이블.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "Data/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    public const int DayCount = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    // 구현 전: 테스트가 컴파일되도록 둔 빈 껍데기다.
    public IReadOnlyList<AttendanceReward> Rewards => throw new NotImplementedException();

    public void Validate()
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
