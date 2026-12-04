using UnityEngine;
using TMPro;

// CurrencyManager의 재화 변경 이벤트를 구독해 골드와 젬 텍스트를 갱신하는 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화가 바뀔 때마다 갱신하도록 구독한다
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;

        // 처음 값을 한 번 보여 준다
        Refresh(CurrencyType.Gold);
        Refresh(CurrencyType.Gem);
    }

    private void OnDestroy()
    {
        // 매니저가 먼저 파괴됐을 수 있으니 확인 후 구독을 해제한다
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    public void Refresh(CurrencyType type)
    {
        // 바뀐 재화에 맞는 텍스트를 고른다
        TextMeshProUGUI text = type switch
        {
            CurrencyType.Gold => _goldText,
            CurrencyType.Gem => _gemText,
            _ => null,
        };

        // 이 UI에 표시할 칸이 없는 재화(예: 루비)는 무시한다
        if (text == null)
        {
            return;
        }

        // 1.50K 같은 줄임 형식으로 잔액을 넣는다.
        text.text = CurrencyManager.Instance.Get(type).ToFormattedString();
    }
}
