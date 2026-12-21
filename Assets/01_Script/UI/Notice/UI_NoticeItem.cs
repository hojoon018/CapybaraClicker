using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 목록의 한 줄. 종류 태그, 제목, 내용 첫 줄을 보여 주고 누르면 알린다
public class UI_NoticeItem : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_NoticeTag _tag;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private GameObject _unreadDot;

    private Notice _notice;
    private Action<Notice> _onClicked;

    private void Start()
    {
        // 버튼 누름을 구독한다
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }
    }

    public void Set(Notice notice, Action<Notice> onClicked)
    {
        // 보여 줄 공지와 눌렀을 때 부를 동작을 기억한다
        _notice = notice;
        _onClicked = onClicked;

        // 태그, 제목, 내용을 그린다. 읽음 표시는 이번 범위가 아니므로 끈다
        _tag.Set(notice.Type);
        _titleText.text = notice.Title;
        _descriptionText.text = notice.Description;
        _unreadDot.SetActive(false);
    }

    private void OnButtonClicked()
    {
        // 기억해 둔 공지를 알린다
        _onClicked?.Invoke(_notice);
    }
}
