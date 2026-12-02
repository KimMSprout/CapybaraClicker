# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 프로젝트 개요

- Unity 2D 프로젝트입니다. 제품 이름은 `CapybaraClicker`입니다. (`ProjectSettings/ProjectSettings.asset`)
- 에디터 버전: **6000.3.22f1** (`ProjectSettings/ProjectVersion.txt`)
- 렌더 파이프라인: URP 2D (`com.unity.render-pipelines.universal` 17.3.0, `Assets/Settings/Renderer2D.asset`)
- 입력: 새 Input System만 사용합니다 (`activeInputHandler: 1`, `com.unity.inputsystem` 1.20.0). 액션 에셋은 `Assets/Settings/InputSystem_Actions.inputactions`입니다. 기존 `UnityEngine.Input` API는 쓰지 마세요.
- UI: uGUI(`com.unity.ugui`)와 TextMesh Pro를 씁니다.
- 테스트 패키지 `com.unity.test-framework` 1.6.0은 설치되어 있지만, 테스트 코드나 `.asmdef`는 아직 없습니다.

## 현재 상태 (초기 단계)

- 게임 로직 스크립트가 아직 없습니다. 스크립트는 `Assets/01_Script/Test.cs` 하나뿐이며, 빈 `MonoBehaviour` 템플릿입니다.
- 프리팹, 스프라이트, 애니메이션, 오디오, 폰트 에셋은 이미 있습니다. 이후 작업은 주로 이 에셋에 붙일 스크립트를 `01_Script`에 작성하는 일입니다.
- 씬은 `Assets/00_Scene/SampleScene.unity` 하나입니다. `ProjectSettings/EditorBuildSettings.asset`의 빌드 목록에는 이 씬이 예전 경로 `Assets/Scenes/SampleScene.unity`로 적혀 있습니다. GUID(`8c9cfa26abfee488c85f1582747f6a02`)는 현재 씬과 같습니다.

## 에셋 폴더 규칙

`Assets/` 바로 아래에 번호 붙은 폴더로 에셋 종류를 나눕니다. 새 에셋은 해당 번호 폴더에 넣으세요.

| 폴더 | 용도 |
|---|---|
| `00_Scene` | 씬 |
| `01_Script` | C# 스크립트 |
| `02_Prefab` | 프리팹. 하위 폴더 `Ingame/`, `UI/` |
| `03_Sprite` | 스프라이트. 하위 폴더 `Ingame/`, `UI/{Attendance,Icon,Login,Main}/` |
| `04_Animation` | Animator Controller(`*.controller`)와 클립(`*_Idle.anim`) |
| `05_Audio` | BGM과 효과음 |
| `06_Font` | 폰트 원본과 TMP SDF 에셋, 머티리얼 |
| `07_Data` | ScriptableObject 데이터 에셋 (현재 비어 있음). SO 클래스 스크립트(.cs)는 `01_Script`에 둡니다 |

`Settings/`(URP·Input 설정)와 `TextMesh Pro/`는 Unity와 패키지가 만든 폴더입니다.

기존 에셋 이름에서 보이는 접두사 규칙:
- UI 프리팹: `UI_` (예: `UI_Login`, `UI_AttendancePopup`, `UI_UpgradeItem`). 예외로 `HUD`는 접두사가 없습니다.
- UI 스프라이트: 화면 이름이 접두사입니다 (`Login_`, `Main_`, `Attend_`). 아이콘은 `UI_ic_`입니다.
- 애니메이션: `<캐릭터>.controller`와 `<캐릭터>_Idle.anim` (Capybara, Duck)

## 작업 시 주의

- 에셋을 옮기거나 이름을 바꿀 때는 `.meta` 파일도 함께 옮겨야 GUID 참조가 유지됩니다. 가능하면 Unity 에디터 안에서 옮기세요.
- `*.csproj`와 `*.sln`은 Unity가 만들고 `.gitignore`에 포함되어 있습니다. 직접 고치지 마세요.
- 빌드, 테스트, 린트 명령은 아직 정해지거나 확인된 것이 없습니다.
