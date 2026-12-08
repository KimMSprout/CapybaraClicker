# 출석체크 PRD

> 참고 문서: [`docs/attendance/spec-fixed.md`](../../attendance/spec-fixed.md) (구현 규칙에 맞춘 기능 정의서)

## 1. 개요

### 배경과 목적

플레이어가 매일 게임에 들어올 이유를 만든다. 하루에 한 번 보상을 받게 하고, 연속으로 받을수록 더 좋은 보상(젬)을 받을 수 있게 한다.

### 기능 요약

- 7일 주기로 일차마다 보상(골드 또는 젬)을 준다. 7일차 다음 날은 1일차로 돌아간다.
- 출석의 기준은 접속이 아니라 **보상 수령**이다. 하루라도 받지 않으면 1일차로 돌아간다.
- 날짜는 기기의 현지 시각 기준이며, 자정에 바뀐다.
- HUD 우상단의 달력 아이콘으로 `UI_AttendancePopup`을 연다. 받을 보상이 있으면 아이콘에 빨간 점을 켠다.
- 출석 기록은 계정(이메일)마다 PlayerPrefs에 저장한다.

### 성공 기준

- TODO

## 2. 사용자 스토리

| ID | 사용자로서 | 원하는 것 | 이유 |
| --- | --- | --- | --- |
| US-1 | 플레이어 | 게임에 들어왔을 때 오늘 받을 출석 보상이 있는지 바로 알고 싶다 | 보상을 놓치지 않으려고 |
| US-2 | 플레이어 | 달력 아이콘을 눌러 7일치 보상과 내 진행 상황을 한눈에 보고 싶다 | 며칠 더 오면 무엇을 받는지 알려고 |
| US-3 | 플레이어 | 오늘 칸이나 `보상 수령` 버튼을 눌러 오늘의 보상을 받고 싶다 | 하루 한 번 보상을 받으려고 |
| US-4 | 플레이어 | 이미 받은 날에는 받았다는 것을 분명히 보고 싶다 | 받았는지 헷갈리지 않으려고 |
| US-5 | 플레이어 | 다음 날 다시 들어오면 다음 일차 보상을 받고 싶다 | 연속 출석의 보람을 느끼려고 |
| US-6 | 플레이어 | 게임을 켜 둔 채 날짜가 바뀌어도, 앱으로 돌아오면 새 보상을 받고 싶다 | 앱을 다시 켜지 않아도 되게 |
| US-7 | 플레이어 | 다른 계정으로 로그인하면 그 계정의 출석 기록을 보고 싶다 | 계정마다 진행이 따로 남게 |

### 인수 조건

- TODO

## 3. 기술 결정

ADR 형식(Context / Decision / Alternatives / Consequences)으로 적는다. 모두 **채택** 상태다.

### ADR-1. 전체 구조: 엔티티 + 저장소 (A안)

- **Context:** 출석 규칙(일차 계산, 수령 가능 여부, 칸 상태)과 오늘 날짜, 저장을 어느 계층에 둘지 정해야 한다. 아웃게임은 `2.UseCase / 3.Manager / 4.Domain / 5.Repository` 계층을 따르고, 업그레이드는 엔티티 + 저장소 인터페이스 + 매니저 이벤트로, 계정은 `IAuthService` 서비스 경계로 만들어져 있다. 서버 저장은 이번 범위 밖이지만 게임 전체 범위에는 들어 있다.
- **Decision:** 업그레이드와 같은 모양으로 만든다.
  - Domain: 바뀌는 엔티티 `Attendance(LastClaimDate?, LastClaimedDay)`가 규칙을 모두 가진다. 오늘 날짜는 매개변수 `today`로만 받는다. 밖에는 `IReadOnlyAttendance`로 내준다.
  - Repository: `IAttendanceRepository.Save/Load`와 구현 `PlayerPrefsAttendanceRepository`.
  - Manager: `AttendanceManager`가 엔티티를 들고, 오늘 날짜를 `Today` 한 곳에서 정해 엔티티에 넘긴다. 수령하면 저장하고 `event Action OnAttendanceChanged`를 낸다.
  - UseCase: `ClaimAttendanceRewardUseCase`가 출석 매니저와 재화 매니저를 엮는다.
  - UI: `UI_AttendanceButton`, `UI_AttendancePopup`, `UI_AttendanceSlot`이 이벤트를 구독해 매니저에 칸마다 상태를 물어 그린다.
- **Alternatives:**
  - B안 (규칙 함수 + `IClock`): 기록을 값 객체로, 규칙을 순수 함수 `AttendanceRule.Evaluate(record, today)`로, 날짜를 `IClock`으로 분리한다. 매니저까지 가짜 시계로 시험할 수 있고 서버 시각으로 바꾸기 쉽지만, `IClock`과 상태 값 객체가 코드베이스에 처음 생긴다.
  - C안 (`IAttendanceService` 서비스 경계): 판정과 저장을 서비스 하나에 넣고 `LocalAttendanceService`로 시작한다. 서버가 판정까지 맡게 되면 구현 하나만 바꾸면 되지만, Domain(규칙)과 Repository(저장)를 나누는 아웃게임 규칙과 어긋나고 테스트에 PlayerPrefs 정리가 필요하다.
- **Consequences:**
  - 업그레이드와 같은 모양이라 새로 익힐 구조가 없다.
  - 규칙은 엔티티에 `today`를 넘겨 EditMode로 시험한다. 매니저는 싱글톤이고 `DateTime.Today`를 직접 쓰므로 단위 테스트 대상이 아니다.
  - 팝업이 7칸을 그릴 때 매니저에 `GetSlotState(day)`를 칸마다 묻는다.
  - 서버로 옮길 때 고칠 곳은 매니저의 `Today`와 저장소 구현 두 곳이다. 서버가 판정까지 맡으면 클라이언트의 규칙은 화면 표시용으로 서버 규칙과 중복된다.

### ADR-2. 출석 판정 기준: 접속이 아닌 보상 수령

- **Context:** 처음 기획서는 "최초 접속일이 1일차"라고 적었지만, "연속으로 받지 못한 경우 1일차"라고도 적어 기준이 접속인지 수령인지 섞여 있다.
- **Decision:** 출석은 그날의 보상을 받는 것이다. 접속만 하고 받지 않은 날은 빠뜨린 날로 친다. 저장하는 기록도 수령 시점에만 바뀐다.
- **Alternatives:**
  - 접속 기준: 앱을 켜면 출석으로 기록하고 보상은 따로 받는다. 접속 기록과 수령 기록 두 가지를 들어야 하고, "출석했지만 보상은 안 받음" 상태가 생긴다.
  - 접속 시 자동 지급: 받기 버튼이 필요 없지만, 팝업의 수령 경험과 빨간 점이 의미를 잃는다.
- **Consequences:**
  - 기록이 마지막 수령일과 그날의 일차 두 값으로 충분하다.
  - 접속하고 팝업을 열지 않은 플레이어는 연속 출석이 끊길 수 있으므로, 빨간 점으로 받을 보상을 알린다(ADR-8).

### ADR-3. 일차 계산: 마지막 수령일과의 날짜 차이

- **Context:** 오늘이 몇 일차인지, 오늘 받을 수 있는지를 매번 저장된 기록에서 다시 계산해야 한다. 기기 날짜가 과거로 돌아가는 경우도 처리해야 한다.
- **Decision:** `오늘 − 마지막 수령일`(일 단위)로 정한다.
  - 받은 적 없음 → 1일차, 받을 수 있음
  - 0일 이하 → 이미 받음, 진행 일차 그대로
  - 1일 → 다음 일차, 받을 수 있음 (7일차 다음은 1일차)
  - 2일 이상 → 1일차, 받을 수 있음
- **Alternatives:**
  - 누적 출석 횟수만 저장: 연속 여부를 알 수 없다.
  - 주기 시작일을 저장하고 `(오늘 − 시작일) % 7`로 계산: 하루를 빠뜨려도 일차가 계속 올라가 "연속으로 받지 못하면 1일차" 규칙과 맞지 않는다.
  - 이번 주기에 받은 날짜 목록 저장: 칸마다 받은 날을 알 수 있지만, 연속 규칙에서는 마지막 날짜만 있으면 나머지 칸 상태를 모두 알 수 있어 필요 없다.
- **Consequences:**
  - 저장 값은 두 개뿐이고, 칸 상태(받음 / 받을 수 있음 / 대기)는 저장 없이 계산한다.
  - 기기 날짜를 과거로 돌려 같은 보상을 다시 받는 것은 0일 이하 규칙으로 막힌다.
  - 경계(0, 1, 2일 차이, 7일차 다음, 날짜 되감기)는 `Attendance` 테스트로 고정한다.

### ADR-4. 날짜 기준: 기기 현지 시각

- **Context:** 날짜가 언제 바뀌는지, 어느 시계를 믿을지 정해야 한다. 지금은 게임 서버가 없다.
- **Decision:** 기기의 현지 날짜(`DateTime.Today`)를 쓰고 자정에 바뀐다. 날짜는 매니저의 `Today` 한 곳에서만 읽고, Domain은 `today`를 매개변수로만 받는다. 게임을 켜 둔 채 자정이 지나는 경우에 대비해, 앱으로 돌아올 때(`OnApplicationFocus`)와 팝업을 열 때 상태를 다시 그린다.
- **Alternatives:**
  - UTC 기준: 시간대마다 날짜가 바뀌는 시각이 달라 플레이어가 느끼는 "하루"와 어긋난다.
  - 서버 시각: 시계 조작을 막을 수 있지만 서버가 아직 없다.
- **Consequences:**
  - 기기 날짜를 앞으로 돌리는 조작은 막지 못한다(Out of Scope).
  - 시간대를 바꾸며 이동하면 하루가 짧거나 길어질 수 있다.
  - 서버 시각으로 바꿀 때는 매니저의 `Today`만 고친다.

### ADR-5. 저장소: 계정별 PlayerPrefs와 `IAttendanceRepository`

- **Context:** 출석 기록은 계정마다 따로 남아야 한다. 재화와 업그레이드는 이미 `{이메일}_` 접두사를 붙인 PlayerPrefs에 저장한다.
- **Decision:** `PlayerPrefsAttendanceRepository(email)`가 두 키를 저장한다.
  - `{이메일}_Attendance_LastClaimDate`: `yyyy-MM-dd`, `InvariantCulture`
  - `{이메일}_Attendance_LastClaimedDay`: 1~7
  - 값이 없거나 깨졌으면(날짜를 읽을 수 없음, 일차가 1~7 밖) 받은 적 없는 기록으로 읽는다.
  - 로그인한 계정이 없으면 저장소를 만들지 않고, 받을 수 없는 상태로 둔다.
- **Alternatives:**
  - 기록 전체를 JSON 문자열 하나로 저장: 필드가 둘뿐이라 얻는 것이 없고, 다른 저장소와 형식이 달라진다.
  - 날짜를 `Ticks`나 기기 문화권 문자열로 저장: 사람이 읽기 어렵거나, 기기 언어 설정에 따라 읽지 못할 수 있다.
- **Consequences:**
  - 매니저는 인터페이스로만 저장소를 쓰므로 서버 저장소로 바꿔 끼울 수 있다.
  - 저장 값이 깨지면 연속 출석이 1일차로 돌아간다. 보상을 더 주는 쪽보다 안전하다.

### ADR-6. 수령 순서: 출석 기록 저장 후 재화 지급

- **Context:** 보상 수령은 출석 기록 저장과 재화 지급 두 단계다. 둘 사이에 앱이 꺼질 수 있고, 매니저끼리는 서로 부르지 않는다.
- **Decision:** `ClaimAttendanceRewardUseCase`가 먼저 `AttendanceManager.TryClaim`으로 기록하고 `PlayerPrefs.Save()`로 디스크에 쓴 다음, `CurrencyManager.Add`로 재화를 준다.
- **Alternatives:**
  - 재화를 먼저 지급: 사이에 꺼지면 다시 켰을 때 같은 보상을 한 번 더 받는다.
  - 두 저장을 한 번에 묶는 트랜잭션: PlayerPrefs로는 만들 수 없다.
- **Consequences:**
  - 사이에 앱이 꺼지면 보상을 한 번 잃을 수 있지만, 두 번 받는 일은 없다.
  - outgame.md의 "UseCase가 두 매니저를 엮는다"를 따른다.

### ADR-7. 보상 값: ScriptableObject 기획 값 에셋

- **Context:** 일차별 보상 종류와 양은 기획이 자주 바꾸는 값이다. 업그레이드는 `UpgradeSpecTableSO`를 `07_Data`에 둔다.
- **Decision:** `AttendanceRewardTableSO`(`List<AttendanceReward>`: 재화 종류 + 양)를 `Assets/07_Data/AttendanceRewardTable.asset`에 둔다. 매니저가 `Awake`에서 7칸인지, 양이 0보다 큰지 검사하고 `Currency`로 바꿔 둔다. 화면 글자도 같은 값에서 그린다.
- **Alternatives:**
  - 코드 상수: 바꿀 때마다 빌드와 코드 수정이 필요하다.
  - 프리팹 글자에 직접 적기: 화면과 실제 지급 값이 어긋날 수 있다.
- **Consequences:**
  - 보상은 Inspector에서만 바꾼다. 칸 수가 맞지 않거나 0 이하면 플레이 시작 시 예외로 바로 드러난다.
  - 주기 길이(7)는 코드 상수 `Attendance.DaysPerCycle`과 프리팹 칸 수에 묶여 있어, 에셋만으로 바꿀 수 없다.

### ADR-8. 팝업 진입: 달력 버튼으로만 열기

- **Context:** 출석 팝업을 언제 보여 줄지 정해야 한다. 처음 기획서는 "달력 아이콘을 클릭하면 Active하여 띄운다"고만 적었다.
- **Decision:** HUD의 `AttendanceButton`을 눌렀을 때만 `UI_AttendancePopup`을 Active한다. 받을 보상이 있으면 버튼의 `RedDot`을 켠다. 수령은 오늘 칸과 `ClaimButton` 두 곳에서 같은 동작으로 받는다.
- **Alternatives:**
  - 로그인 후 받을 보상이 있으면 자동으로 열기: 놓치는 일은 줄지만 기획서에 없고, 게임 시작 흐름을 끊는다.
  - `ClaimButton`만으로 받기: 기획서의 "현재 일차의 버튼 클릭" 문장과 맞지 않는다.
- **Consequences:**
  - 플레이어가 버튼을 누르지 않으면 보상을 놓칠 수 있어, 빨간 점이 유일한 알림이다.
  - 자동 열기는 Out of Scope로 남긴다.

## 4. Out of Scope

- 서버 저장과 서버 시각 검증 (게임 서버 연동 시 매니저의 `Today`와 `IAttendanceRepository` 구현을 바꾼다. ADR-1, ADR-4)
- 기기 날짜를 앞으로 돌리는 조작 방지
- 앱 실행 시 팝업 자동 열기
- 빠뜨린 날 보충(재화로 출석 복구 등)
- 7일 주기 외의 월간 출석, 누적 출석 보상
- 출석 알림(푸시 알림)
- 보상 수령 연출(획득 애니메이션, 효과음)

## 5. 용어 정의

| 용어 | 뜻 | 코드 이름 |
| --- | --- | --- |
| 출석 | 그날의 출석 보상을 받는 것. 접속만으로는 출석이 아니다 | `AttendanceManager` |
| 일차 | 7일 주기 안에서 오늘이 몇 번째 날인지 (1~7) | `Attendance.GetCurrentDay` |
| 주기 | 1일차부터 7일차까지의 한 바퀴 | `Attendance.DaysPerCycle` |
| 마지막 수령일 | 마지막으로 보상을 받은 날짜 | `LastClaimDate` |
| 마지막 수령 일차 | 마지막 수령일에 받은 일차 | `LastClaimedDay` |
| 칸 상태 | 팝업의 각 칸이 보이는 상태. 받을 수 있음 / 받음 / 대기 | `AttendanceSlotState.Ready` / `Done` / `Wait` |
| 보상 | 일차마다 주는 재화(골드 또는 젬)와 양 | `AttendanceReward`, `Currency` |
| 보상 표 | 7일치 보상을 정의한 기획 값 에셋 | `AttendanceRewardTableSO` |
| 빨간 점 | 오늘 받을 보상이 있음을 알리는 달력 아이콘 위 표시 | `RedDot` |
