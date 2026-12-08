using System;
using NUnit.Framework;

// Attendance 엔티티의 출석 규칙(날짜 차이로 일차 계산, 7일 주기, 빠뜨리면 1일차, 과거 날짜 막기, 칸 상태)을 확인한다.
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
}
