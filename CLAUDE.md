# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 게임

세로 화면(1080×2400) 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다. Unity 6000.3.22f1과 URP 2D Renderer를 기준으로 하며, 씬은 `Assets/00_Scene/GameScene.unity` 하나다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 게임 서버 저장, 이펙트·대미지 플로터 오브젝트 풀링(LeanPool)
- 만들지 않는 것: 피버, 동료 3종과 동료 탭, 상점·결제·광고, 룰렛·퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | `Capybara` |
| 오리의 자동 공격 | `AutoClicker` |
| 골드·젬 | `CurrencyType.Gold`, `CurrencyType.Gem` |
| 재화 | `Currency` |
| 클릭 파워·자동 파워 | `ClickPower`, `AutoPower` |
| 업그레이드 | `UpgradeType`, `UpgradeSpec` |
| 계정 | `Account`, `PlayerId` |
| 출석 | `AttendanceManager` |

## 파일 자리

- 새 에셋은 `Assets` 아래의 기존 번호 폴더(`00_Scene` ~ `07_Data`)에 둔다. 스크립트는 `Assets/01_Script`, 기획 값은 `Assets/07_Data`에 둔다.
- 프리팹은 `Assets/02_Prefab`의 `Ingame`(Stage, Capybara, Duck, DamageFloater)과 `UI`(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup)로 나눈다.
- `Assets/04_Animation`의 클립과 Animator Controller는 요청 없이 고치지 않는다.
- GameScene의 Hierarchy는 `--- Manager ---`, `--- Click ---`, `--- Game ---`, `--- Sound ---`, `--- UI ---` 다섯 묶음이다. 새 오브젝트도 맞는 묶음 아래에 둔다.
  - Main Camera와 Global Light 2D는 묶음 밖에 있다.
  - BGM은 `--- Sound ---` 아래에 있다.
  - Stage, Capybara, Duck 프리팹은 `--- Game ---` 아래에, HUD는 `--- UI ---` 아래에 있다.
  - EventSystem은 별도 오브젝트가 아니다. `--- UI ---` 오브젝트에 EventSystem과 InputSystemUIInputModule 컴포넌트가 붙어 있다.
- Capybara 프리팹은 루트에 Box Collider 2D가 있고, 자식 `Visual`에 Sprite Renderer와 Animator가 있다.
- Unity가 생성한 파일과 폴더(`*.csproj`, `*.sln`, `Library`, `Temp`, `Logs`, `UserSettings`)는 손으로 고치지 않는다. git에 커밋되는 csproj는 `Tools/Lint/Lint.csproj` 하나뿐이다.
- 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 하고, `.meta` 파일은 에셋과 함께 관리한다.

## 인게임 구조

때리는 쪽 두 곳 → `Capybara.Hit` 한 곳 → 골드와 연출로 갈라진다.

```
Clicker (--- Click ---)  ──Manual, ClickPower──┐
AutoClicker (Duck)       ──Auto, AutoPower─────┤
                                               ▼
                         Capybara.Hit(damage, hitPosition, clickType)
                           ├─ GameManager.AddGold → OnCurrencyChanged → UI_Currency
                           └─ FeedbackContainer.Play(ClickInfo) → 자식의 IFeedback.Play
```

- **때리기**: `Clicker`는 `Pointer.current`에서 손을 뗀 프레임에 `Physics2D.OverlapPoint`로 Capybara를 찾는다. `AutoClicker`는 `_interval`마다 Capybara 위치를 때린다. 파워는 `GameManager.ClickPower`·`AutoPower`에서 읽는다.
- **`ClickInfo`**: 대미지·맞은 위치·`ClickType`(Manual/Auto)을 담은 읽기 전용 구조체다. 연출에 넘기는 값은 여기에 더한다.
- **피드백**: `FeedbackContainer`(Capybara 루트)가 `Awake`에서 자식의 `IFeedback`을 모아 차례로 재생한다. 새 연출은 `IFeedback`을 구현한 컴포넌트를 Capybara 아래에 붙이면 되고, `Capybara`나 `FeedbackContainer`는 고치지 않는다.
  - Capybara 루트: `CameraShakeFeedback`
  - `Visual`: `FlashFeedback`, `ScaleFeedback`, `DamageFloaterFeedback`, `EffectFeedback`
  - `Sound`: `SoundFeedback`
- **띄우는 오브젝트**: 대미지 숫자(`DamageFloater`)와 파티클 이펙트는 카피바라를 따라가지 않도록 부모 없이 `LeanPool.Spawn`으로 꺼내고 `LeanPool.Despawn`으로 돌려보낸다. `Instantiate`·`Destroy`를 쓰지 않는다.
  - 풀링되는 컴포넌트가 상태를 정리해야 하면 `IPoolable.OnDespawn`에서 한다(예: `DamageFloater`가 남은 Tween을 끊는다). 꺼낼 때 값은 `Show` 같은 시작 메서드에서 매번 다시 정한다.
  - 이펙트 프리팹 파티클의 Stop Action은 `None`으로 둔다. `Destroy`면 스스로 지워져 풀로 돌아오지 못한다.

## UI

- 제공된 UI 프리팹과 그 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 사용한다. UI 프리팹의 Canvas Scaler는 기준 해상도 1080×2400이다.
- 기본 TMP 글꼴 대신 `Assets/06_Font`의 `LilitaOne SDF`와 `ONE-Mobile-POP SDF` 에셋을 쓰고, 세로 화면에서 배치를 확인한다.

## 입력

- 신형 Input System만 쓴다(Player Settings의 Active Input Handling이 Input System 전용이다). 누름은 `Pointer.current`로 받고 `Input.GetMouseButtonDown`은 쓰지 않는다.
- 액션 파일은 `Assets/Settings/InputSystem_Actions.inputactions`다. uGUI 입력은 InputSystemUIInputModule로 받는다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다. 표에서 *로 표시한 규칙은 `.editorconfig`에 정의되어 있어 커밋할 때 자동으로 검사된다. 검사 대상은 `Assets/01_Script/**.cs`뿐이다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | `Capybara`, `Hit`, `ClickPower` |
| private 필드* | `_camelCase` | `_clickPower` |
| 매개변수·지역 변수 | camelCase | `damage` |
| const·static readonly* | PascalCase | `MaxLevel` |
| 인터페이스 | I + PascalCase | `IFeedback` |
| 접근 제한자* | 인터페이스 멤버를 빼고 항상 적는다. `Awake`, `Update` 같은 Unity 메서드에도 `private`을 적는다 | |
| 들여쓰기* | 공백 4칸 | |
| 중괄호* | 새 줄에서 연다 | |

- 인스펙터로 내보낼 필드는 `[SerializeField] private _camelCase`로 쓴다. public 필드는 쓰지 않는다.
- 코드에 한국어 주석을 단다. 클래스 위에는 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.
- 함수를 나눌 때 과도하게 추상화하지 않는다. 재사용하지 않는 코드는 호출 깊이 1~2단계까지만 분리한다. 예: `Update` → `HandleClick`
- 매니저는 UI를 모른다. 매니저 코드에서 UI 클래스나 `TMPro`·`UnityEngine.UI`를 참조하지 않는다. 값이 바뀌면 매니저는 `public event Action`으로 알리기만 하고, UI가 그 이벤트를 구독해 스스로 갱신한다. 예: `GameManager.OnCurrencyChanged` → `UI_Currency.Refresh`
- UI는 `Update`에서 매 프레임 갱신하지 않는다. `Start`에서 이벤트를 구독하고 처음 값을 한 번 그리며, `OnDestroy`에서 매니저가 남아 있는지 확인한 뒤 구독을 해제한다.
- 싱글톤은 `static _instance`와 `Awake` 중복 검사를 클래스마다 직접 쓰지 않고, `Assets/01_Script/Core/SingletonBehaviour.cs`를 상속한다. 예: `public class GameManager : SingletonBehaviour<GameManager>`. `Awake`나 `OnDestroy`가 필요하면 `protected override`로 재정의하고 `base.Awake()`, `base.OnDestroy()`를 먼저 호출한다.

## 커밋 검사 (Husky.Net)

**pre-commit**: 아래 명령으로 코드 스타일을 검사한다. 위반하면 커밋이 막힌다.

```sh
dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn
```

- `Tools/Lint/Lint.csproj`는 검사 전용 프로젝트다. 빌드에는 쓰지 않는다. `../../Assets/01_Script/**/*.cs`를 포함하고 Unity 어셈블리는 참조하지 않는다.
- 이 경로에 맞는 파일이 없으면 검사가 에러 없이 통과한다. 스크립트 폴더 경로를 바꿀 때는 `Lint.csproj`, `.editorconfig`의 `[Assets/01_Script/**.cs]` 섹션, `.gitignore`를 함께 고친다.

**commit-msg**: 커밋 메시지는 `<type>(<scope>)?!?: <설명>` 형식이어야 한다.

- type: `asset | build | chore | ci | docs | feat | fix | perf | refactor | revert | style | test`
- 에셋 변경에는 `asset`을 쓴다. 예: `feat: 클릭 시 골드 증가`, `asset(sprite): 카피바라 스프라이트 추가`

- 변경사항이 여러 작업에 걸쳐 있으면 한 번에 커밋하지 않고, 의미 있는 작업 단위로 나눠 각각 커밋한 뒤 푸시한다. 예: 스킬 추가와 피드백 추가는 커밋을 따로 만든다. 씬·프리팹 변경은 그 변경이 필요한 작업의 커밋에 함께 넣는다.

`.husky/*` 파일은 `.gitattributes`에서 LF 줄바꿈으로 고정되어 있다.

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 코드를 고친 뒤에는 Unity Console에 컴파일 오류가 없는지 확인한다.
