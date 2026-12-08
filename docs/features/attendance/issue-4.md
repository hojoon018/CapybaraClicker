# 이슈 4. 날짜가 바뀌면 다음 칸 받기와 7칸 주기

> 출처: [issues.md](issues.md) 이슈 4, [PRD](prd.md), [확정 스펙](spec-fixed.md)

## 시그니처 (승인됨)

이 이슈는 새 클래스와 새 공개 멤버를 만들지 않는다. 이슈 2에서 정한 `Attendance`의 날짜 판정 동작만 마무리한다.

### 파일 자리

| 파일 | 계층 | 상태 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` | 4.Domain | 고침(날짜 판정 동작) |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs` | 4.Domain | 앞 이슈에서 정함 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | 1.UI | 앞 이슈에서 정함(두 값으로만 그리는지 확인만 한다) |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | 3.Manager | 앞 이슈에서 정함 |
| `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` | 테스트 | 고침(시나리오 추가) |

### 선언

선언(이름, 매개변수, 반환 타입)은 이슈 2와 같다. 바뀌는 것은 아래 동작 규칙뿐이다.

```csharp
// 한 계정의 출석 상태(받은 칸 수, 마지막으로 받은 날짜)와 하루 한 번 받기 규칙을 가진 엔티티. 시계를 모른다.
public class Attendance : IReadOnlyAttendance
{
    public bool CanClaim(DateTime today);               // 고침: 시계 되돌림이면 false
    public int GetClaimedCountInCycle(DateTime today);  // 고침: 7칸 주기가 끝난 다음 날부터는 0
    public int GetNextDay(DateTime today);              // 고침: GetClaimedCountInCycle(today) + 1
    public bool TryClaim(DateTime today);               // 고침: 주기가 끝났으면 1로 다시 시작
}
```

- 날짜: `today`는 `.Date`만 쓴다. `LastClaimDate`는 이미 날짜만 담는다.
- `CanClaim(today)`: `LastClaimDate`가 `null`이면 `true`. 아니면 `today.Date > LastClaimDate`일 때만 `true`(같은 날과 시계 되돌림은 `false`).
- `GetClaimedCountInCycle(today)`: `ClaimedCount`가 7이고 `today.Date > LastClaimDate`이면 0, 나머지는 `ClaimedCount`.
- `GetNextDay(today)`: `GetClaimedCountInCycle(today) + 1`. 호출하는 쪽은 `CanClaim(today)`가 `true`일 때만 쓴다(그때 값은 1~7). 7칸을 받은 같은 날처럼 받을 수 없을 때의 값은 정하지 않는다.
- `TryClaim(today)`: `CanClaim(today)`가 `true`면 `ClaimedCount = GetClaimedCountInCycle(today) + 1`, `LastClaimDate = today.Date`. 아니면 `false`이고 상태 그대로.
- 매니저 `TryClaim`은 `CanClaim`을 먼저 확인한 뒤 `GetNextDay`를 부르므로 고치지 않는다. 팝업은 이미 `GetClaimedCountInCycle(today)`와 `CanClaim(today)` 두 값으로만 7칸을 그리므로 고치지 않고 확인만 한다.

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `Attendance.CanClaim` | `today.Date`가 `LastClaimDate`보다 이전(시계 되돌림) | `false` |
| | `today.Date`가 `LastClaimDate`보다 뒤(다음 날, 며칠 뒤) | `true` |
| `Attendance.TryClaim` | 시계 되돌림 | `false`, `ClaimedCount`·`LastClaimDate`는 그대로 |
| | `ClaimedCount`가 7이고 `today.Date`가 그보다 뒤 | `true`, `ClaimedCount`는 1, `LastClaimDate`는 `today.Date` |
| | `ClaimedCount`가 7이고 같은 날 | `false`, 상태 그대로 |

새 예외와 예외 메시지는 없다.

### 스펙과 다른 점

없음.

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`

공통 준비: 엔티티는 `new Attendance(count, date)`로 만든다. 가짜 시계는 쓰지 않는다. "오늘"은 2026-12-08이고, 어제는 2026-12-07, 내일은 2026-12-09, 5일 전은 2026-12-03이다.

### 정상

- [x] [정상] `Attendance.TryClaim` — 칸 수 1, 날짜 2026-12-07(어제)인 출석에 2026-12-08로 받으면 `true`를 돌려준다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — 칸 수 1, 날짜 2026-12-07인 출석에 2026-12-08로 받으면 `ClaimedCount`는 2가 된다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — 칸 수 1, 날짜 2026-12-07인 출석에 2026-12-08로 받으면 `LastClaimDate`는 2026-12-08이 된다 (이미 동작)
- [x] [정상] `Attendance.CanClaim` — 칸 수 1, 날짜 2026-12-07인 출석에 2026-12-08로 물으면 `true`다 (이미 동작)
- [x] [정상] `Attendance.GetNextDay` — 칸 수 2, 날짜 2026-12-03(5일 전)인 출석에 2026-12-08로 물으면 3이다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — 칸 수 2, 날짜 2026-12-03인 출석에 2026-12-08로 받으면 `true`를 돌려준다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — 칸 수 2, 날짜 2026-12-03인 출석에 2026-12-08로 받으면 `ClaimedCount`는 3이 된다 (이미 동작)
- [x] [정상] `Attendance.GetClaimedCountInCycle` — 칸 수 7, 날짜 2026-12-08인 출석에 같은 날 2026-12-08로 물으면 7이다 (이미 동작)
- [x] [정상] `Attendance.CanClaim` — 칸 수 7, 날짜 2026-12-08인 출석에 같은 날 2026-12-08로 물으면 `false`다 (이미 동작)
- [x] [정상] `Attendance.GetClaimedCountInCycle` — 칸 수 7, 날짜 2026-12-07(어제)인 출석에 2026-12-08로 물으면 0이다
- [x] [정상] `Attendance.GetNextDay` — 칸 수 7, 날짜 2026-12-07인 출석에 2026-12-08로 물으면 1이다
- [x] [정상] `Attendance.CanClaim` — 칸 수 7, 날짜 2026-12-07인 출석에 2026-12-08로 물으면 `true`다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — 칸 수 7, 날짜 2026-12-07인 출석에 2026-12-08로 받으면 `true`를 돌려준다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — 칸 수 7, 날짜 2026-12-07인 출석에 2026-12-08로 받으면 `ClaimedCount`는 1이 된다
- [x] [정상] `Attendance.TryClaim` — 칸 수 7, 날짜 2026-12-07인 출석에 2026-12-08로 받으면 `LastClaimDate`는 2026-12-08이 된다 (이미 동작)

### 경계

- [x] [경계] `Attendance.CanClaim` — 칸 수 1, 날짜 2026-12-09(내일, 하루 되돌림)인 출석에 2026-12-08로 물으면 `false`다
- [x] [경계] `Attendance.CanClaim` — 칸 수 1, 날짜 2026-12-08인 출석에 전날 늦은 시각 2026-12-07 23:59:59로 물으면 `false`다
- [x] [경계] `Attendance.CanClaim` — 칸 수 1, 날짜 2026-12-08인 출석에 다음 날 자정 2026-12-09 00:00:00으로 물으면 `true`다 (이미 동작)
- [x] [경계] `Attendance.GetClaimedCountInCycle` — 칸 수 7, 날짜 2026-12-08인 출석에 다음 날 자정 2026-12-09 00:00:00으로 물으면 0이다
- [x] [경계] `Attendance.GetClaimedCountInCycle` — 칸 수 7, 날짜 2026-12-08인 출석에 같은 날 늦은 시각 2026-12-08 23:59:59로 물으면 7이다 (이미 동작)
- [x] [경계] `Attendance.GetClaimedCountInCycle` — 칸 수 7, 날짜 2026-12-03(며칠 전)인 출석에 2026-12-08로 물으면 0이다
- [x] [경계] `Attendance.GetNextDay` — 칸 수 7, 날짜 2026-12-03인 출석에 2026-12-08로 물으면 1이다
- [x] [경계] `Attendance.GetClaimedCountInCycle` — 칸 수 7, 날짜 2026-12-09(오늘보다 뒤, 시계 되돌림)인 출석에 2026-12-08로 물으면 7이다 (이미 동작)
- [x] [경계] `Attendance.GetClaimedCountInCycle` — 칸 수 6(7보다 하나 적음), 날짜 2026-12-07인 출석에 2026-12-08로 물으면 6이다 (이미 동작)
- [x] [경계] `Attendance.GetNextDay` — 칸 수 6, 날짜 2026-12-07인 출석에 2026-12-08로 물으면 7이다 (이미 동작)
- [x] [경계] `Attendance.TryClaim` — 칸 수 6, 날짜 2026-12-07인 출석에 2026-12-08로 받으면 `ClaimedCount`는 7이 된다 (이미 동작)

### 예외

- [x] [예외] `Attendance.TryClaim` — 칸 수 1, 날짜 2026-12-09(시계 되돌림)인 출석에 2026-12-08로 받으면 `false`를 돌려준다
- [x] [예외] `Attendance.TryClaim` — 칸 수 1, 날짜 2026-12-09인 출석에 2026-12-08로 받으면 `ClaimedCount`는 1 그대로다
- [x] [예외] `Attendance.TryClaim` — 칸 수 1, 날짜 2026-12-09인 출석에 2026-12-08로 받으면 `LastClaimDate`는 2026-12-09 그대로다
- [x] [예외] `Attendance.TryClaim` — 칸 수 7, 날짜 2026-12-09(시계 되돌림)인 출석에 2026-12-08로 받으면 `false`를 돌려준다
- [x] [예외] `Attendance.TryClaim` — 칸 수 7, 날짜 2026-12-09인 출석에 2026-12-08로 받으면 `ClaimedCount`는 7 그대로다
- [x] [예외] `Attendance.TryClaim` — 칸 수 7, 날짜 2026-12-08인 출석에 같은 날 2026-12-08로 받으면 `false`를 돌려준다 (이미 동작)
- [x] [예외] `Attendance.TryClaim` — 칸 수 7, 날짜 2026-12-08인 출석에 같은 날 2026-12-08로 받으면 `ClaimedCount`는 7 그대로다 (이미 동작)

## 완료 조건 대조

| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| Given 어제 1일차를 받은 출석, When 오늘 `TryClaim`, Then 성공하고 `ClaimedCount` 2 | [정상] `TryClaim` 어제 1칸 → `true`, `ClaimedCount` 2, `LastClaimDate` 2026-12-08, [정상] `CanClaim` 어제 1칸 → `true`, [경계] `CanClaim` 다음 날 자정 → `true` |
| Given 5일 전 2일차까지 받은 출석, When 오늘 `GetNextDay`, Then 3 (누적형) | [정상] `GetNextDay` 2칸·5일 전 → 3, [정상] `TryClaim` 2칸·5일 전 → `true`, `ClaimedCount` 3 |
| Given `LastClaimDate`가 오늘보다 뒤(시계 되돌림), When 오늘 `CanClaim`, Then `false`이고 `TryClaim`도 실패 | [경계] `CanClaim` 내일 날짜 → `false`, [경계] `CanClaim` 전날 23:59:59 → `false`, [예외] `TryClaim` 1칸·내일 날짜 → `false`, `ClaimedCount` 1 그대로, `LastClaimDate` 그대로, [예외] `TryClaim` 7칸·내일 날짜 → `false`, `ClaimedCount` 7 그대로 |
| Given 오늘 7일차를 받은 출석, When 같은 날 `GetClaimedCountInCycle`과 `CanClaim`, Then 7과 `false` | [정상] `GetClaimedCountInCycle` 7칸·같은 날 → 7, [정상] `CanClaim` 7칸·같은 날 → `false`, [경계] 같은 날 23:59:59 → 7, [예외] `TryClaim` 7칸·같은 날 → `false`, `ClaimedCount` 7 그대로 |
| Given 어제 7일차를 받은 출석, When 오늘 `GetClaimedCountInCycle`과 `GetNextDay`, Then 0과 1 | [정상] `GetClaimedCountInCycle` 7칸·어제 → 0, [정상] `GetNextDay` 7칸·어제 → 1, [정상] `CanClaim` 7칸·어제 → `true`, [경계] 다음 날 자정 → 0, [경계] 7칸·며칠 전 → 0과 1, [경계] 6칸 → 6과 7, [경계] 7칸·오늘보다 뒤 날짜 → 7 |
| Given 어제 7일차를 받은 출석, When 오늘 `TryClaim`, Then 성공하고 `ClaimedCount` 1, `LastClaimDate` 오늘 | [정상] `TryClaim` 7칸·어제 → `true`, `ClaimedCount` 1, `LastClaimDate` 2026-12-08, [경계] `TryClaim` 6칸 → `ClaimedCount` 7 |

`AttendanceManager`와 `UI_AttendancePopup`은 싱글톤 MonoBehaviour라 EditMode에서 `Awake`가 돌지 않는다. 팝업이 `GetClaimedCountInCycle(today)`와 `CanClaim(today)` 두 값으로만 7칸을 그리는지는 코드를 읽어 확인하고, 화면 모습은 아래 「Play로 확인」에서 확인한다.

## Play로 확인

- [x] Given 오늘 1일차를 받고 Play를 멈췄을 때, When PC 날짜를 다음 날로 바꾸고 다시 Play해 팝업을 열면, Then 1일차는 '받음', 2일차는 '오늘 받을 수 있음'으로 보이고, 받으면 젬이 20 는다.
  - 자동 Play 확인(2026-12-08 18:25, 시계는 Play 중 가짜 IClock으로 바꿈): 새 계정으로 로그인해 실제 날짜(2026-12-08)에 `ClaimButton`으로 1일차 받음(젬 0→10) → Play를 멈췄다가 다시 Play·같은 계정으로 로그인(팝업은 닫힌 채 시작) → 가짜 시계를 2026-12-09 10:00으로 바꾸고 Unity 포커스를 뺐다가 되돌림 → `AttendanceButton`으로 팝업을 열자 Slot1 '받음', Slot2 '받을 수 있음', 나머지 빈칸, `ClaimButton` interactable true → `ClaimButton`을 누르자 Slot2 '받음', 젬 10→30(+20), `ClaimButton` 꺼짐
- [x] Given 2일차까지 받았을 때, When 다음 날 3일차를 받으면, Then HUD의 골드가 1,000,000 는다.
  - 자동 Play 확인(2026-12-08 18:25, 시계는 Play 중 가짜 IClock으로 바꿈): 가짜 시계를 2026-12-10 10:00으로 바꾸고 포커스를 뺐다가 되돌림(Slot3 '받을 수 있음') → `ClaimButton`을 누르자 `CurrencyManager` 골드 91→1,000,094(약 4초 사이 오리 자동 공격 +3 포함, 출석 보상 +1,000,000), HUD 골드 표기 1.00M
- [x] Given 7일차까지 받은 날일 때, When 팝업을 열면, Then 7칸 모두 '받음'이고 `ClaimButton`이 꺼져 있다.
  - 자동 Play 확인(2026-12-08 18:25, 시계는 Play 중 가짜 IClock으로 바꿈): 가짜 시계를 2026-12-11·12·13·14로 하루씩 넘기며 매번 포커스를 뺐다가 되돌리고 `ClaimButton`으로 4~7일차를 받음(젬 30→80→180→680→1,680) → 2026-12-14에 `CloseButton`으로 닫고 `AttendanceButton`으로 다시 열자 Slot1~7 모두 '받음', `ClaimButton` interactable false, 안내 글 「내일 다시 와서 출석 보상을 받으세요.」
- [x] Given 7일차까지 받은 다음 날일 때, When 팝업을 열면, Then 7칸이 모두 비어 있고 1일차만 '오늘 받을 수 있음'으로 보인다.
  - 자동 Play 확인(2026-12-08 18:25, 시계는 Play 중 가짜 IClock으로 바꿈): 팝업을 닫고 가짜 시계를 2026-12-15 10:00으로 바꾼 뒤 포커스를 뺐다가 되돌림 → `AttendanceButton`으로 열자 Slot1만 '받을 수 있음', Slot2~7은 '받음'도 '받을 수 있음'도 아닌 빈칸, `ClaimButton` interactable true
- [x] Given 오늘 받은 뒤 PC 날짜를 어제로 되돌렸을 때, When 팝업을 열면, Then 받을 수 있는 칸이 없고 `ClaimButton`이 꺼져 있다.
  - 자동 Play 확인(2026-12-08 18:25, 시계는 Play 중 가짜 IClock으로 바꿈): 2026-12-15에 새 주기 1일차를 받고(젬 1,680→1,690) `CloseButton`으로 닫음 → 가짜 시계를 2026-12-14 10:00(어제)으로 되돌리고 포커스를 뺐다가 되돌림 → `AttendanceButton`으로 열자 Slot1 '받음', 나머지 빈칸으로 '받을 수 있음' 칸 없음, `ClaimButton` interactable false
  - 자동 Play 스모크(2026-12-08 16:12): 새 계정으로 로그인해 팝업을 열었을 때 1일차만 "받을 수 있음"이었고(ClaimButton 켜짐), 받자 1일차가 "받음"이 되고 ClaimButton이 꺼졌으며 젬이 0에서 10으로 늘었다. Console에 게임 코드 오류는 없었다. 위 5개 조건은 PC 날짜를 바꿔야 해서 확인하지 않았다(수동).
