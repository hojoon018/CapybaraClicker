---
name: tdd-red
description: 승인된 테스트 시나리오(docs/features/{기능}/issue-{N}.md)를 실패하는 NUnit EditMode 테스트로 바꾸고, 테스트가 컴파일되도록 시그니처대로 빈 껍데기(stub)를 만든다. 사용법: /tdd-red 1 (이슈 번호). 예: "이슈 1 실패하는 테스트 만들어 줘", "레드 단계 해 줘".
argument-hint: "[기능] <이슈 번호>"
---

# tdd-red

승인된 테스트 시나리오를 **실패하는 테스트 코드**로 바꾼다. 테스트가 컴파일되도록 시그니처대로 빈 껍데기(stub)만 만들고, 구현은 하지 않는다. 앞 단계는 `/test-scenarios`, 다음 단계는 구현(Green)이다.

입력: `$ARGUMENTS`

## 제약

- **테스트 파일과 stub만 만든다.** stub에 구현을 넣지 않는다. 메서드·프로퍼티·생성자 본문은 `throw new NotImplementedException();` 한 줄이다.
- 씬, 프리팹, 에셋(`.asset`, ScriptableObject 인스턴스)은 만들지 않는다.
- 이미 구현된 코드는 고치지 않는다. 기존 파일에 없는 멤버만 stub으로 더한다.
- 시그니처나 시나리오를 바꿔야 할 것 같으면 바꾸지 말고 멈춰서 알린다. 고치는 일은 `/test-scenarios`에서 한다.
- `CLAUDE.md`의 코드 규칙을 지킨다. stub과 테스트도 커밋 검사(`dotnet format`) 대상이다.
- 사용자에게 보이는 글은 한국어로 쓴다.

## 0. 입력 풀고 확인하기

- `$ARGUMENTS`가 숫자 하나면 이슈 번호다. `docs/features/*/issue-{N}.md`를 찾아 기능을 정한다. 여럿이면 어느 기능인지 묻는다(예: `/tdd-red attendance 1`). `<기능> <번호>`면 그대로 쓴다.
- `issue-{N}.md`가 없거나, 「시그니처 (승인됨)」 또는 「테스트 시나리오」가 없으면 멈추고 `/test-scenarios {N}`을 먼저 하라고 알린다.
- **기준선**: 아무것도 만들기 전에 EditMode 테스트를 한 번 돌린다(4단계의 명령). 기존 테스트 수와 결과를 기억한다. 이미 실패하는 기존 테스트가 있으면 멈추고 알린다. 새 테스트의 실패와 섞이면 판단할 수 없다.

## 1. 읽기

- `issue-{N}.md`: 파일 자리 표, 선언, 실패하는 경우 표, 테스트 파일 경로, 공통 준비, 시나리오 목록
- 앞 이슈의 `issue-*.md`: "앞 이슈에서 정함"으로 표시된 멤버
- 기존 테스트 모양: `Assets/01_Script/Tests/Editor/*/*Tests.cs` (특히 `UpgradeTests.cs`의 JSON으로 기획 값 채우기, `CurrencyTests.cs`의 `Assert.Throws`)
- 파일 자리 표에 "고침"이나 "앞 이슈에서 정함"인 파일은 지금 내용을 읽는다.

## 2. stub 만들기

시그니처의 **선언 그대로** 만든다. 목적은 테스트가 컴파일되게 하는 것뿐이다.

| 시그니처 | stub |
| --- | --- |
| 클래스·인터페이스·enum·struct 선언, 상속과 구현, 특성(`[Serializable]`, `[CreateAssetMenu]`) | 그대로 적는다 |
| `[SerializeField] private` 필드, `const` | 그대로 적는다(선언이지 구현이 아니다) |
| enum 값 | 그대로 적는다 |
| 메서드, 생성자, Unity 메서드(`Awake`, `Start` 등) | 본문은 `throw new NotImplementedException();` |
| 프로퍼티 | `public T Name => throw new NotImplementedException();` |
| 인터페이스 멤버 | 선언만 |

- 자리: `issue-{N}.md` 파일 자리 표의 경로. 파일 이름 = 클래스 이름(Unity가 MonoBehaviour·ScriptableObject를 찾으려면 같아야 한다).
- `using System;`을 넣는다(`NotImplementedException`).
- 주석: 클래스 위에 무엇을 하는 클래스인지 한 줄(시그니처의 주석), 각 stub 본문 위에 `// 구현 전: 테스트가 컴파일되도록 둔 빈 껍데기다.` 한 줄.
- 필드를 아직 읽는 곳이 없어 생기는 경고는 그대로 둔다. 경고를 없애려고 구현을 넣지 않는다.
- 만든 stub은 씬·프리팹에 붙이지 않는다. 붙어 있지 않으므로 Unity 메서드의 `throw`는 실행되지 않는다.

## 3. 시나리오를 NUnit 테스트로 바꾸기

**자리**: `issue-{N}.md`에 적힌 테스트 파일(예: `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTableTests.cs`). 파일이 이미 있으면 테스트만 더한다.

**클래스 모양** (기존 테스트처럼)

```csharp
using System;
using NUnit.Framework;
using UnityEngine;

// {대상}이 정해 둔 규칙대로 동작하는지 확인하는 테스트.
public class {대상}Tests
{
    [Test]
    public void 조건이면_기대_동작이다()
    {
        // 준비: …
        // 실행: …
        // 확인: …
    }
}
```

**이름**: 시나리오 `- [ ] [분류] 대상 — 조건이면 기대 동작이다`에서 **「조건이면 기대 동작이다」**를 메서드 이름으로 쓴다.

- 띄어쓰기는 `_`로 잇는다. 예: `칸이 6개(하나 모자람)면 InvalidOperationException을 던진다` → `칸이_6개면_InvalidOperationException을_던진다`
- 식별자에 쓸 수 없는 글자(괄호, 쉼표, 마침표, 따옴표, `-`, 백틱)는 빼거나 말로 바꾼다. 괄호 안 설명은 빼도 된다. `-10` → `음수_10`, `0.01` → `0점01`
- 숫자로 시작하면 대상 멤버 이름을 앞에 붙인다. 예: `1일차 양이 0이면 …` → `Validate_1일차_양이_0이면_…`
- 같은 클래스 안에서 이름이 겹치면 조건의 값을 더 넣어 구별한다.

**본문**

- 준비 / 실행 / 확인 주석을 단다. 준비와 실행이 한 줄이면 `// 준비와 실행: …`으로 합친다(`CurrencyTests` 모양).
- 시나리오의 조건 값을 그대로 쓴다. 공통 준비가 적혀 있으면 `private static` 도우미 메서드 하나로 만든다(예: 확정 보상 7칸 테이블 만들기).
- 기획 값(`[Serializable]` 클래스, ScriptableObject)은 `JsonUtility.FromJson` / `JsonUtility.FromJsonOverwrite`로 private 직렬화 필드를 채운다. 시나리오가 리플렉션을 말하면 그때만 리플렉션을 쓴다.
- `ScriptableObject.CreateInstance`로 만든 것은 `[TearDown]`에서 `UnityEngine.Object.DestroyImmediate`로 지운다.
- PlayerPrefs를 쓰면 시나리오의 격리 조건(테스트 전용 키)을 지키고, `[SetUp]`/`[TearDown]`에서 그 키를 지운다.
- 확인은 시나리오 하나에 결과 하나다.
  - 값: `Assert.That(actual, Is.EqualTo(expected))`, 실수는 `.Within(1e-9)`
  - 예외: `var exception = Assert.Throws<T>(…);` 뒤에 메시지가 시나리오에 있으면 `Assert.That(exception.Message, Does.Contain("…"))`
  - 실패 후 상태가 그대로인지 확인하는 시나리오면 실행 전 값을 저장해 두고 비교한다.
- 시나리오에 없는 테스트를 더하지 않는다. 테스트 수 = 시나리오 수다.

## 4. 돌려서 실패 확인하기

1. **서식 검사**
   ```sh
   dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn
   ```
   위반이 있으면 `dotnet format Tools/Lint/Lint.csproj whitespace`로 고치고 다시 검사한다.
2. **컴파일** (Unity Editor가 켜져 있어야 한다)
   ```sh
   unity recompile --json --no-banner --no-color --non-interactive
   ```
3. **EditMode 테스트 전체**
   ```sh
   unity command test run --mode editor --json --no-banner --non-interactive --result-only
   ```
   - `test run`에는 `--no-color`가 없다. 넣으면 인수 오류로 테스트가 돌지 않는다.
   - 모두 통과하면 테스트별 결과 JSON 배열이 나온다. 하나라도 실패하면 `COMMAND_FAILED`와 실패한 테스트 이름만 나오고, **실패 이유는 나오지 않는다.** 이때는 Unity가 남긴 `%USERPROFILE%/AppData/LocalLow/{CompanyName}/{ProductName}/TestResults.xml`(이 프로젝트: `DefaultCompany/CapybaraClicker`)을 읽는다. 파일의 `start-time`이 방금 돌린 시각인지 확인하고, `test-case`마다 `result`와 `failure/message`를 본다.

   CLI가 안 되면 unity-editor-mcp의 테스트 실행 도구를 쓴다. 둘 다 안 되면 "테스트 실행 못 함"으로 보고하고 멈춘다. 결과를 지어내지 않는다.

**판정** (테스트마다)

| 결과 | 판단 | 할 일 |
| --- | --- | --- |
| 새 테스트가 `NotImplementedException`으로 실패 | 맞는 실패 | 그대로 둔다 |
| 새 테스트가 `Assert.Throws<T>`에서 "기대한 T가 아니라 `NotImplementedException`"으로 실패 | 맞는 실패 | 그대로 둔다 |
| 컴파일 오류 | 잘못된 실패 | 테스트나 stub의 선언을 고친다(구현은 넣지 않는다) |
| 새 테스트가 다른 이유(`NullReferenceException`, 준비 코드 오류, 잘못된 JSON 등)로 실패 | 잘못된 실패 | 테스트를 고친다 |
| 새 테스트가 처음부터 통과 | 알릴 것 | 왜 통과하는지 적는다(예: `const`나 enum 값만 확인함, JSON으로 채운 필드를 그대로 읽음). 시나리오가 구현 없이도 참이면 그 사실을 알린다. 억지로 실패하게 만들지 않는다 |
| 기존 테스트가 실패 | 잘못됨 | stub이 기존 코드를 깨뜨렸는지 보고 고친다. 기존 테스트는 모두 통과해야 한다 |

고친 뒤에는 2~3을 다시 돌린다.

**Stop 훅 주의**: `.claude/hooks/domain-tests.sh`는 커밋하지 않은 `4.Domain` 변경이 있으면 멈출 때 EditMode 테스트를 돌리고, 실패가 있으면 "테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다"며 멈춤을 막는다. 레드 단계에서는 새 테스트의 실패가 **의도한 결과**다. 훅이 알린 실패가 모두 4단계 판정에서 "맞는 실패"면, 테스트도 stub도 고치지 말고 그 목록을 보고에 넣는다. 훅은 두 번째 멈춤에서 다시 막지 않는다.

## 5. 보고

첫 줄은 이 형식 그대로 쓴다.

```
새 테스트 {N}개 중 {N}개 실패, 기존 테스트 {N}개 통과
```

이어서:

- 만든 파일: stub 파일 목록과 테스트 파일
- 실패 이유 표: `테스트 이름 | 시나리오 분류 | 실패 이유` (모두 `NotImplementedException` 계열이어야 한다)
- 처음부터 통과한 테스트와 그 이유(있으면)
- 고친 것(컴파일 오류, 잘못된 실패를 고친 내용, 있으면)
- 서식 검사 결과
- 다음 단계: 구현으로 테스트를 통과시키기(Green)

커밋은 사용자가 부탁할 때만 한다. 이때 메시지는 `test({기능}): 이슈 {N} 실패하는 테스트와 stub 추가`처럼 쓴다.
