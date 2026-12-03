---
name: add-feedback
description: IFeedback을 구현하는 새 피드백 컴포넌트를 추가할 때 쓴다. 예: "피드백 추가", "타격 시 화면 흔들기", "대미지 숫자 띄우기"처럼 카피바라를 때렸을 때 재생할 연출을 새로 만드는 요청.
---

# 피드백 컴포넌트 추가

카피바라를 때릴 때 재생할 새 연출을 `IFeedback` 구현체 하나로 추가합니다.

## 먼저 읽을 것

- `CLAUDE.md`: 코드 규칙, 범위, 폴더 위치
- `Assets/01_Script/Ingame/Feedback/IFeedback.cs`: 구현할 약속 `Play(ClickInfo clickInfo)`
- `Assets/01_Script/Ingame/Feedback/FeedbackContainer.cs`: 자신과 자식의 `IFeedback`을 `Awake`에서 모아 `PlayAll`로 재생하는 방식
- 같은 폴더의 기존 피드백(`ScaleFeedback`, `FlashFeedback`, `SoundFeedback` 등): 필드 배치, Tween 처리, 주석 모양

## 작업 순서

1. `Play(ClickInfo clickInfo)`가 넘겨주는 값(`Damage`, `HitPosition`, `ClickType`)과, 새 연출에 필요한 참조·조절값을 확인합니다.
2. `Capybara`, `FeedbackContainer`, `IFeedback`, `GameManager`나 기존 피드백을 바꿔야 한다면, 파일을 만들기 전에 멈추고 무엇을 왜 바꿔야 하는지 사용자에게 알립니다.
3. `Assets/01_Script/Ingame/Feedback/`에 `<이름>Feedback.cs` 파일 하나만 만듭니다.
4. 검사합니다.
   - 서식 검사: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`
   - Unity CLI(unity-editor-mcp)가 연결돼 있으면 다시 컴파일하고 Console에 오류가 없는지 확인합니다. 연결이 없으면 "컴파일 미확인"으로 보고합니다.

## 구현 규칙

- `Play`는 연출만 합니다. 골드나 게임 데이터를 바꾸지 않습니다. 다른 피드백, `Capybara`, `GameManager`를 참조하지 않습니다.
- 조절값은 기본값을 둔 `[SerializeField] private` 필드로 둡니다. 고정된 참조는 `Awake`에서 한 번 찾습니다.
- 같은 대상에 Tween을 다시 시작할 때는 이전 Tween을 끊고(`DOKill`) 기준값으로 되돌린 뒤 시작합니다.
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않습니다. 비어 있다는 것이 드러나게 합니다(예: `Debug.LogError`).
- 씬과 프리팹은 건드리지 않습니다.
- `CLAUDE.md`의 코드 규칙을 따릅니다: 클래스 위 한 줄 한국어 주석, 메서드 안 단계마다 한 줄 주석, Unity 메서드에 `private`, 빈 줄에 공백을 남기지 않습니다.

## 보고할 것

- 새 파일 경로와, 기존 파일을 바꿨는지 여부
- 서식 검사 결과, Console 확인 여부(또는 컴파일 미확인)
- 붙일 오브젝트, Inspector에서 연결할 칸, Play 모드에서 보일 동작
