# 출석체크 확정 스펙

이 문서는 설계 초안이 아니라 확정 스펙이다. 출석체크는 이 문서대로 구현하고 검수한다.

7칸짜리 출석체크다. 하루에 한 번 다음 칸의 보상을 받는다.

## 규칙

- **누적형**: 빠진 날이 있어도 다음 접속 때 다음 칸을 받는다. 연속 출석을 요구하지 않는다.
- **주기**: 7칸을 모두 받으면, 그다음 날 1일차부터 새 주기를 시작한다.
- **하루 한 번**: 같은 날에는 한 칸만 받는다.
- **날짜 기준**: 기기 로컬 시간 자정에 날짜가 바뀐다. 지금 시각은 `IClock.Now`로 받고, 구현은 `SystemClock`(`DateTime.Now`)이다. 게임 서버 시간으로 바꿀 때는 `IClock` 구현만 바꾼다.
- **시계 되돌림**: 오늘이 마지막으로 받은 날짜보다 이전이면 받지 못한다.

## 보상

기획 값은 `Assets/07_Data/AttendanceRewardTable.asset`(`AttendanceRewardTableSO`)에 둔다. 한 칸에 재화 한 종류를 준다.

| 일차 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 재화 | 젬 | 젬 | 골드 | 젬 | 젬 | 젬 | 젬 |
| 양 | 10 | 20 | 1,000,000 | 50 | 100 | 500 | 1000 |

- 테이블은 정확히 7칸이어야 하고, 모든 양은 0보다 커야 한다. 어기면 무엇이 틀렸는지 예외로 알린다.
- 화면의 `Day`·`Amount` 글자는 테이블 값으로 그린다. 프리팹에 적힌 글자를 그대로 믿지 않는다. `Day`에 `"{N}일차\n+{양} {재화 이름}"`을 넣으면, 프리팹의 Linked 설정으로 둘째 줄이 `Amount` 칸에 보인다.
- 칸 아이콘(`Coin`)은 보상 재화에 맞춰 바꾼다. 골드는 `UI_ic_gold`, 젬은 `UI_ic_gem`이다. 프리팹에 놓인 아이콘을 그대로 믿지 않는다.
- 양은 `NumberExtension`의 표기 방식을 따른다. 예: 1000 → 1.00K, 1,000,000 → 1.00M

## 데이터와 저장

계정(이메일)마다 PlayerPrefs에 두 값만 저장한다. 기획 값은 테이블에 있으므로 저장하지 않는다.

| 키 | 값 |
| --- | --- |
| `{email}_Attendance_ClaimedCount` | 지금 주기에서 받은 칸 수 (0~7) |
| `{email}_Attendance_LastClaimDate` | 마지막으로 받은 날짜, `yyyy-MM-dd` |

- 저장소 약속은 `IAttendanceRepository`(`Save(Attendance)`, `Load()`)이고, `PlayerPrefsAttendanceRepository`가 구현한다.
- 저장된 값이 없거나, 읽을 수 없거나, 범위를 벗어나면 기본값(0칸, 받은 날짜 없음)으로 시작한다.
- 저장된 `ClaimedCount`는 7로 둔다. 7이고 오늘이 `LastClaimDate`보다 뒤라면, 도메인(`GetClaimedCountInCycle(today)`)이 지금 주기에서 받은 칸 수를 0으로 계산한다. 다음 수령 때 1이 되어 저장된다.
- 저장소는 다른 저장소처럼 `PlayerPrefs.Save()`를 따로 부르지 않는다.

## 구조

`.claude/rules/outgame.md`의 다섯 계층을 따른다.

| 계층 | 위치 | 구성 |
| --- | --- | --- |
| 1.UI | `UI/Attendance` | `UI_AttendancePopup`, `UI_AttendanceSlot`, `UI_AttendanceButton`(`RedDot`) |
| 2.UseCase | `Outgame/Attendance/2.UseCase` | `ClaimAttendanceUseCase` |
| 3.Manager | `Outgame/Attendance/3.Manager` | `AttendanceManager` |
| 4.Domain | `Outgame/Attendance/4.Domain` | `Attendance`, `IReadOnlyAttendance`, `AttendanceReward`, `AttendanceRewardTableSO`, `IClock`, `IAttendanceRepository` |
| 5.Repository | `Outgame/Attendance/5.Repository` | `PlayerPrefsAttendanceRepository`, `SystemClock` |

- **`Attendance`** (엔티티): `ClaimedCount`와 `LastClaimDate`를 `private set`으로 들고, 밖에는 `IReadOnlyAttendance`로 넘긴다. 시계를 모르며, 날짜 판정 메서드는 모두 오늘 날짜를 인자로 받는다.
  - `CanClaim(today)`: 오늘 받을 수 있는지
  - `GetClaimedCountInCycle(today)`: 지금 주기에서 받은 칸 수
  - `GetNextDay(today)`: 다음에 받을 일차(1~7)
  - `TryClaim(today)`: 상태는 이 메서드로만 바뀐다.
  - 생성자에서 범위를 벗어난 값(칸 수가 0~7 밖, 칸 수와 날짜가 어긋남)을 예외로 막는다.
- **`AttendanceManager`**: 엔티티, `IClock`, 보상 테이블, 저장소를 들고, `_clock.Now.Date`를 엔티티에 넘긴다.
  - `Awake`에서 로그인한 계정의 저장소로 불러온다. 보상 테이블이 연결되지 않았으면 예외를 던진다.
  - 상태 변경은 `TryClaim(out AttendanceReward reward)`로만 받는다. 성공하면 저장한 뒤 `OnAttendanceChanged`로 알린다.
  - 다음 자정까지 남은 시간을 계산해 그때 한 번 `OnAttendanceChanged`로 알린다. 앱이 다시 포그라운드로 오면(`OnApplicationFocus`) 다시 계산하고 한 번 알린다.
- **`ClaimAttendanceUseCase`**
  - `CanExecute`: 오늘 받을 수 있는지만 답한다. UI는 이 값으로 `ClaimButton`을 켜고 끈다.
  - `Execute`: `CanExecute`를 다시 확인하고, **출석 기록(`AttendanceManager.TryClaim(out reward)`)을 먼저** 한다. 그게 성공했을 때만 `CurrencyManager.Add(reward)`로 보상을 지급한다. 두 번 눌러도 두 번째는 실패한다.
- **`UI_AttendancePopup`**: `UI_AttendanceSlot` 7개, `ClaimButton`, `CloseButton`, `MessageText`를 든다. 매니저 이벤트 구독과 수령은 팝업이 맡는다.
- **`UI_AttendanceSlot`**: `Slot1`~`Slot7`에 하나씩 붙는다. 자기 자식(`Day`, `Coin`, 상태 오브젝트 `Highlight`·`Check`)과 골드·젬 아이콘 스프라이트만 참조하고, `Set(AttendanceReward reward, int day, SlotState state)` 하나로 그린다. 상태는 받음, 오늘 받을 수 있음, 아직 받을 수 없음 세 가지다. 매니저를 모른다.

## 화면 흐름

1. HUD의 `AttendanceButton`을 누르면 언제든 `UI_AttendancePopup`이 열린다.
2. 로그인한 뒤 게임에 처음 들어왔을 때, 오늘 받을 수 있으면 팝업이 자동으로 열린다.
3. 오늘 받을 수 있으면 `AttendanceButton`의 `RedDot`이 켜진다.
4. 칸 상태는 세 가지다.
   - 받음: `DoneCover`, `Check`
   - 오늘 받을 수 있음: `ReadyBg`, `Highlight`, `ReadyGlow`, `Sparkle`
   - 아직 받을 수 없음: 기본 모습
5. `ClaimButton`은 오늘 받을 수 있을 때만 켠다. 누르면 보상을 주고, 그 칸을 '받음'으로 바꾸고, `MessageText`를 내일 다시 오라는 안내로 바꾼다. 팝업은 열린 채로 둔다.
6. `CloseButton`을 누르면 팝업을 닫는다.
7. 게임을 켜 둔 채로 자정이 지나면 `RedDot`과 열린 팝업만 다시 그린다. 팝업이 자동으로 열리지는 않는다.

## 연출

- 프리팹에 이미 있는 오브젝트만 켜고 끈다. 수령 순간에 `Confetti`, `FxRays`를 잠깐 켠다.
- 코드로 움직임을 더하지 않는다. `04_Animation`은 고치지 않는다. 효과음은 넣지 않는다.

## 테스트 (EditMode)

`Attendance`의 날짜 경계를 확인한다.

- 처음 받기 (기록 없음 → 1일차)
- 같은 날 두 번째 받기 → 실패
- 다음 날 → 다음 칸
- 며칠 빠진 뒤 → 다음 칸 (누적형)
- 시계를 뒤로 돌린 경우 → 실패
- 7칸을 다 받은 날 → 받을 수 없음, 7칸 모두 받음
- 7칸을 다 받은 다음 날 → 받은 칸 수 0, 1일차 받을 수 있음
