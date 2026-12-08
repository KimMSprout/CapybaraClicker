using System;
using NUnit.Framework;

// FeverGauge의 피버 규칙(클릭 모으기, 피버 들어가기, 시간 줄이기, 끝나면 비우기)을 확인한다.
public class FeverGaugeTests
{
    private const int RequiredClicks = 100;
    private const float Duration = 5f;

    // 클릭을 count번 센 게이지를 만든다
    private static FeverGauge CreateGauge(int count)
    {
        FeverGauge gauge = new FeverGauge(RequiredClicks, Duration);
        for (int i = 0; i < count; i++)
        {
            gauge.AddClick();
        }

        return gauge;
    }

    [Test]
    public void 처음_만든_게이지는_클릭_수가_0이고_비어_있다()
    {
        // 준비와 실행: 처음 만든 게이지
        FeverGauge gauge = CreateGauge(0);

        // 확인: 클릭 수 0, 피버 아님, 채움 0
        Assert.That(gauge.ClickCount, Is.EqualTo(0));
        Assert.That(gauge.IsFever, Is.False);
        Assert.That(gauge.FillAmount, Is.EqualTo(0f));
    }

    [Test]
    public void 클릭_1번이면_클릭_수가_1이고_100분의_1만큼_찬다()
    {
        // 준비와 실행: 1번 클릭한 게이지
        FeverGauge gauge = CreateGauge(1);

        // 확인: 클릭 수 1, 채움 0.01
        Assert.That(gauge.ClickCount, Is.EqualTo(1));
        Assert.That(gauge.FillAmount, Is.EqualTo(0.01f).Within(0.0001f));
    }

    [Test]
    public void 클릭_99번이면_아직_피버가_아니다()
    {
        // 준비와 실행: 99번 클릭한 게이지
        FeverGauge gauge = CreateGauge(99);

        // 확인: 피버가 아니다
        Assert.That(gauge.IsFever, Is.False);
    }

    [Test]
    public void 클릭_100번이면_피버에_들어가고_게이지가_가득_찬다()
    {
        // 준비와 실행: 100번 클릭한 게이지
        FeverGauge gauge = CreateGauge(100);

        // 확인: 피버이고, 남은 시간이 피버 시간 전체이며, 채움이 1이다
        Assert.That(gauge.IsFever, Is.True);
        Assert.That(gauge.RemainingTime, Is.EqualTo(Duration));
        Assert.That(gauge.FillAmount, Is.EqualTo(1f));
    }

    [Test]
    public void 피버_중의_클릭은_세지_않고_false를_돌려준다()
    {
        // 준비: 피버에 들어간 게이지
        FeverGauge gauge = CreateGauge(100);

        // 실행
        bool counted = gauge.AddClick();

        // 확인: 세지 않았고 클릭 수는 100에 머문다
        Assert.That(counted, Is.False);
        Assert.That(gauge.ClickCount, Is.EqualTo(100));
    }

    [Test]
    public void 피버_중_2점5초가_지나면_게이지가_절반으로_준다()
    {
        // 준비: 피버에 들어간 게이지
        FeverGauge gauge = CreateGauge(100);

        // 실행
        gauge.Tick(2.5f);

        // 확인: 피버가 이어지고 채움이 0.5다
        Assert.That(gauge.IsFever, Is.True);
        Assert.That(gauge.FillAmount, Is.EqualTo(0.5f).Within(0.0001f));
    }

    [Test]
    public void 피버_시간이_다_지나면_피버가_끝나고_클릭_수가_0으로_돌아간다()
    {
        // 준비: 피버에 들어간 게이지
        FeverGauge gauge = CreateGauge(100);

        // 실행: 5초를 두 번에 나눠 흘린다
        gauge.Tick(3f);
        gauge.Tick(2f);

        // 확인: 피버가 끝나고 처음 상태로 돌아간다
        Assert.That(gauge.IsFever, Is.False);
        Assert.That(gauge.ClickCount, Is.EqualTo(0));
        Assert.That(gauge.FillAmount, Is.EqualTo(0f));
    }

    [Test]
    public void 피버가_끝난_뒤에는_다시_클릭을_센다()
    {
        // 준비: 피버가 끝난 게이지
        FeverGauge gauge = CreateGauge(100);
        gauge.Tick(Duration);

        // 실행
        bool counted = gauge.AddClick();

        // 확인: 클릭을 다시 센다
        Assert.That(counted, Is.True);
        Assert.That(gauge.ClickCount, Is.EqualTo(1));
    }

    [Test]
    public void 피버가_아닐_때_시간이_흘러도_클릭_수는_그대로다()
    {
        // 준비: 30번 클릭한 게이지
        FeverGauge gauge = CreateGauge(30);

        // 실행
        gauge.Tick(10f);

        // 확인: 클릭 수가 그대로다
        Assert.That(gauge.ClickCount, Is.EqualTo(30));
    }

    [Test]
    public void 흐른_시간이_음수면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 피버에 들어간 게이지
        FeverGauge gauge = CreateGauge(100);

        // 실행과 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => gauge.Tick(-1f));
    }

    [Test]
    public void 필요한_클릭_수가_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행과 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new FeverGauge(0, Duration));
    }

    [Test]
    public void 피버_시간이_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행과 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new FeverGauge(RequiredClicks, 0f));
    }
}
