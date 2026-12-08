using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업. 루트 오브젝트를 켜고 꺼서 열고 닫고, 7칸에 보상을 그린다.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;

    private void Awake()
    {
        // 칸이 정확히 7개 연결돼 있지 않으면 알린다.
        if (_slots == null || _slots.Length != AttendanceRewardTableSO.DayCount)
        {
            Debug.LogError($"{name}: {nameof(UI_AttendancePopup)}의 {nameof(_slots)}에는 칸 {AttendanceRewardTableSO.DayCount}개가 있어야 합니다.", this);
        }

        // 버튼이 비어 있으면 알린다.
        if (_claimButton == null || _closeButton == null)
        {
            Debug.LogError($"{name}: {nameof(UI_AttendancePopup)}의 버튼 칸이 비어 있습니다.", this);
        }
    }

    private void Start()
    {
        // 닫기 버튼 누름을 구독한다.
        _closeButton.onClick.AddListener(Close);

        // 아직 받을 수 없으므로 수령 버튼은 꺼 둔다.
        _claimButton.interactable = false;

        // 처음 값을 한 번 그린다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다.
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }
    }

    public void Open()
    {
        // 팝업을 켠다. 처음 켜질 때 Start가 칸을 그린다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 팝업을 끈다.
        gameObject.SetActive(false);
    }

    private void Refresh()
    {
        // 매니저가 없으면 그릴 보상이 없다.
        AttendanceManager manager = AttendanceManager.Instance;
        if (manager == null)
        {
            return;
        }

        // 1~7일차 칸에 테이블 보상을 그린다. 아직 받을 수 없으므로 모두 기본 모습이다.
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            _slots[i].Set(manager.GetReward(day), day, SlotState.Locked);
        }
    }
}
