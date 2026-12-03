---
paths:
  - "Assets/01_Script/Ingame/**"
  - "Assets/01_Script/UI/**"
---

# 인게임 구조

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
