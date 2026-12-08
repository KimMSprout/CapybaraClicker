# 출석체크 이슈 분해

> 기준 문서: [`prd.md`](prd.md)

수직 슬라이싱으로 나눈다. 이슈마다 화면(UI) → 매니저 → 엔티티 → 저장소를 필요한 만큼만 관통하고, 하나만 끝내도 화면에서 보여 줄 동작이 있다. 뒤 이슈는 앞 이슈의 결과 위에 쌓는다.

- 완료 조건은 Given-When-Then으로 적는다.
- **EditMode 테스트**는 `Tests/Editor/Attendance/AttendanceTests.cs`에서 `Attendance` 엔티티에 오늘 날짜를 넘겨 확인한다(ADR-6, 6장).
- **Play로 확인**은 EditMode 테스트로 확인할 수 없는 것이다. 날짜가 걸린 확인은 Play 중에 기기(OS) 날짜를 바꿔서 한다(6장).
- PRD 4장(Out of Scope)의 항목은 어느 이슈에도 넣지 않는다.

| 순서 | 이슈 | 보여 줄 동작 | 사용자 스토리 |
| --- | --- | --- | --- |
| 1 | 출석 팝업 열고 7일 보상 보기 | 달력 버튼으로 팝업을 열고 닫으며, 7칸에 일차별 보상이 보인다 | US-2 |
| 2 | 첫 출석 보상 받기 | 1일차 칸을 눌러 골드를 받고, 칸이 체크로 바뀐다 | US-3, US-4 |
| 3 | 다시 켜도 받은 출석이 내 계정에 남기 | 받은 뒤 다시 켜도 받음으로 남고, 계정마다 따로다 | US-4, US-7 |
| 4 | 다음 날 이어서 받기 | 날짜를 넘기면 다음 일차를 받고, 빠뜨리면 1일차로 돌아간다 | US-5 |
| 5 | 빨간 점과 앱 복귀 갱신 | 받을 보상이 있으면 달력 버튼에 빨간 점이 켜지고, 앱으로 돌아오면 다시 그린다 | US-1, US-6 |

---

## 이슈 1. 출석 팝업 열고 7일 보상 보기

### 설명

HUD의 달력 버튼(`AttendanceButton`)을 누르면 `UI_AttendancePopup`을 열고, 7칸에 일차와 보상(재화 아이콘, 양)을 그린다. 보상 값은 기획 값 에셋에서 읽는다(ADR-7). 이 이슈에서는 받기 동작이 없고, 칸 상태는 그리지 않는다.

- Domain: `AttendanceReward`, `AttendanceRewardTableSO`, `Attendance.DaysPerCycle`
- 에셋: `Assets/07_Data/AttendanceRewardTable.asset` (골드 100, 골드 100, 젬 5, 골드 100, 골드 100, 젬 5, 젬 5)
- Manager: `AttendanceManager`가 `Awake`에서 보상 표를 검사하고 `GetReward(day)`를 내준다.
- UI: `UI_AttendanceButton`(팝업 열기), `UI_AttendancePopup`(닫기, 7칸 그리기), `UI_AttendanceSlot`(일차·보상 글자, 재화 아이콘)
- 씬: `--- Manager ---` 아래 `AttendanceManager`, `--- UI ---` 아래 비활성 팝업

### 완료 조건

**Play로 확인**

- Given 게임 화면이 열려 있다, When 달력 버튼을 누른다, Then 출석 팝업이 열린다.
- Given 출석 팝업이 열려 있다, When `CloseButton`을 누른다, Then 팝업이 닫힌다.
- Given 보상 표 에셋이 기본값이다, When 팝업을 연다, Then 1~7칸에 "N일차"와 보상(골드 100 / 젬 5)이 에셋 순서대로 보이고, 재화 종류에 맞는 아이콘이 보인다.
- Given 보상 표의 한 칸 양을 바꾼다, When 플레이를 다시 시작해 팝업을 연다, Then 바뀐 양이 그 칸에 보인다.
- Given 보상 표가 7칸이 아니거나 양이 0 이하인 칸이 있다, When 플레이를 시작한다, Then `AttendanceManager`가 예외를 내고 Console에 원인이 보인다.

---

## 이슈 2. 첫 출석 보상 받기

### 설명

처음 출석하는 플레이어가 오늘 칸이나 `ClaimButton`을 눌러 1일차 보상을 받는다. 받으면 재화가 늘고, 칸이 체크(받음)로 바뀌고, 같은 날에는 다시 받을 수 없다. 이 이슈에서는 기록을 메모리에만 들고, 저장은 이슈 3에서 한다.

- Domain: `Attendance`(받은 칸 수, 마지막 수령 날짜), `IReadOnlyAttendance`, `AttendanceSlotState`, `IDateProvider` (ADR-2, ADR-3)
- Repository: `LocalDateProvider`
- Manager: `CanClaim`, `CurrentDay`, `GetSlotState(day)`, `TryClaim`, `OnAttendanceChanged`
- UseCase: `ClaimAttendanceRewardUseCase` (출석 기록 → 재화 지급, ADR-5)
- UI: 칸 상태(하이라이트 / 체크와 회색 / 기본), `ClaimButton` 활성·비활성, 안내 문구, 오늘 칸 눌러 받기

### 완료 조건

**EditMode 테스트**

- Given 처음 출석하는 상태(0칸, 날짜 없음), When 오늘 날짜로 묻는다, Then 받을 수 있고 오늘 받을 칸은 1이며 체크로 보일 칸 수는 0이다.
- Given 처음 출석하는 상태, When 오늘 날짜로 1~7칸의 상태를 묻는다, Then 1칸은 받을 수 있음, 2~7칸은 대기다.
- Given 처음 출석하는 상태, When 오늘 받는다, Then 1을 돌려주고, 받은 칸 수는 1, 마지막 수령 날짜는 오늘(시각 없음)이 된다.
- Given 오늘 1일차를 받은 상태, When 같은 날 다른 시각으로 묻는다, Then 받을 수 없고 오늘 칸은 1이며, 1칸은 받음, 2~7칸은 대기다.
- Given 오늘 1일차를 받은 상태, When 같은 날 다시 받는다, Then 예외가 난다.
- Given 받은 날짜가 없는데 받은 칸 수가 0이 아니거나, 받은 날짜가 있는데 받은 칸 수가 1~7 밖이다, When 엔티티를 만든다, Then 예외가 난다.
- Given 아무 상태, When 1~7 밖의 칸 상태를 묻는다, Then 예외가 난다.

**Play로 확인**

- Given 처음 출석하는 계정으로 팝업을 연다, When 화면을 본다, Then 1칸만 노란 하이라이트이고, `ClaimButton`이 활성이며, 안내 문구는 "오늘 출석 보상을 받으세요."다.
- Given 같은 화면, When 1칸을 누른다, Then 골드가 100 늘고, 1칸이 녹색 체크와 회색으로 바뀌고, `ClaimButton`이 비활성되고, 안내 문구가 "내일 또 만나요!"로 바뀐다.
- Given 처음 출석하는 계정, When 1칸 대신 `ClaimButton`을 누른다, Then 1칸을 눌렀을 때와 같은 결과다.
- Given 1칸을 받은 뒤, When 1칸과 `ClaimButton`을 다시 누른다, Then 재화와 화면이 바뀌지 않는다.
- Given 받을 수 있는 상태, When 2~7칸(대기)을 누른다, Then 아무 일도 없다.

---

## 이슈 3. 다시 켜도 받은 출석이 내 계정에 남기

### 설명

오늘 받은 출석이 게임을 다시 켜도 팝업에 "받음"으로 남고, 같은 날 다시 받을 수 없다. 다른 계정으로 로그인하면 그 계정의 출석이 따로 보인다. 이를 위해 받은 기록(받은 칸 수, 마지막 수령 날짜)을 로그인한 계정의 PlayerPrefs에 저장하고, 시작할 때 불러온다(ADR-4). 재화를 주기 전에 저장해, 받은 직후 꺼져도 보상을 두 번 받지 않는다(ADR-5). 로그인한 계정이 없으면 받을 수 없게 둔다. 화면 코드는 이슈 2의 것을 그대로 쓴다.

- Repository: `IAttendanceRepository`, `PlayerPrefsAttendanceRepository(email)`
  - `{이메일}_Attendance_LastClaimDate` (`yyyy-MM-dd`, `InvariantCulture`), `{이메일}_Attendance_ClaimedCount` (1~7)
  - 값이 없거나 깨졌으면 받은 적 없는 상태로 읽고, 저장된 값이 있는데 깨졌으면 경고 로그 한 줄을 남긴다.
- Manager: `Awake`에서 로그인한 이메일로 저장소를 만들어 불러오고, `TryClaim`에서 저장한다.

### 완료 조건

**EditMode 테스트**

- 없음. 저장소와 매니저는 EditMode로 시험하지 않는다(ADR-6).

**Play로 확인**

- Given 오늘 1일차를 받은 계정, When 플레이를 멈췄다가 다시 시작해 팝업을 연다, Then 1칸이 받음이고 `ClaimButton`이 비활성이며, 재화는 한 번 받은 만큼만 늘어 있다.
- Given A 계정은 오늘 받았고 B 계정은 받은 적이 없다, When B 계정으로 로그인해 팝업을 연다, Then B 계정은 1칸을 받을 수 있다.
- Given 처음 출석하는 계정으로 팝업을 열었다, When 1칸을 받자마자 플레이를 멈추고 다시 시작해 팝업을 연다, Then 1칸이 받음이고 다시 받을 수 없으며, 재화는 한 번만 늘어 있다. (수령 순서: 출석 기록 저장 → 재화 지급, ADR-5)
- Given 받은 기록을 저장한 뒤, When PlayerPrefs의 두 키를 확인한다, Then `{이메일}_Attendance_LastClaimDate`에 오늘 날짜(`yyyy-MM-dd`), `{이메일}_Attendance_ClaimedCount`에 1이 들어 있다. (위 화면 동작을 뒷받침하는 확인)
- Given 출석 키에 읽을 수 없는 날짜나 1~7 밖의 칸 수가 저장되어 있다, When 플레이를 시작해 팝업을 연다, Then Console에 경고 로그가 한 줄 남고, 1칸을 받을 수 있는 처음 상태로 보인다.
- Given 출석 키가 없는 새 계정, When 플레이를 시작한다, Then 출석 경고 로그가 남지 않는다.
- Given 로그인하지 않았다, When SampleScene을 바로 시작한다, Then 출석 경고 로그가 남고 받을 수 없다.

---

## 이슈 4. 다음 날 이어서 받기

### 설명

마지막 수령 날짜와 오늘의 차이로 일차를 정한다(ADR-2). 다음 날이면 다음 일차, 7일차 다음 날은 1일차, 하루라도 빠뜨리면 1일차, 날짜가 과거로 돌아가면 받을 수 없다. 이슈 2의 엔티티 규칙을 넓히고, 이슈 3의 저장 기록으로 다음 날을 확인한다. 화면 코드는 이슈 2의 칸 상태 그리기를 그대로 쓴다.

### 완료 조건

**EditMode 테스트**

- Given 어제 3일차를 받은 상태, When 오늘 날짜로 묻는다, Then 받을 수 있고 오늘 칸은 4이며, 1~3칸은 받음, 4칸은 받을 수 있음, 5~7칸은 대기다.
- Given 어제 23시 59분에 3일차를 받은 상태, When 오늘 0시 1분으로 묻는다, Then 받을 수 있고 오늘 칸은 4다.
- Given 어제 3일차를 받은 상태, When 오늘 받는다, Then 4를 돌려주고 받은 칸 수는 4, 마지막 수령 날짜는 오늘이 된다.
- Given 오늘 4일차를 받은 상태, When 같은 날 묻는다, Then 1~4칸은 받음, 5~7칸은 대기다.
- Given 오늘 7일차를 받은 상태, When 같은 날 묻는다, Then 7칸이 모두 받음이다.
- Given 어제 7일차를 받은 상태, When 오늘 날짜로 묻는다, Then 오늘 칸은 1이고, 1칸은 받을 수 있음, 2~7칸은 대기다.
- Given 그저께 3일차를 받은 상태, When 오늘 날짜로 묻는다, Then 받을 수 있고 오늘 칸은 1이며, 1칸은 받을 수 있음, 2~7칸은 대기다.
- Given 오늘 3일차를 받은 상태, When 어제 날짜로 묻는다, Then 받을 수 없고 오늘 칸은 3이다.

**Play로 확인**

- Given 오늘 1일차를 받은 계정, When 기기 날짜를 +1일로 바꾸고 플레이를 다시 시작해 팝업을 연다, Then 1칸은 받음, 2칸은 하이라이트이며, 2칸을 누르면 2일차 보상(골드 100)을 받는다.
- Given 2일차를 받은 계정, When 기기 날짜를 하루 더 +1일로 바꿔 3일차를 받는다, Then 젬이 5 늘어난다.
- Given 2일차를 받은 계정, When 기기 날짜를 +2일로 바꾸고 팝업을 연다, Then 1칸만 하이라이트이고 2~7칸은 대기다.
- Given 오늘 받은 계정, When 기기 날짜를 −1일로 바꾸고 팝업을 연다, Then `ClaimButton`이 비활성이고 받을 수 없다.
- 확인이 끝나면 기기 날짜를 되돌리고 테스트 계정의 PlayerPrefs를 지운다.

---

## 이슈 5. 빨간 점과 앱 복귀 갱신

### 설명

오늘 받을 보상이 있으면 달력 버튼의 `RedDot`을 켜고, 받으면 끈다(ADR-8). 앱으로 돌아오면 매니저가 `OnAttendanceChanged`를 한 번 내고, 버튼과 팝업이 오늘 날짜로 다시 그린다. 팝업을 다시 열 때도 다시 그린다. 게임 화면을 켜 둔 채 자정이 지나는 순간의 갱신은 하지 않는다(4장).

- Manager: `OnApplicationFocus(true)`에서 `OnAttendanceChanged`를 낸다.
- UI: `UI_AttendanceButton`이 이벤트를 구독해 `RedDot`을 켜고 끈다. `UI_AttendancePopup`은 `OnEnable`에서 다시 그린다.

### 완료 조건

**EditMode 테스트**

- 없음. 이벤트와 화면 갱신은 Play로 확인한다(ADR-6, ADR-8).

**Play로 확인**

- Given 오늘 받을 보상이 있는 계정, When 게임 화면이 열린다, Then 달력 버튼에 빨간 점이 켜져 있다.
- Given 빨간 점이 켜져 있다, When 팝업에서 오늘 보상을 받는다, Then 팝업을 닫지 않아도 빨간 점이 꺼진다.
- Given 오늘 받은 계정, When 게임 화면이 열린다, Then 빨간 점이 꺼져 있다.
- Given 오늘 받아 빨간 점이 꺼져 있다, When 다른 창으로 갔다가 기기 날짜를 +1일로 바꾸고 게임 창으로 돌아온다, Then 빨간 점이 켜진다.
- Given 팝업을 연 채 오늘 받았다, When 다른 창으로 갔다가 기기 날짜를 +1일로 바꾸고 돌아온다, Then 팝업을 닫지 않아도 다음 칸이 하이라이트되고 `ClaimButton`이 활성된다.
- Given 오늘 받은 뒤 팝업을 닫았다, When 기기 날짜를 +1일로 바꾸고 게임 창으로 돌아와 팝업을 다시 연다, Then 다음 칸이 하이라이트되어 있다.
- 확인이 끝나면 기기 날짜를 되돌리고 테스트 계정의 PlayerPrefs를 지운다.
