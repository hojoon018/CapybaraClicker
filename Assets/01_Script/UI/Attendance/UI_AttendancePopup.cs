using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업. 열고 닫고, 7칸에 보상과 상태를 그리고, 수령 버튼으로 오늘 보상을 받는다.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private GameObject _confetti;
    [SerializeField] private GameObject _fxRays;

    // 받은 뒤 MessageText에 보이는 안내다.
    private const string ClaimedMessage = "내일 다시 와서 출석 보상을 받으세요.";

    // 수령 연출을 켜 두는 시간(초)이다.
    private const float ClaimEffectSeconds = 1f;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();

    // 받기 전 MessageText에 보이는 프리팹 글자다.
    private string _readyMessage;

    // 도는 중인 수령 연출이다.
    private Coroutine _claimEffectRoutine;

    private void Awake()
    {
        // 칸이 정확히 7개 연결돼 있지 않으면 알린다.
        if (_slots == null || _slots.Length != AttendanceRewardTableSO.DayCount)
        {
            Debug.LogError($"{name}: {nameof(UI_AttendancePopup)}의 {nameof(_slots)}에는 칸 {AttendanceRewardTableSO.DayCount}개가 있어야 합니다.", this);
        }

        // 버튼이 비어 있으면 알린다.
        if (_claimButton == null || _closeButton == null)
        {
            Debug.LogError($"{name}: {nameof(UI_AttendancePopup)}의 버튼 칸이 비어 있습니다.", this);
        }

        // 안내 글이 비어 있으면 알리고, 있으면 받기 전 글자를 기억해 둔다.
        if (_messageText == null)
        {
            Debug.LogError($"{name}: {nameof(UI_AttendancePopup)}의 {nameof(_messageText)}가 비어 있습니다.", this);
        }
        else
        {
            _readyMessage = _messageText.text;
        }

        // 연출 오브젝트가 비어 있으면 알린다.
        if (_confetti == null || _fxRays == null)
        {
            Debug.LogError($"{name}: {nameof(UI_AttendancePopup)}의 연출 오브젝트 칸이 비어 있습니다.", this);
        }
    }

    private void Start()
    {
        // 닫기와 수령 버튼 누름을 구독한다.
        _closeButton.onClick.AddListener(Close);
        _claimButton.onClick.AddListener(OnClaimButtonClicked);

        // 출석이 바뀌면 다시 그리도록 구독한다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        }

        // 처음 값을 한 번 그린다.
        Refresh();

        // 씬에서 켠 채 시작하므로, 오늘 받을 수 없으면 닫는다. 받을 수 있으면 열린 채로 둔다.
        if (!_claimUseCase.CanExecute())
        {
            Close();
        }
    }

    private void OnDisable()
    {
        // 연출 도중 팝업이 닫히면 연출을 멈춘다.
        if (_claimEffectRoutine != null)
        {
            StopCoroutine(_claimEffectRoutine);
            _claimEffectRoutine = null;
        }

        // 다시 열 때 켜진 채 남지 않도록 연출 오브젝트를 끈다.
        SetClaimEffectActive(false);
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다.
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }

        if (_claimButton != null)
        {
            _claimButton.onClick.RemoveListener(OnClaimButtonClicked);
        }

        // 매니저가 남아 있으면 출석 구독을 해제한다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
    }

    public void Open()
    {
        // 팝업을 켠다. 처음 켜질 때 Start가 칸을 그리고, 그 뒤로는 출석 이벤트가 다시 그린다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 팝업을 끈다.
        gameObject.SetActive(false);
    }

    private void OnClaimButtonClicked()
    {
        // 오늘 보상을 받는다. 받을 수 없으면 연출 없이 끝낸다. 다시 그리기는 매니저 이벤트가 한다.
        if (!_claimUseCase.Execute())
        {
            return;
        }

        // 도는 연출이 있으면 멈추고 새로 시작한다.
        if (_claimEffectRoutine != null)
        {
            StopCoroutine(_claimEffectRoutine);
        }

        _claimEffectRoutine = StartCoroutine(PlayClaimEffect());
    }

    private IEnumerator PlayClaimEffect()
    {
        // 연출 오브젝트를 켠다.
        SetClaimEffectActive(true);

        // 정한 시간만큼 기다린다.
        yield return new WaitForSeconds(ClaimEffectSeconds);

        // 연출 오브젝트를 끄고 연출이 끝났음을 기록한다.
        SetClaimEffectActive(false);
        _claimEffectRoutine = null;
    }

    private void SetClaimEffectActive(bool active)
    {
        // 연결된 연출 오브젝트만 켜거나 끈다.
        if (_confetti != null)
        {
            _confetti.SetActive(active);
        }

        if (_fxRays != null)
        {
            _fxRays.SetActive(active);
        }
    }

    private void Refresh()
    {
        // 매니저가 없으면 그릴 보상이 없다.
        AttendanceManager manager = AttendanceManager.Instance;
        if (manager == null)
        {
            return;
        }

        // 오늘 날짜로 받은 칸 수와 받을 수 있는지를 읽는다.
        DateTime today = manager.Today;
        IReadOnlyAttendance attendance = manager.Get();
        int claimedCount = attendance.GetClaimedCountInCycle(today);
        bool canClaim = attendance.CanClaim(today);

        // 받은 칸 앞은 받음, 바로 다음 칸은 오늘 받을 수 있으면 받을 수 있음, 나머지는 아직 받을 수 없음으로 그린다.
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            SlotState state = SlotState.Locked;
            if (i < claimedCount)
            {
                state = SlotState.Claimed;
            }
            else if (i == claimedCount && canClaim)
            {
                state = SlotState.Claimable;
            }

            _slots[i].Set(manager.GetReward(day), day, state);
        }

        // 수령 버튼은 오늘 받을 수 있을 때만 켠다.
        _claimButton.interactable = _claimUseCase.CanExecute();

        // 받을 수 있으면 프리팹 안내를, 이미 받았으면 내일 다시 오라는 안내를 보인다.
        _messageText.text = canClaim ? _readyMessage : ClaimedMessage;
    }
}
