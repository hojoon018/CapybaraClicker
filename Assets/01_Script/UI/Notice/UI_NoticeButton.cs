using UnityEngine;
using UnityEngine.UI;

// HUD의 공지 버튼. 누르면 씬의 공지 목록 팝업을 열고, 게임에 들어와 공지를 처음 받으면 한 번 자동으로 연다
public class UI_NoticeButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_NoticePopup _popup;

    // 이번 입장에서 이미 자동으로 열었으면 true다
    private bool _hasAutoOpened;

    private void Start()
    {
        // 버튼 누름을 구독한다
        _button.onClick.AddListener(OnButtonClicked);

        // 공지를 처음 받으면 자동으로 열도록 구독한다
        if (NoticeManager.Instance != null)
        {
            NoticeManager.Instance.OnNoticesChanged += TryAutoOpen;
        }

        // 이미 받아 둔 공지가 있으면 바로 연다
        TryAutoOpen();
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }

        // 매니저가 남아 있으면 공지 구독을 해제한다
        if (NoticeManager.Instance != null)
        {
            NoticeManager.Instance.OnNoticesChanged -= TryAutoOpen;
        }
    }

    private void OnButtonClicked()
    {
        // 공지 목록 팝업을 연다
        _popup.Open();
    }

    private void TryAutoOpen()
    {
        // 이미 열었거나 보여 줄 공지가 없으면 열지 않는다
        NoticeManager manager = NoticeManager.Instance;
        if (_hasAutoOpened || manager == null || manager.Get().Count == 0)
        {
            return;
        }

        // 한 번만 열고, 그 뒤 갱신에서는 다시 열지 않는다
        _hasAutoOpened = true;
        manager.OnNoticesChanged -= TryAutoOpen;
        _popup.Open();
    }
}
