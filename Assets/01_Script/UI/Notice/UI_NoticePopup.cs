using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 공지 목록 팝업. 매니저의 공지를 한 줄씩 그리고, 한 줄을 누르면 공지 내용 팝업을 연다
public class UI_NoticePopup : MonoBehaviour
{
    [SerializeField] private Transform _content;
    [SerializeField] private UI_NoticeItem _itemPrefab;
    [SerializeField] private ScrollRect _noticeList;
    [SerializeField] private GameObject _errorText;
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_NoticeDetailPopup _detailPopup;

    // 지금 그려 둔 줄들이다
    private readonly List<UI_NoticeItem> _items = new List<UI_NoticeItem>();

    private bool _isSubscribed;

    private void Start()
    {
        // 닫기 버튼 누름을 구독한다
        _closeButton.onClick.AddListener(Close);

        // 공지가 다시 읽히면 다시 그리도록 구독한다
        if (NoticeManager.Instance != null)
        {
            NoticeManager.Instance.OnNoticesChanged += Refresh;
            _isSubscribed = true;
        }

        // 처음 값을 한 번 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }

        // 매니저가 남아 있으면 공지 구독을 해제한다
        if (_isSubscribed && NoticeManager.Instance != null)
        {
            NoticeManager.Instance.OnNoticesChanged -= Refresh;
        }
    }

    public void Open()
    {
        // 목록을 켜고 맨 위부터 보이게 한다. 처음 켜질 때는 Start가 그린다
        gameObject.SetActive(true);
        _noticeList.verticalNormalizedPosition = 1f;
    }

    public void Close()
    {
        // 목록을 끈다
        gameObject.SetActive(false);
    }

    private void Refresh()
    {
        // 1. 매니저가 없으면 그릴 공지가 없다
        NoticeManager manager = NoticeManager.Instance;
        if (manager == null)
        {
            return;
        }

        // 2. 이전에 그린 줄을 모두 지운다
        foreach (UI_NoticeItem item in _items)
        {
            Destroy(item.gameObject);
        }

        _items.Clear();

        // 3. 공지마다 한 줄을 만든다
        IReadOnlyList<Notice> notices = manager.Get();
        foreach (Notice notice in notices)
        {
            UI_NoticeItem item = Instantiate(_itemPrefab, _content);
            item.Set(notice, OnItemClicked);
            _items.Add(item);
        }

        // 4. 보여 줄 공지가 없고 읽기에 실패했을 때만 안내 글을 켠다
        _errorText.SetActive(notices.Count == 0 && manager.HasLoadError);
    }

    private void OnItemClicked(Notice notice)
    {
        // 목록을 끄고 공지 내용 팝업을 연다. "목록으로"를 누르면 목록을 다시 연다
        Close();
        _detailPopup.Open(notice, Open);
    }
}
