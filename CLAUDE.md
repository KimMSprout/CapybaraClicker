# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 게임

세로 화면 2D 클리커입니다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 삽니다.

- Unity **6000.3.22f1** (`ProjectSettings/ProjectVersion.txt`), URP 2D Renderer (`Assets/Settings/Renderer2D.asset`)
- UI 기준 해상도는 1080×2400입니다 (`HUD`, `UI_Login`의 Canvas Scaler).
- 씬은 `Assets/00_Scene/SampleScene.unity` 하나입니다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, LeanPool을 쓴 대미지 숫자·이펙트 풀링, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 피버 모드, 룰렛(하루 3번), 게임 서버 저장
- 만들지 않는 것: 동료 3종과 동료 탭, 상점·결제·광고, 퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 요청에 없는 기능은 추가하지 않습니다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | `Capybara` |
| 오리의 자동 공격 | `AutoClicker` |
| 골드·젬 | `CurrencyType.Gold`, `CurrencyType.Gem` |
| 재화 | `Currency` |
| 클릭 파워·자동 파워 | `ClickPower`, `AutoPower` |
| 업그레이드 | `UpgradeType`, `UpgradeSpec` |
| 계정 | `Account`, `PlayerId` |
| 출석 | `AttendanceManager` |

## 파일 자리

새 에셋은 `Assets/` 아래의 기존 번호 폴더에 둡니다.

| 폴더 | 용도 |
| --- | --- |
| `00_Scene` | 씬 |
| `01_Script` | C# 스크립트. ScriptableObject 클래스도 여기에 둡니다 |
| `02_Prefab` | `Ingame/`(Stage, Capybara, Duck, DamageFloater), `UI/`(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup) |
| `03_Sprite` | `Ingame/`, `UI/{Attendance,Icon,Login,Main}/` |
| `04_Animation` | Animator Controller와 클립. 요청 없이 고치지 않습니다 |
| `05_Audio` | BGM과 효과음 |
| `06_Font` | 폰트 원본과 TMP SDF 에셋 |
| `07_Data` | 기획 값 (ScriptableObject 에셋) |

- `Settings/`(URP·Input 설정)와 `TextMesh Pro/`는 Unity와 패키지가 만든 폴더입니다.
- 기존 에셋 이름의 접두사: UI 프리팹은 `UI_`(`HUD`만 예외), UI 스프라이트는 화면 이름(`Login_`, `Main_`, `Attend_`), 아이콘은 `UI_ic_`, 애니메이션은 `<캐릭터>.controller`와 `<캐릭터>_Idle.anim`입니다.

### 씬 Hierarchy

- 최상위 묶음은 `--- Manager ---`, `--- Click ---`, `--- Game ---`, `--- UI ---`, `--- Sound ---`입니다. 새 오브젝트도 맞는 묶음 아래에 둡니다.
- `Main Camera`와 `Global Light 2D`는 묶음 밖 최상위에 있습니다.
- `BGM`(Audio Source)은 `--- Sound ---` 아래에 있습니다.
- `--- UI ---` 오브젝트 자체에 `EventSystem`과 `InputSystemUIInputModule` 컴포넌트가 붙어 있습니다. `HUD` 프리팹은 그 아래에 있습니다.
- `Stage`, `Capybara`, `Duck` 프리팹은 `--- Game ---` 아래에 있습니다.
- `Capybara` 프리팹은 루트에 Box Collider 2D가 있고, 자식 `Visual`에 Sprite Renderer와 Animator가 있습니다.

### Unity 파일 다루기

- Unity가 생성한 파일과 폴더(`*.csproj`, `*.sln`, `Library`, `Temp`, `Logs`, `UserSettings`)는 손으로 고치지 않습니다. 단, `Tools/Lint/Lint.csproj`는 직접 관리하는 검사용 프로젝트입니다.
- 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 합니다. `.meta` 파일은 에셋과 함께 옮겨 GUID 참조를 유지합니다.

## UI

- 제공된 UI 프리팹과 그 자식 이름을 그대로 사용합니다. 코드로 UI를 새로 만들지 않습니다.
- uGUI와 TextMesh Pro를 씁니다. 기본 TMP 글꼴 대신 `Assets/06_Font`의 `LilitaOne SDF`와 `ONE-Mobile-POP SDF` 에셋을 씁니다. 배치는 세로 화면에서 확인합니다.

## 입력

- 신형 Input System만 씁니다 (`activeInputHandler: 1`). 누름은 `Pointer.current`로 받고, `Input.GetMouseButtonDown` 같은 `UnityEngine.Input` API는 쓰지 않습니다.
- 액션 파일은 `Assets/Settings/InputSystem_Actions.inputactions`입니다. uGUI 입력 모듈은 `InputSystemUIInputModule`입니다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따릅니다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | `Capybara`, `Hit`, `ClickPower` |
| private 필드 | `_camelCase` | `_clickPower` |
| 매개변수·지역 변수 | camelCase | `damage` |
| const·static readonly | PascalCase | `MaxLevel` |
| 인터페이스 | I + PascalCase | `IFeedback` |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 엽니다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 `[SerializeField] private _camelCase`로 씁니다. public 필드는 쓰지 않습니다.
- `Awake`, `Update` 같은 Unity 메서드에도 `private`을 적습니다.
- 코드에 한국어 주석을 답니다. 클래스 위에는 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적습니다.
- 함수를 나눌 때는 호출 깊이를 1~2단계로 둡니다. 다른 곳에서 다시 쓰지 않는 코드는 잘게 쪼개서 추상화하지 않습니다.
- 싱글톤은 `static instance` 필드와 `Awake` 검사를 직접 쓰지 않고 `SingletonBehaviour<T>`(`Assets/01_Script/Core/SingletonBehaviour.cs`)를 상속합니다. 예: `public class GameManager : SingletonBehaviour<GameManager>`. 자식에서 `Awake`가 필요하면 `protected override void Awake()`로 쓰고 맨 앞에서 `base.Awake()`를 부릅니다. 이 경우는 Unity 메서드를 `private`으로 적는 규칙의 예외입니다.
- 매니저는 UI를 모릅니다. 매니저 코드에서 UI 타입(`UI_` 클래스, TMP 텍스트 등)을 참조하거나 UI 메서드를 직접 부르지 않습니다. 데이터가 바뀌면 `public event Action` 이벤트를 발생시키고(예: `GameManager.OnCurrencyChanged`), UI가 그 이벤트를 구독해 스스로 Refresh합니다.
  - UI는 `Start`에서 구독하고 첫 값을 한 번 그리며, `OnDestroy`에서 해제합니다. 해제 전에 매니저 `Instance`가 `null`인지 확인합니다.
  - UI는 `Update`에서 매 프레임 값을 다시 그리지 않고, 이벤트가 올 때만 갱신합니다.

## 검사와 커밋

- `.editorconfig`가 `Assets/01_Script/**.cs`에 들여쓰기, 중괄호, 접근 제한자, private 필드 이름 규칙을 적용합니다.
- 코드 스타일 검사 (pre-commit 훅이 같은 검사를 실행합니다):
  ```
  dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn
  ```
- 훅은 Husky.Net으로 관리합니다 (`.husky/`). 저장소를 새로 받으면 `dotnet husky install`로 훅을 켭니다.
- 커밋 메시지 첫 줄은 `<type>: <설명>` 형식입니다. commit-msg 훅이 검사합니다.
- 커밋할 변경사항이 많으면 한 커밋에 몰지 않고, 의미 있는 기능과 작업 단위로 나누어 여러 커밋으로 커밋하고 푸시합니다.

| type | 언제 쓰나요 |
| --- | --- |
| `feat` | 기능 추가 |
| `fix` | 버그 수정 |
| `refactor` | 동작은 그대로 두고 구조 변경 |
| `asset` | 그림, 소리, 폰트 |
| `docs` | 문서 |
| `test` | 테스트 |
| `chore` | 설정, 패키지 같은 그 밖의 작업 |

## 작업 방식

- 요청받은 범위 밖의 파일은 고치지 않습니다.
- 코드를 고친 뒤에는 Unity Console에 컴파일 오류가 없는지 확인합니다.
- 기능 개발용 브랜치를 따로 만들지 않습니다. 모든 작업은 `main`에서 커밋하고 `main`에 바로 푸시합니다.
- 인게임 코드(`Assets/01_Script/Ingame/`)를 다룰 때는 `.claude/rules/ingame.md`를 읽습니다.
- 아웃게임 코드(`Assets/01_Script/Outgame/`, `Assets/01_Script/UI/`)를 다룰 때는 `.claude/rules/outgame.md`를 읽습니다.

## 단위 테스트
- '4.Domain 이나 명세 코드를'
