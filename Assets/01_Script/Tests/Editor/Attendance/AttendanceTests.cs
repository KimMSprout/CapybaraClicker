using System;
using System.Globalization;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// Attendance 엔티티의 출석 규칙(날짜 차이로 일차 계산, 7일 주기, 빠뜨리면 1일차, 과거 날짜 막기, 칸 상태)과 출석 보상 기획 값을 확인한다.
public class AttendanceTests
{
    private static readonly DateTime LastClaimDate = new DateTime(2026, 12, 8);

    [Test]
    public void 처음_출석하면_받을_수_있고_오늘_칸은_1이며_체크된_칸은_없다()
    {
        // Given: 처음 출석하는 상태(0칸, 날짜 없음)
        Attendance attendance = new Attendance(null, 0);
        DateTime today = LastClaimDate;

        // When: 오늘 날짜로 체크로 보일 칸 수를 센다
        int doneCount = 0;
        for (int day = 1; day <= Attendance.DaysPerCycle; day++)
        {
            if (attendance.GetSlotState(day, today) == AttendanceSlotState.Done)
            {
                doneCount++;
            }
        }

        // Then: 받을 수 있고, 오늘 받을 칸은 1이며, 체크로 보일 칸은 0이다
        Assert.That(attendance.CanClaim(today), Is.True);
        Assert.That(attendance.GetCurrentDay(today), Is.EqualTo(1));
        Assert.That(doneCount, Is.EqualTo(0));
    }

    [Test]
    public void 같은_날에는_다시_받을_수_없고_일차가_그대로다()
    {
        // 오늘 3일차를 받은 출석
        Attendance attendance = new Attendance(LastClaimDate, 3);

        Assert.That(attendance.CanClaim(LastClaimDate), Is.False);
        Assert.That(attendance.GetCurrentDay(LastClaimDate), Is.EqualTo(3));
    }

    [Test]
    public void 같은_날이면_시각이_달라도_다시_받을_수_없다()
    {
        // 자정 직전에 확인해도 같은 날이다
        Attendance attendance = new Attendance(LastClaimDate.AddHours(0.5), 3);

        Assert.That(attendance.CanClaim(LastClaimDate.AddHours(23.99)), Is.False);
    }

    [Test]
    public void 다음_날이면_다음_일차를_받을_수_있다()
    {
        // 어제 3일차를 받은 출석
        Attendance attendance = new Attendance(LastClaimDate, 3);
        DateTime today = LastClaimDate.AddDays(1);

        Assert.That(attendance.CanClaim(today), Is.True);
        Assert.That(attendance.GetCurrentDay(today), Is.EqualTo(4));
    }

    [Test]
    public void 자정을_넘기면_바로_다음_날이다()
    {
        // 23시 59분에 받고 다음 날 0시에 확인한다
        Attendance attendance = new Attendance(LastClaimDate.AddMinutes(23 * 60 + 59), 3);
        DateTime today = LastClaimDate.AddDays(1);

        Assert.That(attendance.CanClaim(today), Is.True);
        Assert.That(attendance.GetCurrentDay(today), Is.EqualTo(4));
    }

    [Test]
    public void 일곱째_날을_받은_다음_날은_1일차다()
    {
        // 어제 7일차를 받은 출석
        Attendance attendance = new Attendance(LastClaimDate, 7);

        Assert.That(attendance.GetCurrentDay(LastClaimDate.AddDays(1)), Is.EqualTo(1));
    }

    [Test]
    public void 하루를_빠뜨리면_1일차로_돌아간다()
    {
        // 그저께 3일차를 받은 출석
        Attendance attendance = new Attendance(LastClaimDate, 3);
        DateTime today = LastClaimDate.AddDays(2);

        Assert.That(attendance.CanClaim(today), Is.True);
        Assert.That(attendance.GetCurrentDay(today), Is.EqualTo(1));
    }

    [Test]
    public void 날짜가_과거로_돌아가면_받을_수_없고_일차가_그대로다()
    {
        // 마지막으로 받은 날보다 하루 앞선 날짜
        Attendance attendance = new Attendance(LastClaimDate, 3);
        DateTime today = LastClaimDate.AddDays(-1);

        Assert.That(attendance.CanClaim(today), Is.False);
        Assert.That(attendance.GetCurrentDay(today), Is.EqualTo(3));
    }

    [Test]
    public void 받으면_오늘_날짜와_받은_칸_수가_기록되고_그_일차를_돌려준다()
    {
        // 어제 3일차를 받은 출석에서 오늘 받는다
        Attendance attendance = new Attendance(LastClaimDate, 3);
        DateTime today = LastClaimDate.AddDays(1).AddHours(15);

        int day = attendance.Claim(today);

        Assert.That(day, Is.EqualTo(4));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(today.Date));
        Assert.That(attendance.ClaimedCount, Is.EqualTo(4));
        Assert.That(attendance.CanClaim(today), Is.False);
    }

    [Test]
    public void 받을_수_없는_날에_받으면_예외가_난다()
    {
        // 오늘 이미 받은 출석
        Attendance attendance = new Attendance(LastClaimDate, 3);

        Assert.Throws<InvalidOperationException>(() => attendance.Claim(LastClaimDate));
    }

    [Test]
    public void 받을_수_있는_날에는_오늘_앞은_받음_오늘은_받을_수_있음_뒤는_대기다()
    {
        // 어제 3일차를 받아 오늘은 4일차다
        Attendance attendance = new Attendance(LastClaimDate, 3);
        DateTime today = LastClaimDate.AddDays(1);

        Assert.That(attendance.GetSlotState(3, today), Is.EqualTo(AttendanceSlotState.Done));
        Assert.That(attendance.GetSlotState(4, today), Is.EqualTo(AttendanceSlotState.Ready));
        Assert.That(attendance.GetSlotState(5, today), Is.EqualTo(AttendanceSlotState.Wait));
    }

    [Test]
    public void 오늘_받은_뒤에는_받은_일차까지_받음이고_나머지는_대기다()
    {
        // 오늘 4일차를 받은 출석
        Attendance attendance = new Attendance(LastClaimDate, 4);

        Assert.That(attendance.GetSlotState(4, LastClaimDate), Is.EqualTo(AttendanceSlotState.Done));
        Assert.That(attendance.GetSlotState(5, LastClaimDate), Is.EqualTo(AttendanceSlotState.Wait));
    }

    [Test]
    public void 일곱째_날을_받은_날에는_7칸이_모두_받음이다()
    {
        // 오늘 7일차를 받은 출석
        Attendance attendance = new Attendance(LastClaimDate, 7);

        for (int day = 1; day <= Attendance.DaysPerCycle; day++)
        {
            Assert.That(attendance.GetSlotState(day, LastClaimDate), Is.EqualTo(AttendanceSlotState.Done));
        }
    }

    [Test]
    public void 새_주기와_빠뜨린_뒤에는_1일차만_받을_수_있고_나머지는_대기다()
    {
        // 어제 7일차를 받은 출석과 그저께 3일차를 받은 출석
        Attendance newCycle = new Attendance(LastClaimDate, 7);
        Attendance missed = new Attendance(LastClaimDate, 3);
        DateTime newCycleToday = LastClaimDate.AddDays(1);
        DateTime missedToday = LastClaimDate.AddDays(2);

        Assert.That(newCycle.GetSlotState(1, newCycleToday), Is.EqualTo(AttendanceSlotState.Ready));
        Assert.That(missed.GetSlotState(1, missedToday), Is.EqualTo(AttendanceSlotState.Ready));
        for (int day = 2; day <= Attendance.DaysPerCycle; day++)
        {
            Assert.That(newCycle.GetSlotState(day, newCycleToday), Is.EqualTo(AttendanceSlotState.Wait));
            Assert.That(missed.GetSlotState(day, missedToday), Is.EqualTo(AttendanceSlotState.Wait));
        }
    }

    [TestCase(0)]
    [TestCase(8)]
    public void 칸_번호가_1에서_7_밖이면_예외가_난다(int day)
    {
        // 기록이 없는 출석
        Attendance attendance = new Attendance(null, 0);

        Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetSlotState(day, LastClaimDate));
    }

    [TestCase(0)]
    [TestCase(8)]
    public void 받은_날짜가_있는데_받은_칸_수가_1에서_7_밖이면_만들_수_없다(int claimedCount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(LastClaimDate, claimedCount));
    }

    [Test]
    public void 받은_날짜가_없는데_받은_칸_수가_있으면_만들_수_없다()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(null, 3));
    }

    // 이슈 2(첫 출석 보상 받기) 시나리오. docs/features/attendance/issue-2.md
    private static readonly DateTime Today = new DateTime(2026, 12, 8);

    // [정상]

    [Test]
    public void 받은_날짜_없이_0칸으로_만들면_LastClaimDate는_null이다()
    {
        // 준비와 실행: 받은 날짜 없이 0칸으로 만든다
        Attendance attendance = new Attendance(null, 0);

        // 확인: 마지막 수령 날짜가 없다
        Assert.That(attendance.LastClaimDate, Is.Null);
    }

    [Test]
    public void 받은_날짜_없이_0칸으로_만들면_ClaimedCount는_0이다()
    {
        // 준비와 실행: 받은 날짜 없이 0칸으로 만든다
        Attendance attendance = new Attendance(null, 0);

        // 확인: 받은 칸 수가 0이다
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 날짜_없이_0칸인_처음_상태에서_오늘_날짜로_물으면_true다()
    {
        // 준비: 처음 출석하는 상태
        Attendance attendance = new Attendance(null, 0);

        // 실행
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 있다
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 처음_출석하는_상태에서_오늘_날짜로_물으면_1이다()
    {
        // 준비: 처음 출석하는 상태
        Attendance attendance = new Attendance(null, 0);

        // 실행
        int day = attendance.GetCurrentDay(Today);

        // 확인: 오늘 받을 칸은 1이다
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void 처음_출석하는_상태에서_오늘_날짜로_1에서_7칸을_물으면_Done인_칸은_0개다()
    {
        // 준비: 처음 출석하는 상태
        Attendance attendance = new Attendance(null, 0);

        // 실행: 1~7칸 중 받음인 칸을 센다
        int doneCount = 0;
        for (int day = 1; day <= Attendance.DaysPerCycle; day++)
        {
            if (attendance.GetSlotState(day, Today) == AttendanceSlotState.Done)
            {
                doneCount++;
            }
        }

        // 확인: 체크로 보일 칸이 없다
        Assert.That(doneCount, Is.EqualTo(0));
    }

    [Test]
    public void 처음_출석하는_상태에서_오늘_날짜로_1칸을_물으면_Ready다()
    {
        // 준비: 처음 출석하는 상태
        Attendance attendance = new Attendance(null, 0);

        // 실행
        AttendanceSlotState state = attendance.GetSlotState(1, Today);

        // 확인: 1칸은 받을 수 있음이다
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 처음_출석하는_상태에서_오늘_날짜로_2에서_7칸을_물으면_모두_Wait다()
    {
        // 준비: 처음 출석하는 상태
        Attendance attendance = new Attendance(null, 0);

        // 실행과 확인: 2~7칸은 모두 대기다
        for (int day = 2; day <= Attendance.DaysPerCycle; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(AttendanceSlotState.Wait), $"{day}칸");
        }
    }

    [Test]
    public void 처음_출석하는_상태에서_오늘_받으면_1을_돌려준다()
    {
        // 준비: 처음 출석하는 상태
        Attendance attendance = new Attendance(null, 0);

        // 실행
        int day = attendance.Claim(Today);

        // 확인: 1일차를 받았다
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void 처음_출석하는_상태에서_오늘_받으면_ClaimedCount는_1이다()
    {
        // 준비: 처음 출석하는 상태
        Attendance attendance = new Attendance(null, 0);

        // 실행
        attendance.Claim(Today);

        // 확인: 받은 칸 수가 1이다
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 처음_출석하는_상태에서_오늘_받은_뒤_같은_날_CanClaim은_false다()
    {
        // 준비: 처음 출석하는 상태
        Attendance attendance = new Attendance(null, 0);

        // 실행: 오늘 받는다
        attendance.Claim(Today);

        // 확인: 같은 날에는 받을 수 없다
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void 오늘_9시에_1칸을_받은_상태에서_오늘_18시로_물으면_false다()
    {
        // 준비: 오늘 9시에 1칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddHours(9), 1);

        // 실행
        bool canClaim = attendance.CanClaim(Today.AddHours(18));

        // 확인: 받을 수 없다
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 오늘_9시에_1칸을_받은_상태에서_오늘_18시로_물으면_1이다()
    {
        // 준비: 오늘 9시에 1칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddHours(9), 1);

        // 실행
        int day = attendance.GetCurrentDay(Today.AddHours(18));

        // 확인: 오늘 칸은 1이다
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void 오늘_9시에_1칸을_받은_상태에서_오늘_18시로_1칸을_물으면_Done이다()
    {
        // 준비: 오늘 9시에 1칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddHours(9), 1);

        // 실행
        AttendanceSlotState state = attendance.GetSlotState(1, Today.AddHours(18));

        // 확인: 1칸은 받음이다
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Done));
    }

    [Test]
    public void 오늘_9시에_1칸을_받은_상태에서_오늘_18시로_2에서_7칸을_물으면_모두_Wait다()
    {
        // 준비: 오늘 9시에 1칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddHours(9), 1);

        // 실행과 확인: 2~7칸은 모두 대기다
        for (int day = 2; day <= Attendance.DaysPerCycle; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today.AddHours(18)), Is.EqualTo(AttendanceSlotState.Wait), $"{day}칸");
        }
    }

    // [경계]

    [Test]
    public void 오늘_15시의_날짜와_1칸으로_만들면_LastClaimDate는_시각_없는_오늘이다()
    {
        // 준비와 실행: 오늘 15시의 날짜와 1칸으로 만든다
        Attendance attendance = new Attendance(Today.AddHours(15), 1);

        // 확인: 시각이 버려진 오늘이다
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 받은_날짜가_있고_1칸으로_만들면_ClaimedCount는_1이다()
    {
        // 준비와 실행: 받은 날짜가 있고 1칸으로 만든다
        Attendance attendance = new Attendance(Today, 1);

        // 확인: 받은 칸 수가 1이다
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 받은_날짜가_있고_7칸으로_만들면_ClaimedCount는_7이다()
    {
        // 준비와 실행: 받은 날짜가 있고 7칸으로 만든다
        Attendance attendance = new Attendance(Today, 7);

        // 확인: 받은 칸 수가 7이다
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void 처음_출석하는_상태에서_오늘_15시로_받으면_LastClaimDate는_시각_없는_오늘이다()
    {
        // 준비: 처음 출석하는 상태
        Attendance attendance = new Attendance(null, 0);

        // 실행: 오늘 15시로 받는다
        attendance.Claim(Today.AddHours(15));

        // 확인: 시각이 버려진 오늘이 기록된다
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_0시에_1칸을_받은_상태에서_오늘_23시_59분_59초로_물으면_false다()
    {
        // 준비: 오늘 0시에 1칸을 받은 출석
        Attendance attendance = new Attendance(Today, 1);

        // 실행: 자정 직전으로 묻는다
        bool canClaim = attendance.CanClaim(Today.AddDays(1).AddSeconds(-1));

        // 확인: 아직 같은 날이라 받을 수 없다
        Assert.That(canClaim, Is.False);
    }

    // [예외]

    [Test]
    public void 받은_날짜가_없는데_1칸이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행과 확인: ArgumentOutOfRangeException을 던진다
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(null, 1));
    }

    [Test]
    public void 받은_날짜가_있는데_0칸이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행과 확인: ArgumentOutOfRangeException을 던진다
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(Today, 0));
    }

    [Test]
    public void 받은_날짜가_있는데_8칸이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행과 확인: ArgumentOutOfRangeException을 던진다
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(Today, 8));
    }

    [Test]
    public void 처음_출석하는_상태에서_0칸을_물으면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 처음 출석하는 상태
        Attendance attendance = new Attendance(null, 0);

        // 실행과 확인: ArgumentOutOfRangeException을 던진다
        Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetSlotState(0, Today));
    }

    [Test]
    public void 처음_출석하는_상태에서_8칸을_물으면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 처음 출석하는 상태
        Attendance attendance = new Attendance(null, 0);

        // 실행과 확인: ArgumentOutOfRangeException을 던진다
        Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetSlotState(8, Today));
    }

    [Test]
    public void 오늘_9시에_1칸을_받은_상태에서_오늘_18시로_다시_받으면_InvalidOperationException을_던진다()
    {
        // 준비: 오늘 9시에 1칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddHours(9), 1);

        // 실행과 확인: InvalidOperationException을 던진다
        Assert.Throws<InvalidOperationException>(() => attendance.Claim(Today.AddHours(18)));
    }

    // 이슈 1: 보상 한 칸을 재화로 바꾸는 규칙과 실제 보상 표 에셋의 모양
    private const string RewardTablePath = "Assets/07_Data/AttendanceRewardTable.asset";

    // Inspector처럼 직렬화 값으로 보상 한 칸을 만든다. 생성자가 없는 기획 값이라 JsonUtility를 쓴다.
    private static AttendanceReward CreateReward(CurrencyType currencyType, double amount)
    {
        string json = $"{{\"_currencyType\":{(int)currencyType},\"_amount\":{amount.ToString(CultureInfo.InvariantCulture)}}}";
        return JsonUtility.FromJson<AttendanceReward>(json);
    }

    [Test]
    public void 골드_100인_보상이면_골드_100_재화를_돌려준다()
    {
        // 준비: 골드 100인 보상
        AttendanceReward reward = CreateReward(CurrencyType.Gold, 100);

        // 실행
        Currency currency = reward.ToCurrency();

        // 확인: 골드 100 재화다
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
    }

    [Test]
    public void 젬_5인_보상이면_젬_5_재화를_돌려준다()
    {
        // 준비: 젬 5인 보상
        AttendanceReward reward = CreateReward(CurrencyType.Gem, 5);

        // 실행
        Currency currency = reward.ToCurrency();

        // 확인: 젬 5 재화다
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
    }

    [Test]
    public void 기본_보상_표_에셋을_읽으면_칸_수가_DaysPerCycle과_같다()
    {
        // 준비: 기본 보상 표 에셋
        AttendanceRewardTableSO table = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>(RewardTablePath);

        // 실행
        int count = table.Rewards.Count;

        // 확인: 칸 수가 DaysPerCycle과 같다
        Assert.That(count, Is.EqualTo(Attendance.DaysPerCycle));
    }

    [Test]
    public void 기본_보상_표_에셋을_읽으면_모든_칸의_양이_0보다_크다()
    {
        // 준비: 기본 보상 표 에셋
        AttendanceRewardTableSO table = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>(RewardTablePath);

        // 실행과 확인: 칸마다 양이 0보다 크다
        for (int i = 0; i < table.Rewards.Count; i++)
        {
            Assert.That(table.Rewards[i].Amount, Is.GreaterThan(0), $"{i + 1}일차 보상의 양");
        }
    }

    [Test]
    public void 기본_보상_표_에셋의_모든_칸을_재화로_바꾸면_예외가_나지_않는다()
    {
        // 준비: 기본 보상 표 에셋
        AttendanceRewardTableSO table = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>(RewardTablePath);

        // 실행과 확인: 칸마다 재화로 바꿔도 예외가 나지 않는다
        for (int i = 0; i < table.Rewards.Count; i++)
        {
            AttendanceReward reward = table.Rewards[i];
            Assert.DoesNotThrow(() => reward.ToCurrency(), $"{i + 1}일차 보상");
        }
    }

    [Test]
    public void 양이_0인_보상이면_0_재화를_돌려준다()
    {
        // 준비: 골드 0인 보상
        AttendanceReward reward = CreateReward(CurrencyType.Gold, 0);

        // 실행
        Currency currency = reward.ToCurrency();

        // 확인: 골드 0 재화다. 0 이하를 막는 것은 매니저다
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gold, 0)));
    }

    [Test]
    public void 재화_종류가_Count인_보상이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 재화 종류가 Count인 보상
        AttendanceReward reward = CreateReward(CurrencyType.Count, 100);

        // 실행과 확인: ArgumentOutOfRangeException을 던진다
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    [Test]
    public void 양이_NaN인_보상이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 양이 NaN인 보상
        AttendanceReward reward = CreateReward(CurrencyType.Gold, double.NaN);

        // 실행과 확인: ArgumentOutOfRangeException을 던진다
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    [Test]
    public void 양이_음수인_보상이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 양이 음수인 보상
        AttendanceReward reward = CreateReward(CurrencyType.Gold, -1);

        // 실행과 확인: ArgumentOutOfRangeException을 던진다
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    // 이슈 4: 다음 날 이어서 받기
    [Test]
    public void 어제_3칸을_받은_상태에서_오늘_날짜로_물으면_true다()
    {
        // 준비: 어제 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-1), 3);

        // 실행
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 있다
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 어제_3칸을_받은_상태에서_오늘_날짜로_물으면_4다()
    {
        // 준비: 어제 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-1), 3);

        // 실행
        int day = attendance.GetCurrentDay(Today);

        // 확인: 4일차다
        Assert.That(day, Is.EqualTo(4));
    }

    [Test]
    public void 어제_3칸을_받은_상태에서_오늘_날짜로_1에서_3칸을_물으면_모두_Done이다()
    {
        // 준비: 어제 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-1), 3);

        // 실행과 확인: 1에서 3칸이 모두 받음이다
        for (int day = 1; day <= 3; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(AttendanceSlotState.Done), $"{day}칸");
        }
    }

    [Test]
    public void 어제_3칸을_받은_상태에서_오늘_날짜로_4칸을_물으면_Ready다()
    {
        // 준비: 어제 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-1), 3);

        // 실행
        AttendanceSlotState state = attendance.GetSlotState(4, Today);

        // 확인: 받을 수 있음이다
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 어제_3칸을_받은_상태에서_오늘_날짜로_5에서_7칸을_물으면_모두_Wait다()
    {
        // 준비: 어제 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-1), 3);

        // 실행과 확인: 5에서 7칸이 모두 대기다
        for (int day = 5; day <= Attendance.DaysPerCycle; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(AttendanceSlotState.Wait), $"{day}칸");
        }
    }

    [Test]
    public void 어제_3칸을_받은_상태에서_오늘_받으면_4를_돌려준다()
    {
        // 준비: 어제 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-1), 3);

        // 실행
        int day = attendance.Claim(Today);

        // 확인: 4일차를 받았다
        Assert.That(day, Is.EqualTo(4));
    }

    [Test]
    public void 어제_3칸을_받은_상태에서_오늘_받으면_ClaimedCount는_4다()
    {
        // 준비: 어제 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-1), 3);

        // 실행
        attendance.Claim(Today);

        // 확인: 받은 칸 수가 4다
        Assert.That(attendance.ClaimedCount, Is.EqualTo(4));
    }

    [Test]
    public void 어제_3칸을_받은_상태에서_오늘_받으면_LastClaimDate는_오늘이다()
    {
        // 준비: 어제 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-1), 3);

        // 실행
        attendance.Claim(Today);

        // 확인: 마지막 수령 날짜가 오늘이다
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_4칸을_받은_상태에서_같은_날_1에서_4칸을_물으면_모두_Done이다()
    {
        // 준비: 오늘 4칸을 받은 출석
        Attendance attendance = new Attendance(Today, 4);

        // 실행과 확인: 1에서 4칸이 모두 받음이다
        for (int day = 1; day <= 4; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(AttendanceSlotState.Done), $"{day}칸");
        }
    }

    [Test]
    public void 오늘_4칸을_받은_상태에서_같은_날_5에서_7칸을_물으면_모두_Wait다()
    {
        // 준비: 오늘 4칸을 받은 출석
        Attendance attendance = new Attendance(Today, 4);

        // 실행과 확인: 5에서 7칸이 모두 대기다
        for (int day = 5; day <= Attendance.DaysPerCycle; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(AttendanceSlotState.Wait), $"{day}칸");
        }
    }

    [Test]
    public void 그저께_3칸을_받은_상태에서_오늘_날짜로_물으면_true다()
    {
        // 준비: 그저께 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-2), 3);

        // 실행
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 있다
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 그저께_3칸을_받은_상태에서_오늘_날짜로_물으면_1이다()
    {
        // 준비: 그저께 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-2), 3);

        // 실행
        int day = attendance.GetCurrentDay(Today);

        // 확인: 1일차로 돌아간다
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void 그저께_3칸을_받은_상태에서_오늘_날짜로_1칸을_물으면_Ready다()
    {
        // 준비: 그저께 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-2), 3);

        // 실행
        AttendanceSlotState state = attendance.GetSlotState(1, Today);

        // 확인: 받을 수 있음이다
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 그저께_3칸을_받은_상태에서_오늘_날짜로_2에서_7칸을_물으면_모두_Wait다()
    {
        // 준비: 그저께 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-2), 3);

        // 실행과 확인: 2에서 7칸이 모두 대기다
        for (int day = 2; day <= Attendance.DaysPerCycle; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(AttendanceSlotState.Wait), $"{day}칸");
        }
    }

    [Test]
    public void 어제_23시_59분에_3칸을_받은_상태에서_오늘_0시_1분으로_물으면_true다()
    {
        // 준비: 어제 23시 59분에 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddMinutes(-1), 3);

        // 실행
        bool canClaim = attendance.CanClaim(Today.AddMinutes(1));

        // 확인: 받을 수 있다
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 어제_23시_59분에_3칸을_받은_상태에서_오늘_0시_1분으로_물으면_4다()
    {
        // 준비: 어제 23시 59분에 3칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddMinutes(-1), 3);

        // 실행
        int day = attendance.GetCurrentDay(Today.AddMinutes(1));

        // 확인: 4일차다
        Assert.That(day, Is.EqualTo(4));
    }

    [Test]
    public void 오늘_7칸을_받은_상태에서_같은_날_1에서_7칸을_물으면_모두_Done이다()
    {
        // 준비: 오늘 7칸을 받은 출석
        Attendance attendance = new Attendance(Today, 7);

        // 실행과 확인: 1에서 7칸이 모두 받음이다
        for (int day = 1; day <= Attendance.DaysPerCycle; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(AttendanceSlotState.Done), $"{day}칸");
        }
    }

    [Test]
    public void 어제_7칸을_받은_상태에서_오늘_날짜로_물으면_1이다()
    {
        // 준비: 어제 7칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-1), 7);

        // 실행
        int day = attendance.GetCurrentDay(Today);

        // 확인: 새 주기의 1일차다
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void 어제_7칸을_받은_상태에서_오늘_날짜로_1칸을_물으면_Ready다()
    {
        // 준비: 어제 7칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-1), 7);

        // 실행
        AttendanceSlotState state = attendance.GetSlotState(1, Today);

        // 확인: 받을 수 있음이다
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 어제_7칸을_받은_상태에서_오늘_날짜로_2에서_7칸을_물으면_모두_Wait다()
    {
        // 준비: 어제 7칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-1), 7);

        // 실행과 확인: 2에서 7칸이 모두 대기다
        for (int day = 2; day <= Attendance.DaysPerCycle; day++)
        {
            Assert.That(attendance.GetSlotState(day, Today), Is.EqualTo(AttendanceSlotState.Wait), $"{day}칸");
        }
    }

    [Test]
    public void 어제_7칸을_받은_상태에서_오늘_받으면_1을_돌려준다()
    {
        // 준비: 어제 7칸을 받은 출석
        Attendance attendance = new Attendance(Today.AddDays(-1), 7);

        // 실행
        int day = attendance.Claim(Today);

        // 확인: 1일차를 받았다
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void 오늘_3칸을_받은_상태에서_어제_날짜로_물으면_false다()
    {
        // 준비: 오늘 3칸을 받은 출석
        Attendance attendance = new Attendance(Today, 3);

        // 실행
        bool canClaim = attendance.CanClaim(Today.AddDays(-1));

        // 확인: 받을 수 없다
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 오늘_3칸을_받은_상태에서_어제_날짜로_물으면_3이다()
    {
        // 준비: 오늘 3칸을 받은 출석
        Attendance attendance = new Attendance(Today, 3);

        // 실행
        int day = attendance.GetCurrentDay(Today.AddDays(-1));

        // 확인: 받은 칸 수 그대로 3일차다
        Assert.That(day, Is.EqualTo(3));
    }

    [Test]
    public void 오늘_3칸을_받은_상태에서_어제_날짜로_받으면_InvalidOperationException을_던진다()
    {
        // 준비: 오늘 3칸을 받은 출석
        Attendance attendance = new Attendance(Today, 3);

        // 실행과 확인: InvalidOperationException을 던진다
        Assert.Throws<InvalidOperationException>(() => attendance.Claim(Today.AddDays(-1)));
    }
}
