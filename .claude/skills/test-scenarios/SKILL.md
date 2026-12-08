---
name: test-scenarios
description: 이슈 하나를 구현하기 전에 시그니처(클래스·메서드·프로퍼티, 실패하는 경우)를 먼저 정하고, 완료 조건으로 정상·경계·예외 테스트 시나리오를 뽑아 docs/features/{기능}/issue-{N}.md에 적는다. 사용법: /test-scenarios 1 (issues.md의 이슈 번호). 예: "이슈 2 테스트 시나리오 뽑아 줘", "구현 전에 시그니처부터 정하자".
argument-hint: "[기능] <이슈 번호>"
---

# test-scenarios

이슈 하나를 구현하기 **전에** 시그니처를 정하고, 그 시그니처로 테스트 시나리오를 뽑는다. 다음 단계에서 이 시나리오를 실패하는 테스트로 바꾼다.

입력: `$ARGUMENTS`

## 원칙

- **구현 코드와 테스트 코드는 쓰지 않는다.** `.cs` 파일을 만들거나 고치지 않는다. 결과물은 `docs/features/{기능}/issue-{N}.md` 하나다.
- **승인 지점 두 곳**에서 멈추고 답을 기다린다. 답이 오기 전에는 다음 단계로 넘어가지 않는다.
  1. 시그니처 승인 (2단계)
  2. 시나리오 승인 (7단계)
- 확정 스펙(`spec-fixed.md`)과 PRD의 ADR에 적힌 이름과 모양을 그대로 쓴다. 이름을 바꾸거나 스펙에 없는 공개 멤버를 더해야 하면, 시그니처를 보여 줄 때 **스펙과 다른 점**으로 따로 표시하고 이유를 적는다.
- 사용자가 고치라고 하면 고친 뒤 다시 보여 주고 승인을 받는다.
- GitHub Issues, PR, E2E 테스트는 쓰지 않는다. 테스트는 EditMode 테스트만 다룬다.
- 사용자에게 보이는 글은 한국어로 쓴다.

## 0. 입력 풀기

- `$ARGUMENTS`가 숫자 하나면 이슈 번호다. `docs/features/*/issues.md`를 찾아 기능을 정한다.
  - 하나뿐이면 그 기능이다.
  - 여럿이면 어느 기능인지 묻는다. 예: `/test-scenarios attendance 1`
- `$ARGUMENTS`가 `<기능> <번호>`면 그대로 쓴다.
- 번호가 없거나, `issues.md`에 그 번호의 이슈가 없으면 멈추고 알린다.
- `issue-{N}.md`가 이미 있으면 덮어쓰기 전에 무엇이 적혀 있는지 보여 주고, 이어서 할지 새로 쓸지 묻는다.

## 1. 읽고 시그니처 정하기

**읽을 것**

- `docs/features/{기능}/issues.md`의 이슈 N: 설명, 작업 범위, 완료 조건
- `docs/features/{기능}/prd.md`: ADR(특히 구조 ADR), 용어 정의
- `docs/features/{기능}/spec-fixed.md`: 구조 표, 규칙, 저장 키
- 앞 이슈의 `issue-{1..N-1}.md`가 있으면 그 시그니처. **이미 정한 것은 다시 정하지 않고** "앞 이슈에서 정함"으로 표시만 한다.
- 지금 코드: `Assets/01_Script/Outgame/{도메인}/`, 그리고 기준 패턴
  - 엔티티: `Outgame/Upgrade/4.Domain/Upgrade.cs`, `IReadOnlyUpgrade.cs`
  - 기획 테이블: `Outgame/Upgrade/4.Domain/UpgradeSpec.cs`, `UpgradeSpecTableSO.cs`
  - 값 객체: `Outgame/Currency/4.Domain/Currency.cs`
  - 매니저·저장소·유스케이스: `UpgradeManager.cs`, `IUpgradeRepository.cs`, `PlayerPrefsUpgradeRepository.cs`, `PurchaseUpgradeUseCase.cs`
  - 테스트: `Assets/01_Script/Tests/Editor/*/*Tests.cs`
- `CLAUDE.md` 코드 규칙, `.claude/rules/outgame.md`

**정할 것** (이 이슈의 작업 범위에 든 것만)

1. **파일 자리**: 클래스마다 `Assets/01_Script/...` 경로와 계층(1.UI ~ 5.Repository). 테스트 파일 자리는 `Assets/01_Script/Tests/Editor/{도메인}/{대상}Tests.cs`
2. **선언**: 클래스·인터페이스·enum 이름, 상속과 구현, 공개 메서드·프로퍼티·이벤트의 이름, 매개변수, 반환 타입. 인스펙터 필드는 `[SerializeField] private _camelCase`로 적는다. 본문은 쓰지 않는다.
3. **실패하는 경우**: 멤버마다 어떤 입력·상태일 때 무엇을 돌려주는지(`false`, 기본값, `null`) 또는 어떤 예외(`ArgumentException`, `ArgumentOutOfRangeException`, `InvalidOperationException` 등)를 던지는지, 예외 메시지에 무엇을 담는지

**기존 패턴 따르기**

- 엔티티는 `Upgrade`처럼: 생성자에서 기획 값과 상태를 검사해 무엇이 틀렸는지 예외로 알리고, 상태는 `private set`, 변경은 `TryXxx`가 `bool`을 돌려준다. 밖에는 `IReadOnlyXxx`로 넘긴다.
- 기획 값은 `UpgradeSpec`·`UpgradeSpecTableSO`처럼: `[Serializable]` 클래스와 `[SerializeField] private` 필드, 읽기 전용 프로퍼티, `[CreateAssetMenu]` 테이블이 `IReadOnlyList<T>`로 내보낸다.
- 값 객체는 `Currency`처럼 `readonly struct`, 생성자에서 잘못된 값을 막는다.
- 저장소 인터페이스는 4.Domain, 구현은 5.Repository. 저장된 값이 없거나 쓸 수 없으면 기본값을 돌려준다.
- 매니저는 `SingletonBehaviour<T>` 상속, 이벤트는 `public event Action...`, 상태 변경은 `TryXxx`.
- 유스케이스는 `CanExecute` / `Execute`(`bool`).
- 날짜·시간처럼 테스트에서 바꿔야 하는 값은 인자로 받거나 인터페이스로 뺀다. EditMode에서 확인할 계산은 MonoBehaviour 밖의 순수 메서드로 둔다.

## 2. 시그니처 승인 — 멈춤

아래 모양으로 보여 주고 승인을 받는다. **답을 기다린다.**

- 파일 자리 표: `파일 | 계층 | 새로 만듦 / 고침 / 앞 이슈에서 정함`
- 클래스별 선언 코드 블록(본문 없음)
- 실패하는 경우 표: `멤버 | 조건 | 결과(반환값 또는 예외)`
- 스펙과 다른 점(있으면)과 이유
- 정하기 애매했던 곳은 선택지와 추천·이유로 따로 묻는다

## 3. 시그니처 적기

승인된 시그니처를 `docs/features/{기능}/issue-{N}.md` **위쪽**에 적는다. 아래 "issue-{N}.md 모양"을 따른다.

## 4. 테스트 시나리오 뽑기

승인된 시그니처의 공개 멤버마다, 그리고 실패하는 경우 표의 줄마다 시나리오를 뽑는다. EditMode에서 확인할 수 있는 것(순수 C#, `ScriptableObject.CreateInstance`, `JsonUtility`로 채운 기획 값, PlayerPrefs)만 다룬다.

- **정상**: 기대한 입력에서 기대한 결과
- **경계**: 범위의 끝과 바로 바깥, 0과 최대, 같은 날·다음 날, 처음·마지막, 빈 기록
- **예외**: 생성자·검사가 예외를 던지는 입력, `TryXxx`가 `false`를 돌려주고 상태가 그대로인 경우

**형식** (한 줄에 하나, 그대로 지킨다)

```
- [ ] [정상] 대상 — 조건이면 기대 동작이다
- [ ] [경계] 대상 — 조건이면 기대 동작이다
- [ ] [예외] 대상 — 조건이면 기대 동작이다
```

- **대상**: `클래스.멤버` (예: `Attendance.TryClaim`, `AttendanceRewardTableSO.Validate`)
- **조건**: 상태와 입력을 구체적인 값으로 쓴다(예: "칸 수 1, 마지막 날짜 2026-12-08인 출석에 2026-12-08로").
- **기대 동작**: 반환값, 바뀐 상태, 던진 예외 종류와 메시지에 담길 것. 실패하면 "상태는 그대로"까지 적는다.
- 시나리오 하나는 결과 하나만 확인한다. 둘을 확인하려면 둘로 나눈다.
- PlayerPrefs처럼 테스트끼리 나눠 쓰는 상태가 있으면, 조건에 "테스트 전용 이메일" 같은 격리 조건을 적는다.

## 5. 시나리오 적기

`issue-{N}.md` **아래쪽**의 「테스트 시나리오」에 정상 / 경계 / 예외 순서로 적는다.

## 6. 완료 조건과 대조하기

- 이슈의 **EditMode** 완료 조건을 하나씩 시나리오와 짝짓는다. 짝이 없는 완료 조건이 있으면 시나리오를 더한다.
- 대조 결과를 `완료 조건 | 시나리오` 표로 남긴다. 모든 EditMode 완료 조건에 시나리오가 하나 이상 있어야 한다.
- **Play로 확인** 완료 조건은 시나리오로 만들지 않는다. `issue-{N}.md`의 「Play로 확인」에 Given-When-Then 그대로 옮겨 적는다.
- 완료 조건에는 없지만 시그니처 때문에 생긴 시나리오(예: 생성자 검사)는 대조 표에 "완료 조건 밖(시그니처)"으로 표시한다.

## 7. 시나리오 승인 — 멈춤

정상·경계·예외 개수, 대조 표, 더한 시나리오를 요약해 보여 주고 승인을 받는다. **답을 기다린다.** 승인 전에는 테스트 코드를 쓰는 단계로 넘어가지 않는다.

## issue-{N}.md 모양

```markdown
# 이슈 {N}. {이슈 제목}

> 출처: [issues.md](issues.md) 이슈 {N}, [PRD](prd.md), [확정 스펙](spec-fixed.md)

## 시그니처 (승인됨)

### 파일 자리

| 파일 | 계층 | 상태 |
| --- | --- | --- |

### 선언

(클래스별 C# 코드 블록. 본문 없음)

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/{도메인}/{대상}Tests.cs`

### 정상
- [ ] [정상] …

### 경계
- [ ] [경계] …

### 예외
- [ ] [예외] …

## 완료 조건 대조

| 완료 조건 (EditMode) | 시나리오 |
| --- | --- |

## Play로 확인

(issues.md 이슈 {N}의 「Play로 확인」을 그대로 옮긴다)
```

## 마지막 보고

- 만든 파일 경로
- 시그니처 요약(새로 만드는 클래스 수, 스펙과 다른 점)
- 시나리오 개수(정상 / 경계 / 예외)와 대조 결과
- 다음 단계: 시나리오를 실패하는 테스트로 바꾸기
