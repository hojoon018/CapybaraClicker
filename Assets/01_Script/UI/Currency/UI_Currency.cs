using UnityEngine;
using TMPro;

// CurrencyManager의 재화 변경 이벤트를 구독해 골드와 젬 텍스트를 갱신하는 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    // 재화 종류마다 표시를 잠시 멈췄는지. 멈춘 동안에는 잔액이 바뀌어도 글자를 그대로 둔다.
    private readonly bool[] _held = new bool[(int)CurrencyType.Count];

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

    public void Hold(CurrencyType type)
    {
        // 이 재화의 표시를 멈춘다. 잔액은 그대로 바뀌고 글자만 늦게 바뀐다.
        _held[(int)type] = true;
    }

    public void Release(CurrencyType type)
    {
        // 이 재화의 표시를 다시 켜고, 멈춘 동안 바뀐 잔액을 한 번에 그린다.
        _held[(int)type] = false;
        Refresh(type);
    }

    public void Refresh(CurrencyType type)
    {
        // 표시를 멈춘 재화이거나 매니저가 없으면 그리지 않는다
        if (_held[(int)type] || CurrencyManager.Instance == null)
        {
            return;
        }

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
