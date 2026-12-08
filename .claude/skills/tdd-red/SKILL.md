---
name: tdd-red
description: 승인된 테스트 시나리오(docs/features/{기능}/issue-{N}.md)를 실패하는 NUnit EditMode 테스트로 바꾼다. 시그니처대로 NotImplementedException만 던지는 stub을 만들어 컴파일되게 하고, 새 테스트가 "구현이 없어서" 실패하는지 확인한다. 사용법: /tdd-red 1
argument-hint: <이슈 번호>
---

# 실패하는 테스트 만들기 (tdd-red)

`test-scenarios`로 승인된 시나리오를 실패하는 EditMode 테스트로 바꾼다. 구현은 다음 단계에서 한다.

입력: 이슈 번호 `$ARGUMENTS`

## 지킬 것

- **테스트 파일과 stub만 만든다.** stub에 구현을 넣지 않는다. 메서드·생성자·프로퍼티 본문은 `throw new NotImplementedException();` 하나뿐이다.
- **씬, 프리팹, 에셋은 만들지 않는다.** ScriptableObject 에셋도 만들지 않는다. Unity가 만드는 `.cs.meta`는 예외로, 새 `.cs`와 함께 둔다.
- 이미 있는 코드("있음"으로 표시된 시그니처)는 고치지 않는다.
- 시그니처나 시나리오가 모자라거나 틀렸다고 보이면 몰래 고치지 않는다. 멈추고 `test-scenarios`로 돌아가 승인을 다시 받자고 알린다.
- 코드 규칙은 `CLAUDE.md`를 따른다: 중괄호는 새 줄, 공백 4칸, `private _camelCase`, Unity 메서드도 `private`, 클래스 위에 한 줄 한국어 주석.
- 테스트는 EditMode만 쓴다. PlayMode 테스트, E2E 테스트는 만들지 않는다.
- 커밋하지 않는다. 결과를 알리고, 커밋 여부는 사람에게 묻는다(실패하는 테스트가 `main`에 들어가기 때문이다).

## 0. 준비

1. `$ARGUMENTS`에서 이슈 번호 N을 읽는다. 비어 있거나 숫자가 아니면 번호를 묻는다.
2. `docs/features/*/issue-{N}.md`를 찾는다. 여럿이면 어느 기능인지 묻고, 없으면 멈추고 `/test-scenarios {N}`을 먼저 하라고 알린다.
3. 그 문서에 "시그니처", "테스트 파일", "테스트 시나리오" 절이 있는지 본다. 테스트 파일 자리가 없으면 `Assets/01_Script/Tests/Editor/{도메인}/{클래스}Tests.cs`를 제안하고 승인을 받는다.
4. 시나리오가 승인된 것인지 본다(`git log`에 issue-{N}.md 커밋이 있거나 사람이 승인했다고 했는지). 모르면 묻는다.
5. **이미 구현된 이슈인지 본다.** 시그니처에 "새로 만듦"과 "바꿈"이 하나도 없으면, 만들 stub이 없고 새 테스트는 처음부터 통과한다. 이때는 테스트를 만들기 전에 멈춘다.
   - issue-{N}.md에 "진행 방식: 회귀 테스트"가 적혀 있으면 이미 정한 것이다. 그대로 회귀 테스트로 진행한다.
   - 적혀 있지 않으면 알리고 고르게 한다: 회귀 테스트로 진행할지, 멈출지.
   - 회귀 테스트로 진행하면 2단계(stub)를 건너뛰고, 4단계에서 "처음부터 통과"가 목표가 된다. 결과 첫 줄도 회귀 테스트 모양으로 쓴다(5단계).
   - 테스트 파일에 같은 것을 확인하는 기존 테스트가 있으면 함께 알린다. 겹치는 기존 테스트는 지우지 않는다. 정리는 사람이 정한다.
6. **기준선**: 아무것도 고치기 전에 EditMode 테스트를 모두 돌려(4단계 방법) 통과·실패 목록을 적어 둔다. 이미 실패하던 테스트(예: 일부러 실패시키는 `FirstTest`)는 "원래 실패"로 따로 둔다.

## 1. 읽기

- `issue-{N}.md`: 시그니처(새로 만듦 / 있음 / 바꿈), 실패하는 경우 표, 테스트 파일 자리, 시나리오 목록
- 시그니처에 나오는 이미 있는 타입과, 테스트 파일이 이미 있으면 그 파일(이름 짓기, 상수, 주석 모양)
- 같은 계층의 기존 코드(예: `Outgame/Upgrade/4.Domain/`), 기존 테스트(예: `Tests/Editor/Attendance/AttendanceTests.cs`)

## 2. stub 만들기

시그니처에서 "새로 만듦"인 것만 만든다.

- 파일 자리와 이름은 시그니처 그대로다. 파일 하나에 타입 하나.
- 클래스 위에 역할 한 줄 주석을 단다(시그니처의 한 줄 역할).
- 본문이 있는 멤버는 모두 `throw new NotImplementedException();`만 둔다.

  ```csharp
  // 받은 칸 수와 마지막 수령 날짜로 출석 규칙을 계산하는 출석 엔티티.
  public class Attendance : IReadOnlyAttendance
  {
      public const int DaysPerCycle = 7;

      public Attendance(DateTime? lastClaimDate, int claimedCount)
      {
          throw new NotImplementedException();
      }

      public int ClaimedCount => throw new NotImplementedException();

      public bool CanClaim(DateTime today)
      {
          throw new NotImplementedException();
      }
  }
  ```

- 본문이 없는 것은 시그니처 그대로 선언한다: 인터페이스 멤버, enum 값, `const`, `event Action`, `[SerializeField] private` 필드, `[CreateAssetMenu]` 같은 특성.
- 시그니처에 없는 private 필드, 도우미 메서드는 만들지 않는다.
- **"바꿈"인 시그니처**: 이미 동작하는 코드를 stub으로 바꾸면 기존 테스트가 깨진다. 만들지 말고 멈춰서, 무엇을 어떻게 바꿔야 하는지 알리고 방법을 묻는다.

## 3. 시나리오를 테스트로 바꾸기

시나리오 한 줄 = 테스트 메서드 하나. `[TestCase]`로 묶지 않는다.

**자리**: issue-{N}.md의 테스트 파일. 파일이 있으면 클래스 끝에 더하고, 없으면 새로 만든다.

```csharp
using System;
using NUnit.Framework;

// {대상 클래스}의 {이슈 제목} 규칙을 확인한다.
public class XxxTests
{
}
```

**이름**: 시나리오의 「조건이면 기대 동작이다」를 밑줄로 이은 한국어 메서드 이름. 기존 테스트처럼 쓴다.

- `- [ ] [경계] Attendance.GetCurrentDay — 어제 7칸을 받은 상태에서 오늘 날짜로 물으면 1이다`
  → `어제_7칸을_받은_상태에서_오늘_날짜로_물으면_1이다`
- 띄어쓰기는 `_`로 바꾼다. 괄호, 쉼표, 마침표, `~`, `-`, 따옴표처럼 이름에 쓸 수 없는 글자는 뺀다. `1~7`은 `1에서_7`로 쓴다.
- 이름은 숫자로 시작할 수 없다(CS1519). 숫자로 시작하면 앞에 말을 붙인다(`7칸을` → `일곱_칸을`).
- 같은 파일에 같은 이름이 있으면 대상 이름을 앞에 붙여 구분한다.

**본문**: 준비 / 실행 / 확인 주석을 단다.

```csharp
[Test]
public void 어제_7칸을_받은_상태에서_오늘_날짜로_물으면_1이다()
{
    // 준비: 어제 7칸을 받은 출석
    Attendance attendance = new Attendance(Today.AddDays(-1), 7);

    // 실행
    int day = attendance.GetCurrentDay(Today);

    // 확인: 1일차다
    Assert.That(day, Is.EqualTo(1));
}
```

- [예외] 시나리오는 실행과 확인을 한 줄로 묶는다.

  ```csharp
  // 실행과 확인: ArgumentOutOfRangeException을 던진다
  Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(Today, 8));
  ```

- 확인은 시나리오의 기대 동작 하나만 한다. 시나리오에 없는 것을 더 확인하지 않는다.
- 날짜처럼 테스트끼리 같이 쓰는 값은 `private static readonly` 상수로 둔다(예: `private static readonly DateTime Today = new DateTime(2026, 12, 8);`). `DateTime.Today`처럼 실행할 때마다 바뀌는 값은 쓰지 않는다.
- 테스트 대상은 시그니처에 있는 공개 멤버만 쓴다. 리플렉션으로 private에 닿지 않는다.

## 4. 돌려서 실패 확인

1. `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`로 스타일을 확인하고, 어긋나면 고친다.
2. Unity에서 컴파일한다. Unity Editor MCP가 있으면 `AssetDatabase.Refresh()` 후 `recompile_status`가 `completed`, `errors`가 비어 있을 때까지 본다. 컴파일 오류가 있으면 테스트나 stub 선언을 고친다(구현은 넣지 않는다).
3. EditMode 테스트를 **모두** 돌린다.
   - `unity command test run --mode editor`는 씬이 저장되지 않았으면 저장 창에 막힌다. 그때는 Unity Editor MCP `eval`로 `TestRunnerApi`를 쓴다: `ICallbacks.RunFinished`에서 결과(이름, 상태, 메시지)를 `Temp/` 파일에 쓰고, 다른 `eval`로 그 파일을 읽는다. 다 읽으면 그 파일을 지운다.
4. 결과를 판정한다.

   | 경우 | 할 일 |
   | --- | --- |
   | 새 테스트가 `NotImplementedException`으로 실패 | 맞다. 이것이 목표다 |
   | 새 테스트가 다른 이유로 실패(잘못된 확인, `NullReferenceException`, 준비 코드 오류) | 테스트를 고친다 |
   | [예외] 테스트가 기대한 예외 대신 `NotImplementedException`으로 실패 | 맞다. 구현이 없어서다 |
   | 새 테스트가 처음부터 통과 | 고치지 말고, 왜 통과하는지(이미 있는 코드가 동작함, `const`만 확인함, 확인이 빠짐 등) 알린다 |
   | 회귀 테스트로 진행 중인데 새 테스트가 실패 | 지금 코드가 시나리오와 다르게 동작한다는 뜻이다. 테스트도 코드도 고치지 말고, 어느 시나리오가 무엇 때문에 실패하는지 알리고 멈춘다 |
   | 기준선에서 통과하던 기존 테스트가 실패 | stub이나 새 파일이 기존 코드를 건드린 것이다. 원인을 고친다. 못 고치면 멈추고 알린다 |
   | 기준선에서 원래 실패하던 테스트 | 그대로 둔다. 결과에 "원래 실패"로 따로 적는다 |

## 5. 결과 알리기

첫 줄은 이 모양이다.

```
새 테스트 {N}개 중 {N}개 실패, 기존 테스트 {N}개 통과
```

회귀 테스트로 진행했으면 이 모양이다. 이 경우 다음 단계 `tdd-green`은 건너뛴다.

```
회귀 테스트 {N}개 중 {N}개 통과, 기존 테스트 {N}개 통과
```

이어서:

- 만든 stub 파일과 테스트 파일 경로
- 시나리오 → 테스트 메서드 이름 대응(정상 / 경계 / 예외별)
- 처음부터 통과한 새 테스트와 그 이유
- 원래 실패하던 기존 테스트(기준선)
- 다음 단계: stub을 구현해 새 테스트를 통과시킨다. 커밋 여부를 묻는다.
