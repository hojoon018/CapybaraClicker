using UnityEngine;
using UnityEngine.UI;

// HUD의 룰렛 버튼. 누르면 씬의 룰렛 팝업을 열고, 오늘 돌릴 횟수가 남아 있으면 RedDot을 켠다.
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_RoulettePopup _popup;
    [SerializeField] private GameObject _redDot;

    private void Awake()
    {
        // 필수 칸이 비어 있으면 어느 칸인지 알린다.
        if (_button == null || _popup == null || _redDot == null)
        {
            Debug.LogError($"{name}: {nameof(UI_RouletteButton)}의 {nameof(_button)}, {nameof(_popup)}, {nameof(_redDot)} 중 비어 있는 칸이 있습니다.", this);
        }
    }

    private void Start()
    {
        // 버튼 누름을 구독한다.
        _button.onClick.AddListener(OnButtonClicked);

        // 룰렛이 바뀌면 RedDot을 다시 그리도록 구독한다.
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged += Refresh;
        }

        // 처음 값을 한 번 그린다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다.
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }

        // 매니저가 남아 있으면 룰렛 구독을 해제한다.
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= Refresh;
        }
    }

    private void OnButtonClicked()
    {
        // 룰렛 팝업을 연다.
        _popup.Open();
    }

    private void Refresh()
    {
        // 매니저가 없으면 그릴 값이 없다.
        RouletteManager manager = RouletteManager.Instance;
        if (manager == null)
        {
            return;
        }

        // 오늘 1회 이상 남아 있을 때만 RedDot을 켠다.
        _redDot.SetActive(manager.Get().CanSpin(manager.Today));
    }
}
