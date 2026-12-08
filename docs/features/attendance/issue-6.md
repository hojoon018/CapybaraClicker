# 이슈 6. 게임을 켜 둔 채 자정 넘기기

> 출처: [issues.md](issues.md) 이슈 6, [PRD](prd.md) ADR-6, [확정 스펙](spec-fixed.md)

## 시그니처 (승인됨)

「다음 자정까지 남은 시간」 계산은 EditMode에서 확인할 수 있도록 4.Domain `Attendance`의 순수 정적 메서드로 둔다(`now`를 인자로 받는다). 매니저는 `IClock.Now`를 이 메서드에 넘겨 다음 자정을 예약하고, 그때와 포그라운드로 돌아올 때 `OnAttendanceChanged`를 한 번 쏜다. UI는 이슈 2·5의 구독을 그대로 쓰므로 고치지 않는다.

### 파일 자리

| 파일 | 계층 | 상태 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` | 4.Domain | 고침(`GetTimeUntilNextMidnight` 더함) |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | 3.Manager | 고침(자정 예약, `OnApplicationFocus`) |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IClock.cs` | 4.Domain | 앞 이슈에서 정함(`Now`) |
| `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` | 1.UI | 앞 이슈에서 정함(이슈 5의 `OnAttendanceChanged` 구독으로 `RedDot`을 다시 그리는지 확인만 한다) |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | 1.UI | 앞 이슈에서 정함(이슈 2의 `OnAttendanceChanged` 구독으로 다시 그리는지 확인만 한다) |
| `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` | 테스트 | 고침(시나리오 추가) |

### 선언

```csharp
// 한 계정의 출석 상태(받은 칸 수, 마지막으로 받은 날짜)와 하루 한 번 받기 규칙을 가진 엔티티. 시계를 모른다.
public class Attendance : IReadOnlyAttendance
{
    // 새로 더함: now에서 다음 자정(now.Date의 다음 날 00:00:00)까지 남은 시간.
    // now가 정확히 자정이면 0이 아니라 24시간이다.
    public static TimeSpan GetTimeUntilNextMidnight(DateTime now);
}
```

```csharp
// 보상 테이블, 출석 엔티티, 시계, 저장소를 들고 수령을 받아 저장하고 알리는 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private Coroutine _midnightRoutine;                 // 새로 더함: 예약 중인 자정 알림

    private void Start();                               // 새로 더함: 로그인한 계정이 있으면 자정 알림을 예약한다
    private void OnApplicationFocus(bool hasFocus);     // 새로 더함: 돌아오면(hasFocus true) 예약을 다시 하고 한 번 알린다
    private IEnumerator NotifyAtMidnight();             // 새로 더함: GetTimeUntilNextMidnight(_clock.Now)만큼 기다렸다 OnAttendanceChanged를 쏘고 다시 기다린다

    public event Action OnAttendanceChanged;            // 앞 이슈에서 정함
    public DateTime Today { get; }                      // 앞 이슈에서 정함
}
```

- 기다리기: `WaitForSecondsRealtime`으로 기다린다(`Time.timeScale`과 상관없다).
- 다시 예약: `_midnightRoutine`이 있으면 `StopCoroutine`으로 멈춘 뒤 새로 시작한다. 예약은 하나만 돈다.
- 팝업을 저절로 열지 않는다. 매니저는 알리기만 하고, `RedDot`과 열린 팝업이 이벤트를 받아 스스로 다시 그린다.

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `Attendance.GetTimeUntilNextMidnight` | `now`가 정확히 자정(시각 00:00:00) | `TimeSpan.FromHours(24)` (0이 아니다) |
| | `now`의 다음 날이 `DateTime`이 담을 수 있는 범위 밖(9999-12-31) | `ArgumentOutOfRangeException` (`DateTime.AddDays`가 던지는 것 그대로) |
| `AttendanceManager.Start` | 로그인한 이메일이 없어 로그인 씬으로 가는 중(`_repository`가 `null`) | 예약하지 않는다 |
| `AttendanceManager.OnApplicationFocus` | `hasFocus`가 `false` | 아무것도 하지 않는다 |
| | 로그인한 이메일이 없음(`_repository`가 `null`) | 예약과 알림을 건너뛴다 |

### 스펙과 다른 점

- `Attendance.GetTimeUntilNextMidnight(DateTime now)`(public static, `TimeSpan` 반환): 스펙·PRD ADR-6·`issues.md`에는 「다음 자정까지 남은 시간을 계산한다」만 있고 자리와 이름이 없다. 루프 진행자가 정함(사람이 맡긴 결정). EditMode에서 확인하려면 MonoBehaviour 밖의 순수 메서드여야 하고, 날짜 규칙을 가진 4.Domain `Attendance`에 두는 것이 작업 범위에 맞는 가장 단순한 자리다.
- `AttendanceManager`의 `_midnightRoutine`, `Start`, `OnApplicationFocus`, `NotifyAtMidnight`: 모두 private이라 공개 멤버는 늘지 않는다. 루프 진행자가 정함(작업 범위의 「자정 예약」, 「`OnApplicationFocus`」를 가장 단순한 이름으로 옮김). EditMode 대상이 아니다.

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`

### 정상
- [x] [정상] Attendance.GetTimeUntilNextMidnight — now가 2026-12-08 23:59:30이면 30초를 돌려준다
- [x] [정상] Attendance.GetTimeUntilNextMidnight — now가 2026-12-08 12:00:00이면 12시간을 돌려준다
- [x] [정상] Attendance.GetTimeUntilNextMidnight — now가 2026-12-08 00:00:01이면 23시간 59분 59초를 돌려준다

### 경계
- [x] [경계] Attendance.GetTimeUntilNextMidnight — now가 정확히 자정 2026-12-09 00:00:00이면 24시간을 돌려준다(0이 아니다)
- [x] [경계] Attendance.GetTimeUntilNextMidnight — now가 2026-12-08 23:59:59이면 1초를 돌려준다
- [x] [경계] Attendance.GetTimeUntilNextMidnight — now가 해가 바뀌기 직전 2026-12-31 23:00:00이면 1시간을 돌려준다

### 예외
- [x] [예외] Attendance.GetTimeUntilNextMidnight — now가 9999-12-31 23:00:00이라 다음 자정이 DateTime 범위 밖이면 ArgumentOutOfRangeException을 던진다

## 완료 조건 대조

| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| 지금이 2026-12-08 23:59:30이면 다음 자정까지 30초 | [정상] now가 2026-12-08 23:59:30이면 30초 |
| 지금이 정확히 자정(2026-12-09 00:00:00)이면 24시간(0이 아님) | [경계] now가 정확히 자정 2026-12-09 00:00:00이면 24시간 |
| 완료 조건 밖(시그니처) | [정상] 12:00:00이면 12시간, [정상] 00:00:01이면 23시간 59분 59초, [경계] 23:59:59이면 1초, [경계] 2026-12-31 23:00:00이면 1시간, [예외] 9999-12-31이면 ArgumentOutOfRangeException |

## Play로 확인

- [x] Given 오늘 받은 뒤 팝업을 열어 둔 채, When PC 시계가 자정을 넘기면, Then 팝업의 다음 칸이 '오늘 받을 수 있음'으로 바뀌고, `ClaimButton`이 켜지고, `RedDot`이 켜진다.
  - 자동 Play 확인(2026-12-08 18:20, 시계는 Play 중 가짜 IClock으로 바꿈): 새 계정으로 로그인 → 자동으로 열린 팝업에서 `ClaimButton`을 눌러 1일차 받음(팝업 열린 채) → 가짜 시계를 2026-12-08 23:59:50으로 바꾸고 Unity 창 포커스를 뺐다가 되돌림 → 가짜 시계가 2026-12-09 00:00:05일 때 팝업은 열린 채, Slot2가 받을 수 있음, `ClaimButton` interactable true, `RedDot` 켜짐, 안내 글 「오늘 출석 보상을 받으세요.」
- [x] Given 오늘 받은 뒤 팝업을 닫아 둔 채, When 자정이 지나면, Then `RedDot`만 켜지고 팝업은 열리지 않는다.
  - 자동 Play 확인(2026-12-08 18:20, 시계는 Play 중 가짜 IClock으로 바꿈): 2일차를 받고 `CloseButton`으로 닫음(`RedDot` 꺼짐) → 가짜 시계를 2026-12-09 23:59:50으로 바꾸고 포커스를 뺐다가 되돌림 → 되돌린 직후에는 `RedDot` 꺼진 채였고, 약 3.5초 뒤(가짜 자정 무렵) `RedDot`이 켜짐, 팝업은 닫힌 채(activeInHierarchy false)
- [x] Given 오늘 받은 뒤 앱을 백그라운드로 보냈을 때, When PC 날짜를 다음 날로 바꾸고 앱으로 돌아오면, Then `RedDot`이 켜진다.
  - 자동 Play 확인(2026-12-08 18:20, 시계는 Play 중 가짜 IClock으로 바꿈): `AttendanceButton`으로 팝업을 열어 3일차를 받고 `CloseButton`으로 닫음 → 다른 창을 맨 앞으로 보낸 상태(Application.isFocused false)에서 가짜 시계를 2026-12-11 09:00:00으로 바꿈(이때 `RedDot` 꺼진 채) → Unity 창으로 돌아오자 `RedDot` 켜짐, 팝업은 닫힌 채
