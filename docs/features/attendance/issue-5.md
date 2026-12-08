# 이슈 5. 레드닷과 게임 진입 시 자동 열기

> 출처: [issues.md](issues.md) 이슈 5, [PRD](prd.md), [확정 스펙](spec-fixed.md)

## 시그니처 (승인됨)

이 이슈는 도메인·매니저·유스케이스를 건드리지 않는다. 새 클래스도 없다. 1.UI의 두 클래스에서 구독과 그리기만 더한다. 판정(오늘 받을 수 있는지)은 이슈 2·4의 `IReadOnlyAttendance.CanClaim(today)`를 그대로 쓴다.

### 파일 자리

| 파일 | 계층 | 상태 |
| --- | --- | --- |
| `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` | 1.UI | 고침(`RedDot` 칸, 구독, 그리기) |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | 1.UI | 고침(진입 시 자동 열기) |
| `Assets/02_Prefab/UI/HUD.prefab` | 프리팹 | 고침(Unity Editor: `UI_AttendanceButton`의 `_redDot`에 `RedDot` 연결) |
| `Assets/00_Scene/GameScene.unity` | 씬 | 고침(Unity Editor, 아래 「화면 연결 때 볼 점」 참고) |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | 3.Manager | 앞 이슈에서 정함(`Today`, `Get()`, `OnAttendanceChanged`를 읽기만 한다) |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs` | 4.Domain | 앞 이슈에서 정함(`CanClaim(today)`) |
| `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` | 2.UseCase | 앞 이슈에서 정함(`CanExecute()`) |

### 선언

```csharp
// HUD의 출석 버튼. 누르면 출석 팝업을 열고, 오늘 받을 보상이 있으면 RedDot을 켠다.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;                  // 앞 이슈에서 정함: AttendanceButton
    [SerializeField] private UI_AttendancePopup _popup;       // 앞 이슈에서 정함: 씬의 팝업 인스턴스
    [SerializeField] private GameObject _redDot;              // 새로 더함: 자식 RedDot. 프리팹에서는 꺼져 있다

    private void Awake();             // 고침: _redDot이 비었어도 어느 칸인지 Debug.LogError로 알린다
    private void Start();             // 고침: OnAttendanceChanged 구독 + Refresh() 한 번
    private void OnDestroy();         // 고침: AttendanceManager.Instance가 남아 있으면 구독 해제
    private void Refresh();           // 새로 더함: _redDot.SetActive(attendance.CanClaim(manager.Today))
}
```

```csharp
// 출석 팝업. 이슈 5에서 고치는 것은 Start뿐이다. 멤버 선언은 이슈 1·2와 같다.
public class UI_AttendancePopup : MonoBehaviour
{
    private void Start();   // 고침: 처음 그린 뒤, 오늘 받을 수 없으면 Close()로 닫는다(받을 수 있으면 열린 채로 둔다)

    public void Open();     // 앞 이슈에서 정함
    public void Close();    // 앞 이슈에서 정함
}
```

- 이름 근거
  - `_redDot`: 스펙·PRD·이슈의 자식 이름 `RedDot`과 `.claude/rules`·`CLAUDE.md`의 `[SerializeField] private _camelCase` 규칙. 켜고 끄기만 하므로 `_claimableObjects`처럼 `GameObject`로 둔다. HUD 프리팹의 `RedDot`은 `Image`가 붙은 꺼진 자식이다.
  - `Refresh`: 같은 폴더의 `UI_AttendancePopup.Refresh`, `CLAUDE.md`의 `UI_Currency.Refresh`와 같은 이름. `private`이라 공개 멤버는 늘지 않는다.
- 구독 규칙 (`CLAUDE.md`, `outgame.md`, 이슈 5 작업 범위)
  - `UI_AttendanceButton`은 `Start`에서 `AttendanceManager.Instance.OnAttendanceChanged += Refresh`로 구독하고 처음 값을 `Refresh()`로 한 번 그린다. `Update`로 매 프레임 갱신하지 않는다.
  - `OnDestroy`에서 `AttendanceManager.Instance != null`을 확인한 뒤 `-= Refresh`로 해제한다. 기존 `_button` 구독 해제는 그대로 둔다.
  - `Start`에서 매니저가 없으면 `UI_AttendancePopup.Refresh`처럼 구독과 그리기를 건너뛴다.
- 그리는 값: `Refresh`는 `UI_AttendancePopup.Refresh`와 같이 `manager.Get().CanClaim(manager.Today)` 하나만 읽는다. 매니저는 UI를 모르고, UI는 상태를 바꾸지 않는다.
- 자동 열기: `UI_AttendancePopup.Start`가 `Refresh()` 뒤에 `_claimUseCase.CanExecute()`(= 오늘 받을 수 있는지)가 `false`면 `Close()`를 부른다. `true`면 아무것도 하지 않아 열린 채로 남는다. 새 공개 멤버는 없다.
- 레드닷과 팝업은 따로 움직인다: 팝업을 받지 않고 닫아도 `RedDot`은 켜져 있고, 수령하면 `OnAttendanceChanged`로 `RedDot`이 바로 꺼진다(이슈 2에서 이미 쏘는 이벤트를 쓴다).

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `UI_AttendanceButton.Awake` | `_button`, `_popup`, `_redDot` 중 하나가 비어 있음 | `Debug.LogError`로 어느 오브젝트의 어느 칸인지 알린다 (앞 이슈 UI `Awake`와 같은 방식) |
| `UI_AttendanceButton.Start` / `Refresh` | `AttendanceManager.Instance`가 없음 | 구독과 그리기를 건너뛴다 |
| `UI_AttendanceButton.OnDestroy` | `AttendanceManager.Instance`가 없음 | 구독 해제를 건너뛴다 |
| `UI_AttendancePopup.Start` | 오늘 받을 수 없음(이미 받음, 시계 되돌림 포함) | `Close()`로 닫는다 |
| | 오늘 받을 수 있음 | 열린 채로 둔다 |

새 예외와 예외 메시지는 없다.

### 스펙과 다른 점

- 새 공개 멤버와 새 클래스는 없다. `[SerializeField] private _redDot`과 `private Refresh`만 더한다.
- 확인할 점(화면 연결 단계): `UI_AttendancePopup` 인스턴스는 지금 GameScene에서 꺼진 채로 시작한다(`m_IsActive: 0`, 이슈 1). 꺼진 오브젝트는 `Start`가 돌지 않으므로, 「게임에 들어와 처음 시작할 때」 팝업이 스스로 열린 채로 시작하려면 씬에서 팝업 인스턴스를 켜 둔 채로 시작해야 한다. 그러면 `Start`가 받을 수 없을 때 닫는다. 이 씬 수정은 Unity Editor에서 하고, 이슈 5의 작업 범위(「팝업: 게임에 들어와 처음 시작할 때, 오늘 받을 수 있으면 열린 채로 시작한다」)를 따른 것이다. 켜 둔 채 시작하면 이슈 1의 「씬에서는 꺼진 채로 시작한다」가 「받을 수 없으면 `Start`에서 닫는다」로 바뀌는 점도 함께 기록한다.

## 테스트 시나리오

없음. 이슈의 EditMode 완료 조건이 「없음」이다. `UI_AttendanceButton`과 `UI_AttendancePopup`은 MonoBehaviour라 EditMode에서 `Awake`·`Start`가 돌지 않고, 판정(오늘 받을 수 있는지)은 이슈 2와 4의 `Attendance` 테스트가 확인한다.

## 완료 조건 대조

| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| 없음 | 없음 |

## Play로 확인

- [x] Given 오늘 아직 받지 않은 계정일 때, When 로그인해 게임에 들어오면, Then 출석 팝업이 저절로 열려 있고 `RedDot`이 켜져 있다.
  - 자동 Play 확인(2026-12-08 16:12, 로그인 입력은 코드로 넣음): LoginScene에서 새 계정 autoloop-attendance-5-202612081611@test.local 가입 버튼(LoginButton)만 눌러 GameScene 진입, AttendanceButton은 누르지 않음 → 진입 직후 팝업 activeInHierarchy=True, RedDot 켜짐, HUD 정상(스크린샷 c1_A_entered.png)
- [x] Given 오늘 이미 받은 계정일 때, When 로그인해 게임에 들어오면, Then 팝업이 열리지 않고 `RedDot`이 꺼져 있다.
  - 자동 Play 확인(2026-12-08 16:12, 로그인 입력은 코드로 넣음): 1일차를 받은 같은 계정으로 Play를 멈췄다 다시 로그인해 GameScene 진입 → 팝업 activeInHierarchy=False, RedDot 꺼짐(c2_A_relogin.png)
- [x] Given 자동으로 열린 팝업에서, When 보상을 받으면, Then `RedDot`이 바로 꺼진다.
  - 자동 Play 확인(2026-12-08 16:12, 로그인 입력은 코드로 넣음): 자동으로 열린 팝업의 ClaimButton을 화면 좌표로 눌러 받음 → 누른 직후 RedDot 꺼짐, ClaimButton 비활성(c3_A_claimed.png)
- [x] Given 받지 않은 채 팝업을 닫았을 때, When HUD를 보면, Then `RedDot`이 켜져 있다.
  - 자동 Play 확인(2026-12-08 16:12, 로그인 입력은 코드로 넣음): 새 계정 autoloop-attendance-5-202612081611-b@test.local로 진입해 자동으로 열린 팝업의 CloseButton을 화면 좌표로 누름 → 팝업 activeInHierarchy=False, RedDot 켜짐(c4_B_closed.png)
