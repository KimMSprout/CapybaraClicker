using System;
using NUnit.Framework;
using UnityEngine;

// Upgrade 엔티티에 정해 둔 규칙(비용·효과 계산, 최대 레벨, 레벨 범위)을 확인한다.
public class UpgradeTests
{
    private const double BaseCost = 100;
    private const double CostGrowthRate = 1.5;
    private const double EffectPerLevel = 2;
    private const int MaxLevel = 10;

    private UpgradeSpec _spec;

    [SetUp]
    public void SetUp()
    {
        // UpgradeSpec은 Inspector용 private 필드만 있으므로 JsonUtility로 값을 채운다
        _spec = JsonUtility.FromJson<UpgradeSpec>(
            "{" +
            $"\"_type\":{(int)UpgradeType.ClickFlat}," +
            $"\"_costCurrencyType\":{(int)CurrencyType.Gold}," +
            $"\"_baseCost\":{BaseCost}," +
            $"\"_costGrowthRate\":{CostGrowthRate.ToString(System.Globalization.CultureInfo.InvariantCulture)}," +
            $"\"_effectPerLevel\":{EffectPerLevel}," +
            $"\"_maxLevel\":{MaxLevel}" +
            "}");
    }

    [Test]
    public void 레벨이_0이면_비용은_기본_비용이다()
    {
        // 레벨 0 업그레이드
        Upgrade upgrade = new Upgrade(_spec, 0);

        Assert.That(upgrade.Cost, Is.EqualTo(new Currency(CurrencyType.Gold, BaseCost)));
    }

    [Test]
    public void 레벨이_하나_오르면_비용에_비용_증가율이_곱해진다()
    {
        // 레벨 0에서 하나 올린다
        Upgrade upgrade = new Upgrade(_spec, 0);
        upgrade.TryLevelUp();

        Assert.That(upgrade.Cost.Amount, Is.EqualTo(BaseCost * CostGrowthRate).Within(1e-9));
    }

    [Test]
    public void 효과는_레벨당_효과_곱하기_레벨이다()
    {
        // 레벨 3 업그레이드
        Upgrade upgrade = new Upgrade(_spec, 3);

        Assert.That(upgrade.Effect, Is.EqualTo(EffectPerLevel * 3));
    }

    [Test]
    public void 최대_레벨이면_레벨이_오르지_않는다()
    {
        // 최대 레벨에서 올리려고 한다
        Upgrade upgrade = new Upgrade(_spec, MaxLevel);
        upgrade.TryLevelUp();

        Assert.That(upgrade.Level, Is.EqualTo(MaxLevel));
    }

    [Test]
    public void 레벨이_0보다_작으면_만들_수_없다()
    {
        // 레벨 -1로 만들려고 하면 막힌다
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(_spec, -1));
    }

    [Test]
    public void 레벨이_최대_레벨보다_크면_만들_수_없다()
    {
        // 최대 레벨 + 1로 만들려고 하면 막힌다
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(_spec, MaxLevel + 1));
    }
}
