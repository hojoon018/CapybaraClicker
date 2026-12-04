---
paths:
  - "Assets/01_Script/Outgame/**/*.cs"
  - "Assets/01_Script/UI/**/*.cs"
---

# 아웃게임 구조

모든 아웃게임 기능(재화, 업그레이드, 그리고 앞으로 만들 계정·출석 등)은 같은 다섯 계층을 따른다.

## 폴더

- 기능(도메인)마다 `Outgame/<도메인>/` 폴더를 하나 만들고, 그 아래에 계층 번호를 붙인 폴더 `2.UseCase`, `3.Manager`, `4.Domain`, `5.Repository`를 둔다. 예: `Outgame/Upgrade/3.Manager`
- 1계층(화면)은 `Outgame`이 아니라 `UI/<도메인>/`에 둔다. 예: `UI/Upgrade/UI_UpgradeItem`
- 필요한 계층 폴더만 만든다. 다른 도메인과 협력할 일이 없으면 `2.UseCase`는 없다(재화처럼).

## 다섯 계층

- **1.Presentation(UI)**: 값을 그리고 입력을 받는 MonoBehaviour. `Start`에서 매니저 이벤트를 구독하고 처음 값을 한 번 그리며, `OnDestroy`에서 해제한다.
  상태를 직접 바꾸지 않는다. 읽기는 매니저의 `Get`, 행동은 UseCase나 매니저 메서드를 부른다.
- **2.UseCase**: 여러 도메인이 협력하는 시나리오 하나를 맡는 일반 C# 클래스(MonoBehaviour 아님). 예: "재화로 업그레이드를 산다"
  매니저끼리는 서로 부르지 않으므로, 도메인을 넘나드는 일은 여기서 한다.
- **3.Manager**: 한 도메인의 객체들을 들고 관리하는 싱글톤(예: `SingletonBehaviour<T>` 상속). `Awake`에서 저장소로 불러오고, 바뀌면 저장한 뒤 `event Action`으로 알린다.
  밖으로는 읽기 전용 약속만 넘기고, 상태 변경은 매니저 메서드(`TryXxx`)로만 받는다. UI를 모른다.
- **4.Domain**: 게임 규칙을 가진 값 객체·엔티티와, 저장소 인터페이스를 둔다. Unity 씬이나 매니저를 모르는 순수 C#이다.
  기획 값(`[Serializable]` 스펙, 기획 테이블 ScriptableObject)도 이 계층에 둔다.
- **5.Repository**: 4계층의 저장소 인터페이스를 구현해 실제로 저장하고 불러온다. 예: PlayerPrefs
  변환과 저장만 하고 게임 규칙은 갖지 않는다.

## 참조 방향

- 위에서 아래로만 참조한다: Presentation → UseCase → Manager → Domain. Repository는 Domain의 인터페이스를 구현하므로 Domain을 향한다.
- 아래 계층은 위 계층을 모른다. 위로 알릴 일은 매니저의 이벤트로만 한다.
- 예외:
  - UI는 읽기(`Get`)와 이벤트 구독을 위해 UseCase를 건너뛰고 매니저를 직접 참조할 수 있다.
  - 매니저는 저장소를 인터페이스로만 부르지만, `Awake`에서 구현 클래스를 `new`로 만드는 한 줄만은 구현을 안다.
  - 인게임 코드는 매니저를 직접 부른다. 예: 카피바라를 때리면 `CurrencyManager.Add`, 클리커는 `UpgradeManager.ClickPower`를 읽는다.

## 구성 요소

- **값 객체** (4.Domain): 만든 뒤 바뀌지 않는 `readonly struct`. 값이 같으면 같은 것으로 보고, 연산은 새 값을 만든다.
  생성자에서 잘못된 값(음수, NaN 등)을 예외로 막는다. 예: `Currency`
- **엔티티** (4.Domain): 식별자(예: 종류)로 구별되는 클래스. 기획 값과 변하는 상태(레벨 등)를 들고, 생성자에서 기획 값을 검사해 무엇이 틀렸는지 예외로 알린다.
  상태는 `private set`이고 `TryXxx`(성공 여부 `bool`)로만 바뀐다. 밖에는 `IReadOnlyXxx`(변경 메서드 없는 약속)로 넘긴다. 예: `Upgrade`, `IReadOnlyUpgrade`
- **저장소**: 인터페이스(`IXxxRepository`, Save·Load)는 4.Domain, 구현은 5.Repository에 둔다. 기획 값은 테이블에 있으므로 변하는 상태만 저장한다.
  저장된 값이 없거나 쓸 수 없으면 기본값으로 돌려준다. 키는 도메인 접두어 + 종류다. 예: `Upgrade_ClickFlat`
- **유스케이스** (2.UseCase): `CanExecute`(할 수 있는지)와 `Execute`(실행, `bool` 반환)를 둔다. UI는 `CanExecute`로 버튼을 켜고 끈다.
  `Execute`는 `CanExecute`를 다시 확인하고, 비용을 먼저 뺀 뒤 상태를 바꾼다. 예: `PurchaseUpgradeUseCase`
