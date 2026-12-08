# 이슈 1. 출석 팝업 열고 7일 보상 보기

> 기준: [issues.md](issues.md) 이슈 1, [prd.md](prd.md)

## 시그니처

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` (있음)
진행 방식: 회귀 테스트 (시그니처가 모두 있음)

이 이슈의 시그니처는 모두 이미 있는 코드다(있음). 새로 만들거나 바꾸는 것은 없다.
완료 조건은 모두 「Play로 확인」이다. 보상 표 검사(7칸, 양이 0보다 큼)는 ADR-7대로 `AttendanceManager.Awake`에 있어 EditMode 대상이 아니다(ADR-6).
그래서 시나리오는 보상 한 칸을 재화로 바꾸는 규칙과, 실제 보상 표 에셋의 모양을 고정한다. 에셋 모양 확인은 ADR-7의 단점(잘못된 값은 플레이를 시작해야 드러난다)을 테스트 실행 때 미리 잡는다.

### `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceReward.cs` (있음)

```csharp
// 출석 한 칸의 보상 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceReward
{
    public CurrencyType CurrencyType { get; }   // [SerializeField] private _currencyType
    public double Amount { get; }               // [SerializeField] private _amount
    public Currency ToCurrency();
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `ToCurrency()` | 재화 종류가 정의 밖(`CurrencyType.Count` 등)이면 `Currency` 생성자가 `ArgumentOutOfRangeException` |
| | 양이 NaN, 무한대, 음수면 `Currency` 생성자가 `ArgumentOutOfRangeException` |
| | 양이 0이면 실패 없음. 0 이하를 막는 것은 매니저다(ADR-7) |

### `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs` (있음)

```csharp
// 1~7일차 출석 보상 목록을 담는 에셋. 0번 칸이 1일차다.
public class AttendanceRewardTableSO : ScriptableObject
{
    public IReadOnlyList<AttendanceReward> Rewards { get; }   // [SerializeField] private List<AttendanceReward> _rewards
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `Rewards` | 실패 없음 |

### `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` (있음, 이 이슈에서는 상수만 씀)

```csharp
public const int DaysPerCycle = 7;
```

### 시나리오 대상이 아닌 것 (있음)

- `3.Manager/AttendanceManager.cs`
  - `Awake()`: 보상 표가 없거나, 칸 수가 `DaysPerCycle`이 아니거나, 비어 있거나 양이 0 이하인 칸이 있으면 `InvalidOperationException`
  - `Currency GetReward(int day)`: `day`가 1~7 밖이면 `ArgumentOutOfRangeException`
- `UI/Attendance/UI_AttendanceButton.cs`, `UI_AttendancePopup.cs`, `UI_AttendanceSlot.cs`
- 에셋: `Assets/07_Data/AttendanceRewardTable.asset`

### 테스트 준비 메모

- 보상 값은 `[SerializeField] private` 필드라 생성자가 없다. 테스트에서는 Inspector와 같은 직렬화 경로인 `JsonUtility.FromJson`으로 `_currencyType`, `_amount`를 넣어 만든다. 리플렉션으로 private에 닿지 않는다(`tdd-red` 규칙). NaN과 `CurrencyType.Count`도 이 방법으로 들어가는 것을 확인했다.
- 에셋은 `AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>("Assets/07_Data/AttendanceRewardTable.asset")`로 읽는다.
- 기본값의 숫자(골드 100, 젬 5)는 고정하지 않는다. 기획이 바꾸는 값이다(이슈 1 넷째 완료 조건).

## 테스트 시나리오

### [정상]

- [ ] [정상] AttendanceReward.ToCurrency — 골드 100인 보상이면 골드 100 재화를 돌려준다
- [ ] [정상] AttendanceReward.ToCurrency — 젬 5인 보상이면 젬 5 재화를 돌려준다
- [ ] [정상] AttendanceRewardTableSO.Rewards — 기본 보상 표 에셋을 읽으면 칸 수가 DaysPerCycle과 같다
- [ ] [정상] AttendanceRewardTableSO.Rewards — 기본 보상 표 에셋을 읽으면 모든 칸의 양이 0보다 크다
- [ ] [정상] AttendanceRewardTableSO.Rewards — 기본 보상 표 에셋의 모든 칸을 재화로 바꾸면 예외가 나지 않는다

### [경계]

- [ ] [경계] AttendanceReward.ToCurrency — 양이 0인 보상이면 0 재화를 돌려준다

### [예외]

- [ ] [예외] AttendanceReward.ToCurrency — 재화 종류가 Count인 보상이면 ArgumentOutOfRangeException을 던진다
- [ ] [예외] AttendanceReward.ToCurrency — 양이 NaN인 보상이면 ArgumentOutOfRangeException을 던진다
- [ ] [예외] AttendanceReward.ToCurrency — 양이 음수인 보상이면 ArgumentOutOfRangeException을 던진다

## Play로 확인

- [ ] Given 게임 화면이 열려 있다, When 달력 버튼을 누른다, Then 출석 팝업이 열린다.
- [ ] Given 출석 팝업이 열려 있다, When `CloseButton`을 누른다, Then 팝업이 닫힌다.
- [ ] Given 보상 표 에셋이 기본값이다, When 팝업을 연다, Then 1~7칸에 "N일차"와 보상(골드 100 / 젬 5)이 에셋 순서대로 보이고, 재화 종류에 맞는 아이콘이 보인다.
- [ ] Given 보상 표의 한 칸 양을 바꾼다, When 플레이를 다시 시작해 팝업을 연다, Then 바뀐 양이 그 칸에 보인다.
- [ ] Given 보상 표가 7칸이 아니거나 양이 0 이하인 칸이 있다, When 플레이를 시작한다, Then `AttendanceManager`가 예외를 내고 Console에 원인이 보인다.
