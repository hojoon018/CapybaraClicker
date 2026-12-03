---
name: add-feedback
description: IFeedback을 구현하는 새 피드백 컴포넌트를 추가할 때 쓴다. 예: 피드백 추가, 타격 시 화면 흔들기, 대미지 숫자 띄우기, 카피바라를 때렸을 때의 새 연출.
---

# add-feedback

카피바라를 때렸을 때 재생되는 새 연출을 `IFeedback` 구현체 하나로 추가한다.

## 먼저 읽을 것

- `CLAUDE.md` (범위, 코드 규칙, 파일 자리)
- `Assets/01_Script/Ingame/Feedback/IFeedback.cs`
- `Assets/01_Script/Ingame/Feedback/FeedbackContainer.cs`
- 같은 폴더의 기존 피드백 (`ScaleFeedback.cs`, `FlashFeedback.cs`, `SoundFeedback.cs` 등)
- `Assets/01_Script/Ingame/Click/ClickInfo.cs` (연출에 넘어오는 값)

## 작업 순서

1. `IFeedback.Play(ClickInfo clickInfo)`의 매개변수(`Damage`, `HitPosition`, `ClickType`)를 확인하고, 새 연출에 필요한 참조(컴포넌트, 프리팹 등)와 조절값(세기, 시간 등)을 정한다.
2. `Capybara`, `FeedbackContainer`, `IFeedback`, `ClickInfo`, `GameManager`나 기존 피드백을 바꿔야 한다면 **파일을 만들기 전에 멈추고** 무엇을 왜 바꿔야 하는지 사용자에게 알린다. 승인 없이 고치지 않는다.
3. `Assets/01_Script/Ingame/Feedback/<이름>Feedback.cs` 파일 **하나만** 만든다. 클래스 이름은 파일 이름과 같게 하고 `MonoBehaviour, IFeedback`을 구현한다.
4. 서식 검사를 돌린다.
   ```sh
   dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn
   ```
   위반이 있으면 `dotnet format Tools/Lint/Lint.csproj whitespace`로 고친 뒤 다시 검사한다.
5. Unity 에디터가 연결돼 있으면(unity-editor-mcp) 다시 컴파일하고 Console에 오류가 없는지 확인한다. 연결이 없으면 "컴파일 미확인"으로 보고한다.

## 구현 규칙

- `Play`는 연출만 한다. 골드나 게임 데이터를 바꾸지 않는다. 다른 피드백, `Capybara`, `GameManager`를 참조하지 않는다.
- 조절값은 기본값을 둔 `[SerializeField] private` 필드로 둔다. 고정된 참조(자기 `SpriteRenderer`, `AudioSource`, 카메라 등)는 `Awake`에서 한 번 찾아 둔다. `Play`에서 매번 찾지 않는다.
- 같은 대상에 Tween을 다시 시작할 때는 `DOKill()`로 이전 Tween을 끊고, `Awake`에서 저장한 기준값(원래 위치, 크기, 색)으로 되돌린 뒤 시작한다. 연타해도 값이 누적되어 어긋나지 않아야 한다.
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않는다. `Awake`에서 `Debug.LogError`로 어느 오브젝트의 어느 칸이 비었는지 알린다. 같은 오브젝트의 필수 컴포넌트는 `[RequireComponent]`로 강제한다.
- 씬과 프리팹은 건드리지 않는다. 컴포넌트를 붙이고 칸을 연결하는 일은 사용자에게 안내만 한다.
- `CLAUDE.md`의 코드 규칙을 따른다: 클래스 위 한 줄 한국어 주석, 메서드 안 단계마다 한 줄 주석, 접근 제한자 명시(Unity 메서드 포함), `_camelCase` private 필드, 새 줄 중괄호, 공백 4칸. 오브젝트 풀링처럼 `CLAUDE.md`가 범위 밖이라고 한 기능은 넣지 않는다.

## 보고할 것

- 새로 만든 파일 경로, 기존 파일 변경 여부(원칙적으로 없음)
- 서식 검사 결과, Console 확인 여부(또는 컴파일 미확인)
- 붙일 오브젝트: `FeedbackContainer`가 자식의 `IFeedback`을 모으므로 Capybara 아래 어느 오브젝트에 붙일지(예: 스프라이트 연출이면 `Visual`)
- 연결할 Inspector 칸과 넣을 값
- Play 모드에서 카피바라를 눌렀을 때 보일 동작
