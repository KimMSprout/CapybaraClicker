---
paths:
  - "Assets/01_Script/Ingame/**"
---

# 인게임 구조

스크립트는 `01_Script/Core`(공용)와 `Ingame/{Capybara,Click,DamageFloater,Effect,Feedback}`로 나눕니다. 재화, 업그레이드, UI는 아웃게임이며 `.claude/rules/outgame.md`를 따릅니다.

## 타격 흐름

1. 입력: `Clicker`(`--- Click ---` 아래)가 `Pointer.current`의 누름을 월드 좌표로 바꾸고 `Physics2D.OverlapPoint`로 `Capybara`를 찾아 `Hit(UpgradeManager.ClickPower, 맞은 위치, ClickType.Manual)`을 부릅니다. `AutoClicker`(씬의 `Duck`에 붙음)는 `_interval`마다 카피바라 위치로 `Hit(UpgradeManager.AutoPower, …, ClickType.Auto)`를 부릅니다.
2. 타격: `Capybara.Hit`이 `ClickInfo`(대미지, 맞은 위치, `ClickType`)를 만들고, 대미지만큼 골드를 `CurrencyManager.Add`로 더한 뒤 `FeedbackContainer.PlayAll`에 넘깁니다.
3. 연출: `FeedbackContainer`는 `Awake`에서 자신과 자식의 `IFeedback`을 모두 모아 두고, 타격마다 같은 `ClickInfo`로 `Play`를 부릅니다.

## 피드백

| 컴포넌트 | 붙은 곳 | 하는 일 |
| --- | --- | --- |
| `ScaleFeedback` | `Capybara` 프리팹 루트 | `DOPunchScale`로 움찔 |
| `FlashFeedback` | `Capybara` 프리팹 루트 (자식 `Visual`의 Sprite Renderer 사용) | 색 번쩍임 |
| `CameraShakeFeedback` | 씬의 `Capybara` 인스턴스 루트 | 직접 클릭일 때만 메인 카메라 흔들기 |
| `DamageFloaterFeedback` | 씬의 `Capybara` 인스턴스 루트 | 맞은 자리 ± 랜덤 오프셋에 `DamageFloater` 띄우기 |
| `EffectFeedback` | 씬의 `Capybara` 인스턴스 루트 | 맞은 자리에 `02_Prefab/Effect/`의 파티클 재생 |
| `SoundFeedback` | 씬의 `Capybara` 인스턴스 자식 `Sound` (Audio Source) | 피치를 0.9~1.1로 바꿔 효과음 재생 |

- 새 연출은 `IFeedback`을 구현한 컴포넌트를 카피바라나 그 자식에 붙입니다. `FeedbackContainer`가 알아서 찾으므로 `Capybara`와 `FeedbackContainer`는 고치지 않습니다 (`add-feedback` 스킬).
- 직접 클릭과 자동 공격을 다르게 보여야 하면 각 피드백 안에서 `clickInfo.ClickType`으로 나눕니다.
- 트윈은 DOTween을 씁니다. 다시 재생하기 전에 `DOKill`로 이전 트윈을 끊습니다.

## 풀링

- 대미지 숫자와 이펙트는 `Instantiate`/`Destroy` 대신 static 팩토리 `DamageFloaterFactory`, `EffectFactory`로 꺼내고 돌려줍니다. 둘 다 LeanPool을 씁니다.
- 꺼낸 오브젝트는 부모를 두지 않습니다. 카피바라의 움찔 연출에 끌려가지 않게 하기 위해서입니다.
- `DamageFloater`는 `Show`에서 상태를 처음부터 다시 정하고, DOTween Sequence가 끝나면 `DamageFloaterFactory.Release`로 스스로 돌아갑니다.
- `EffectFactory`는 꺼낼 때 `Clear`·`Play`로 처음부터 재생하고, 프리팹별로 한 번 계산해 둔 재생 시간 뒤에 `LeanPool.Despawn`합니다. 파티클의 `stopAction`은 `None`으로 바꿔 Unity가 풀 오브젝트를 지우거나 끄지 않게 합니다.

## 숫자

- 대미지는 `double`입니다. 화면에 적을 때는 `ToFormattedString()`(`Core/Number/NumberExtension.cs`)으로 `1.50K`, `2.30M`처럼 줄여 적습니다.
- 대미지를 골드로 바꿀 때만 `new Currency(CurrencyType.Gold, 대미지)`로 값 객체를 만들어 넘깁니다.
