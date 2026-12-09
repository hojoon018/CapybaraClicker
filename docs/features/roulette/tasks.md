# 룰렛 태스크

> 기준 문서: [확정 스펙](spec-fixed.md), [ADR](adr.md). 태스크와 확정 스펙이 다르면 확정 스펙을 따른다.
>
> 수직 슬라이싱 원칙으로 나눴다. 태스크 하나를 끝낼 때마다 Play에서 눈으로 확인할 수 있는 동작이 하나씩 늘어난다. 태스크는 만드는 순서대로 번호를 매겼고, 뒤 태스크는 앞 태스크의 결과를 쓴다.
>
> 완료 조건은 Given-When-Then 형식이다. **EditMode**는 EditMode(단위) 테스트로 확인하고, **Play로 확인**은 Unity에서 Play로 확인한다.

## 순서 한눈에 보기

| # | 태스크 | Play에서 보이는 동작 | 관련 ADR |
| --- | --- | --- | --- |
| 1 | 룰렛 팝업 열고 닫기, 테이블 값과 남은 횟수 그리기 | HUD 오른쪽 위 룰렛 버튼에 `RedDot`이 켜져 있고, 누르면 테이블 값이 적힌 바퀴와 `남은 횟수: 3/3`이 보이는 팝업이 열리고 닫힌다 | 1, 2, 3, 4, 5, 8 |
| 2 | 룰렛 돌려 보상 받기 | `SpinButton`을 누르면 바퀴가 3초 돌아 결과 칸에 멈추고, 젬이 늘고, 남은 횟수가 줄어든다. 3회를 다 쓰면 더 돌릴 수 없고, 다시 켜도 유지된다 | 3, 5, 7, 8 |
| 3 | 게임을 켜 둔 채 자정 넘기기 | 자정이 지나거나 자정 뒤에 앱으로 돌아오면 `RedDot`과 열린 팝업이 3회로 다시 그려진다. 바퀴가 도는 중이면 멈춘 뒤에 바뀐다 | 4, 6 |

### 선행 조건

태스크가 아니라 먼저 준비되어 있어야 하는 것이다.

- `UI_RoulettePopup`, `UI_RouletteButton` 프리팹과 룰렛 스프라이트: 제공되어 커밋됨 (`a47d17e`, `e8effe6`)
- `CLAUDE.md` 범위·용어 표에 룰렛 반영: 완료 (`40277f8`)

---

## 태스크 1. 룰렛 팝업 열고 닫기, 테이블 값과 남은 횟수 그리기

### 설명

HUD 오른쪽 위의 룰렛 버튼으로 `UI_RoulettePopup`을 열고, `CloseButton`으로 닫는다. 바퀴의 6칸은 프리팹에 적힌 숫자가 아니라 보상 테이블 값으로 그린다. `RemainingText`와 `RedDot`은 저장된 기록과 오늘 날짜로 판정한 남은 횟수로 그린다.

이 태스크에서는 아직 돌릴 수 없다. `SpinButton`은 꺼 두고, 바퀴도 돌지 않는다. 자정 알림도 아직 없다.

### 작업 범위

- **공용 (ADR-4)**: `IClock`, `SystemClock`을 `Outgame/Attendance/…`에서 `Core/Time/`으로 Unity Editor에서 옮긴다(`.meta` 포함, 코드 내용은 그대로).
- **4.Domain**
  - `RouletteReward`(`CurrencyType`, `Amount`, `Weight`, `ToCurrency()`)
  - `RouletteRewardTableSO`(`Rewards`, `Validate()`)
  - `Roulette`, `IReadOnlyRoulette`: `RemainingCount`, `LastSpinDate`, `DailySpinCount = 3`, `GetRemainingCount(today)`, `CanSpin(today)`. 생성자에서 범위(0~3) 밖 값을 예외로 막는다.
  - `IRouletteRepository`(`Save`, `Load`)
- **5.Repository**: `PlayerPrefsRouletteRepository`. 키는 `{email}_Roulette_RemainingCount`, `{email}_Roulette_LastSpinDate`이고, 깨진 값은 기본값(3회, 날짜 없음)으로 돌려준다.
- **3.Manager**: `RouletteManager`(`SingletonBehaviour`). `Awake`에서 테이블 연결 확인과 `Validate()`를 하고, 로그인한 계정 저장소에서 불러온다. 이메일이 없으면 `LoginScene`으로 간다. `Get()`, `Today`, `GetReward(index)`, `OnRouletteChanged`를 둔다.
- **1.UI**
  - `UI_RouletteButton`: `RedDot`을 그리고, 누르면 팝업을 연다.
  - `UI_RoulettePopup`: `Amount0`~`Amount5`, `GemIcon0`~`GemIcon5`(골드·젬 스프라이트), `RemainingText`, `MessageText`, `SpinButton`(끔), `CloseButton`. `Open()` 때 `Wheel` 회전을 0도로 되돌린다.
- **데이터·씬**
  - `Assets/07_Data/RouletteRewardTable.asset`을 만들고 확정 값(젬 1/2/3/5/10/30, 확률 35/25/20/12/6/2)을 넣는다.
  - `RouletteManager`를 `--- Manager ---` 아래에 두고 테이블을 연결한다.
  - `UI_RouletteButton`을 HUD 오른쪽 위에 배치한다.
  - 씬의 `UI_RoulettePopup`은 꺼 둔 채로 시작한다.

### 완료 조건

**EditMode**

- Given 확정 값 6칸이 든 테이블일 때, When `Validate()`를 부르면, Then 예외가 나지 않는다.
- Given 칸이 5개 또는 7개인 테이블일 때, When `Validate()`를 부르면, Then 지금 칸 수를 담은 예외가 난다.
- Given 어느 칸의 양이 0, 음수, NaN 중 하나인 테이블일 때, When `Validate()`를 부르면, Then 그 칸 번호를 담은 예외가 난다.
- Given 어느 칸의 확률이 0 이하인 테이블일 때, When `Validate()`를 부르면, Then 그 칸 번호를 담은 예외가 난다.
- Given 확률 합이 99 또는 101인 테이블일 때, When `Validate()`를 부르면, Then 지금 합을 담은 예외가 난다.
- Given 기록이 없는 룰렛일 때, When `GetRemainingCount(오늘)`을 부르면, Then 3이다.
- Given 2026-12-09에 남은 횟수가 1인 기록일 때, When `GetRemainingCount(2026-12-09)`를 부르면, Then 1이다.
- Given 2026-12-09에 남은 횟수가 0인 기록일 때, When `GetRemainingCount(2026-12-10)`을 부르면, Then 3이다.
- Given 2026-12-09에 남은 횟수가 0인 기록일 때, When `GetRemainingCount(2026-12-15)`를 부르면, Then 3이다(쌓이지 않는다).
- Given 2026-12-09에 남은 횟수가 1인 기록일 때, When 시계를 되돌린 `GetRemainingCount(2026-12-08)`을 부르면, Then 1이다(초기화하지 않는다).
- Given 남은 횟수 0이 오늘 기록일 때, When `CanSpin(오늘)`을 부르면, Then false다.
- Given 남은 횟수 -1 또는 4로 엔티티를 만들 때, When 생성자를 부르면, Then 예외가 난다.
- Given 저장된 값이 없을 때, When 저장소의 `Load()`를 부르면, Then 남은 횟수 3, 날짜 없음이다.
- Given 저장된 남은 횟수가 5이거나 날짜 글자가 `"abc"`일 때, When `Load()`를 부르면, Then 남은 횟수 3, 날짜 없음이다.
- Given 남은 횟수 1, 날짜 2026-12-09를 `Save()`했을 때, When 같은 이메일로 `Load()`하면, Then 남은 횟수 1, 날짜 2026-12-09다.
- Given 계정 A로 남은 횟수 0을 저장했을 때, When 계정 B로 `Load()`하면, Then 남은 횟수 3이다.
- Given 시계를 `Core/Time`으로 옮긴 뒤일 때, When 기존 출석 EditMode 테스트를 모두 돌리면, Then 모두 통과한다.

**Play로 확인**

- Given 룰렛 기록이 없는 계정으로 들어왔을 때, When HUD를 보면, Then 오른쪽 위 룰렛 버튼의 `RedDot`이 켜져 있다.
- Given 게임에 들어왔을 때, When 아무것도 누르지 않으면, Then 룰렛 팝업은 자동으로 열리지 않는다.
- Given HUD가 보일 때, When 룰렛 버튼을 누르면, Then `UI_RoulettePopup`이 열리고 `Amount0`~`Amount5`에 1, 2, 3, 5, 10, 30이, 칸 아이콘에 젬이, `RemainingText`에 `남은 횟수: 3/3`이 보이고, `MessageText`는 비어 있다.
- Given 테이블의 0번 칸을 골드 1000으로 바꿨을 때, When 팝업을 열면, Then `Amount0`에 `1.00K`가, `GemIcon0`에 골드 아이콘이 보인다(확인한 뒤 값을 되돌린다).
- Given 팝업이 열려 있을 때, When `CloseButton`을 누르면, Then 팝업이 닫힌다.
- Given 팝업이 열려 있을 때, When `SpinButton`을 보면, Then 꺼져 있어 눌리지 않는다.
- Given 테이블의 확률 합을 99로 바꿨을 때, When Play를 누르면, Then Console에 확률 합이 틀렸다는 오류가 난다(확인한 뒤 값을 되돌린다).
- Given 출석 기능을 쓸 때, When 출석 팝업을 열고 받으면, Then 시계를 옮기기 전과 똑같이 동작한다.

---

## 태스크 2. 룰렛 돌려 보상 받기

### 설명

`SpinButton`을 누르면 그 순간 확률대로 결과 칸이 정해지고, 횟수를 먼저 1 줄인 뒤 곧바로 보상을 지급하고 저장한다. 바퀴는 3초 동안 최소 5바퀴를 돌며 점점 느려지다가 결과 칸 가운데에 멈춘다. 멈추면 획득 문구를 띄운다. 도는 동안에는 `SpinButton`과 `CloseButton`을 꺼 둔다.

3회를 다 쓰면 `SpinButton`이 꺼지고 `RedDot`도 꺼진다. 게임을 다시 켜도 남은 횟수가 유지된다.

이 태스크에서는 아직 게임을 켜 둔 채 자정을 넘겨도 3회로 다시 그려지지 않는다. 팝업을 다시 열거나 게임을 다시 켜면 반영된다.

### 작업 범위

- **4.Domain**
  - `Roulette.TrySpin(today)`: 돌릴 수 있으면 `GetRemainingCount(today)`에서 1을 뺀 값을 남은 횟수로 두고, `LastSpinDate`는 저장된 날짜와 `today` 가운데 늦은 날로 둔다(앞당기지 않는다, ADR-2). 다음 날 첫 돌리기는 3에서 시작해 2가 된다.
  - `RouletteRewardTableSO.PickIndex(int roll)`: 0~99의 굴림값을 받아 칸 번호를 돌려준다. 범위 밖이면 예외를 낸다.
- **3.Manager**: `RouletteManager.TrySpin(out int slotIndex, out RouletteReward reward)`. 오늘 날짜를 한 번 읽고, `PickIndex(Random.Range(0, 100))`로 결과를 정하고, 엔티티로 횟수를 쓰고, 저장한 뒤 `OnRouletteChanged`를 낸다.
- **2.UseCase**: `SpinRouletteUseCase`(`CanExecute()`, `Execute(out int slotIndex)`). 횟수를 먼저 쓰고, 성공했을 때만 `CurrencyManager.Add(reward.ToCurrency())`를 부른다.
- **1.UI**: `UI_RoulettePopup`
  - `SpinButton`을 `CanExecute()`로 켜고 끈다. 누르면 `Execute`를 부르고, 받은 `slotIndex`로 회전을 시작한다.
  - 회전 코루틴: `Time.unscaledDeltaTime`, 3초, ease-out, 최소 5바퀴.
  - 멈출 각도 계산을 칸 번호·칸 수·바퀴 수를 받는 정적 함수로 뺀다.
  - 도는 동안 `SpinButton`·`CloseButton`을 끄고, 멈추면 `MessageText`에 `"{재화 이름} {양}개 획득!"`을 띄운 뒤 버튼을 다시 그린다.
  - 0회로 팝업을 열면 `MessageText`에 `내일 다시 돌릴 수 있어요!`를 띄운다.

### 완료 조건

**EditMode**

- Given 기록이 없는 룰렛일 때, When `TrySpin(2026-12-09)`을 부르면, Then true이고 `GetRemainingCount(2026-12-09)`는 2, `LastSpinDate`는 2026-12-09다.
- Given 2026-12-09에 3번 돌린 룰렛일 때, When 같은 날 `TrySpin`을 한 번 더 부르면, Then false이고 남은 횟수는 0 그대로다.
- Given 2026-12-09에 남은 횟수가 0인 룰렛일 때, When `TrySpin(2026-12-10)`을 부르면, Then true이고 `GetRemainingCount(2026-12-10)`은 2다.
- Given 2026-12-09에 남은 횟수가 1인 룰렛일 때, When 시계를 되돌린 `TrySpin(2026-12-08)`을 부르면, Then true이고 남은 횟수는 0이며 `LastSpinDate`는 2026-12-09 그대로다.
- Given 위처럼 시계를 되돌린 채 마지막 1회를 쓴 룰렛일 때, When 시계를 원래대로 돌려 `GetRemainingCount(2026-12-09)`를 부르면, Then 0이다(시계를 앞뒤로 돌려 횟수를 늘릴 수 없다).
- Given 남은 횟수가 1인 룰렛일 때, When 같은 날 `TrySpin`을 연속 두 번 부르면, Then 첫째는 true, 둘째는 false다(두 번 눌러도 한 번만 처리됨).
- Given 확정 값 테이블일 때, When `PickIndex`에 0, 34, 35, 59, 60, 79, 80, 91, 92, 97, 98, 99를 넣으면, Then 차례로 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5번 칸이다.
- Given 확정 값 테이블일 때, When `PickIndex`에 0~99를 모두 넣어 칸별 개수를 세면, Then 35, 25, 20, 12, 6, 2개다.
- Given 확정 값 테이블일 때, When `PickIndex`에 -1 또는 100을 넣으면, Then 예외가 난다.
- Given 칸 6개, 바퀴 5바퀴일 때, When 0~5번 칸의 멈출 각도를 계산하면, Then 모두 1800도 이상이고, 360으로 나눈 나머지가 그 칸의 가운데를 `Pin` 방향에 맞추는 각도다.

**Play로 확인**

- Given 남은 횟수 3으로 팝업을 열었을 때, When `SpinButton`을 누르면, Then `RemainingText`가 곧바로 `남은 횟수: 2/3`이 되고, `Wheel`이 3초 동안 최소 5바퀴를 돌며 점점 느려지다가 멈춘다.
- Given 바퀴가 도는 중일 때, When HUD의 젬 숫자를 보면, Then 누르기 전 숫자 그대로다(잔액은 이미 늘어 있지만 표시만 멈춤, ADR-7).
- Given 바퀴가 도는 중일 때, When 오리 자동 공격으로 골드가 들어오면, Then HUD의 골드 숫자는 계속 오른다(테이블에 없는 재화는 멈추지 않음).
- Given 바퀴가 멈췄을 때, When `Pin`이 가리키는 칸을 보면, Then 그 칸 가운데에 멈춰 있고, 멈추는 순간 HUD의 젬 숫자가 오르며, 그 칸의 양이 `MessageText`의 `젬 {양}개 획득!`과 HUD 젬 증가량과 같다.
- Given 바퀴가 도는 중일 때, When `SpinButton`과 `CloseButton`을 누르면, Then 둘 다 꺼져 있어 아무 일도 없다.
- Given 바퀴가 멈췄고 횟수가 남아 있을 때, When 버튼을 보면, Then `SpinButton`과 `CloseButton`이 다시 켜져 있다.
- Given 남은 횟수 1일 때, When 돌리고 멈추면, Then `RemainingText`는 `남은 횟수: 0/3`, `SpinButton`은 꺼짐, `MessageText`는 획득 문구이고, HUD 룰렛 버튼의 `RedDot`이 꺼져 있다.
- Given 오늘 3회를 다 쓴 뒤일 때, When 팝업을 닫았다 다시 열면, Then 바퀴는 처음 자리에 있고 `남은 횟수: 0/3`, `SpinButton` 꺼짐, `MessageText`는 `내일 다시 돌릴 수 있어요!`다.
- Given 1회를 돌린 뒤일 때, When Play를 껐다 다시 켜고 팝업을 열면, Then `남은 횟수: 2/3`이고 받은 젬이 남아 있다.
- Given 바퀴가 도는 중일 때, When Play를 멈췄다 다시 켜고 팝업을 열면, Then 바퀴는 처음 자리에 있고 줄어든 횟수와 받은 젬이 반영되어 있다.
- Given 계정 A로 3회를 다 쓴 뒤일 때, When 계정 B로 로그인해 팝업을 열면, Then `남은 횟수: 3/3`이다.
- Given 기기 날짜를 하루 뒤로 바꾸고 게임을 다시 켰을 때, When 팝업을 열면, Then `남은 횟수: 3/3`이고 `RedDot`이 켜져 있다.

---

## 태스크 3. 게임을 켜 둔 채 자정 넘기기

### 설명

공용 `DayChangeNotifier`가 다음 자정과 앱이 포그라운드로 돌아오는 순간에 한 번 알린다. 룰렛 매니저와 출석 매니저가 이를 구독해 각자 변경 이벤트를 낸다. 게임을 켜 둔 채 자정이 지나면 `RedDot`과 열려 있는 팝업이 3회로 다시 그려진다. 바퀴가 도는 중이면 멈춘 뒤에 다시 그린다. 팝업이 자동으로 열리지는 않는다.

출석 매니저에서 자정 예약 코드를 빼고 같은 알림을 구독하게 바꾸므로, 출석의 자정 동작(출석 이슈 6)도 다시 확인한다.

### 작업 범위

- **공용 (ADR-6)**: `Core/Time/DayChangeNotifier`(`SingletonBehaviour`)
  - 다음 자정까지 `WaitForSecondsRealtime`으로 기다렸다가 `OnDayChanged`를 낸다. 예약은 하나만 돈다.
  - `OnApplicationFocus(true)`에서 예약을 다시 하고 `OnDayChanged`를 한 번 낸다.
  - `GetTimeUntilNextMidnight(now)`를 `Attendance`에서 이 클래스의 정적 함수로 옮기고, 이 함수를 다루는 출석 테스트도 함께 옮긴다.
- **3.Manager**
  - `AttendanceManager`: 자정 코루틴과 `OnApplicationFocus`를 빼고, `Start`에서 `OnDayChanged`를 구독해 `OnAttendanceChanged`를 다시 낸다. `OnDestroy`에서 해제한다.
  - `RouletteManager`: 같은 방식으로 구독해 `OnRouletteChanged`를 낸다.
  - `DayChangeNotifier`가 없으면 경고만 남긴다.
- **1.UI**: `UI_RoulettePopup`이 도는 중에 이벤트를 받으면 "다시 그려야 함"만 표시해 두고, 멈춘 뒤 다시 그린다. 새날로 다시 그릴 때는 `MessageText`를 비운다.
- **씬**: `DayChangeNotifier`를 `--- Manager ---` 아래에 둔다.

### 완료 조건

**EditMode**

- Given 2026-12-08 23:59:30일 때, When `DayChangeNotifier.GetTimeUntilNextMidnight`를 부르면, Then 30초다.
- Given 2026-12-08 00:00:00 정각일 때, When `GetTimeUntilNextMidnight`를 부르면, Then 24시간이다.
- Given 2026-12-31 23:00:00일 때, When `GetTimeUntilNextMidnight`를 부르면, Then 1시간이다(연도가 넘어가도 맞다).
- Given 출석 테스트에서 옮긴 남은 시간 테스트와 나머지 출석 EditMode 테스트일 때, When 모두 돌리면, Then 모두 통과한다.

**Play로 확인**

자정은 기기 시계를 23:59:30 근처로 맞춰 확인한다.

- Given 오늘 3회를 다 쓰고 팝업을 연 채일 때, When 자정이 지나면, Then 팝업을 다시 열지 않아도 `RemainingText`가 `남은 횟수: 3/3`, `SpinButton`이 켜짐, `MessageText`가 비워지고, HUD 룰렛 버튼의 `RedDot`이 켜진다.
- Given 오늘 3회를 다 쓰고 팝업을 닫은 채일 때, When 자정이 지나면, Then `RedDot`만 켜지고 룰렛 팝업은 자동으로 열리지 않는다.
- Given 바퀴가 도는 중일 때, When 자정이 지나면, Then 바퀴가 멈출 때까지 `SpinButton`·`CloseButton`은 꺼져 있고, 멈춘 뒤 `남은 횟수: 3/3`과 켜진 `SpinButton`으로 다시 그려진다.
- Given 3회를 다 쓴 채 앱을 백그라운드로 보냈을 때, When 자정 뒤에 앱으로 돌아오면, Then `RedDot`과 열린 팝업이 3회로 다시 그려진다.
- Given 출석을 오늘 받은 채 출석 팝업을 연 채일 때, When 자정이 지나면, Then 출석 이슈 6과 똑같이 출석의 `RedDot`과 열린 팝업이 다음 날 기준으로 다시 그려진다.
- Given 출석과 룰렛을 오늘 모두 쓴 채일 때, When 자정이 지나면, Then 두 버튼의 `RedDot`이 같은 순간에 켜진다.
