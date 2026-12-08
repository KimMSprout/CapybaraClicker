# 이슈 2. 첫 출석 보상 받기

> 기준: [issues.md](issues.md) 이슈 2, [prd.md](prd.md)

## 시그니처

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` (있음)

이 이슈의 시그니처는 모두 이미 있는 코드다(있음). 새로 만들거나 바꾸는 것은 없다.

### `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` (있음)

```csharp
// 받은 칸 수와 마지막 수령 날짜로 오늘의 일차, 받을 수 있는지, 칸마다의 상태를 계산하는 출석 엔티티.
public class Attendance : IReadOnlyAttendance
{
    public const int DaysPerCycle = 7;
    public Attendance(DateTime? lastClaimDate, int claimedCount);
    public DateTime? LastClaimDate { get; }      // set은 private
    public int ClaimedCount { get; }             // set은 private
    public bool CanClaim(DateTime today);
    public int GetCurrentDay(DateTime today);
    public AttendanceSlotState GetSlotState(int day, DateTime today);
    public int Claim(DateTime today);
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `Attendance(lastClaimDate, claimedCount)` | 받은 날짜가 없는데 `claimedCount`가 0이 아니면 `ArgumentOutOfRangeException` |
| | 받은 날짜가 있는데 `claimedCount`가 1~7 밖이면 `ArgumentOutOfRangeException` |
| `CanClaim(today)` | 실패 없음. 받을 수 없으면 `false` |
| `GetCurrentDay(today)` | 실패 없음 |
| `GetSlotState(day, today)` | `day`가 1~7 밖이면 `ArgumentOutOfRangeException` |
| `Claim(today)` | 오늘 받을 수 없으면 `InvalidOperationException` |

### `Assets/01_Script/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs` (있음)

```csharp
// 출석 상태(받은 칸 수와 마지막 수령 날짜)를 읽기만 하는 약속. 기록은 AttendanceManager.TryClaim으로만 바꾼다.
public interface IReadOnlyAttendance
{
    DateTime? LastClaimDate { get; }
    int ClaimedCount { get; }
    bool CanClaim(DateTime today);
    int GetCurrentDay(DateTime today);
    AttendanceSlotState GetSlotState(int day, DateTime today);
}
```

### `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceSlotState.cs` (있음)

```csharp
// 출석 칸 하나가 화면에 어떤 모습으로 보일지 나타내는 상태.
public enum AttendanceSlotState { Wait, Ready, Done }
```

### 시나리오를 뽑지 않는 시그니처 (있음)

Domain이 아니어서 EditMode로 시험하지 않는다(ADR-6). 아래 "Play로 확인"에서 확인한다.

- `4.Domain/IDateProvider.cs`: `DateTime Today { get; }`
- `5.Repository/LocalDateProvider.cs`: `public DateTime Today { get; }`
- `3.Manager/AttendanceManager.cs`: `event Action OnAttendanceChanged`, `bool CanClaim { get; }`, `int CurrentDay { get; }`, `AttendanceSlotState GetSlotState(int day)`, `bool TryClaim(out Currency reward)` (받을 수 없으면 `false`)
- `2.UseCase/ClaimAttendanceRewardUseCase.cs`: `bool CanExecute()`, `bool Execute()` (받을 수 없으면 `false`)

### 결정

- "체크로 보일 칸 수"를 돌려주는 메서드는 더하지 않는다. `GetSlotState`로 1~7칸을 물어 센다. 쓸 곳이 테스트뿐이기 때문이다.
- `Claim`은 받을 수 없으면 `InvalidOperationException`을 던진다. "받을 수 없을 수도 있음"은 매니저의 `TryClaim`이 맡는다.

## 테스트 시나리오

이 이슈는 처음 출석하는 날과 같은 날만 다룬다. 다음 날, 하루 빠뜨림, 날짜 되감기는 이슈 4에서 다룬다.

### [정상]

- [ ] [정상] Attendance 생성자 — 받은 날짜 없이 0칸으로 만들면 LastClaimDate는 null이다
- [ ] [정상] Attendance 생성자 — 받은 날짜 없이 0칸으로 만들면 ClaimedCount는 0이다
- [ ] [정상] Attendance.CanClaim — 처음 출석하는 상태(0칸, 날짜 없음)에서 오늘 날짜로 물으면 true다 (완료 조건)
- [ ] [정상] Attendance.GetCurrentDay — 처음 출석하는 상태에서 오늘 날짜로 물으면 1이다 (완료 조건)
- [ ] [정상] Attendance.GetSlotState — 처음 출석하는 상태에서 오늘 날짜로 1~7칸을 물으면 Done인 칸은 0개다 (완료 조건)
- [ ] [정상] Attendance.GetSlotState — 처음 출석하는 상태에서 오늘 날짜로 1칸을 물으면 Ready다 (완료 조건)
- [ ] [정상] Attendance.GetSlotState — 처음 출석하는 상태에서 오늘 날짜로 2~7칸을 물으면 모두 Wait다 (완료 조건)
- [ ] [정상] Attendance.Claim — 처음 출석하는 상태에서 오늘 받으면 1을 돌려준다 (완료 조건)
- [ ] [정상] Attendance.Claim — 처음 출석하는 상태에서 오늘 받으면 ClaimedCount는 1이다 (완료 조건)
- [ ] [정상] Attendance.Claim — 처음 출석하는 상태에서 오늘 받은 뒤 같은 날 CanClaim은 false다
- [ ] [정상] Attendance.CanClaim — 오늘 9시에 1칸을 받은 상태에서 오늘 18시로 물으면 false다 (완료 조건)
- [ ] [정상] Attendance.GetCurrentDay — 오늘 9시에 1칸을 받은 상태에서 오늘 18시로 물으면 1이다 (완료 조건)
- [ ] [정상] Attendance.GetSlotState — 오늘 9시에 1칸을 받은 상태에서 오늘 18시로 1칸을 물으면 Done이다 (완료 조건)
- [ ] [정상] Attendance.GetSlotState — 오늘 9시에 1칸을 받은 상태에서 오늘 18시로 2~7칸을 물으면 모두 Wait다 (완료 조건)

### [경계]

- [ ] [경계] Attendance 생성자 — 오늘 15시의 날짜와 1칸으로 만들면 LastClaimDate는 시각 없는 오늘이다
- [ ] [경계] Attendance 생성자 — 받은 날짜가 있고 1칸으로 만들면 ClaimedCount는 1이다
- [ ] [경계] Attendance 생성자 — 받은 날짜가 있고 7칸으로 만들면 ClaimedCount는 7이다
- [ ] [경계] Attendance.Claim — 처음 출석하는 상태에서 오늘 15시로 받으면 LastClaimDate는 시각 없는 오늘이다 (완료 조건)
- [ ] [경계] Attendance.CanClaim — 오늘 0시에 1칸을 받은 상태에서 오늘 23시 59분 59초로 물으면 false다

### [예외]

- [ ] [예외] Attendance 생성자 — 받은 날짜가 없는데 1칸이면 ArgumentOutOfRangeException을 던진다 (완료 조건)
- [ ] [예외] Attendance 생성자 — 받은 날짜가 있는데 0칸이면 ArgumentOutOfRangeException을 던진다 (완료 조건)
- [ ] [예외] Attendance 생성자 — 받은 날짜가 있는데 8칸이면 ArgumentOutOfRangeException을 던진다 (완료 조건)
- [ ] [예외] Attendance.GetSlotState — 처음 출석하는 상태에서 0칸을 물으면 ArgumentOutOfRangeException을 던진다 (완료 조건)
- [ ] [예외] Attendance.GetSlotState — 처음 출석하는 상태에서 8칸을 물으면 ArgumentOutOfRangeException을 던진다 (완료 조건)
- [ ] [예외] Attendance.Claim — 오늘 9시에 1칸을 받은 상태에서 오늘 18시로 다시 받으면 InvalidOperationException을 던진다 (완료 조건)

## Play로 확인

- [ ] Given 처음 출석하는 계정으로 팝업을 연다, When 화면을 본다, Then 1칸만 노란 하이라이트이고, `ClaimButton`이 활성이며, 안내 문구는 "오늘 출석 보상을 받으세요."다.
- [ ] Given 같은 화면, When 1칸을 누른다, Then 골드가 100 늘고, 1칸이 녹색 체크와 회색으로 바뀌고, `ClaimButton`이 비활성되고, 안내 문구가 "내일 또 만나요!"로 바뀐다.
- [ ] Given 처음 출석하는 계정, When 1칸 대신 `ClaimButton`을 누른다, Then 1칸을 눌렀을 때와 같은 결과다.
- [ ] Given 1칸을 받은 뒤, When 1칸과 `ClaimButton`을 다시 누른다, Then 재화와 화면이 바뀌지 않는다.
- [ ] Given 받을 수 있는 상태, When 2~7칸(대기)을 누른다, Then 아무 일도 없다.
