using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 종류 태그. 종류에 맞는 배경 스프라이트와 글자(공지·이벤트·업데이트)를 보여 준다
public class UI_NoticeTag : MonoBehaviour
{
    [SerializeField] private Image _background;
    [SerializeField] private TextMeshProUGUI _label;
    [SerializeField] private Sprite _noticeSprite;
    [SerializeField] private Sprite _eventSprite;
    [SerializeField] private Sprite _updateSprite;

    public void Set(NoticeType type)
    {
        // 종류마다 배경과 글자를 고른다
        switch (type)
        {
            case NoticeType.Event:
                _background.sprite = _eventSprite;
                _label.text = "이벤트";
                break;
            case NoticeType.Update:
                _background.sprite = _updateSprite;
                _label.text = "업데이트";
                break;
            default:
                _background.sprite = _noticeSprite;
                _label.text = "공지";
                break;
        }
    }
}
