using UnityEngine;
using TMPro;

// GameManager의 재화 변경 이벤트를 구독해 골드와 젬 텍스트를 갱신하는 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화가 바뀔 때마다 갱신하도록 구독한다
        GameManager.Instance.OnCurrencyChanged += Refresh;

        // 처음 값을 한 번 보여 준다
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 먼저 파괴됐을 수 있으니 확인 후 구독을 해제한다
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    public void Refresh()
    {
        // 현재 골드와 젬을 텍스트에 표시한다
        _goldText.text = GameManager.Instance.Gold.ToFormattedString();
        _gemText.text = GameManager.Instance.Gem.ToFormattedString();
    }
}
