# 출석체크 확정 스펙

이 문서는 설계 초안이 아니라 확정 스펙이다. 출석체크는 이 문서대로 구현하고 검수한다.

7칸짜리 출석체크다. 하루에 한 번 다음 칸의 보상을 받는다.

## 규칙

- **누적형**: 빠진 날이 있어도 다음 접속 때 다음 칸을 받는다. 연속 출석을 요구하지 않는다.
- **주기**: 7칸을 모두 받으면, 그다음 날 1일차부터 새 주기를 시작한다.
- **하루 한 번**: 같은 날에는 한 칸만 받는다.
- **날짜 기준**: 기기 로컬 시간 자정에 날짜가 바뀐다. 오늘 날짜는 `IClock`으로 받는다. 테스트에서는 가짜 시계로 바꿔 끼우고, 게임 서버가 생기면 구현만 바꾼다.
- **시계 되돌림**: 오늘이 마지막으로 받은 날짜보다 이전이면 받지 못한다.

## 보상

기획 값은 `Assets/07_Data/AttendanceRewardTable.asset`(`AttendanceRewardTableSO`)에 둔다. 한 칸에 재화 한 종류를 준다.

| 일차 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 재화 | 젬 | 젬 | 골드 | 젬 | 젬 | 젬 | 젬 |
| 양 | 10 | 20 | 1,000,000 | 50 | 100 | 500 | 1000 |

- 테이블은 정확히 7칸이어야 하고, 모든 양은 0보다 커야 한다. 어기면 무엇이 틀렸는지 예외로 알린다.
- 화면의 `Day`·`Amount` 글자는 테이블 값으로 그린다. 프리팹에 적힌 글자를 그대로 믿지 않는다.
- `Amount`는 `NumberExtension`의 표기 방식을 따른다. 예: 1000 → 1K

## 데이터와 저장

계정(이메일)마다 PlayerPrefs에 두 값만 저장한다. 기획 값은 테이블에 있으므로 저장하지 않는다.

| 키 | 값 |
| --- | --- |
| `{email}_Attendance_ClaimedCount` | 지금 주기에서 받은 칸 수 (0~7) |
| `{email}_Attendance_LastClaimDate` | 마지막으로 받은 날짜, `yyyy-MM-dd` |

- 저장된 값이 없거나 읽을 수 없으면 기본값(0칸, 받은 날짜 없음)으로 시작한다.
- `ClaimedCount`가 7이고 오늘이 `LastClaimDate`보다 뒤라면, 도메인은 지금 주기에서 받은 칸 수를 0으로 계산한다.
- 저장소는 다른 저장소처럼 `PlayerPrefs.Save()`를 따로 부르지 않는다.

## 구조

`.claude/rules/outgame.md`의 다섯 계층을 따른다.

| 계층 | 위치 | 구성 |
| --- | --- | --- |
| 1.UI | `UI/Attendance` | `UI_AttendancePopup`, `UI_AttendanceButton`(`RedDot`) |
| 2.UseCase | `Outgame/Attendance/2.UseCase` | `ClaimAttendanceUseCase` |
| 3.Manager | `Outgame/Attendance/3.Manager` | `AttendanceManager` |
| 4.Domain | `Outgame/Attendance/4.Domain` | `Attendance`, `IReadOnlyAttendance`, `AttendanceReward`, `AttendanceRewardTableSO`, `IClock`, `IAttendanceRepository` |
| 5.Repository | `Outgame/Attendance/5.Repository` | `PlayerPrefsAttendanceRepository`, `SystemClock` |

- **`Attendance`** (엔티티): 지금 주기에서 받은 칸 수, 오늘 받을 수 있는지, 다음에 받을 일차를 계산한다. 상태는 `TryClaim(today)`로만 바뀐다.
- **`AttendanceManager`**: `Awake`에서 로그인한 계정의 저장소로 불러온다. 바뀌면 저장한 뒤 `OnAttendanceChanged`로 알린다. 다음 자정에 날짜를 다시 확인해 알리고, 앱이 다시 포그라운드로 오면 다시 계산한다.
- **`ClaimAttendanceUseCase`**
  - `CanExecute`: 오늘 받을 수 있는지만 답한다.
  - `Execute`: `CanExecute`를 다시 확인하고, **출석 기록(`AttendanceManager.TryClaim`)을 먼저** 한 뒤 `CurrencyManager.Add`로 보상을 지급한다. 두 번 눌러도 두 번째는 실패한다.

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
