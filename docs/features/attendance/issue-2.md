# 이슈 2. 오늘 보상 받기

> 출처: [issues.md](issues.md) 이슈 2, [PRD](prd.md), [확정 스펙](spec-fixed.md)

## 시그니처 (승인됨)

### 파일 자리

| 파일 | 계층 | 상태 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` | 4.Domain | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs` | 4.Domain | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IClock.cs` | 4.Domain | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/5.Repository/SystemClock.cs` | 5.Repository | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | 3.Manager | 고침 |
| `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` | 2.UseCase | 새로 만듦 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | 1.UI | 고침 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceReward.cs` | 4.Domain | 앞 이슈에서 정함 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs` | 4.Domain | 앞 이슈에서 정함 |
| `Assets/01_Script/UI/Attendance/SlotState.cs` | 1.UI | 앞 이슈에서 정함 |
| `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` | 1.UI | 앞 이슈에서 정함 |
| `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` | 1.UI | 앞 이슈에서 정함 |
| `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` | 테스트 | 새로 만듦 |

### 선언

```csharp
// 지금 시각을 알려 주는 약속. 게임 서버 시간으로 바꿀 때는 구현만 바꾼다.
public interface IClock
{
    DateTime Now { get; }
}
```

```csharp
// 기기 로컬 시간(DateTime.Now)을 알려 주는 시계.
public class SystemClock : IClock
{
    public DateTime Now { get; }
}
```

```csharp
// 출석을 읽기만 하는 약속. 상태는 AttendanceManager.TryClaim으로만 바뀐다.
public interface IReadOnlyAttendance
{
    int ClaimedCount { get; }
    DateTime? LastClaimDate { get; }

    bool CanClaim(DateTime today);
    int GetClaimedCountInCycle(DateTime today);
    int GetNextDay(DateTime today);
}
```

```csharp
// 한 계정의 출석 상태(받은 칸 수, 마지막으로 받은 날짜)와 하루 한 번 받기 규칙을 가진 엔티티. 시계를 모른다.
public class Attendance : IReadOnlyAttendance
{
    public const int MaxClaimedCount = 7;   // AttendanceRewardTableSO.DayCount와 같은 값을 쓴다

    public int ClaimedCount { get; private set; }
    public DateTime? LastClaimDate { get; private set; }   // 날짜만(시각 00:00). 받은 적 없으면 null

    public Attendance(int claimedCount, DateTime? lastClaimDate);

    public bool CanClaim(DateTime today);
    public int GetClaimedCountInCycle(DateTime today);
    public int GetNextDay(DateTime today);
    public bool TryClaim(DateTime today);
}
```

```csharp
// 보상 테이블, 출석 엔티티, 시계를 들고 수령을 받아 알리는 매니저. 저장은 이슈 3.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private Attendance _attendance;   // 이슈 2: Awake에서 new Attendance(0, null)
    private IClock _clock;            // Awake에서 new SystemClock()

    public event Action OnAttendanceChanged;

    public DateTime Today { get; }    // _clock.Now.Date

    protected override void Awake();              // 고침: 시계와 빈 출석을 만든다
    public AttendanceReward GetReward(int day);   // 앞 이슈에서 정함
    public IReadOnlyAttendance Get();
    public bool TryClaim(out AttendanceReward reward);
}
```

```csharp
// 오늘 출석 보상을 받는다. 출석 기록을 먼저 하고, 성공했을 때만 재화를 지급한다.
public class ClaimAttendanceUseCase
{
    public bool CanExecute();
    public bool Execute();
}
```

```csharp
// 출석 팝업. 이슈 2에서 고친다: 이벤트 구독, 칸 상태, 수령 버튼, 안내 글.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;

    public void Open();
    public void Close();
}
```

- 날짜: `today`와 `lastClaimDate`는 시각을 버리고 날짜(`.Date`)만 비교한다. `TryClaim`이 저장하는 `LastClaimDate`도 `today.Date`다.
- 이슈 2의 날짜 판정: 기록이 없거나 `LastClaimDate`가 오늘과 다른 날이면 받을 수 있고, 같은 날이면 받을 수 없다. `GetClaimedCountInCycle`은 `ClaimedCount`를, `GetNextDay`는 `ClaimedCount + 1`을 돌려준다. 다음 날·시계 되돌림·7칸 주기(`ClaimedCount`가 7일 때)는 이슈 4에서 마무리한다.
- 매니저 `TryClaim`: 받을 일차(`GetNextDay(Today)`)의 보상을 테이블에서 찾고, 엔티티 `TryClaim(Today)`가 성공하면 `OnAttendanceChanged`를 쏜다.
- 유스케이스 `Execute`: `CanExecute()`를 다시 확인하고, `AttendanceManager.TryClaim(out reward)`가 성공했을 때만 `CurrencyManager.Instance.Add(reward.ToCurrency())`를 부른다.
- 팝업: `Start`에서 `OnAttendanceChanged`를 구독하고 `ClaimButton` 누름을 `Execute`에 잇는다. 칸 상태는 `GetClaimedCountInCycle(Today)`보다 앞 칸은 `Claimed`, 바로 다음 칸은 `CanClaim(Today)`이면 `Claimable`, 나머지는 `Locked`. `ClaimButton.interactable`은 `CanExecute()`. 받은 뒤 `MessageText`는 내일 다시 오라는 안내(받기 전에는 프리팹 글자 "오늘 출석 보상을 받으세요.")로 바꾸고 팝업은 열어 둔다.

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `Attendance` 생성자 | `claimedCount`가 0~7 밖(예: -1, 8) | `ArgumentOutOfRangeException`(`claimedCount`). 메시지에 그 값과 "0~7" |
| | `claimedCount`가 1 이상인데 `lastClaimDate`가 `null` | `ArgumentException`. 메시지에 칸 수와 날짜가 어긋났다는 것 |
| | `claimedCount`가 0인데 `lastClaimDate`가 있음 | `ArgumentException`. 메시지에 칸 수와 날짜가 어긋났다는 것 |
| | 모두 맞음 | 그 값을 담는다(`lastClaimDate`는 `.Date`로) |
| `Attendance.CanClaim` | `LastClaimDate`가 오늘과 같은 날 | `false` |
| `Attendance.TryClaim` | `CanClaim(today)`가 `false` | `false`, `ClaimedCount`·`LastClaimDate`는 그대로 |
| | 받을 수 있음 | `true`, `ClaimedCount + 1`, `LastClaimDate = today.Date` |
| `AttendanceManager.TryClaim` | 오늘 받을 수 없음 | `false`, `reward`는 `null`, 이벤트를 쏘지 않는다 |
| `AttendanceManager.Awake` | 테이블이 연결되지 않음 / 중복 인스턴스 | 앞 이슈에서 정함 |
| `ClaimAttendanceUseCase.Execute` | `CanExecute()`가 `false` | `false`, 재화를 지급하지 않는다 |
| | 매니저 `TryClaim`이 실패 | `false`, 재화를 지급하지 않는다 |

### 스펙과 다른 점

| 무엇 | 근거 |
| --- | --- |
| `LastClaimDate`를 `DateTime?`로 둔다 | 스펙·이슈의 "날짜 없음"(0칸, 받은 날짜 없음)을 `null`로 나타낸다 |
| `Attendance.MaxClaimedCount` | 스펙의 "칸 수가 0~7 밖"의 7. `AttendanceRewardTableSO.DayCount`(이슈 1)와 같은 값 |
| `AttendanceManager.Get()` | `.claude/rules/outgame.md`의 "읽기는 매니저의 `Get`", "밖으로는 읽기 전용 약속만", 스펙의 "밖에는 `IReadOnlyAttendance`로 넘긴다" |
| `AttendanceManager.Today` | ADR-8의 "`_clock.Now.Date`를 엔티티에 넘긴다", 이슈 4의 "팝업이 `GetClaimedCountInCycle(today)`와 `CanClaim(today)`로 그린다". UI가 시계를 모르고 오늘 날짜를 받는다 |
| `CurrencyManager.Add(reward)` → `Add(reward.ToCurrency())` | `CurrencyManager.Add`는 `Currency`를 받는다. `ToCurrency()`는 이슈 1에서 이 용도로 정함 |

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`

공통 준비: 엔티티는 `new Attendance(count, date)`로 만든다. 가짜 시계는 쓰지 않는다. "오늘"은 2026-12-08이다.

### 정상

- [x] [정상] `Attendance` 생성자 — 칸 수 3, 날짜 2026-12-07이면 `ClaimedCount`는 3이다
- [x] [정상] `Attendance` 생성자 — 칸 수 3, 날짜 2026-12-07이면 `LastClaimDate`는 2026-12-07이다
- [x] [정상] `Attendance.CanClaim` — 칸 수 0, 날짜 없는 출석에 2026-12-08로 물으면 `true`다
- [x] [정상] `Attendance.GetNextDay` — 칸 수 0, 날짜 없는 출석에 2026-12-08로 물으면 1이다
- [x] [정상] `Attendance.TryClaim` — 칸 수 0, 날짜 없는 출석에 2026-12-08로 받으면 `true`를 돌려준다
- [x] [정상] `Attendance.TryClaim` — 칸 수 0, 날짜 없는 출석에 2026-12-08로 받으면 `ClaimedCount`는 1이 된다
- [x] [정상] `Attendance.TryClaim` — 칸 수 0, 날짜 없는 출석에 2026-12-08로 받으면 `LastClaimDate`는 2026-12-08이 된다
- [x] [정상] `Attendance.GetClaimedCountInCycle` — 칸 수 3, 날짜 2026-12-08인 출석에 2026-12-08로 물으면 3이다
- [x] [정상] `SystemClock.Now` — 부르기 직전과 직후의 `DateTime.Now` 사이 값이다

### 경계

- [x] [경계] `Attendance` 생성자 — 칸 수 0, 날짜 없음(가장 작은 값)이면 예외 없이 만들어지고 `LastClaimDate`는 `null`이다
- [x] [경계] `Attendance` 생성자 — 칸 수 7, 날짜 2026-12-08(가장 큰 값)이면 예외 없이 만들어지고 `ClaimedCount`는 7이다
- [x] [경계] `Attendance` 생성자 — 칸 수 8(하나 많음), 날짜 2026-12-08이면 `ArgumentOutOfRangeException`을 던지고 메시지에 8이 담긴다
- [x] [경계] `Attendance` 생성자 — 칸 수 -1(하나 모자람), 날짜 없음이면 `ArgumentOutOfRangeException`을 던지고 메시지에 -1이 담긴다
- [x] [경계] `Attendance.CanClaim` — 칸 수 1, 날짜 2026-12-08인 출석에 같은 날 2026-12-08로 물으면 `false`다
- [x] [경계] `Attendance.CanClaim` — 칸 수 1, 날짜 2026-12-08인 출석에 같은 날 늦은 시각 2026-12-08 23:59:59로 물으면 `false`다
- [x] [경계] `Attendance.GetClaimedCountInCycle` — 칸 수 0, 날짜 없는 출석에 2026-12-08로 물으면 0이다
- [x] [경계] `Attendance.TryClaim` — 칸 수 0, 날짜 없는 출석에 시각이 있는 2026-12-08 15:30:00으로 받으면 `LastClaimDate`는 시각 없는 2026-12-08 00:00:00이다
- [x] [경계] `Attendance` 생성자 — 칸 수 8, 날짜 2026-12-08이면 `ArgumentOutOfRangeException`의 메시지에 "0~7"이 담긴다 (이미 동작)
- [x] [경계] `Attendance` 생성자 — 칸 수 -1, 날짜 없음이면 `ArgumentOutOfRangeException`의 메시지에 "0~7"이 담긴다 (이미 동작)

### 예외

- [x] [예외] `Attendance.TryClaim` — 칸 수 0, 날짜 없는 출석에 2026-12-08로 한 번 받은 뒤 같은 날 2026-12-08로 다시 받으면 `false`를 돌려준다
- [x] [예외] `Attendance.TryClaim` — 칸 수 0, 날짜 없는 출석에 2026-12-08로 한 번 받은 뒤 같은 날 다시 받으면 `ClaimedCount`는 1 그대로다
- [x] [예외] `Attendance.TryClaim` — 칸 수 0, 날짜 없는 출석에 2026-12-08로 한 번 받은 뒤 같은 날 다시 받으면 `LastClaimDate`는 2026-12-08 그대로다
- [x] [예외] `Attendance` 생성자 — 칸 수 1, 날짜 없음이면 `ArgumentException`을 던진다
- [x] [예외] `Attendance` 생성자 — 칸 수 0, 날짜 2026-12-08이면 `ArgumentException`을 던진다
- [x] [예외] `Attendance` 생성자 — 칸 수 1, 날짜 없음이면 `ArgumentException`의 메시지에 칸 수 1과 날짜 "없음"이 담긴다 (이미 동작)
- [x] [예외] `Attendance` 생성자 — 칸 수 0, 날짜 2026-12-08이면 `ArgumentException`의 메시지에 칸 수 0과 날짜 2026-12-08이 담긴다 (이미 동작)

## 완료 조건 대조

| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| Given 기록 없는 출석(0칸, 날짜 없음), When 오늘로 `CanClaim`, Then `true`이고 `GetNextDay`는 1 | [정상] `CanClaim` 0칸 → `true`, [정상] `GetNextDay` 0칸 → 1 |
| Given 기록 없는 출석, When 오늘로 `TryClaim`, Then `true`, `ClaimedCount` 1, `LastClaimDate` 오늘 | [정상] `TryClaim` `true`, `ClaimedCount` 1, `LastClaimDate` 2026-12-08, [경계] `TryClaim` 시각 버림 |
| Given 오늘 이미 한 칸 받은 출석, When 같은 날 다시 `TryClaim`, Then `false`이고 상태 그대로 | [예외] `TryClaim` 두 번째 `false`, `ClaimedCount` 그대로, `LastClaimDate` 그대로, [경계] `CanClaim` 같은 날·늦은 시각 `false` |
| Given 칸 수 8 또는 -1, When `Attendance` 생성, Then 예외 | [경계] 생성자 8, -1, [경계] 생성자 8, -1 메시지에 "0~7" |
| Given 칸 수 1 이상인데 날짜 없음(또는 0인데 날짜 있음), When 생성, Then 예외 | [예외] 생성자 1칸·날짜 없음, 0칸·날짜 있음, [예외] 두 경우 메시지에 칸 수와 날짜 |
| 완료 조건 밖(시그니처) | 생성자 3칸 값 담기 2개, 0칸·7칸 경계, `GetClaimedCountInCycle` 3칸·0칸, `SystemClock.Now` |

`AttendanceManager`, `ClaimAttendanceUseCase`, `UI_AttendancePopup`은 싱글톤 MonoBehaviour와 그 위에서 돌아 EditMode에서 `Awake`가 돌지 않는다. 아래 「Play로 확인」에서 확인한다.

## Play로 확인

- [x] Given 오늘 처음 팝업을 열었을 때, When 7칸을 보면, Then 1일차 칸만 '오늘 받을 수 있음'(`ReadyBg`, `Highlight`, `ReadyGlow`, `Sparkle`)으로 보이고 `ClaimButton`이 켜져 있다.
  - 자동 Play 확인(2026-12-08 15:48, 로그인은 코드로 건너뜀): 새 계정으로 GameScene에 들어가 HUD `AttendanceButton` 누름 → 팝업 켜짐, Slot1만 `ReadyBg`·`Highlight`·`Sparkle` 켜짐(Slot1~6 프리팹에는 `ReadyGlow` 자식이 없음, issue-1 설계대로), Slot2~7은 모두 꺼짐, `ClaimButton.interactable`=true, `MessageText`="오늘 출석 보상을 받으세요."
- [x] Given 1일차를 받을 수 있을 때, When `ClaimButton`을 누르면, Then HUD의 젬이 10 늘고, 1일차 칸이 '받음'(`DoneCover`, `Check`)으로 바뀌고, `ClaimButton`이 꺼지고, `MessageText`가 내일 다시 오라는 안내로 바뀌고, 팝업은 열려 있다.
  - 자동 Play 확인(2026-12-08 15:48, 로그인은 코드로 건너뜀): `ClaimButton` 한 번 누름 → HUD 젬 0→10, Slot1 `DoneCover`·`Check` 켜짐·`ReadyBg`·`Highlight`·`Sparkle` 꺼짐, `ClaimButton.interactable`=false, `MessageText`="내일 다시 와서 출석 보상을 받으세요.", 팝업 켜진 채
- [x] Given 오늘 이미 받았을 때, When `ClaimButton`을 빠르게 여러 번 누르면, Then 재화는 한 번만 늘어난다.
  - 자동 Play 확인(2026-12-08 15:49, 로그인은 코드로 건너뜀): 받은 뒤 `ClaimButton`을 5번 연달아 누름(입력 5번 모두 게임에 도착) → 젬 10 그대로(HUD·`CurrencyManager` 모두), Slot1 받음 상태·`ClaimButton` 꺼짐·`MessageText` 그대로

## 자율 루프 STOP

- 시각: 2026-12-08 15:04
- 단계: 완료 조건 검증
- 코드: ac_not_met
- 이유: EditMode 완료 조건 5개 중 3개는 충족, 2개는 부분 충족이다. 「칸 수가 8이거나 -1」과 「칸 수와 날짜가 어긋남」의 생성자 예외 테스트가 예외 종류·값만 보고, 「실패하는 경우」 표가 정한 메시지 내용(`0~7`, 칸 수와 날짜가 어긋났다는 내용)을 확인하지 않는다.
- 지금 상태: 커밋하지 않음. Red 테스트 22개와 Green 구현(`Attendance`, `SystemClock`)이 작업 폴더에 남아 있다. 테스트는 73개 모두 통과한다. `AttendanceManager`의 `Today`·`Get`·`TryClaim`과 `ClaimAttendanceUseCase`는 아직 `NotImplementedException` 껍데기다(EditMode 테스트 대상이 아님).
- 앞 단계 결과: 사전 점검 OK, 시나리오 OK(정상 9, 경계 8, 예외 5), Red OK(구현 없음 22), Green OK(1번째 시도, 73개 통과)
- 더할 시나리오(검증 단계일 때):
  - [ ] [경계] Attendance 생성자 — 칸 수 8, 날짜 2026-12-08이면 ArgumentOutOfRangeException의 메시지에 "0~7"이 담긴다
  - [ ] [경계] Attendance 생성자 — 칸 수 -1, 날짜 없음이면 ArgumentOutOfRangeException의 메시지에 "0~7"이 담긴다
  - [ ] [예외] Attendance 생성자 — 칸 수 1, 날짜 없음이면 ArgumentException의 메시지에 칸 수 1과 날짜 "없음"이 담긴다
  - [ ] [예외] Attendance 생성자 — 칸 수 0, 날짜 2026-12-08이면 ArgumentException의 메시지에 칸 수 0과 날짜 2026-12-08이 담긴다
- 재개: 2026-12-08 사람의 요청으로 위 시나리오 4개를 「테스트 시나리오」에 더하고 Red부터 다시 진행했다.
- Red 재실행: 새 테스트 4개가 처음부터 통과했다. 1차 Green에서 메시지까지 구현했고 테스트만 빠져 있었으므로 4개 시나리오를 (이미 동작)으로 표시하고 Green을 건너뛰었다.
