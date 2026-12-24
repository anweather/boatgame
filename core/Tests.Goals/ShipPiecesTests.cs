using System.Linq;
using NUnit.Framework;

// The ship in five pieces (#1655): the five cost together exactly what she does whole, whatever her price; each is paid for in order and only once the crew stands well enough there; the yard builds them one after another, so a crew that comes back sees what it bought, and one paid all at once takes her whole time and no longer; timber brought two logs at a time lies by the slip for a piece not paid yet and comes off its price; no coin is made or lost.
public class ShipPiecesTests
{
    const int City = YardQuoteTests.City;

    [Test]
    public void TheFiveCostWhatTheWholeShipDoes()
    {
        foreach (var price in new[] { ShipPrice.Default, new ShipPrice { coins = 733, timber = 13, resin = 5, sails = 4, standing = 2, buildMinutes = 45f }, new ShipPrice { coins = 1, timber = 1, resin = 1, sails = 1, standing = 1 } })
        {
            var pieces = ShipPieces.Of(price);
            Assert.AreEqual(ShipPieces.Count, pieces.Length);
            Assert.AreEqual(price.coins, pieces.Sum(p => p.coins));
            Assert.AreEqual(price.timber, pieces.Sum(p => p.timber));
            Assert.AreEqual(price.resin, pieces.Sum(p => p.resin));
            Assert.AreEqual(price.sails, pieces.Sum(p => p.sails));
            Assert.AreEqual(price.standing, pieces[^1].standing);
            Assert.AreEqual(price.buildMinutes * 60.0, pieces.Sum(p => p.seconds), 1e-6);
        }
        foreach (var p in ShipPieces.Of(ShipPrice.Default)) TestContext.Out?.WriteLine($"{p.name}: {Coins.Say(p.coins)}, {p.timber} timber, {p.resin} resin, {p.sails} sails, standing {p.standing}, {p.seconds / 60.0:0} minutes; {p.seen}");
        Assert.AreEqual(new[] { 1, 2, 3, 4, 5 }, ShipPieces.Of(ShipPrice.Default).Select(p => p.standing).ToArray());
    }

    [Test]
    public void EachIsPaidForInOrderAndStandsOnTheSlipWhenTheCrewComesBack()
    {
        var (e, journal) = YardQuoteTests.Port(0);
        var yard = new Shipyard(City);
        var purse = new Hoard(HoardKind.Purse) { coins = 2000 };
        long coins = e.Coins(purse);
        double now = 0.0, each = yard.pieces[0].seconds;
        for (int k = 0; k < ShipPieces.Count; k++)
        {
            Assert.AreEqual(-1, yard.Pay(e, City, journal, purse, purse, now), "not before the crew stands well enough");
            journal.Stands(City, 1);
            Assert.AreSame(yard.pieces[k], yard.Next);
            StringAssert.StartsWith(yard.pieces[k].name, yard.Quote(e, City, journal, purse).Said()[0]);
            Assert.Greater(yard.Pay(e, City, journal, purse, purse, now), 0);
            Assert.AreEqual(ShipOrderState.Building, yard.state);
            Assert.AreEqual(k, yard.Standing(now));
            Assert.AreEqual(0.5f, yard.Rising(now + each / 2), 1e-4f);
            Assert.IsFalse(yard.Launch(City, now), "not while a piece is wanting");
            now += each + 600.0;
            Assert.AreEqual(k + 1, yard.Standing(now));
            Assert.AreEqual(0f, yard.Rising(now));
        }
        Assert.AreEqual(2000 - 1100, purse.coins);
        Assert.AreEqual(coins, e.Coins(purse));
        Assert.IsNull(yard.Next);
        Assert.IsTrue(yard.Launch(City, now));
        Assert.AreEqual(ShipOrderState.Launched, yard.state);
        Assert.AreEqual(ShipPieces.Count, yard.Left, "the slip is clear for the next");
    }

    [Test]
    public void PaidAllAtOnceTheyRiseOneAfterAnotherInHerWholeTime()
    {
        var (e, journal) = YardQuoteTests.Port();
        var yard = new Shipyard(City);
        var purse = new Hoard(HoardKind.Purse) { coins = 1100 };
        Assert.AreEqual(1100, yard.Order(e, City, journal, purse, purse, 100.0));
        double whole = yard.price.buildMinutes * 60.0;
        Assert.AreEqual(100.0 + whole, yard.ReadyAt, 1e-6);
        Assert.AreEqual(2, yard.Standing(100.0 + whole * 0.5));
        Assert.AreEqual("already ordered", yard.Quote(e, City, journal, purse).refused);
        Assert.IsFalse(yard.Launch(City, 99.0 + whole));
        Assert.IsTrue(yard.Launch(City, 101.0 + whole));
    }

    [Test]
    public void LogsBroughtTwoAtATimeLieByTheSlipAndComeOffThePrice()
    {
        var (e, journal) = YardQuoteTests.Port();
        var yard = new Shipyard(City);
        var hold = new Hoard(HoardKind.Strongbox) { coins = 133 };
        for (int trip = 0; trip < 2; trip++)
        {
            hold.Add(ShipPrice.Timber, 2);
            Assert.AreEqual(0, yard.LayByTheSlip(City + 1, hold, ShipPrice.Timber, 2), "only at the yard");
            Assert.AreEqual(2, yard.LayByTheSlip(City, hold, ShipPrice.Timber, 2));
        }
        Assert.AreEqual(133, yard.Pay(e, City, journal, hold, hold, 0.0), "the keel's three logs are the crew's own");
        Assert.AreEqual(1, yard.slip.Has(ShipPrice.Timber));
        hold.Add(ShipPrice.Timber, 20);
        hold.Add(ShipPrice.WovenSail, 5);
        Assert.AreEqual(6, yard.LayByTheSlip(City, hold, ShipPrice.Timber, 20), "no more than she still wants");
        Assert.AreEqual(3, yard.LayByTheSlip(City, hold, ShipPrice.WovenSail, 5));
        hold.coins = 1000;
        Assert.AreEqual(667 + 36, yard.Pay(e, City, journal, hold, hold, 0.0, yard.Left), "all but the resin is the crew's");
        Assert.AreEqual(0, yard.slip.goods.Count);
    }
}
