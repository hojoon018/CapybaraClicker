using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼. 누르면 씬의 출석 팝업을 연다.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
}
