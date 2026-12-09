# 룰렛 태스크 분해

> 기준 문서: [`spec-fixed.md`](spec-fixed.md), [`adr.md`](adr.md)

수직 슬라이스로 나눈다. 태스크마다 화면(UI) → 유스케이스 → 매니저 → 엔티티 → 저장소를 필요한 만큼만 지난다. 태스크 하나만 끝내도 Play에서 눈으로 확인할 동작이 있다. 뒤 태스크는 앞 태스크의 결과 위에 쌓는다.

- 완료 조건은 Given-When-Then으로 적는다.
- **EditMode 테스트**는 `Tests/Editor/Roulette/RouletteTests.cs`에서 Domain(`Roulette`, `PickSlot`, 보상 표)을 확인한다. 오늘 날짜와 난수는 인자로 넘긴다(ADR-2, ADR-3).
- **Play 테스트**는 EditMode로 확인할 수 없는 것을 확인한다. 대상은 화면, 연출, 유스케이스 순서, 저장이다. 날짜가 걸린 확인은 Play 중에 기기(OS) 날짜를 바꿔서 한다.

| 순서 | 태스크 | Play에서 보이는 동작 |
| --- | --- | --- |
| 1 | 룰렛을 열고 한 번 돌려 젬 받기 | 룰렛 버튼으로 팝업을 연다. 돌리기를 누르면 판이 3초 돌고 당첨 칸에 멈추며, 젬이 늘어난다 |
| 2 | 하루 3번 제한과 계정별 저장 | 3번 돌리면 버튼이 회색이 되고 "내일 다시..."가 뜬다. 다시 켜도 횟수가 남고, 날이 바뀌면 3/3으로 돌아간다 |
| 3 | 빨간 점과 다시 열 때 갱신 | 남은 횟수가 있으면 룰렛 버튼에 빨간 점이 켜진다. 팝업을 다시 열거나 앱으로 돌아오면 지금 상태로 다시 그린다 |

## 시작 전에 할 일 (태스크 밖)

- CLAUDE.md의 "만들지 않는 것"에 있는 룰렛을 "만드는 것"으로 옮긴다.
- `.claude/rules/outgame.md`에 두 기준을 더한다.
  - 공용 폴더(`Outgame/Common/`) 기준 (ADR-7)
  - 결과 값을 돌려주는 유스케이스 기준 (ADR-4)

---

## 태스크 1. 룰렛을 열고 한 번 돌려 젬 받기

### 설명

HUD의 룰렛 버튼으로 `UI_RoulettePopup`을 연다. 6칸에 보상을 그린다. 돌리기를 누르면 그 순간 칸이 정해지고 젬이 지급된다. 판은 3초 동안 돌고 당첨 칸 가운데에 멈춘다.
이 태스크에는 횟수 제한과 저장이 없다. 몇 번이든 돌릴 수 있고, 남은 횟수 글자는 아직 그리지 않는다.

- **Domain**
  - `RouletteReward`, `RouletteRewardTableSO`
  - `Roulette.SlotCount`(6)
  - `PickSlot(randomValue)` (ADR-3)
- **에셋:** `Assets/07_Data/RouletteRewardTable.asset` (젬 1, 5, 5, 20, 30, 1)
- **Manager:** `RouletteManager`
  - `Awake`에서 보상 표를 검사한다.
  - `GetReward(slotIndex)`를 내준다.
  - `TrySpin(out slotIndex, out reward)`는 칸을 고르기만 한다.
- **UseCase:** `SpinRouletteUseCase.Execute(out slotIndex)`
  - 룰렛 매니저에서 칸을 정한 뒤 `CurrencyManager.Add`로 지급한다 (ADR-4).
- **UI**
  - `UI_RouletteButton`: 팝업을 연다.
  - `UI_RoulettePopup`
    - 닫기
    - `Amount0~5`에 보상 글자를 그린다.
    - DOTween으로 `Wheel`을 돌린다. 칸 각도는 `Amount0~5`의 위치에서 읽는다.
    - 도는 동안에는 돌리기와 닫기를 막는다.
    - 멈추면 당첨 칸을 강조하고, "젬 N개 획득!"을 띄운다 (ADR-5, ADR-6).
- **씬과 프리팹**
  - `--- Manager ---` 아래에 `RouletteManager`를 둔다.
  - HUD 우상단 출석 아이콘 옆에 `UI_RouletteButton`을 둔다.
  - `--- UI ---` 아래에 비활성 팝업을 둔다.

### 완료 조건

**EditMode 테스트**

- **경계에서 칸 번호**
  - Given 난수 0, When `PickSlot`을 부른다, Then 0번 칸이다.
  - Given 난수 0.9999, When `PickSlot`을 부른다, Then 5번 칸이다.
- **칸마다 같은 폭(1/6)**
  - Given 난수가 k/6 바로 아래와 k/6이다 (k = 1~5), When `PickSlot`을 부른다, Then 각각 k−1번 칸과 k번 칸이다.
- **잘못된 난수**
  - Given 난수가 0 미만, 1 이상, NaN 중 하나다, When `PickSlot`을 부른다, Then `ArgumentOutOfRangeException`이 난다.
- **보상 표 에셋**
  - Given 기본 보상 표 에셋이다, When 칸을 읽는다, Then 6칸이다.
  - Then 순서대로 젬 1, 5, 5, 20, 30, 1이다.
  - Then 모든 칸이 예외 없이 재화로 바뀐다.

**Play 테스트**

- **팝업 열고 닫기**
  - Given 게임 화면이 열려 있다, When 룰렛 버튼을 누른다, Then 룰렛 팝업이 열린다.
  - Given 팝업이 열려 있고 판이 멈춰 있다, When `CloseButton`을 누른다, Then 팝업이 닫힌다.
- **보상 표시**
  - Given 보상 표 에셋이 기본값이다, When 팝업을 연다, Then `Amount0~5`에 1, 5, 5, 20, 30, 1이 보인다.
  - Given 보상 표의 한 칸 값을 바꾼다, When 플레이를 다시 시작해 팝업을 연다, Then 바뀐 값이 그 칸에 보인다.
- **돌리기**
  - Given 팝업이 열려 있다, When 돌리기를 누른다, Then 젬이 그 즉시 당첨 칸의 값만큼 늘어난다.
  - Then 판이 약 3초 동안 4~5바퀴 돌고, 점점 느려지다가 화살표가 그 칸의 가운데를 가리키며 멈춘다.
  - When 판이 멈춘다, Then 당첨 칸이 강조되고 `MessageText`에 "젬 N개 획득!"이 보인다. N은 늘어난 젬과 같다.
  - Given 판이 도는 중이다, When 돌리기나 닫기를 누른다, Then 아무 일도 없다.
  - Given 한 번 돌려 멈췄다, When 다시 돌린다, Then 판이 멈춘 각도에서 이어서 돈다.
- **잘못된 보상 표**
  - Given 보상 표가 6칸이 아니거나, 0 이하인 칸이 있다, When 플레이를 시작한다, Then `RouletteManager`가 예외를 내고 Console에 원인이 보인다.

---

## 태스크 2. 하루 3번 제한과 계정별 저장

### 설명

하루 3번 제한을 넣는다. 횟수는 기기 현지 날짜 자정에 다시 찬다. 계정마다 저장해서 다시 켜도 남는다.
3번을 다 쓰면 돌리기 버튼이 회색이 되고 안내 문구가 뜬다. 시계를 되돌린 경우와 저장 값이 깨진 경우는 스펙대로 처리한다.
날짜 공급자는 이 태스크에서 처음 쓰므로, 여기서 공용 폴더로 옮긴다.

- **refactor (커밋을 따로 나눔):** `IDateProvider`, `LocalDateProvider`를 `Outgame/Common/`으로 옮긴다 (ADR-7).
- **Domain:** `Roulette`
  - 들고 있는 값: `LastSpinDate`, `UsedCount`, `SpinsPerDay` (ADR-2)
  - 메서드: `GetRemaining(today)`, `CanSpin(today)`, `Spin(today)`
- **Repository**
  - `IRouletteRepository`, `PlayerPrefsRouletteRepository(email)`
  - 키 두 개를 쓰고, 깨진 값을 처리한다 (ADR-6).
- **Manager**
  - `CanSpin`, `RemainingSpins`, `OnRouletteChanged`를 내준다.
  - `TrySpin`은 다음을 차례로 한다.
    1. 칸을 고른다.
    2. `Spin(today)`을 부른다.
    3. 저장한다.
    4. 이벤트로 알린다.
  - 로그인한 계정이 없으면 돌릴 수 없는 상태로 둔다.
- **UI:** `UI_RoulettePopup`이 `OnRouletteChanged`를 받으면 바로 다시 그린다 (ADR-5).
  - `RemainingText`("남은 횟수: N/3")
  - 0회일 때: 돌리기 버튼을 회색으로 바꿔 누를 수 없게 하고, "내일 다시 돌릴 수 있어요"를 띄운다.
  - 도는 중(`_isSpinning`)에는 다시 그릴 때 버튼을 켜지 않는다.

### 완료 조건

**EditMode 테스트**

- **날짜에 따른 남은 횟수**
  - Given 돌린 적 없음, When `GetRemaining(today)`를 부른다, Then 3이다.
  - Given 오늘 1번, 2번, 3번 썼다, When `GetRemaining(today)`를 부른다, Then 각각 2, 1, 0이다.
  - Given 어제 3번 썼다, When `GetRemaining(today)`를 부른다, Then 3이다. 며칠 전에 썼어도 3이다.
  - Given 마지막으로 돌린 날짜가 오늘보다 미래다, When `GetRemaining(today)`와 `CanSpin(today)`를 부른다, Then 0이고 `false`다.
- **`Spin(today)`의 동작**
  - Given 어제 3번 썼다, When 오늘 `Spin`을 부른다, Then 쓴 횟수가 1이고 마지막 날짜가 오늘이다.
  - Given 오늘 3번 썼다, When `Spin`을 부른다, Then `InvalidOperationException`이 난다.
  - Given 날짜가 미래다, When `Spin`을 부른다, Then `InvalidOperationException`이 난다.
- **생성자 검사**
  - Given 쓴 횟수가 0~3 밖이다, When 엔티티를 만든다, Then `ArgumentOutOfRangeException`이 난다.
  - 범위 밖의 값을 범위 안으로 맞추는 일은 저장소가 한다.

**Play 테스트**

- **하루 3번**
  - Given 오늘 처음 연다, When 팝업을 연다, Then "남은 횟수: 3/3"이 보이고 돌리기 버튼이 켜져 있다.
  - Given 3/3이다, When 한 번 돌린다, Then 판이 도는 중에 "남은 횟수: 2/3"으로 바뀌고, 멈춘 뒤 돌리기 버튼이 다시 켜진다.
  - Given 1/3이다, When 마지막으로 돌린다, Then 도는 동안 "0/3"과 "내일 다시 돌릴 수 있어요"가 보인다.
    - 멈추면 "젬 N개 획득!"으로 바뀐다.
    - 돌리기 버튼은 회색이고 눌러도 아무 일이 없다.
- **저장**
  - Given 오늘 2번 돌렸다, When 플레이를 멈추고 다시 시작해 팝업을 연다, Then "1/3"이다.
  - Given A 계정으로 3번 돌렸다, When B 계정으로 로그인해 팝업을 연다, Then "3/3"이다.
  - When 다시 A로 로그인한다, Then "0/3"이다.
- **날짜 바뀜**
  - Given 오늘 0/3이다, When 기기 날짜를 다음 날로 바꾸고 팝업을 다시 연다, Then "3/3"이고 돌리기 버튼이 켜진다.
  - Given 오늘 돌렸다, When 기기 날짜를 어제로 되돌리고 팝업을 다시 연다, Then "0/3"이고 돌릴 수 없다.
- **깨진 저장 값**
  - Given PlayerPrefs의 `UsedCount`를 5로, 또는 −1로 바꾼다, When 팝업을 연다, Then 각각 0/3, 3/3으로 보인다. 이때 Console에 경고가 한 줄 남는다.
  - Given PlayerPrefs의 `LastSpinDate`를 읽을 수 없는 글자로 바꾼다, When 팝업을 연다, Then "3/3"이고, Console에 경고가 한 줄 남는다.
- **유스케이스 순서**
  - Given 돌리기를 누른 직후다, When 판이 다 돌기 전에 플레이를 멈추고 다시 시작한다, Then 젬은 이미 늘어 있고 남은 횟수도 이미 줄어 있다.
- **출석 회귀 (날짜 공급자 이동)**
  - Given 날짜 공급자를 옮겼다, When 출석 팝업을 열고 보상을 받는다, Then 이전과 같이 동작하고 Console에 오류가 없다.
  - Then 출석 EditMode 테스트가 모두 통과한다.

---

## 태스크 3. 빨간 점과 다시 열 때 갱신

### 설명

남은 횟수가 있으면 룰렛 버튼에 빨간 점(`RedDot`)을 켠다.
팝업을 다시 열면 지난 결과 문구와 당첨 칸 강조를 지우고, 그때의 상태로 다시 그린다. 앱으로 돌아오면 날짜가 바뀌었을 수 있으므로 매니저가 알림을 한 번 보낸다.

- **Manager:** `OnApplicationFocus(true)`일 때 `OnRouletteChanged`를 보낸다. 출석 매니저와 같다.
- **UI**
  - `UI_RouletteButton`: `Start`에서 이벤트를 구독하고 빨간 점을 그린다. `OnDestroy`에서 구독을 해제한다.
  - `UI_RoulettePopup`: `OnEnable`에서 다음을 한다.
    1. 결과 문구와 강조를 지운다.
    2. 남은 횟수로 다시 그린다.
    3. 1회 이상이면 `MessageText`를 비우고, 0회면 "내일 다시..."를 띄운다.
  - `OnDisable`에서 회전 트윈을 정리한다.

### 완료 조건

**EditMode 테스트**

- 새 Domain 규칙이 없다. 남은 횟수 계산은 태스크 2의 테스트로 덮인다.

**Play 테스트**

- **빨간 점**
  - Given 남은 횟수가 1 이상이다, When 게임 화면에 들어온다, Then 룰렛 버튼에 빨간 점이 보인다.
  - Given 1/3이다, When 마지막으로 돌린다, Then 판이 돌기 시작할 때 빨간 점이 꺼진다.
  - Given 0/3이다, When 기기 날짜를 다음 날로 바꾸고 다른 앱에 갔다가 돌아온다, Then 팝업을 열지 않아도 빨간 점이 다시 켜진다.
- **다시 열 때 갱신**
  - Given 돌려서 "젬 N개 획득!"과 당첨 칸 강조가 보인다, When 팝업을 닫았다 다시 연다, Then 결과 문구와 강조가 없다.
    - 남은 횟수가 1 이상이면 `MessageText`가 비어 있다.
  - Given 0/3에서 결과 문구가 보인다, When 팝업을 닫았다 다시 연다, Then "내일 다시 돌릴 수 있어요"가 보인다.
- **팝업이 열린 채로 자정**
  - Given 0/3인 팝업이 열려 있다, When 기기 날짜를 다음 날로 바꾼다, Then 화면은 그대로다.
  - When 팝업을 닫았다 다시 연다, Then "3/3"이 된다.
- **트윈 정리**
  - Given 판이 도는 중이다, When 팝업 오브젝트를 Hierarchy에서 끈다, Then Console에 트윈 오류가 없다.
  - When 다시 켠다, Then 판이 멈춘 상태로 보이고 돌리기 버튼을 쓸 수 있다.
