# 출석체크 이슈

> 기준 문서: [PRD](prd.md), [확정 스펙](spec-fixed.md)
>
> 수직 슬라이싱 원칙으로 나눴다. 이슈 하나를 끝낼 때마다 화면에서 보여 줄 수 있는 동작이 하나씩 늘어난다. 이슈는 앞 이슈의 결과를 쓰는 순서로 놓았다.
>
> 완료 조건은 Given-When-Then 형식이다. **EditMode**는 EditMode 테스트로 확인하고, **Play로 확인**은 Unity에서 Play로 확인한다.

## 순서 한눈에 보기

| # | 이슈 | 보여 줄 수 있는 동작 | 관련 |
| --- | --- | --- | --- |
| 1 | 출석 팝업 열고 닫기, 보상 7칸 그리기 | HUD 버튼을 누르면 확정 보상이 적힌 7칸 팝업이 열리고 닫힌다 | US-2, ADR-3, ADR-9 |
| 2 | 오늘 보상 받기 | 수령 버튼을 누르면 재화가 늘고 칸이 '받음'이 된다. 같은 날 두 번은 받지 못한다 | US-4, US-8, ADR-5, ADR-8 |
| 3 | 계정별 출석 저장 | 게임을 다시 켜도 받은 칸이 남고, 다른 계정은 따로 센다 | ADR-4 |
| 4 | 날짜가 바뀌면 다음 칸 받기와 7칸 주기 | 다음 날 다음 칸을 받고, 빠진 날이 있어도 이어서 받고, 7칸 뒤에는 1일차로 돌아간다 | US-5, US-6, US-8, ADR-1, ADR-2, ADR-7 |
| 5 | 레드닷과 게임 진입 시 자동 열기 | 받을 보상이 있으면 레드닷이 켜지고, 게임에 들어오면 팝업이 저절로 열린다 | US-1, US-3 |
| 6 | 게임을 켜 둔 채 자정 넘기기 | 자정이 지나면 레드닷과 열린 팝업이 새 날짜로 다시 그려진다 | US-7, ADR-6 |
| 7 | 수령 연출 | 받는 순간 `Confetti`와 `FxRays`가 잠깐 켜진다 | 확정 스펙 › 연출 |

---

## 이슈 1. 출석 팝업 열고 닫기, 보상 7칸 그리기

### 설명

HUD의 `AttendanceButton`으로 `UI_AttendancePopup`을 열고, `CloseButton`으로 닫는다. 팝업의 7칸은 프리팹에 적힌 글자가 아니라 보상 테이블 값으로 그린다. 이 이슈에서는 아직 받을 수 없으므로 모든 칸을 '아직 받을 수 없음'으로 그리고 `ClaimButton`은 꺼 둔다.

### 작업 범위

- 4.Domain: `AttendanceReward`(`CurrencyType`, `Amount`), `AttendanceRewardTableSO`와 검사(정확히 7칸, 모든 양이 0보다 큼)
- 데이터: `Assets/07_Data/AttendanceRewardTable.asset` (젬 10, 젬 20, 골드 1,000,000, 젬 50, 젬 100, 젬 500, 젬 1000)
- 3.Manager: `AttendanceManager` 뼈대. `--- Manager ---` 아래에 두고, 테이블을 연결하고, 칸별 보상을 읽게 한다. 테이블이 빠졌으면 `Awake`에서 예외를 던진다.
- 1.UI
  - `UI_AttendanceSlot`: `Slot1`~`Slot7`에 붙이고 `Set(reward, day, state)`로 그린다.
  - `UI_AttendancePopup`: 칸 7개, `ClaimButton`, `CloseButton`, `MessageText`를 든다.
  - `UI_AttendanceButton`: 누르면 팝업을 연다.

### 완료 조건

**EditMode**

- Given 보상이 7칸이고 모든 양이 0보다 큰 테이블이 있을 때, When 테이블을 검사하면, Then 예외 없이 통과한다.
- Given 보상이 7칸이 아닌 테이블(예: 6칸)이 있을 때, When 테이블을 검사하면, Then 칸 수가 틀렸다는 메시지와 함께 예외가 난다.
- Given 양이 0 이하인 칸이 있는 테이블이 있을 때, When 테이블을 검사하면, Then 몇 일차의 양이 틀렸는지 알리는 예외가 난다.

**Play로 확인**

- Given 로그인한 뒤 게임 화면에 있을 때, When HUD의 `AttendanceButton`을 누르면, Then 출석 팝업이 열린다.
- Given 팝업이 열려 있을 때, When 7칸을 보면, Then 1~7일차 칸의 `Day`와 `Amount`가 순서대로 젬 10, 젬 20, 골드 1.00M, 젬 50, 젬 100, 젬 500, 젬 1.00K로 보인다(`NumberExtension` 표기).
- Given 팝업이 열려 있을 때, When `CloseButton`을 누르면, Then 팝업이 닫힌다.
- Given 매니저 인스펙터에서 보상 테이블 연결을 비웠을 때, When Play를 누르면, Then Console에 테이블이 연결되지 않았다는 예외가 난다.

---

## 이슈 2. 오늘 보상 받기

### 설명

출석 상태를 가진 엔티티 `Attendance`와 수령 유스케이스를 만든다. 수령 버튼을 누르면 출석을 먼저 기록한 뒤 그 칸의 재화를 지급한다. 같은 날에는 한 번만 받는다. 이 이슈에서는 아직 저장하지 않으므로 상태는 게임을 켜 둔 동안만 남는다.

### 작업 범위

- 4.Domain: `Attendance`, `IReadOnlyAttendance`, `IClock`
  - 메서드: `CanClaim(today)`, `GetClaimedCountInCycle(today)`, `GetNextDay(today)`, `TryClaim(today)`
  - 생성자 검사: 칸 수가 0~7 밖이거나, 칸 수와 날짜가 어긋나면 예외를 던진다.
- 5.Repository: `SystemClock`(`DateTime.Now`)
- 3.Manager: `AttendanceManager`가 엔티티와 `IClock`을 든다. `TryClaim(out AttendanceReward reward)`로 상태를 바꾸고 `OnAttendanceChanged`로 알린다.
- 2.UseCase: `ClaimAttendanceUseCase`(`CanExecute`, `Execute`). 출석 기록이 성공했을 때만 `CurrencyManager.Add(reward)`를 부른다.
- 1.UI
  - 팝업이 `OnAttendanceChanged`를 구독해 칸 상태(받음 / 오늘 받을 수 있음 / 아직 받을 수 없음)를 다시 그린다.
  - `ClaimButton`은 `CanExecute`로 켜고 끈다. 받은 뒤에는 `MessageText`를 내일 다시 오라는 안내로 바꾸고, 팝업은 열어 둔다.

### 완료 조건

**EditMode**

- Given 받은 기록이 없는 출석(0칸, 날짜 없음)이 있을 때, When 오늘로 `CanClaim`을 물으면, Then `true`이고 `GetNextDay`는 1이다.
- Given 받은 기록이 없는 출석이 있을 때, When 오늘로 `TryClaim`을 하면, Then `true`를 돌려주고, `ClaimedCount`는 1, `LastClaimDate`는 오늘이 된다.
- Given 오늘 이미 한 칸을 받은 출석이 있을 때, When 같은 날로 다시 `TryClaim`을 하면, Then `false`를 돌려주고 상태가 바뀌지 않는다.
- Given 칸 수가 8이거나 -1일 때, When `Attendance`를 만들면, Then 예외가 난다.
- Given 칸 수는 1 이상인데 날짜가 없을 때(또는 칸 수가 0인데 날짜가 있을 때), When `Attendance`를 만들면, Then 예외가 난다.

**Play로 확인**

- Given 오늘 처음 팝업을 열었을 때, When 7칸을 보면, Then 1일차 칸만 '오늘 받을 수 있음'(`ReadyBg`, `Highlight`, `ReadyGlow`, `Sparkle`)으로 보이고 `ClaimButton`이 켜져 있다.
- Given 1일차를 받을 수 있을 때, When `ClaimButton`을 누르면, Then HUD의 젬이 10 늘고, 1일차 칸이 '받음'(`DoneCover`, `Check`)으로 바뀌고, `ClaimButton`이 꺼지고, `MessageText`가 내일 다시 오라는 안내로 바뀌고, 팝업은 열려 있다.
- Given 오늘 이미 받았을 때, When `ClaimButton`을 빠르게 여러 번 누르면, Then 재화는 한 번만 늘어난다.

---

## 이슈 3. 계정별 출석 저장

### 설명

출석 상태를 계정(이메일)마다 PlayerPrefs에 저장하고, 게임에 들어올 때 불러온다. 이 이슈가 끝나면 게임을 다시 켜도 같은 날 다시 받을 수 없다.

### 작업 범위

- 4.Domain: `IAttendanceRepository`(`Save(Attendance)`, `Load()`)
- 5.Repository: `PlayerPrefsAttendanceRepository`
  - 키: `{email}_Attendance_ClaimedCount`, `{email}_Attendance_LastClaimDate`(`yyyy-MM-dd`)
  - 저장된 값이 없거나, 읽을 수 없거나, 범위를 벗어나면 기본값(0칸, 날짜 없음)으로 돌려준다.
  - `PlayerPrefs.Save()`를 따로 부르지 않는다.
- 3.Manager: `Awake`에서 로그인한 계정의 저장소로 불러오고, 수령에 성공하면 저장한 뒤 알린다. 로그인한 이메일이 없으면 다른 매니저처럼 처리한다(경고를 남기고 `LoginScene`을 연다).

### 완료 조건

**EditMode**

- Given 칸 수가 3이고 날짜가 2026-12-08인 출석을 저장했을 때, When 같은 이메일로 불러오면, Then 칸 수 3, 날짜 2026-12-08인 출석이 돌아온다.
- Given 아무것도 저장하지 않은 이메일일 때, When 불러오면, Then 0칸, 날짜 없는 출석이 돌아온다.
- Given 저장된 날짜가 `yyyy-MM-dd`로 읽을 수 없는 글자이거나 칸 수가 0~7 밖일 때, When 불러오면, Then 기본값(0칸, 날짜 없음)이 돌아온다.
- Given 계정 A로 칸 수 2를 저장했을 때, When 계정 B로 불러오면, Then 0칸이 돌아온다.

**Play로 확인**

- Given 오늘 1일차를 받은 뒤 Play를 멈췄을 때, When 같은 계정으로 다시 Play하고 팝업을 열면, Then 1일차가 '받음'으로 보이고 `ClaimButton`이 꺼져 있다.
- Given 계정 A로 오늘 1일차를 받았을 때, When 처음 쓰는 계정 B로 로그인해 팝업을 열면, Then 1일차를 받을 수 있다.

---

## 이슈 4. 날짜가 바뀌면 다음 칸 받기와 7칸 주기

### 설명

누적형 규칙과 7칸 주기를 완성한다. 다음 날이나 며칠 뒤에 들어오면 다음 칸을 받는다. 시계를 되돌리면 받지 못한다. 7일차를 받은 날에는 7칸 모두 '받음'으로 보이고, 다음 날에는 7칸이 모두 비워진 채 1일차를 받을 수 있다.

### 작업 범위

- 4.Domain: `Attendance`의 날짜 판정을 마무리한다.
  - 다음 날과 며칠 뒤에는 다음 칸을 받을 수 있다.
  - 오늘이 `LastClaimDate`보다 이전이면 받을 수 없다.
  - `ClaimedCount`가 7이고 오늘이 그보다 뒤면 `GetClaimedCountInCycle`은 0, `GetNextDay`는 1이다. 수령하면 1로 저장한다.
- 1.UI: 팝업이 `GetClaimedCountInCycle(today)`와 `CanClaim(today)` 두 값으로만 7칸을 그리는지 확인한다.

### 완료 조건

**EditMode**

- Given 어제 1일차를 받은 출석이 있을 때, When 오늘 `TryClaim`을 하면, Then 성공하고 `ClaimedCount`는 2가 된다.
- Given 5일 전에 2일차까지 받은 출석이 있을 때, When 오늘 `GetNextDay`를 물으면, Then 3이다(누적형).
- Given `LastClaimDate`가 오늘보다 뒤인 출석이 있을 때(시계를 되돌림), When 오늘 `CanClaim`을 물으면, Then `false`이고 `TryClaim`도 실패한다.
- Given 오늘 7일차를 받은 출석이 있을 때, When 같은 날 `GetClaimedCountInCycle`과 `CanClaim`을 물으면, Then 7과 `false`다.
- Given 어제 7일차를 받은 출석이 있을 때, When 오늘 `GetClaimedCountInCycle`과 `GetNextDay`를 물으면, Then 0과 1이다.
- Given 어제 7일차를 받은 출석이 있을 때, When 오늘 `TryClaim`을 하면, Then 성공하고 `ClaimedCount`는 1, `LastClaimDate`는 오늘이 된다.

**Play로 확인**

- Given 오늘 1일차를 받고 Play를 멈췄을 때, When PC 날짜를 다음 날로 바꾸고 다시 Play해 팝업을 열면, Then 1일차는 '받음', 2일차는 '오늘 받을 수 있음'으로 보이고, 받으면 젬이 20 는다.
- Given 2일차까지 받았을 때, When 다음 날 3일차를 받으면, Then HUD의 골드가 1,000,000 는다.
- Given 7일차까지 받은 날일 때, When 팝업을 열면, Then 7칸 모두 '받음'이고 `ClaimButton`이 꺼져 있다.
- Given 7일차까지 받은 다음 날일 때, When 팝업을 열면, Then 7칸이 모두 비어 있고 1일차만 '오늘 받을 수 있음'으로 보인다.
- Given 오늘 받은 뒤 PC 날짜를 어제로 되돌렸을 때, When 팝업을 열면, Then 받을 수 있는 칸이 없고 `ClaimButton`이 꺼져 있다.

---

## 이슈 5. 레드닷과 게임 진입 시 자동 열기

### 설명

오늘 받을 보상이 있으면 HUD의 `RedDot`을 켠다. 로그인한 뒤 게임에 처음 들어왔을 때 받을 수 있으면 팝업을 저절로 연다.

### 작업 범위

- 1.UI
  - `UI_AttendanceButton`: `Start`에서 `OnAttendanceChanged`를 구독하고, 처음 값으로 `RedDot`을 한 번 그린다. `OnDestroy`에서 매니저가 남아 있는지 확인한 뒤 해제한다.
  - `UI_AttendancePopup`: 게임에 들어와 처음 시작할 때, 오늘 받을 수 있으면 열린 채로 시작한다.

### 완료 조건

**EditMode**

- 없음. 이 이슈의 판정(오늘 받을 수 있는지)은 이슈 2와 4의 테스트가 확인한다.

**Play로 확인**

- Given 오늘 아직 받지 않은 계정일 때, When 로그인해 게임에 들어오면, Then 출석 팝업이 저절로 열려 있고 `RedDot`이 켜져 있다.
- Given 오늘 이미 받은 계정일 때, When 로그인해 게임에 들어오면, Then 팝업이 열리지 않고 `RedDot`이 꺼져 있다.
- Given 자동으로 열린 팝업에서, When 보상을 받으면, Then `RedDot`이 바로 꺼진다.
- Given 받지 않은 채 팝업을 닫았을 때, When HUD를 보면, Then `RedDot`이 켜져 있다.

---

## 이슈 6. 게임을 켜 둔 채 자정 넘기기

### 설명

게임을 켜 둔 채 자정이 지나거나, 백그라운드에서 돌아왔을 때 날짜가 바뀌었으면 새 날짜로 다시 그린다. 팝업을 저절로 열지는 않는다.

### 작업 범위

- 3.Manager: `AttendanceManager`가 `IClock.Now`로 다음 자정까지 남은 시간을 계산해, 그때 한 번 `OnAttendanceChanged`를 쏘고 다음 자정을 다시 예약한다. `OnApplicationFocus`로 돌아오면 다시 계산하고 한 번 알린다.
- 1.UI: `RedDot`과 열린 팝업이 이벤트를 받아 다시 그리는지 확인한다(이슈 2·5의 구독을 그대로 쓴다).

### 완료 조건

**EditMode**

- Given 지금이 2026-12-08 23:59:30일 때, When 다음 자정까지 남은 시간을 계산하면, Then 30초다.
- Given 지금이 정확히 자정(2026-12-09 00:00:00)일 때, When 다음 자정까지 남은 시간을 계산하면, Then 24시간이다(0이 아니다).

**Play로 확인**

- Given 오늘 받은 뒤 팝업을 열어 둔 채, When PC 시계가 자정을 넘기면, Then 팝업의 다음 칸이 '오늘 받을 수 있음'으로 바뀌고, `ClaimButton`이 켜지고, `RedDot`이 켜진다.
- Given 오늘 받은 뒤 팝업을 닫아 둔 채, When 자정이 지나면, Then `RedDot`만 켜지고 팝업은 열리지 않는다.
- Given 오늘 받은 뒤 앱을 백그라운드로 보냈을 때, When PC 날짜를 다음 날로 바꾸고 앱으로 돌아오면, Then `RedDot`이 켜진다.

---

## 이슈 7. 수령 연출

### 설명

보상을 받는 순간 팝업에 이미 있는 연출 오브젝트를 잠깐 켠다. 코드로 움직임을 만들지 않고, `04_Animation`을 고치지 않고, 효과음은 넣지 않는다.

### 작업 범위

- 1.UI: `UI_AttendancePopup`이 수령에 성공하면 `Confetti`와 `FxRays`를 켰다가 1초 뒤 끈다.
- 프리팹: `UI_AttendancePopup.prefab`에서 `Confetti`와 `FxRays`를 꺼 둔 채 저장한다. 처음 상태를 코드로 끄지 않는다.

### 확정 값

- 연출을 켜 두는 시간: 1초 (2026-12-08 사람이 정함)
- `Confetti`·`FxRays`의 처음 상태: 프리팹에서 꺼 둔다 (2026-12-08 사람이 정함)

### 완료 조건

**EditMode**

- 없음. 화면 연출만 다룬다.

**Play로 확인**

- Given 오늘 받을 수 있을 때, When `ClaimButton`을 누르면, Then `Confetti`와 `FxRays`가 잠깐 켜졌다가 꺼지고, 그 칸은 '받음'으로 바뀐다.
- Given 오늘 이미 받았을 때, When 팝업을 다시 열면, Then `Confetti`와 `FxRays`는 꺼져 있다.
- Given 수령 연출이 끝났을 때, When 팝업을 닫았다 다시 열면, Then 연출 오브젝트가 켜진 채 남아 있지 않다.
