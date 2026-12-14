using System.Collections.Generic;
using UnityEngine;

// 출석 보상 7칸을 인스펙터에서 넣어 두는 ScriptableObject. 검사와 조회는 AttendanceRewardTable이 한다.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "Data/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    public const int DayCount = AttendanceRewardTable.DayCount;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;
}
