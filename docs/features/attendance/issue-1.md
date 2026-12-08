# 이슈 1. 출석 팝업 열고 닫기, 보상 7칸 그리기

> 출처: [issues.md](issues.md) 이슈 1, [PRD](prd.md), [확정 스펙](spec-fixed.md)

## 시그니처 (승인됨)

### 파일 자리

| 파일 | 계층 | 상태 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceReward.cs` | 4.Domain | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs` | 4.Domain | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | 3.Manager | 새로 만듦 (뼈대) |
| `Assets/01_Script/UI/Attendance/SlotState.cs` | 1.UI | 새로 만듦 |
| `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` | 1.UI | 새로 만듦 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | 1.UI | 새로 만듦 |
| `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` | 1.UI | 새로 만듦 |
| `Assets/07_Data/AttendanceRewardTable.asset` | 기획 값 | 새로 만듦 (Unity Editor) |

### 선언

```csharp
// 출석 한 칸의 보상 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    public CurrencyType CurrencyType { get; }
    public double Amount { get; }

    public Currency ToCurrency();
}
```

```csharp
// 출석 보상 7칸을 담는 ScriptableObject 테이블.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "Data/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    public const int DayCount = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards { get; }

    public void Validate();
    public AttendanceReward GetReward(int day);   // day는 1~7
}
```

```csharp
// 보상 테이블을 들고 칸별 보상을 알려 주는 매니저. 이슈 1은 뼈대만 둔다(상태·저장·이벤트는 이슈 2~3).
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    protected override void Awake();
    public AttendanceReward GetReward(int day);
}
```

```csharp
// 출석 칸 하나의 화면 상태.
public enum SlotState
{
    Locked,     // 아직 받을 수 없음: 기본 모습
    Claimable,  // 오늘 받을 수 있음: ReadyBg, Highlight, ReadyGlow, Sparkle
    Claimed,    // 받음: DoneCover, Check
}
```

```csharp
// 출석 칸 하나(Slot1~Slot7)에 붙어 보상·일차·상태를 그리는 UI. 매니저를 모른다.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;        // Day: "{N}일차\n+{양} {재화 이름}"
    [SerializeField] private TextMeshProUGUI _amountText;     // Amount: "{양}"
    [SerializeField] private GameObject[] _claimableObjects;  // ReadyBg, Highlight, ReadyGlow, Sparkle
    [SerializeField] private GameObject[] _claimedObjects;    // DoneCover, Check

    public void Set(AttendanceReward reward, int day, SlotState state);
}
```

```csharp
// 출석 팝업. 루트는 켜 두고 Panel만 켜고 끈다(이슈 5의 자동 열기를 루트의 Start에서 판단하기 위해).
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private GameObject _panel;               // Panel
    [SerializeField] private UI_AttendanceSlot[] _slots;      // Slot1~Slot7
    [SerializeField] private Button _claimButton;            // 이슈 1에서는 꺼 둔다
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;

    public void Open();
    public void Close();
}
```

```csharp
// HUD의 출석 버튼. 누르면 씬의 출석 팝업을 연다.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;                  // AttendanceButton
    [SerializeField] private UI_AttendancePopup _popup;       // 씬의 팝업 인스턴스
}
```

- 화면 표기: `Day`는 `"{N}일차\n+{양} {재화 이름}"`(재화 이름은 골드·젬), `Amount`는 `"{양}"`이다. 양은 `ToCurrency().ToFormattedString()`으로 적는다. `Coin` 아이콘은 바꾸지 않는다.
- 배치: `AttendanceManager`는 `--- Manager ---` 아래, `UI_AttendancePopup` 프리팹은 `--- UI ---` 아래에 둔다.

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `AttendanceRewardTableSO.Validate` | 칸 수가 7이 아님 | `InvalidOperationException`. 메시지에 "7칸"과 지금 칸 수 |
| | `null`인 칸이 있음 | `InvalidOperationException`. 메시지에 몇 일차인지 |
| | 양이 0 이하, NaN, 무한대 | `InvalidOperationException`. 메시지에 몇 일차인지와 그 양 |
| | 재화 종류가 정의되지 않음(음수 또는 `Count` 이상) | `InvalidOperationException`. 메시지에 몇 일차인지와 그 종류 |
| | 모두 맞음 | 예외 없이 통과 |
| `AttendanceRewardTableSO.GetReward` | `day`가 1~7 밖 | `ArgumentOutOfRangeException`(`day`) |
| `AttendanceReward.ToCurrency` | 양이 음수, NaN, 무한대 | `Currency` 생성자의 `ArgumentOutOfRangeException` (보통은 `Validate`가 먼저 막는다) |
| `AttendanceManager.Awake` | `_rewardTable`이 연결되지 않음 | `InvalidOperationException`: "`AttendanceManager`에 `AttendanceRewardTableSO`가 연결되지 않았습니다." |
| | 테이블이 검사를 통과하지 못함 | `Validate`의 예외를 그대로 던진다 |
| | 중복 인스턴스 | 아무것도 하지 않는다 |
| `AttendanceManager.GetReward` | `day`가 1~7 밖 | 테이블의 `ArgumentOutOfRangeException` |
| `UI_AttendanceSlot.Set` | `reward`가 `null` | `ArgumentNullException`(`reward`) |
| | `day`가 1~7 밖 | `ArgumentOutOfRangeException`(`day`) |
| UI 세 개의 `Awake` | 인스펙터 칸이 비었거나 `_slots`가 7개가 아님 | `Debug.LogError`로 어느 오브젝트의 어느 칸인지 알린다 |

### 스펙과 다른 점

시그니처를 정하며 스펙·ADR에 없던 공개 멤버를 더했다. 이름은 스펙 그대로다(`SlotState`).

| 무엇 | 이유 |
| --- | --- |
| `AttendanceReward.ToCurrency()` | 화면 표기와 이슈 2의 `CurrencyManager.Add`가 모두 `Currency`를 받는다 |
| `AttendanceRewardTableSO.DayCount`, `GetReward(day)` | 7이라는 숫자와 일차(1부터) ↔ 인덱스(0부터) 변환을 한 곳에 둔다 |
| `Validate`의 재화 종류 검사 | 잘못된 종류를 `Currency` 생성자보다 먼저, 몇 일차인지와 함께 알린다 |

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTableTests.cs`

공통 준비: 테이블은 `ScriptableObject.CreateInstance<AttendanceRewardTableSO>()`로 만들고 `JsonUtility.FromJsonOverwrite`로 `_rewards`를 채운다. "확정 보상 7칸"은 젬 10, 젬 20, 골드 1,000,000, 젬 50, 젬 100, 젬 500, 젬 1000이다.

### 정상

- [ ] [정상] `AttendanceReward.CurrencyType` — `_currencyType`이 젬, `_amount`가 10인 보상이면 `CurrencyType.Gem`이다
- [ ] [정상] `AttendanceReward.Amount` — `_currencyType`이 젬, `_amount`가 10인 보상이면 10이다
- [ ] [정상] `AttendanceReward.ToCurrency` — 젬 10 보상이면 `new Currency(CurrencyType.Gem, 10)`과 같은 값을 돌려준다
- [ ] [정상] `AttendanceRewardTableSO.Validate` — 확정 보상 7칸 테이블이면 예외 없이 통과한다
- [ ] [정상] `AttendanceRewardTableSO.Rewards` — 확정 보상 7칸 테이블이면 개수가 7이다
- [ ] [정상] `AttendanceRewardTableSO.GetReward` — 확정 보상 7칸 테이블에 3일차를 물으면 골드 1,000,000을 돌려준다

### 경계

- [ ] [경계] `AttendanceRewardTableSO.GetReward` — 확정 보상 7칸 테이블에 1일차(첫 칸)를 물으면 젬 10을 돌려준다
- [ ] [경계] `AttendanceRewardTableSO.GetReward` — 확정 보상 7칸 테이블에 7일차(마지막 칸)를 물으면 젬 1000을 돌려준다
- [ ] [경계] `AttendanceRewardTableSO.Validate` — 칸이 6개(하나 모자람)면 `InvalidOperationException`을 던지고 메시지에 "7칸"과 6이 담긴다
- [ ] [경계] `AttendanceRewardTableSO.Validate` — 칸이 8개(하나 많음)면 `InvalidOperationException`을 던지고 메시지에 "7칸"과 8이 담긴다
- [ ] [경계] `AttendanceRewardTableSO.Validate` — 칸이 0개(빈 테이블)면 `InvalidOperationException`을 던진다
- [ ] [경계] `AttendanceRewardTableSO.Validate` — 1일차 양이 0이고 나머지는 확정 보상이면 `InvalidOperationException`을 던지고 메시지에 "1일차"가 담긴다
- [ ] [경계] `AttendanceRewardTableSO.Validate` — 7일차 양이 0.01(0보다 조금 큼)이고 나머지는 확정 보상이면 예외 없이 통과한다

### 예외

- [ ] [예외] `AttendanceRewardTableSO.Validate` — 2일차 양이 -10이고 나머지는 확정 보상이면 `InvalidOperationException`을 던지고 메시지에 "2일차"가 담긴다
- [ ] [예외] `AttendanceRewardTableSO.Validate` — 5일차 양이 NaN이고 나머지는 확정 보상이면 `InvalidOperationException`을 던지고 메시지에 "5일차"가 담긴다
- [ ] [예외] `AttendanceRewardTableSO.Validate` — 6일차 양이 무한대이고 나머지는 확정 보상이면 `InvalidOperationException`을 던지고 메시지에 "6일차"가 담긴다
- [ ] [예외] `AttendanceRewardTableSO.Validate` — 7일차 재화 종류가 `CurrencyType.Count`이고 나머지는 확정 보상이면 `InvalidOperationException`을 던지고 메시지에 "7일차"가 담긴다
- [ ] [예외] `AttendanceRewardTableSO.Validate` — 4일차 칸을 리플렉션으로 `null`로 바꾼 테이블이면 `InvalidOperationException`을 던지고 메시지에 "4일차"가 담긴다
- [ ] [예외] `AttendanceRewardTableSO.GetReward` — 확정 보상 7칸 테이블에 0일차를 물으면 `ArgumentOutOfRangeException`을 던진다
- [ ] [예외] `AttendanceRewardTableSO.GetReward` — 확정 보상 7칸 테이블에 8일차를 물으면 `ArgumentOutOfRangeException`을 던진다
- [ ] [예외] `AttendanceReward.ToCurrency` — `_amount`가 -1인 보상이면 `ArgumentOutOfRangeException`을 던진다

## 완료 조건 대조

| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| Given 7칸, 모든 양 > 0 테이블, When 검사, Then 예외 없이 통과 | [정상] `Validate` 확정 보상 7칸, [경계] `Validate` 7일차 0.01 |
| Given 7칸이 아닌 테이블(예: 6칸), When 검사, Then 칸 수가 틀렸다는 예외 | [경계] `Validate` 6칸, 8칸, 0칸 |
| Given 양이 0 이하인 칸이 있는 테이블, When 검사, Then 몇 일차가 틀렸는지 알리는 예외 | [경계] `Validate` 1일차 0, [예외] `Validate` 2일차 -10 |
| 완료 조건 밖(시그니처) | `AttendanceReward`의 `CurrencyType`·`Amount`·`ToCurrency` 3개, `ToCurrency` 음수, `Rewards` 개수, `GetReward` 1·3·7일차와 0·8일차, `Validate`의 NaN·무한대·재화 종류·`null` 칸 |

`AttendanceManager.Awake`와 UI 세 개는 MonoBehaviour라 EditMode에서 `Awake`가 돌지 않는다. 아래 「Play로 확인」에서 확인한다.

## Play로 확인

- Given 로그인한 뒤 게임 화면에 있을 때, When HUD의 `AttendanceButton`을 누르면, Then 출석 팝업이 열린다.
- Given 팝업이 열려 있을 때, When 7칸을 보면, Then 1~7일차 칸의 `Day`와 `Amount`가 순서대로 젬 10, 젬 20, 골드 1M, 젬 50, 젬 100, 젬 500, 젬 1K로 보인다(`NumberExtension` 표기).
- Given 팝업이 열려 있을 때, When `CloseButton`을 누르면, Then 팝업이 닫힌다.
- Given 매니저 인스펙터에서 보상 테이블 연결을 비웠을 때, When Play를 누르면, Then Console에 테이블이 연결되지 않았다는 예외가 난다.

> 표기 주의: 지금 `NumberExtension`은 1,000,000을 `1.00M`, 1000을 `1.00K`로 적는다. 위 「골드 1M」「젬 1K」는 실제로는 `1.00M`, `1.00K`로 보인다. 이 표기를 그대로 둘지, 바꾼다면 `NumberExtension`을 고칠지는 이 이슈 범위 밖이므로 따로 정한다.
