using System;
using NUnit.Framework;

// Currency 값 객체에 정해 둔 규칙(음수 금지, 같은 종류끼리 계산, 0에서 멈춤, 값 비교)을 확인한다.
public class CurrencyTests
{
    [Test]
    public void 음수_금액이면_만들_수_없다()
    {
        // -1골드를 만들려고 하면 막힌다
        Assert.Throws<ArgumentOutOfRangeException>(() => new Currency(CurrencyType.Gold, -1));
    }

    [Test]
    public void 같은_종류끼리_더하면_금액이_합쳐진다()
    {
        // 100골드 + 50골드
        Currency result = new Currency(CurrencyType.Gold, 100) + new Currency(CurrencyType.Gold, 50);

        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 150)));
    }

    [Test]
    public void 같은_종류끼리_빼면_금액이_줄어든다()
    {
        // 100골드 - 30골드
        Currency result = new Currency(CurrencyType.Gold, 100) - new Currency(CurrencyType.Gold, 30);

        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 70)));
    }

    [Test]
    public void 빼서_0보다_작아지면_0에서_멈춘다()
    {
        // 30골드 - 100골드
        Currency result = new Currency(CurrencyType.Gold, 30) - new Currency(CurrencyType.Gold, 100);

        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 0)));
    }

    [Test]
    public void 종류가_다르면_더할_수_없다()
    {
        // 골드와 젬을 더하려고 하면 막힌다
        Currency gold = new Currency(CurrencyType.Gold, 100);
        Currency gem = new Currency(CurrencyType.Gem, 100);

        Assert.Throws<InvalidOperationException>(() => { _ = gold + gem; });
    }

    [Test]
    public void 종류와_금액이_같으면_같은_값이다()
    {
        // 따로 만든 두 100골드
        Currency first = new Currency(CurrencyType.Gold, 100);
        Currency second = new Currency(CurrencyType.Gold, 100);

        Assert.That(first == second, Is.True);
    }
}
