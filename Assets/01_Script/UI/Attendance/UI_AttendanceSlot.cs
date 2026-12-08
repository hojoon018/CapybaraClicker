using System;
using TMPro;
using UnityEngine;

// 출석 칸 하나(Slot1~Slot7)에 붙어 보상·일차·상태를 그리는 UI. 매니저를 모른다.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private GameObject[] _claimableObjects;
    [SerializeField] private GameObject[] _claimedObjects;

    public void Set(AttendanceReward reward, int day, SlotState state)
    {
        // 구현 전: 테스트가 컴파일되도록 둔 빈 껍데기다.
        throw new NotImplementedException();
    }
}
