using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 내용 팝업. 종류 태그, 제목, 내용을 보여 주고 "목록으로"와 닫기 버튼 누름을 받는다
public class UI_NoticeDetailPopup : MonoBehaviour
{
    [SerializeField] private UI_NoticeTag _tag;
    [SerializeField] private TextMeshProUGUI _subjectText;
    [SerializeField] private TextMeshProUGUI _bodyText;
    [SerializeField] private ScrollRect _bodyScroll;
    [SerializeField] private GameObject _date;
    [SerializeField] private Button _listButton;
    [SerializeField] private Button _closeButton;

    // "목록으로"를 눌렀을 때 부를 동작이다
    private Action _onBack;

    private void Awake()
    {
        // 버튼 구독은 처음 열리기 전에 한 번만 한다
        _listButton.onClick.AddListener(OnListButtonClicked);
        _closeButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다
        if (_listButton != null)
        {
            _listButton.onClick.RemoveListener(OnListButtonClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }
    }

    public void Open(Notice notice, Action onBack)
    {
        // 돌아갈 동작을 기억한다
        _onBack = onBack;

        // 태그, 제목, 내용을 그린다. 날짜는 서버에 없으므로 숨긴다
        _tag.Set(notice.Type);
        _subjectText.text = notice.Title;
        _bodyText.text = notice.Description;
        _date.SetActive(false);

        // 팝업을 켜고 내용을 맨 위부터 보이게 한다
        gameObject.SetActive(true);
        _bodyScroll.verticalNormalizedPosition = 1f;
    }

    public void Close()
    {
        // 팝업을 끈다
        gameObject.SetActive(false);
    }

    private void OnListButtonClicked()
    {
        // 팝업을 끄고 목록으로 돌아간다
        Close();
        _onBack?.Invoke();
    }
}
