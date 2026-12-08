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

ADR 형식(Context / Decision / Alternatives / Consequences)으로 적는다.

### ADR-1. 출석 판정 기준: 접속이 아닌 보상 수령

- **Context:** TODO
- **Decision:** TODO
- **Alternatives:** TODO
- **Consequences:** TODO

### ADR-2. 일차 계산: 마지막 수령일과의 날짜 차이

- **Context:** TODO
- **Decision:** TODO
- **Alternatives:** TODO
- **Consequences:** TODO

### ADR-3. 날짜 기준: 기기 현지 시각

- **Context:** TODO
- **Decision:** TODO
- **Alternatives:** TODO
- **Consequences:** TODO

### ADR-4. 저장소: 계정별 PlayerPrefs와 `IAttendanceRepository`

- **Context:** TODO
- **Decision:** TODO
- **Alternatives:** TODO
- **Consequences:** TODO

### ADR-5. 수령 순서: 출석 기록 저장 후 재화 지급

- **Context:** TODO
- **Decision:** TODO
- **Alternatives:** TODO
- **Consequences:** TODO

### ADR-6. 보상 값: ScriptableObject 기획 값 에셋

- **Context:** TODO
- **Decision:** TODO
- **Alternatives:** TODO
- **Consequences:** TODO

### ADR-7. 팝업 진입: 달력 버튼으로만 열기

- **Context:** TODO
- **Decision:** TODO
- **Alternatives:** TODO
- **Consequences:** TODO

## 4. Out of Scope

- 서버 저장과 서버 시각 검증 (게임 서버 연동 시 `IAttendanceRepository` 구현만 바꿔 끼운다)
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
