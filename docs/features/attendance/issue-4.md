# 이슈 4. 다음 날 이어서 받기

> 기준: [issues.md](issues.md) 이슈 4, [prd.md](prd.md)

## 시그니처

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` (있음)
진행 방식: TDD 연습 (red → green). 시그니처는 모두 있지만, red를 보기 위해 규칙 메서드 본문을 잠시 비웠다가 green에서 다시 채운다.

### `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` (바꿈: 연습용으로 본문을 비움)

```csharp
// 받은 칸 수와 마지막 수령 날짜로 오늘의 일차, 받을 수 있는지, 칸마다의 상태를 계산하는 출석 엔티티.
public class Attendance : IReadOnlyAttendance
{
    public const int DaysPerCycle = 7;
    public Attendance(DateTime? lastClaimDate, int claimedCount);   // 그대로 둔다
    public DateTime? LastClaimDate { get; }                         // 그대로 둔다
    public int ClaimedCount { get; }                                // 그대로 둔다
    public bool CanClaim(DateTime today);                           // 비움
    public int GetCurrentDay(DateTime today);                       // 비움
    public AttendanceSlotState GetSlotState(int day, DateTime today); // 비움
    public int Claim(DateTime today);                               // 비움
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `CanClaim(today)` | 실패 없음. 같은 날이거나 날짜가 과거로 돌아갔으면 `false` |
| `GetCurrentDay(today)` | 실패 없음. 날짜가 과거로 돌아가도 받은 칸 수를 그대로 돌려준다 |
| `GetSlotState(day, today)` | 이 이슈에서는 1~7칸만 넘긴다. 범위 밖 예외는 이슈 2에서 고정했다 |
| `Claim(today)` | 날짜가 과거로 돌아갔으면 `InvalidOperationException` |

- 이름, 매개변수, 반환 타입은 바꾸지 않는다. 생성자와 두 프로퍼티는 비우지 않는다(이슈 2 범위).
- 본문을 비우는 동안 이 메서드를 쓰는 기존 테스트도 실패한다. green이 끝나면 기존 테스트까지 모두 통과해야 커밋한다.
- 이슈 2에서 고정한 실패(생성자 칸 수 검사, 0·8칸, 같은 날 다시 받기)는 이 이슈에서 다시 뽑지 않는다.

### 시나리오를 뽑지 않는 시그니처 (있음)

화면은 이슈 2의 `AttendanceManager.GetSlotState`, `UI_AttendancePopup`, `UI_AttendanceSlot`을, 저장은 이슈 3의 저장소를 그대로 쓴다. 아래 "Play로 확인"에서 기기 날짜를 바꿔 확인한다.

## 테스트 시나리오

### [정상]

- [x] [정상] Attendance.CanClaim — 어제 3칸을 받은 상태에서 오늘 날짜로 물으면 true다 (완료 조건)
- [x] [정상] Attendance.GetCurrentDay — 어제 3칸을 받은 상태에서 오늘 날짜로 물으면 4다 (완료 조건)
- [x] [정상] Attendance.GetSlotState — 어제 3칸을 받은 상태에서 오늘 날짜로 1에서 3칸을 물으면 모두 Done이다 (완료 조건)
- [x] [정상] Attendance.GetSlotState — 어제 3칸을 받은 상태에서 오늘 날짜로 4칸을 물으면 Ready다 (완료 조건)
- [x] [정상] Attendance.GetSlotState — 어제 3칸을 받은 상태에서 오늘 날짜로 5에서 7칸을 물으면 모두 Wait다 (완료 조건)
- [x] [정상] Attendance.Claim — 어제 3칸을 받은 상태에서 오늘 받으면 4를 돌려준다 (완료 조건)
- [x] [정상] Attendance.Claim — 어제 3칸을 받은 상태에서 오늘 받으면 ClaimedCount는 4다 (완료 조건)
- [x] [정상] Attendance.Claim — 어제 3칸을 받은 상태에서 오늘 받으면 LastClaimDate는 오늘이다 (완료 조건)
- [x] [정상] Attendance.GetSlotState — 오늘 4칸을 받은 상태에서 같은 날 1에서 4칸을 물으면 모두 Done이다 (완료 조건)
- [x] [정상] Attendance.GetSlotState — 오늘 4칸을 받은 상태에서 같은 날 5에서 7칸을 물으면 모두 Wait다 (완료 조건)
- [x] [정상] Attendance.CanClaim — 그저께 3칸을 받은 상태에서 오늘 날짜로 물으면 true다 (완료 조건)
- [x] [정상] Attendance.GetCurrentDay — 그저께 3칸을 받은 상태에서 오늘 날짜로 물으면 1이다 (완료 조건)
- [x] [정상] Attendance.GetSlotState — 그저께 3칸을 받은 상태에서 오늘 날짜로 1칸을 물으면 Ready다 (완료 조건)
- [x] [정상] Attendance.GetSlotState — 그저께 3칸을 받은 상태에서 오늘 날짜로 2에서 7칸을 물으면 모두 Wait다 (완료 조건)

### [경계]

- [x] [경계] Attendance.CanClaim — 어제 23시 59분에 3칸을 받은 상태에서 오늘 0시 1분으로 물으면 true다 (완료 조건)
- [x] [경계] Attendance.GetCurrentDay — 어제 23시 59분에 3칸을 받은 상태에서 오늘 0시 1분으로 물으면 4다 (완료 조건)
- [x] [경계] Attendance.GetSlotState — 오늘 7칸을 받은 상태에서 같은 날 1에서 7칸을 물으면 모두 Done이다 (완료 조건)
- [x] [경계] Attendance.GetCurrentDay — 어제 7칸을 받은 상태에서 오늘 날짜로 물으면 1이다 (완료 조건)
- [x] [경계] Attendance.GetSlotState — 어제 7칸을 받은 상태에서 오늘 날짜로 1칸을 물으면 Ready다 (완료 조건)
- [x] [경계] Attendance.GetSlotState — 어제 7칸을 받은 상태에서 오늘 날짜로 2에서 7칸을 물으면 모두 Wait다 (완료 조건)
- [x] [경계] Attendance.Claim — 어제 7칸을 받은 상태에서 오늘 받으면 1을 돌려준다
- [x] [경계] Attendance.CanClaim — 오늘 3칸을 받은 상태에서 어제 날짜로 물으면 false다 (완료 조건)
- [x] [경계] Attendance.GetCurrentDay — 오늘 3칸을 받은 상태에서 어제 날짜로 물으면 3이다 (완료 조건)

### [예외]

- [x] [예외] Attendance.Claim — 오늘 3칸을 받은 상태에서 어제 날짜로 받으면 InvalidOperationException을 던진다

## Play로 확인

- [ ] Given 오늘 1일차를 받은 계정, When 기기 날짜를 +1일로 바꾸고 플레이를 다시 시작해 팝업을 연다, Then 1칸은 받음, 2칸은 하이라이트이며, 2칸을 누르면 2일차 보상(골드 100)을 받는다.
- [ ] Given 2일차를 받은 계정, When 기기 날짜를 하루 더 +1일로 바꿔 3일차를 받는다, Then 젬이 5 늘어난다.
- [ ] Given 2일차를 받은 계정, When 기기 날짜를 +2일로 바꾸고 팝업을 연다, Then 1칸만 하이라이트이고 2~7칸은 대기다.
- [ ] Given 오늘 받은 계정, When 기기 날짜를 −1일로 바꾸고 팝업을 연다, Then `ClaimButton`이 비활성이고 받을 수 없다.
- [ ] 확인이 끝나면 기기 날짜를 되돌리고 테스트 계정의 PlayerPrefs를 지운다.
