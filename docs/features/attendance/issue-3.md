# 이슈 3. 계정별 출석 저장

> 출처: [issues.md](issues.md) 이슈 3, [PRD](prd.md), [확정 스펙](spec-fixed.md)

## 시그니처 (승인됨)

### 파일 자리

| 파일 | 계층 | 상태 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceRepository.cs` | 4.Domain | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs` | 5.Repository | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | 3.Manager | 고침 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` | 4.Domain | 앞 이슈에서 정함 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs` | 4.Domain | 앞 이슈에서 정함 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IClock.cs` | 4.Domain | 앞 이슈에서 정함 |
| `Assets/01_Script/Outgame/Attendance/5.Repository/SystemClock.cs` | 5.Repository | 앞 이슈에서 정함 |
| `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` | 2.UseCase | 앞 이슈에서 정함 |
| `Assets/01_Script/Tests/Editor/Attendance/PlayerPrefsAttendanceRepositoryTests.cs` | 테스트 | 새로 만듦 |

### 선언

```csharp
// 출석 상태(받은 칸 수, 마지막으로 받은 날짜)를 저장하고 불러오는 약속. 어디에 저장할지는 구현이 정한다
public interface IAttendanceRepository
{
    void Save(Attendance attendance);
    Attendance Load();
}
```

```csharp
// 출석 상태를 계정(이메일)마다 따로 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string KeyPrefix = "Attendance_";
    private const string DateFormat = "yyyy-MM-dd";

    // 이 저장소가 맡은 계정의 이메일. 모든 키 앞에 붙인다
    private readonly string _email;

    public PlayerPrefsAttendanceRepository(string email);

    public void Save(Attendance attendance);
    public Attendance Load();
}
```

```csharp
// 보상 테이블, 출석 엔티티, 시계, 저장소를 들고 수령을 받아 저장하고 알리는 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private Attendance _attendance;              // 이슈 3: Awake에서 _repository.Load()
    private IClock _clock;                       // 앞 이슈에서 정함
    private IAttendanceRepository _repository;   // 새로: Awake에서 new PlayerPrefsAttendanceRepository(email)

    public event Action OnAttendanceChanged;     // 앞 이슈에서 정함
    public DateTime Today { get; }               // 앞 이슈에서 정함

    protected override void Awake();             // 고침: 로그인한 계정의 저장소로 불러온다
    public AttendanceReward GetReward(int day);  // 앞 이슈에서 정함
    public IReadOnlyAttendance Get();            // 앞 이슈에서 정함
    public bool TryClaim(out AttendanceReward reward);   // 고침: 성공하면 저장한 뒤 알린다
}
```

- 키: `{email}_Attendance_ClaimedCount`(`int`), `{email}_Attendance_LastClaimDate`(`string`, `yyyy-MM-dd`, `CultureInfo.InvariantCulture`).
- `Save`: `ClaimedCount`를 `SetInt`로, `LastClaimDate`를 `yyyy-MM-dd` 문자열로 `SetString`한다. 날짜가 `null`이면 빈 문자열을 저장한다. `PlayerPrefs.Save()`는 부르지 않는다.
- `Load`: 칸 수(없으면 0)와 날짜 문자열(없으면 빈 문자열)을 읽는다. 날짜는 `DateTime.TryParseExact(…, "yyyy-MM-dd", InvariantCulture, …)`로 읽고, 빈 문자열은 "날짜 없음"이다. 아래 「실패하는 경우」의 어느 하나라도 걸리면 `new Attendance(0, null)`을 돌려준다.
- 매니저 `Awake`: 테이블 검사 뒤, 로그인한 이메일이 없으면 `Debug.LogWarning` 후 `SceneManager.LoadScene("LoginScene")`을 부르고, 씬이 바뀌기 전까지 쓸 수 있게 `new Attendance(0, null)`을 들고 끝낸다(`UpgradeManager`와 같은 처리). 이메일이 있으면 `new PlayerPrefsAttendanceRepository(email)`로 `_attendance = _repository.Load()`.
- 매니저 `TryClaim`: 엔티티 `TryClaim(Today)`가 성공하면 `_repository.Save(_attendance)` 뒤 `OnAttendanceChanged`를 쏜다.

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `PlayerPrefsAttendanceRepository` 생성자 | `email`이 `null`이거나 빈 문자열 | `ArgumentException`(`email`). 메시지 "출석을 저장할 계정의 이메일이 비어 있습니다." |
| `PlayerPrefsAttendanceRepository.Load` | 이 이메일로 저장된 값이 없음 | `new Attendance(0, null)` |
| | 저장된 칸 수가 0~7 밖(예: 8, -1) | `new Attendance(0, null)` |
| | 저장된 날짜가 `yyyy-MM-dd`로 읽을 수 없는 글자(예: `"abc"`, `"2026/12/08"`, `"2026-13-45"`) | `new Attendance(0, null)` |
| | 칸 수와 날짜가 어긋남(칸 수 1 이상인데 날짜 없음, 칸 수 0인데 날짜 있음) | `new Attendance(0, null)` |
| | 모두 맞음 | 저장된 칸 수와 날짜로 만든 `Attendance` |
| `AttendanceManager.Awake` | 로그인한 이메일이 없음 | 경고를 남기고 `LoginScene`을 연다. 출석은 0칸, 날짜 없음 |
| `AttendanceManager.TryClaim` | 오늘 받을 수 없음 | 앞 이슈에서 정함. 저장하지 않는다 |

### 스펙과 다른 점

| 무엇 | 근거 |
| --- | --- |
| `PlayerPrefsAttendanceRepository(string email)` 생성자와 빈 이메일 예외 | 스펙 키가 `{email}_` 접두어. ADR-4 "기존 저장소와 키 모양, 처리 방식이 같다"(`PlayerPrefsCurrencyRepository`, `PlayerPrefsUpgradeRepository`가 같은 생성자·예외를 쓴다) |
| `Load()`의 반환 타입 `Attendance` | 이슈 3 완료 조건 "불러오면 … 출석이 돌아온다", 스펙 `Save(Attendance)`와 짝 |
| 칸 수와 날짜가 어긋난 저장값도 기본값으로 돌려준다 | 스펙·ADR-4 "읽을 수 없거나 범위를 벗어나면 기본값". `Attendance` 생성자가 막는 값이므로 쓸 수 없는 값이다 |
| 날짜가 `null`이면 빈 문자열로 저장 | 스펙 "저장된 값이 없으면 기본값". 불러올 때 빈 문자열을 "날짜 없음"으로 읽는다 |

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/PlayerPrefsAttendanceRepositoryTests.cs`

공통 준비: PlayerPrefs는 테스트끼리 나눠 쓰므로 테스트 전용 이메일 `attendance-test-a@test.local`(계정 A)과 `attendance-test-b@test.local`(계정 B)만 쓴다. 테스트 앞뒤(`SetUp`·`TearDown`)에 두 이메일의 `_Attendance_ClaimedCount`·`_Attendance_LastClaimDate` 키를 `PlayerPrefs.DeleteKey`로 지운다. 저장값을 직접 넣는 시나리오는 `PlayerPrefs.SetInt`·`SetString`으로 넣는다.

### 정상

- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — 계정 A로 칸 수 3, 날짜 2026-12-08인 출석을 `Save`한 뒤 계정 A로 불러오면 `ClaimedCount`는 3이다
- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — 계정 A로 칸 수 3, 날짜 2026-12-08인 출석을 `Save`한 뒤 계정 A로 불러오면 `LastClaimDate`는 2026-12-08이다
- [x] [정상] `PlayerPrefsAttendanceRepository.Save` — 계정 A로 칸 수 3, 날짜 2026-12-08인 출석을 저장하면 `attendance-test-a@test.local_Attendance_ClaimedCount` 키의 정수가 3이다
- [x] [정상] `PlayerPrefsAttendanceRepository.Save` — 계정 A로 칸 수 3, 날짜 2026-12-08인 출석을 저장하면 `attendance-test-a@test.local_Attendance_LastClaimDate` 키의 글자가 "2026-12-08"이다
- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — 계정 A로 칸 수 2, 날짜 2026-12-08인 출석을 저장한 뒤 계정 B로 불러오면 `ClaimedCount`는 0이다
- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — 계정 A로 칸 수 3, 날짜 2026-12-07을 저장한 뒤 칸 수 4, 날짜 2026-12-08을 다시 저장하고 불러오면 `ClaimedCount`는 4다

### 경계

- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 아무것도 저장하지 않은 계정 A로 불러오면 `ClaimedCount`는 0이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 아무것도 저장하지 않은 계정 A로 불러오면 `LastClaimDate`는 `null`이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 계정 A로 칸 수 7, 날짜 2026-12-08(가장 큰 값)을 저장한 뒤 불러오면 `ClaimedCount`는 7이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 계정 A로 칸 수 0, 날짜 없는 출석을 저장한 뒤 불러오면 `LastClaimDate`는 `null`이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 계정 A의 저장값이 칸 수 8(하나 많음), 날짜 "2026-12-08"이면 `ClaimedCount`는 0이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 계정 A의 저장값이 칸 수 8, 날짜 "2026-12-08"이면 `LastClaimDate`는 `null`이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 계정 A의 저장값이 칸 수 -1(하나 모자람), 날짜 없음이면 `ClaimedCount`는 0이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 계정 A의 저장값이 칸 수 3, 날짜 "2026-13-45"(형식은 맞지만 없는 날짜)이면 `ClaimedCount`는 0이다

### 예외

- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 계정 A의 저장값이 칸 수 3, 날짜 "abc"면 `ClaimedCount`는 0이다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 계정 A의 저장값이 칸 수 3, 날짜 "abc"면 `LastClaimDate`는 `null`이다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 계정 A의 저장값이 칸 수 3, 날짜 "2026/12/08"(다른 형식)이면 `ClaimedCount`는 0이다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 계정 A의 저장값이 칸 수 3이고 날짜 키가 없으면(칸 수와 날짜가 어긋남) `ClaimedCount`는 0이다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 계정 A의 저장값이 칸 수 0, 날짜 "2026-12-08"이면(칸 수와 날짜가 어긋남) `LastClaimDate`는 `null`이다
- [x] [예외] `PlayerPrefsAttendanceRepository` 생성자 — 이메일이 빈 문자열이면 `ArgumentException`을 던진다
- [x] [예외] `PlayerPrefsAttendanceRepository` 생성자 — 이메일이 `null`이면 `ArgumentException`을 던진다
- [x] [예외] `PlayerPrefsAttendanceRepository` 생성자 — 이메일이 빈 문자열이면 `ArgumentException`의 메시지에 "출석을 저장할 계정의 이메일이 비어 있습니다."가 담긴다

## 완료 조건 대조

| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| Given 칸 수 3, 날짜 2026-12-08인 출석을 저장, When 같은 이메일로 불러오면, Then 칸 수 3, 날짜 2026-12-08 | [정상] `Load` 3칸 → `ClaimedCount` 3, `LastClaimDate` 2026-12-08, [정상] `Save` 두 키 값, [정상] 다시 저장하면 덮어씀, [경계] 7칸 |
| Given 아무것도 저장하지 않은 이메일, When 불러오면, Then 0칸, 날짜 없음 | [경계] 저장 없음 → `ClaimedCount` 0, `LastClaimDate` `null`, [경계] 0칸·날짜 없음 저장 → `null` |
| Given 저장된 날짜를 읽을 수 없거나 칸 수가 0~7 밖, When 불러오면, Then 기본값 | [경계] 칸 수 8 → 0·`null`, 칸 수 -1 → 0, 날짜 "2026-13-45" → 0, [예외] 날짜 "abc" → 0·`null`, "2026/12/08" → 0, 칸 수와 날짜 어긋남 2개 |
| Given 계정 A로 칸 수 2 저장, When 계정 B로 불러오면, Then 0칸 | [정상] 계정 A 저장 → 계정 B `ClaimedCount` 0 |
| 완료 조건 밖(시그니처) | [예외] 생성자 빈 이메일·`null` 이메일 예외, 빈 이메일 예외 메시지 |

`AttendanceManager`의 `Awake`(불러오기, 로그인 이메일 없음 처리)와 `TryClaim`(저장 후 알림)은 싱글톤 MonoBehaviour라 EditMode에서 `Awake`가 돌지 않는다. 아래 「Play로 확인」에서 확인한다.

## Play로 확인

- [x] Given 오늘 1일차를 받은 뒤 Play를 멈췄을 때, When 같은 계정으로 다시 Play하고 팝업을 열면, Then 1일차가 '받음'으로 보이고 `ClaimButton`이 꺼져 있다.
  - 자동 Play 확인(2026-12-08 15:52, 로그인 입력은 코드로 넣음): 계정 A로 LoginButton → AttendanceButton → ClaimButton(젬 0→10)을 누르고 Play를 멈춘 뒤 다시 Play해 같은 계정으로 LoginButton → AttendanceButton → 슬롯1 DoneCover·Check 켜짐, ReadyBg·Highlight·Sparkle 꺼짐, ClaimButton.interactable false, MessageText '내일 다시 와서 출석 보상을 받으세요.', HUD 젬 10
- [x] Given 계정 A로 오늘 1일차를 받았을 때, When 처음 쓰는 계정 B로 로그인해 팝업을 열면, Then 1일차를 받을 수 있다.
  - 자동 Play 확인(2026-12-08 15:52, 로그인 입력은 코드로 넣음): 계정 A가 1일차를 받은 뒤 Play를 멈췄다 다시 Play해 처음 쓰는 계정 B로 LoginButton → AttendanceButton → 슬롯1 ReadyBg·Highlight·Sparkle 켜짐, DoneCover·Check 꺼짐, ClaimButton.interactable true, MessageText '오늘 출석 보상을 받으세요.', HUD 젬 0 → ClaimButton을 누르니 슬롯1 받음, 젬 10
