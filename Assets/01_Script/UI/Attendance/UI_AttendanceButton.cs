using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼. 누르면 씬의 출석 팝업을 연다.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    private void Awake()
    {
        // 필수 칸이 비어 있으면 어느 칸인지 알린다.
        if (_button == null || _popup == null)
        {
            Debug.LogError($"{name}: {nameof(UI_AttendanceButton)}의 {nameof(_button)} 또는 {nameof(_popup)}이 비어 있습니다.", this);
        }
    }

    private void Start()
    {
        // 버튼 누름을 구독한다.
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다.
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }
    }

    private void OnButtonClicked()
    {
        // 출석 팝업을 연다.
        _popup.Open();
    }
}
