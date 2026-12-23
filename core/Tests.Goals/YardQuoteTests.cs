using System.Linq;
using NUnit.Framework;

// The yard sells the ship's timber, resin and cloth (#1654): a crew with coins and standing and nothing else can order her, each good a line of the quote at its worth; what the crew brings itself, plain cloth or woven sails, comes off the sum and the yard says how much; not a coin is made or lost; a city whose market is out of timber still builds her, from the yard's own store.
public class YardQuoteTests
{
    public const int City = 7;
    static readonly int AllBought = 800 + 10 * 12 + 6 * 6 + 9 * 16;

    public static (Economy e, Journal journal) Port(int standing = 5)
    {
        var e = new Economy(1);
        e.Add(new Settlement(City, SettlementKind.City, 300, new[] { "grain", "flax" }, new[] { "cod" }));
        var journal = new Journal();
        journal.Stands(City, standing);
        return (e, journal);
    }

    [Test]
    public void ACrewWithCoinsAloneOrdersHerAndTheYardSellsTheRestAtItsWorth()
    {
        var (e, journal) = Port();
        var yard = new Shipyard(City);
        var purse = new Hoard(HoardKind.Purse) { coins = 1200 };
        long coins = e.Coins(purse);
        int timber = e.At(City).Stock(ShipPrice.Timber);
        var quote = yard.Quote(e, City, journal, purse, ShipPieces.Count);
        Assert.AreEqual(AllBought, quote.Total);
        Assert.AreEqual(0, quote.Saved);
        Assert.IsTrue(quote.Open);
        Assert.AreEqual(AllBought, yard.Order(e, City, journal, purse, purse, 0.0));
        Assert.AreEqual(1200 - AllBought, purse.coins);
        Assert.AreEqual(coins, e.Coins(purse), "every coin still somewhere");
        Assert.AreEqual(timber, e.At(City).Stock(ShipPrice.Timber), "out of the yard's own store, not the market's");
        Assert.AreEqual(ShipOrderState.Building, yard.state);
    }

    [Test]
    public void WhatTheCrewBringsComesOffTheSumAndTheYardSaysSo()
    {
        var (e, journal) = Port();
        var yard = new Shipyard(City);
        var purse = new Hoard(HoardKind.Purse) { coins = 1000 };
        purse.Add(ShipPrice.Timber, 4);
        purse.Add(ShipPrice.WovenSail, 2);
        purse.Add(ShipPrice.Sailcloth, 1);
        var quote = yard.Quote(e, City, journal, purse, ShipPieces.Count);
        Assert.AreEqual(4 * 12 + 7 * 16, quote.Saved);
        Assert.AreEqual(AllBought - quote.Saved, quote.Total);
        var said = quote.Said();
        TestContext.Out?.WriteLine(string.Join("\n", said));
        Assert.IsTrue(said.Contains($"10 timber, 4 of them yours, 6 from the yard at {Coins.Say(12)}: {Coins.Say(72)}"));
        StringAssert.EndsWith("less for what you bring)", said.Last());
        Assert.AreEqual(quote.Total, yard.Order(e, City, journal, purse, purse, 0.0));
        Assert.AreEqual(0, purse.goods.Count, "her own goods went into the ship");
    }

    [Test]
    public void WhatIsMissingIsSaidAndNothingIsTaken()
    {
        var (e, journal) = Port(3);
        var yard = new Shipyard(City);
        var purse = new Hoard(HoardKind.Purse) { coins = 2000 };
        Assert.IsFalse(yard.Quote(e, City, journal, purse, ShipPieces.Count).Open);
        StringAssert.Contains("standing 5 here, and yours is 3", string.Join("; ", yard.Quote(e, City, journal, purse, ShipPieces.Count).Said()));
        Assert.AreEqual(-1, yard.Order(e, City, journal, purse, purse, 0.0));
        journal.Stands(City, 2);
        purse.coins = 700;
        Assert.AreEqual(-1, yard.Order(e, City, journal, purse, purse, 0.0), "700 is not the whole");
        Assert.AreEqual(700, purse.coins);
        Assert.AreEqual(YardOffers.Mends("grid").Offers(YardWork.Order), new Shipyard(City, null, null, YardOffers.Mends("grid")).Quote(e, City, journal, purse).Open);
    }

    [Test]
    public void ACityWhoseMarketIsOutOfTimberStillBuildsHer()
    {
        var (e, journal) = Port();
        for (int d = 0; d < 30; d++) e.Day();
        Assert.AreEqual(0, e.At(City).Stock(ShipPrice.Timber), "it grows none, and used up what it began with");
        var purse = new Hoard(HoardKind.Purse) { coins = AllBought };
        Assert.AreEqual(AllBought, new Shipyard(City).Order(e, City, journal, purse, purse, 0.0));
    }
}
