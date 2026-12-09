using System;
using NUnit.Framework;
using UnityEditor;

// Roulette 엔티티의 룰렛 규칙(난수로 칸 고르기, 날짜에 따른 남은 횟수, 하루 3번, 미래 날짜 막기)과 룰렛 보상 기획 값을 확인한다.
public class RouletteTests
{
    private const string RewardTablePath = "Assets/07_Data/RouletteRewardTable.asset";

    private static readonly DateTime Today = new DateTime(2026, 12, 9);

    // ---------- 태스크 1: 칸 고르기 ----------

    [Test]
    public void 난수_0이면_0번_칸이다()
    {
        // 실행
        int slot = Roulette.PickSlot(0d);

        // 확인
        Assert.That(slot, Is.EqualTo(0));
    }

    [Test]
    public void 난수_0점9999이면_5번_칸이다()
    {
        // 실행
        int slot = Roulette.PickSlot(0.9999d);

        // 확인
        Assert.That(slot, Is.EqualTo(5));
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    [TestCase(4)]
    [TestCase(5)]
    public void k의_6분의_1_바로_아래는_k빼기1번_칸이고_k의_6분의_1은_k번_칸이다(int k)
    {
        // 준비: 칸 경계 k/6과 그 바로 아래 값
        double boundary = k / 6d;
        double justBelow = boundary - 1e-9;

        // 실행
        int belowSlot = Roulette.PickSlot(justBelow);
        int boundarySlot = Roulette.PickSlot(boundary);

        // 확인: 칸마다 1/6씩 같은 폭을 맡는다
        Assert.That(belowSlot, Is.EqualTo(k - 1));
        Assert.That(boundarySlot, Is.EqualTo(k));
    }

    [TestCase(-0.0001d)]
    [TestCase(1d)]
    [TestCase(1.5d)]
    [TestCase(double.NaN)]
    public void 난수가_0_이상_1_미만이_아니면_예외가_난다(double randomValue)
    {
        // 실행과 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => Roulette.PickSlot(randomValue));
    }

    // ---------- 태스크 1: 보상 기획 값 ----------

    [Test]
    public void 기본_보상_표는_6칸이다()
    {
        // 준비
        RouletteRewardTableSO table = AssetDatabase.LoadAssetAtPath<RouletteRewardTableSO>(RewardTablePath);

        // 실행과 확인
        Assert.That(table, Is.Not.Null);
        Assert.That(table.Rewards.Count, Is.EqualTo(Roulette.SlotCount));
    }

    [Test]
    public void 기본_보상_표는_순서대로_젬_1_5_5_20_30_1이다()
    {
        // 준비
        RouletteRewardTableSO table = AssetDatabase.LoadAssetAtPath<RouletteRewardTableSO>(RewardTablePath);
        double[] expected = { 1, 5, 5, 20, 30, 1 };

        // 실행과 확인: 칸마다 젬이고 양이 기획과 같다
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.That(table.Rewards[i].CurrencyType, Is.EqualTo(CurrencyType.Gem), $"{i}번 칸");
            Assert.That(table.Rewards[i].Amount, Is.EqualTo(expected[i]), $"{i}번 칸");
        }
    }

    [Test]
    public void 기본_보상_표의_모든_칸은_예외_없이_재화로_바뀐다()
    {
        // 준비
        RouletteRewardTableSO table = AssetDatabase.LoadAssetAtPath<RouletteRewardTableSO>(RewardTablePath);

        // 실행과 확인
        for (int i = 0; i < table.Rewards.Count; i++)
        {
            int index = i;
            Assert.DoesNotThrow(() => table.Rewards[index].ToCurrency(), $"{index}번 칸");
        }
    }

    // ---------- 태스크 2: 날짜에 따른 남은 횟수 ----------

    [Test]
    public void 돌린_적이_없으면_3번_남았다()
    {
        // 준비
        Roulette roulette = new Roulette(null, 0);

        // 실행과 확인
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(3));
        Assert.That(roulette.CanSpin(Today), Is.True);
    }

    [TestCase(1, 2)]
    [TestCase(2, 1)]
    [TestCase(3, 0)]
    public void 오늘_쓴_만큼_남은_횟수가_준다(int usedCount, int expectedRemaining)
    {
        // 준비
        Roulette roulette = new Roulette(Today, usedCount);

        // 실행과 확인
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(expectedRemaining));
        Assert.That(roulette.CanSpin(Today), Is.EqualTo(expectedRemaining > 0));
    }

    [TestCase(1)]
    [TestCase(5)]
    public void 며칠_전에_3번_썼어도_오늘은_3번_남았다(int daysAgo)
    {
        // 준비
        Roulette roulette = new Roulette(Today.AddDays(-daysAgo), 3);

        // 실행과 확인
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(3));
    }

    [Test]
    public void 마지막으로_돌린_날짜가_미래면_0번이고_돌릴_수_없다()
    {
        // 준비: 시계를 되돌려 마지막 날짜가 내일로 보인다
        Roulette roulette = new Roulette(Today.AddDays(1), 1);

        // 실행과 확인
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(0));
        Assert.That(roulette.CanSpin(Today), Is.False);
    }

    [Test]
    public void 같은_날_시각이_달라도_같은_날로_센다()
    {
        // 준비: 오늘 아침에 1번 썼다
        Roulette roulette = new Roulette(Today.AddHours(8), 1);

        // 실행과 확인: 오늘 밤에도 2번 남았다
        Assert.That(roulette.GetRemaining(Today.AddHours(23)), Is.EqualTo(2));
    }

    // ---------- 태스크 2: Spin ----------

    [Test]
    public void 처음_돌리면_쓴_횟수가_1이고_마지막_날짜가_오늘이다()
    {
        // 준비
        Roulette roulette = new Roulette(null, 0);

        // 실행
        roulette.Spin(Today);

        // 확인
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(2));
    }

    [Test]
    public void 같은_날_세_번_돌리면_남은_횟수가_0이다()
    {
        // 준비
        Roulette roulette = new Roulette(null, 0);

        // 실행
        roulette.Spin(Today);
        roulette.Spin(Today);
        roulette.Spin(Today);

        // 확인
        Assert.That(roulette.UsedCount, Is.EqualTo(3));
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(0));
    }

    [Test]
    public void 어제_3번_썼으면_오늘_돌릴_때_쓴_횟수가_1부터_다시_센다()
    {
        // 준비
        Roulette roulette = new Roulette(Today.AddDays(-1), 3);

        // 실행
        roulette.Spin(Today);

        // 확인
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_3번_다_썼으면_네_번째는_예외가_나고_기록이_그대로다()
    {
        // 준비
        Roulette roulette = new Roulette(Today, 3);

        // 실행과 확인
        Assert.Throws<InvalidOperationException>(() => roulette.Spin(Today));
        Assert.That(roulette.UsedCount, Is.EqualTo(3));
    }

    [Test]
    public void 날짜가_미래면_돌릴_때_예외가_나고_기록이_그대로다()
    {
        // 준비
        DateTime future = Today.AddDays(2);
        Roulette roulette = new Roulette(future, 1);

        // 실행과 확인
        Assert.Throws<InvalidOperationException>(() => roulette.Spin(Today));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(future));
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
    }

    // ---------- 태스크 2: 생성자 검사 ----------

    [TestCase(-1)]
    [TestCase(4)]
    public void 쓴_횟수가_0에서_3_밖이면_만들_때_예외가_난다(int usedCount)
    {
        // 실행과 확인. 범위 밖의 값을 맞추는 일은 저장소가 한다
        Assert.Throws<ArgumentOutOfRangeException>(() => new Roulette(Today, usedCount));
    }

    [Test]
    public void 돌린_날짜가_없는데_쓴_횟수가_있으면_만들_때_예외가_난다()
    {
        // 실행과 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new Roulette(null, 2));
    }
}
