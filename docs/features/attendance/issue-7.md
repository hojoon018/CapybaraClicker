# 이슈 7. 수령 연출

> 출처: [issues.md](issues.md) 이슈 7, [PRD](prd.md), [확정 스펙](spec-fixed.md) 「연출」

## 시그니처 (승인됨)

수령에 성공하면 `UI_AttendancePopup`이 프리팹에 이미 있는 `Confetti`·`FxRays`를 켰다가 1초 뒤 끈다(issues.md 이슈 7 「확정 값」). 두 오브젝트의 처음 상태는 프리팹에서 꺼 두고, 코드로 처음 상태를 끄지 않는다. 코드로 움직임을 만들지 않고, `04_Animation`을 고치지 않고, 효과음은 넣지 않는다. 화면 연출만 다루므로 EditMode로 확인할 완료 조건이 없고, 공개 멤버도 늘지 않는다.

### 파일 자리

| 파일 | 계층 | 상태 |
| --- | --- | --- |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | 1.UI | 고침(연출 오브젝트 칸, 수령 성공 시 켰다가 1초 뒤 끄기) |
| `Assets/02_Prefab/UI/UI_AttendancePopup.prefab` | 프리팹 | 고침(`Confetti`·`FxRays`를 꺼 둔 채 저장, 새 칸에 연결) |
| `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` | 2.UseCase | 앞 이슈에서 정함(`Execute`가 `bool`을 돌려준다. 성공 여부를 이 값으로 안다) |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | 3.Manager | 앞 이슈에서 정함(고치지 않는다) |

테스트 파일은 만들지 않는다(EditMode 완료 조건 없음).

### 선언

```csharp
// 출석 팝업. 열고 닫고, 7칸에 보상과 상태를 그리고, 수령 버튼으로 오늘 보상을 받는다.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private GameObject _confetti;      // 새로 더함: 프리팹의 Confetti (처음엔 꺼 둠)
    [SerializeField] private GameObject _fxRays;        // 새로 더함: 프리팹의 FxRays (처음엔 꺼 둠)

    private const float ClaimEffectSeconds = 1f;        // 새로 더함: 연출을 켜 두는 시간(확정 값 1초)

    private Coroutine _claimEffectRoutine;              // 새로 더함: 도는 중인 연출

    private void OnClaimButtonClicked();                // 고침: Execute()가 true일 때만 연출을 시작한다
    private IEnumerator PlayClaimEffect();              // 새로 더함: 두 오브젝트를 켜고 ClaimEffectSeconds 뒤 끈다
    private void OnDisable();                           // 새로 더함: 연출 도중 팝업이 닫히면 연출을 멈추고 두 오브젝트를 끈다

    public void Open();                                 // 앞 이슈에서 정함
    public void Close();                                // 앞 이슈에서 정함
}
```

- 다시 시작: `_claimEffectRoutine`이 있으면 `StopCoroutine`으로 멈춘 뒤 새로 시작한다. 연출은 하나만 돈다.
- 처음 상태: `Awake`·`Start`에서 두 오브젝트를 끄지 않는다. 프리팹에서 꺼 둔 상태를 그대로 쓴다.

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `UI_AttendancePopup.OnClaimButtonClicked` | `ClaimAttendanceUseCase.Execute()`가 `false`(이미 받음, 매니저 없음, 기록 실패) | 연출을 켜지 않는다 |
| `UI_AttendancePopup.Awake` | `_confetti` 또는 `_fxRays`가 비어 있음 | `Debug.LogError`로 알린다(앞 칸들과 같은 방식) |
| `UI_AttendancePopup.PlayClaimEffect` | 연출 도중 팝업이 닫힘(`OnDisable`) | 코루틴을 멈추고 두 오브젝트를 끈다. 다시 열 때 켜진 채 남지 않는다 |

### 스펙과 다른 점

- `_confetti`, `_fxRays`, `ClaimEffectSeconds`, `_claimEffectRoutine`, `PlayClaimEffect`, `OnDisable`: 모두 private이라 공개 멤버는 늘지 않는다. 이름은 프리팹 오브젝트 이름(`Confetti`, `FxRays`)과 작업 범위(「켰다가 1초 뒤 끈다」)를 그대로 옮겼다. 1초와 프리팹에서 꺼 두기는 issues.md 이슈 7 「확정 값」(2026-12-08 사람이 정함)이 근거다.

## 테스트 시나리오

EditMode로 확인할 완료 조건이 없어 시나리오를 만들지 않는다(issues.md 이슈 7 「EditMode: 없음. 화면 연출만 다룬다.」).

## 완료 조건 대조

| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |
| 없음 | 없음 |

## Play로 확인

- [x] Given 오늘 받을 수 있을 때, When `ClaimButton`을 누르면, Then `Confetti`와 `FxRays`가 잠깐 켜졌다가 꺼지고, 그 칸은 '받음'으로 바뀐다.
  - 자동 Play 확인(2026-12-08 18:37): 새 계정으로 로그인해 열린 팝업의 `ClaimButton` 누름 → `Confetti`·`FxRays` 켜짐(true) 뒤 1초 지나 꺼짐(false), Slot1 `Check` 켜짐·`Highlight` 꺼짐, 안내 글 '내일 다시 와서 출석 보상을 받으세요.', `ClaimButton` 비활성
- [x] Given 오늘 이미 받았을 때, When 팝업을 다시 열면, Then `Confetti`와 `FxRays`는 꺼져 있다.
  - 자동 Play 확인(2026-12-08 18:37): 받은 계정으로 Play를 다시 시작해 로그인(팝업 닫힌 채 시작) 후 `AttendanceButton` 누름 → 팝업 켜짐, `Confetti`·`FxRays` 꺼짐(false), Slot1 '받음'
- [x] Given 수령 연출이 끝났을 때, When 팝업을 닫았다 다시 열면, Then 연출 오브젝트가 켜진 채 남아 있지 않다.
  - 자동 Play 확인(2026-12-08 18:36): 수령하고 1초 넘게 지난 뒤 `CloseButton` → `AttendanceButton` 누름 → 팝업 다시 켜짐, `Confetti`·`FxRays` 꺼짐(false)
