using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 오류 안내 팝업. 안내 글을 보여 주고 "다시 시도"와 "종료" 버튼 누름을 받는다.
public class UI_ErrorPopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _retryButton;
    [SerializeField] private Button _quitButton;

    // 다시 시도를 눌렀을 때 부를 동작이다.
    private Action _onRetry;

    private void Start()
    {
        // 두 버튼 누름을 구독한다.
        _retryButton.onClick.AddListener(OnRetryButtonClicked);
        _quitButton.onClick.AddListener(OnQuitButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다.
        if (_retryButton != null)
        {
            _retryButton.onClick.RemoveListener(OnRetryButtonClicked);
        }

        if (_quitButton != null)
        {
            _quitButton.onClick.RemoveListener(OnQuitButtonClicked);
        }
    }

    public void Open(string message, Action onRetry)
    {
        // 안내 글과 다시 시도 동작을 기억한 뒤 팝업을 켠다.
        _messageText.text = message;
        _onRetry = onRetry;
        gameObject.SetActive(true);
    }

    private void OnRetryButtonClicked()
    {
        // 팝업을 끄고 기억해 둔 다시 시도 동작을 부른다.
        gameObject.SetActive(false);
        _onRetry?.Invoke();
    }

    private void OnQuitButtonClicked()
    {
        // 에디터에서는 플레이를 멈추고, 빌드에서는 앱을 종료한다.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
