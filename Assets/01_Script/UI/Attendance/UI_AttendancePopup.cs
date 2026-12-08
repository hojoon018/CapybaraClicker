using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업. 루트는 켜 두고 Panel만 켜고 끈다.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;

    public void Open()
    {
        // 구현 전: 테스트가 컴파일되도록 둔 빈 껍데기다.
        throw new NotImplementedException();
    }

    public void Close()
    {
        // 구현 전: 테스트가 컴파일되도록 둔 빈 껍데기다.
        throw new NotImplementedException();
    }
}
