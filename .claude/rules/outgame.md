---
paths:
  - "Assets/01_Script/Outgame/**"
  - "Assets/01_Script/UI/**"
---

# 아웃게임 구조

재화, 업그레이드처럼 게임 밖의 데이터를 다루는 기능은 모두 이 구조를 따릅니다. 앞으로 만들 계정, 출석도 같습니다.

## 폴더

- 기능(도메인)마다 `Outgame/<도메인>/`을 만들고, 그 안을 계층 번호 폴더 `2.UseCase`, `3.Manager`, `4.Domain`, `5.Repository`로 나눕니다. 쓰지 않는 계층의 폴더는 만들지 않습니다.
- 1.Presentation은 화면이므로 `UI/<도메인>/`에 둡니다. 예: `UI/Upgrade/UI_UpgradeItem.cs`.
- 두 기능 이상이 같은 일로 쓰는 것만 `Outgame/Common/`에 둡니다. 안은 기능 폴더와 같은 계층 번호 폴더로 나눕니다. 예: 출석과 룰렛이 쓰는 `Common/4.Domain/IDateProvider.cs`, `Common/5.Repository/LocalDateProvider.cs`.

## 다섯 계층

1. **Presentation (UI)**: 매니저 이벤트를 구독해 화면을 다시 그리고, 버튼 입력을 UseCase나 매니저에 넘깁니다. 데이터를 직접 바꾸거나 저장하지 않습니다.
2. **UseCase**: 두 매니저 이상에 걸친 동작 하나를 한 곳에 모읍니다. 예: 재화를 내고 레벨 올리기.
3. **Manager**: `SingletonBehaviour<T>`를 상속한 싱글톤입니다. 도메인 하나의 상태를 들고, 그 상태를 바꾸는 유일한 입구입니다. 바뀌면 저장소에 저장하고 `event`로 알립니다.
4. **Domain**: 값 객체, 엔티티, 기획 값입니다. 씬, 싱글톤, 저장 방식을 모르는 규칙과 계산만 둡니다.
5. **Repository**: 저장하고 불러옵니다. 인터페이스(예: `ICurrencyRepository`)와 구현(예: `PlayerPrefsCurrencyRepository`)을 나눕니다.

## 참조 방향

- 위에서 아래로만 참조합니다. UI → UseCase → Manager → Domain, 그리고 Manager → Repository → Domain입니다.
- 아래 계층은 위를 모릅니다. 매니저가 UI에 알릴 때는 `event`만 씁니다.
- 매니저끼리는 서로 부르지 않습니다. 두 매니저를 엮는 일은 UseCase가 맡습니다.

예외:

- 매니저 하나만 읽거나 부르는 일은 UI가 UseCase 없이 매니저를 바로 부릅니다. 예: 잔액 읽기, 이벤트 구독.
- Domain은 다른 도메인의 값 객체를 쓸 수 있습니다. 예: 업그레이드 비용은 `Currency`입니다.
- 매니저는 저장소 구현을 필드에서 한 번 `new`로 만들고, 그 뒤로는 인터페이스로만 씁니다.
- 인게임 코드는 아웃게임의 Manager만 부릅니다. 예: `CurrencyManager.Add`, `UpgradeManager.ClickPower`. 아웃게임은 인게임을 모릅니다.

## 구성 요소

- **값 객체 (Domain)**: 예: `Currency`. `readonly struct`로 만들고, 만든 뒤에는 바뀌지 않습니다. 값이 같으면 같은 것으로 봅니다. 잘못된 값은 생성자에서 예외로 막고, 숫자를 값 객체로 저절로 바꾸지 않습니다.
- **엔티티 (Domain)**: 예: `Upgrade`. 종류나 ID로 서로를 구별하고, 만들 때 기획 값을 검사합니다. 밖에는 읽기 전용 인터페이스(예: `IReadOnlyUpgrade`)로만 내주고, 상태는 매니저를 거쳐서만 바꿉니다.
- **기획 값 (Domain)**: 예: `UpgradeSpec`, `UpgradeSpecTableSO`. Inspector에서 넣고 코드는 읽기만 합니다. 플레이 중에 바뀌는 값은 넣지 않고, 에셋은 `07_Data`에 둡니다.
- **저장소 (Repository)**: 저장 형식(키, 문자열 변환)은 저장소 안에만 둡니다. 매니저가 `Awake`에서 불러오고 바뀔 때마다 저장합니다. 읽은 값이 잘못됐으면 기본값이나 허용 범위로 맞춥니다.
- **유스케이스 (UseCase)**: 상태를 들지 않는 일반 C# 클래스입니다. 할 수 있는지 묻는 메서드와 실행하는 메서드를 함께 둡니다. 실행 메서드는 확인하고, 재화를 낸 다음에 상태를 바꿉니다.
  - 실행 메서드는 성공 여부를 `bool`로 돌려줍니다. 부른 쪽이 결과 값을 곧바로 써야 하면(예: 룰렛 당첨 칸 번호) `out`으로 함께 돌려줍니다. 예: `bool Execute(out int slotIndex)`. 이런 일회성 결과를 매니저 상태나 별도 이벤트로 남기지 않습니다.

## 숫자

- 재화 금액은 `Currency`로 주고받고, 중간에 `double`로 풀지 않습니다. 화면에 적을 때는 `ToFormattedString()`을 씁니다.
