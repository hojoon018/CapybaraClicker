using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 팝업. 열고 닫고, 6칸에 보상을 그리고, 돌리기 버튼으로 룰렛을 돌려 바퀴를 결과 칸에 멈춘다.
public class UI_RoulettePopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI[] _amountTexts;
    [SerializeField] private Image[] _icons;
    [SerializeField] private Sprite _goldSprite;
    [SerializeField] private Sprite _gemSprite;
    [SerializeField] private RectTransform _wheel;
    [SerializeField] private TextMeshProUGUI _remainingText;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _spinButton;
    [SerializeField] private Button _closeButton;

    // 바퀴가 멈추기 전에 결과가 보이지 않도록, 도는 동안 표시를 멈출 HUD 재화 표시다.
    [SerializeField] private UI_Currency _currencyView;

    // 0회로 팝업을 열었을 때 MessageText에 보이는 안내다.
    private const string NoSpinMessage = "내일 다시 돌릴 수 있어요!";

    // 바퀴가 도는 시간(초)이다.
    private const float SpinSeconds = 3f;

    // 결과 칸에 멈추기 전에 최소로 도는 바퀴 수다.
    private const int MinTurns = 5;

    private readonly SpinRouletteUseCase _spinUseCase = new SpinRouletteUseCase();

    // 바퀴가 처음 자리에서 시계 방향으로 돈 각도(도)다. 바퀴의 Z 회전은 이 값의 음수다.
    private float _wheelAngle;

    // 도는 중인 회전 연출이다. 도는 중이 아니면 null이다.
    private Coroutine _spinRoutine;

    // 마지막으로 그린 날짜. 날짜가 바뀐 뒤 다시 그릴 때 지난날의 안내를 지우는 데 쓴다.
    private DateTime? _drawnDate;

    private bool IsSpinning => _spinRoutine != null;

    private void Awake()
    {
        // 칸 글자와 아이콘이 정확히 6개씩 연결돼 있지 않으면 알린다.
        int slotCount = RouletteRewardTableSO.SlotCount;
        if (_amountTexts == null || _amountTexts.Length != slotCount || _icons == null || _icons.Length != slotCount)
        {
            Debug.LogError($"{name}: {nameof(UI_RoulettePopup)}의 {nameof(_amountTexts)}와 {nameof(_icons)}에는 칸 {slotCount}개씩이 있어야 합니다.", this);
        }

        // 나머지 필수 칸이 비어 있으면 알린다.
        if (_goldSprite == null || _gemSprite == null || _wheel == null || _remainingText == null
            || _messageText == null || _spinButton == null || _closeButton == null || _currencyView == null)
        {
            Debug.LogError($"{name}: {nameof(UI_RoulettePopup)}의 필수 칸 중 비어 있는 칸이 있습니다.", this);
        }
    }

    private void OnEnable()
    {
        // 열 때마다 바퀴를 처음 자리로 되돌린다.
        SetWheelAngle(0f);

        // 칸 보상, 남은 횟수, 버튼을 그린다.
        Refresh();

        // 남아 있으면 안내를 비우고, 0회면 내일 다시 오라고 안내한다.
        _messageText.text = _spinUseCase.CanExecute() ? string.Empty : NoSpinMessage;
    }

    private void Start()
    {
        // 닫기와 돌리기 버튼 누름을 구독한다.
        _closeButton.onClick.AddListener(Close);
        _spinButton.onClick.AddListener(OnSpinButtonClicked);

        // 룰렛이 바뀌면 다시 그리도록 구독한다.
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged += OnRouletteChanged;
        }
    }

    private void OnDisable()
    {
        // 도는 중에 꺼지면 연출을 멈추고 HUD 표시를 다시 켠다. 횟수와 보상은 이미 처리되어 있다.
        if (_spinRoutine != null)
        {
            StopCoroutine(_spinRoutine);
            _spinRoutine = null;
            SetCurrencyViewHeld(false);
        }
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다.
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }

        if (_spinButton != null)
        {
            _spinButton.onClick.RemoveListener(OnSpinButtonClicked);
        }

        // 매니저가 남아 있으면 룰렛 구독을 해제한다.
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
        }
    }

    public void Open()
    {
        // 팝업을 켠다. 켜질 때 OnEnable이 바퀴를 되돌리고 다시 그린다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 도는 중에는 닫지 않는다.
        if (IsSpinning)
        {
            return;
        }

        // 팝업을 끈다.
        gameObject.SetActive(false);
    }

    // 처음 자리에서 시계 방향으로 turns바퀴를 돈 뒤 slotIndex 칸 가운데가 맨 위(Pin)에 오는 각도.
    // 칸은 맨 위에서 반시계 방향으로 0번부터 놓여 있다.
    public static float GetStopAngle(int slotIndex, int slotCount, int turns)
    {
        // 한 칸의 각도와, 0번 칸 가운데부터 slotIndex 칸 가운데까지의 각도를 구한다.
        float slotAngle = 360f / slotCount;
        float slotCenter = slotAngle * (slotIndex + 0.5f);

        // 바퀴 수만큼 돈 뒤 그 칸 가운데가 맨 위에 오도록 더한다.
        return turns * 360f + slotCenter;
    }

    private void OnRouletteChanged()
    {
        // 바퀴가 도는 중이면 지금 그리지 않는다. 멈출 때 다시 그리므로 그때 반영된다(자정이 지난 경우 포함).
        if (IsSpinning)
        {
            return;
        }

        // 도는 중이 아니면 바로 다시 그린다.
        Refresh();
    }

    private void OnSpinButtonClicked()
    {
        // 도는 중이면 무시한다.
        if (IsSpinning)
        {
            return;
        }

        // 보상이 바로 지급되어도 결과가 미리 보이지 않도록 HUD의 재화 표시를 먼저 멈춘다.
        SetCurrencyViewHeld(true);

        // 룰렛을 돌린다. 횟수와 보상은 여기서 바로 처리되고, 다시 그리기는 매니저 이벤트가 한다.
        if (!_spinUseCase.Execute(out int slotIndex))
        {
            // 돌리지 못했으면 표시를 다시 켠다.
            SetCurrencyViewHeld(false);
            return;
        }

        // 결과 칸에 멈추는 회전을 시작하고, 도는 동안의 버튼 상태를 그린다.
        _spinRoutine = StartCoroutine(Spin(slotIndex));
        Refresh();
    }

    private IEnumerator Spin(int slotIndex)
    {
        // 지금 각도에서 최소 바퀴 수를 돌아 결과 칸에 멈추는 끝 각도를 구한다.
        float startAngle = _wheelAngle;
        float offset = Mathf.Repeat(startAngle, 360f);
        float delta = GetStopAngle(slotIndex, RouletteRewardTableSO.SlotCount, MinTurns) - offset;
        if (delta < MinTurns * 360f)
        {
            delta += 360f;
        }

        // 정한 시간 동안 처음엔 빠르고 끝으로 갈수록 느려지게(ease-out) 돌린다.
        float elapsed = 0f;
        while (elapsed < SpinSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / SpinSeconds);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            SetWheelAngle(startAngle + delta * eased);
            yield return null;
        }

        // 끝 각도에 정확히 맞추고 회전이 끝났음을 기록한다.
        SetWheelAngle(startAngle + delta);
        _spinRoutine = null;

        // 멈췄으니 HUD의 재화 표시를 다시 켜 받은 보상을 그린다.
        SetCurrencyViewHeld(false);

        // 도는 동안 미뤄 둔 것까지 다시 그린 뒤 획득 문구를 띄운다.
        Refresh();
        RouletteReward reward = RouletteManager.Instance.GetReward(slotIndex);
        _messageText.text = $"{GetCurrencyName(reward.CurrencyType)} {reward.ToCurrency().ToFormattedString()}개 획득!";
    }

    private void SetCurrencyViewHeld(bool held)
    {
        // 매니저가 없으면 테이블의 재화 종류를 알 수 없다.
        RouletteManager manager = RouletteManager.Instance;
        if (manager == null || _currencyView == null)
        {
            return;
        }

        // 테이블에 나오는 재화 종류만 멈추거나 다시 켠다. 나오지 않는 재화(예: 클릭으로 버는 골드)는 그대로 그린다.
        for (int i = 0; i < RouletteRewardTableSO.SlotCount; i++)
        {
            CurrencyType type = manager.GetReward(i).CurrencyType;
            if (held)
            {
                _currencyView.Hold(type);
            }
            else
            {
                _currencyView.Release(type);
            }
        }
    }

    private void SetWheelAngle(float angle)
    {
        // 시계 방향 각도를 기억하고, 바퀴는 Z축으로 그 음수만큼 돌린다.
        _wheelAngle = angle;
        _wheel.localRotation = Quaternion.Euler(0f, 0f, -angle);
    }

    private void Refresh()
    {
        // 매니저가 없으면 그릴 값이 없다.
        RouletteManager manager = RouletteManager.Instance;
        if (manager == null)
        {
            return;
        }

        // 칸마다 테이블의 양과 재화 아이콘을 그린다.
        for (int i = 0; i < _amountTexts.Length; i++)
        {
            RouletteReward reward = manager.GetReward(i);
            _amountTexts[i].text = reward.ToCurrency().ToFormattedString();
            _icons[i].sprite = reward.CurrencyType == CurrencyType.Gold ? _goldSprite : _gemSprite;
        }

        // 오늘 남은 횟수를 그린다.
        int remaining = manager.Get().GetRemainingCount(manager.Today);
        _remainingText.text = $"남은 횟수: {remaining}/{Roulette.DailySpinCount}";

        // 도는 중에는 두 버튼을 끄고, 아니면 닫기는 켜고 돌리기는 남아 있을 때만 켠다.
        _spinButton.interactable = !IsSpinning && _spinUseCase.CanExecute();
        _closeButton.interactable = !IsSpinning;

        // 지난번에 그린 뒤 날짜가 바뀌었으면 지난날의 안내(획득 문구, 내일 다시)를 지운다.
        DateTime today = manager.Today;
        if (_drawnDate.HasValue && today != _drawnDate.Value)
        {
            _messageText.text = string.Empty;
        }

        _drawnDate = today;
    }

    private static string GetCurrencyName(CurrencyType type)
    {
        // 재화 종류마다 화면에 적을 이름을 고른다.
        switch (type)
        {
            case CurrencyType.Gold:
                return "골드";
            case CurrencyType.Gem:
                return "젬";
            default:
                return type.ToString();
        }
    }
}
