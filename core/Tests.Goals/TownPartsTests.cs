using System.Linq;
using NUnit.Framework;

// The ship's parts from the towns (docs/design/studies/ship-from-the-towns.md), behind ShipPrice.fromTowns: off, nobody but the yard makes a piece of her and her price is as it was; on, a place that has had one job done for it makes its own part once, paid into its own chest; a part stands for the next piece after the keel, which then costs nothing and wants no standing; the yard alone still finishes her for a crew that finds no town; when she has sailed the parts she lacks may still be had; what is brought is read off her afterwards; no coin is made or lost.
public class TownPartsTests
{
    const int City = YardQuoteTests.City, Farm = 21, Hermit = 22, Cutter = 23, OtherFarm = 24, Cliff = 25;
    static readonly (int place, string ground)[] Near = { (Farm, "downs"), (Hermit, "thorn"), (Cutter, "pines"), (OtherFarm, "moor"), (Cliff, "birdmount") };

    static (Economy e, Journal journal, Hoard purse) Sea(int coins = 2000, int atTheCity = 5)
    {
        var (e, journal) = YardQuoteTests.Port(atTheCity);
        foreach (var (place, _) in Near)
        {
            e.Add(new Settlement(place, SettlementKind.Farmstead, 5, new[] { "wool" }, new[] { "cod" }));
            journal.Stands(place, 1);
        }
        return (e, journal, new Hoard(HoardKind.Purse) { coins = coins });
    }

    static Shipyard On(ShipPrice price = null) => new(City, price ?? ShipPrice.WithTownParts);

    [Test]
    public void OffNoTownMakesAPartAndSheCostsWhatSheDid()
    {
        var (e, journal, purse) = Sea();
        var yard = new Shipyard(City);
        Assert.IsFalse(ShipPrice.Default.fromTowns);
        Assert.AreSame(ShipPrice.Default, ShipPrice.InPlay);
        Assert.AreEqual(-1, yard.BuyPart(e, journal, purse, Farm, "downs", null, 0.0));
        Assert.AreEqual(2000, purse.coins);
        Assert.AreEqual(yard.Quote(e, City, journal, purse, 5).Total, On().Quote(e, City, journal, purse, 5).Total, "and on, the yard's own price is the same");
    }

    [Test]
    public void ATownMakesItsOwnPartOnceForACrewThatDidAJobThere()
    {
        var (e, journal, purse) = Sea();
        var yard = On();
        long coins = e.Coins(purse);
        int had = e.At(Farm).chest.coins;
        e.Add(new Settlement(99, SettlementKind.Hermit, 1, new[] { "salt" }, new[] { "cod" }));
        coins += e.At(99).chest.coins;
        Assert.AreEqual(-1, yard.BuyPart(e, journal, purse, 99, "salt", null, 0.0), "no job done there");
        Assert.AreEqual(yard.price.partCoins, yard.BuyPart(e, journal, purse, Farm, "downs", null, 0.0));
        Assert.AreEqual(had + yard.price.partCoins, e.At(Farm).chest.coins, "the coins are the farm's");
        Assert.AreEqual(-1, yard.BuyPart(e, journal, purse, Farm, "downs", null, 0.0), "once");
        Assert.IsTrue(yard.Wears("sails"));
        Assert.AreEqual(coins, e.Coins(purse));
        Assert.AreEqual(-1, yard.BuyPart(e, journal, new Hoard(HoardKind.Purse) { coins = yard.price.partCoins - 1 }, Hermit, "thorn", null, 0.0), "not for less");
    }

    [Test]
    public void APartStandsForAPieceButNeverForTheKeel()
    {
        var (e, journal, purse) = Sea(atTheCity: 1);
        var yard = On();
        Assert.Greater(yard.BuyPart(e, journal, purse, Hermit, "thorn", null, 0.0), 0);
        var keel = yard.Quote(e, City, journal, purse);
        Assert.AreEqual(0, keel.parts.Count);
        Assert.AreEqual(136, keel.Total);
        Assert.AreEqual(136, yard.Pay(e, City, journal, purse, purse, 1.0));
        var ribs = yard.Quote(e, City, journal, purse);
        Assert.AreEqual((0, 0, 1), (ribs.Total, ribs.standing, ribs.parts.Count));
        Assert.IsTrue(ribs.Open, "standing 1 is enough: the part speaks for the crew");
        StringAssert.Contains("her ballast", string.Join("; ", ribs.Said()));
        Assert.AreEqual(0, yard.Pay(e, City, journal, purse, purse, 2.0));
        Assert.AreEqual(2, yard.paidAt.Count);
        Assert.AreEqual(2, yard.Quote(e, City, journal, purse).standing, "the second piece paid in coins wants the second standing");
        Assert.AreEqual(2 + 2, yard.StillWanted(ShipPrice.Timber), "her planks and masts");
    }

    [Test]
    public void FourPartsAndTheKeelAreAShipAndAFifthWaitsUntilSheSails()
    {
        var (e, journal, purse) = Sea(atTheCity: 1);
        var yard = On();
        long coins = e.Coins(purse);
        foreach (var (place, ground) in Near.Take(4)) Assert.Greater(yard.BuyPart(e, journal, purse, place, ground, null, 0.0), 0, ground);
        Assert.AreEqual(-1, yard.BuyPart(e, journal, purse, Cliff, "birdmount", null, 0.0));
        Assert.AreEqual(0, yard.StillWanted(ShipPrice.Resin));
        Assert.AreEqual(136, yard.Order(e, City, journal, purse, purse, 0.0), "the keel, and nothing else to pay");
        Assert.IsTrue(yard.Launch(City, yard.ReadyAt));
        Assert.AreEqual(yard.price.partCoins, yard.BuyPart(e, journal, purse, Cliff, "birdmount", null, 0.0));
        Assert.AreEqual(new[] { "sails", "ballast", "mast", "sails", "nest" }, yard.parts.Select(p => p.part).ToArray());
        Assert.AreEqual(coins, e.Coins(purse));
        var second = yard.Quote(e, City, journal, purse, 5);
        Assert.AreEqual((0, 900), (second.parts.Count, second.Total), "a second ship is not paid for by the first one's parts");
    }

    [Test]
    public void ACrewThatFindsNoTownStillGetsHerAtTheYard()
    {
        var (e, journal, purse) = Sea();
        var yard = On();
        while (yard.Left > 0) Assert.Greater(yard.Pay(e, City, journal, purse, purse, 0.0), 0);
        Assert.AreEqual(2000 - 900, purse.coins);
        Assert.IsTrue(yard.Launch(City, yard.ReadyAt));
        Assert.IsEmpty(yard.parts);
    }

    [Test]
    public void TwoAlikeCanBeLeftOut()
    {
        var (e, journal, purse) = Sea();
        var yard = On(new ShipPrice { fromTowns = true, twoAlikeCount = false });
        Assert.Greater(yard.BuyPart(e, journal, purse, Farm, "downs", null, 0.0), 0);
        Assert.AreEqual(-1, yard.BuyPart(e, journal, purse, OtherFarm, "moor", null, 0.0));
    }

    [Test]
    public void NoTownMakesAPartOncePiecesAreAllPaidFor()
    {
        var (e, journal, purse) = Sea();
        var yard = On();
        Assert.Greater(yard.Pay(e, City, journal, purse, purse, 0.0, 4), 0);
        Assert.Greater(yard.BuyPart(e, journal, purse, Farm, "downs", null, 0.0), 0);
        Assert.AreEqual(-1, yard.BuyPart(e, journal, purse, Hermit, "thorn", null, 0.0));
        Assert.AreEqual(0, yard.Pay(e, City, journal, purse, purse, 0.0));
        Assert.AreEqual(0, yard.Left);
    }

    [Test]
    public void ATownsPartCostsLessThanTheYardsPieceInItsPlace()
    {
        var pieces = ShipPieces.Of(ShipPrice.Default).Skip(1).ToArray();
        double each = pieces.Average(p => p.coins + p.timber * 12 + p.resin * 6 + p.sails * 3 * 16);
        TestContext.Out?.WriteLine($"a piece after the keel costs {each:0} at the yard on the average, a town's part {ShipPrice.Default.partCoins}");
        Assert.Less(ShipPrice.Default.partCoins, each);
        Assert.Greater(ShipPrice.Default.partCoins, each / 2);
    }
}
