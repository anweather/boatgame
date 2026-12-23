using System.Linq;
using NUnit.Framework;

// The ship on the slip in the crew's save (#1655): a keel paid for by one player and logs left by the slip read back as they were, the piece goes on rising by the world's clock, the next one is quoted for what is still wanted, and a save from before the yard reads as an empty slip; a text with a yard in it is not read against another city.
public class ShipSavedTests
{
    const string Ann = "ann", Bo = "bo";

    static readonly ShipCity City = new(4711, new[] { "grain", "wool" }, new[] { "cod" });

    static double At(int day, double minutes = 1.0) => HomeBoardTests.At(day, minutes);

    static CrewAsks Begun()
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1), null, City);
        asks.Advance(At(0));
        return asks;
    }

    static CrewAsks Reread(CrewAsks asks)
    {
        string text = AsksSaved.Write(asks);
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(text, 1, asks.sea, out var back, null, City));
        Assert.AreEqual(text, AsksSaved.Write(back));
        Assert.AreEqual(asks.Coins, back.Coins);
        return back;
    }

    [Test]
    public void AKeelPaidForAndLogsLeftReadBackAsTheyWere()
    {
        var asks = Begun();
        long coins = asks.Coins;
        asks.Home.chest.MoveCoins(asks.Purse(Ann), 200);
        asks.journal.Stands(City.place, 1);
        asks.Purse(Bo).Add(ShipPrice.Timber, 5);
        Assert.AreEqual(5, asks.yard.LayByTheSlip(City.place, asks.Purse(Bo), ShipPrice.Timber, 5));
        Assert.AreEqual(100, asks.Quote(Ann).Total);
        Assert.AreEqual(100, asks.PayTheYard(Ann, At(0, 2)));
        var back = Reread(asks);
        Assert.AreEqual(1, back.yard.paidAt.Count);
        Assert.AreEqual(2, back.yard.slip.Has(ShipPrice.Timber));
        Assert.AreEqual(asks.yard.DoneAt(0), back.yard.DoneAt(0));
        Assert.AreEqual(1, back.yard.Standing(back.yard.DoneAt(0) + 1.0), "it rose while nobody looked");
        Assert.AreEqual("her ribs", back.yard.Next.name);
        Assert.AreEqual(1, back.Quote(Ann).lines.Single().Sold, "one log more than the two that lie there");
        Assert.AreEqual(coins, back.Coins);
        for (int day = 1; day < 4; day++) back.Advance(At(day));
        Assert.AreEqual(1, Reread(back).yard.paidAt.Count);
    }

    [Test]
    public void APartFromATownIsKeptAndStandsForItsPieceAfterReading()
    {
        var city = new ShipCity(City.place, City.goods, City.fish, null, ShipPrice.WithTownParts);
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1), null, city);
        asks.Advance(At(0));
        asks.Home.chest.MoveCoins(asks.Purse(Ann), 400);
        asks.journal.Stands(City.place, 1);
        Assert.AreEqual(-1, asks.BuyPart(Ann, 555, "downs", null, At(0)), "no such place");
        Assert.AreEqual(160, asks.BuyPart(Ann, City.place, "downs", "chalk", At(0)));
        Assert.AreEqual(136, asks.PayTheYard(Ann, At(0, 2)));
        string text = AsksSaved.Write(asks);
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(text, 1, asks.sea, out var back, null, city));
        Assert.AreEqual(1, back.yard.PartsWaiting);
        Assert.AreEqual(0, back.PayTheYard(Ann, At(0, 3)));
        text = AsksSaved.Write(back);
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(text, 1, asks.sea, out var again, null, city));
        Assert.AreEqual(text, AsksSaved.Write(again));
        Assert.AreEqual((2, 0, 1), (again.yard.paidAt.Count, again.yard.PartsWaiting, again.yard.stood));
        Assert.IsTrue(again.yard.Wears("sails"));
    }

    [Test]
    public void ASaveFromBeforeTheYardHasAnEmptySlip()
    {
        var old = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        old.Advance(At(0));
        string text = AsksSaved.Write(old).Replace($"asks {AsksSaved.Version}\n", "asks 2\n");
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(text, 1, old.sea, out var asks, null, City));
        Assert.AreEqual((ShipOrderState.None, 0), (asks.yard.state, asks.yard.slip.goods.Count));
        Assert.IsNull(old.yard);
        Assert.AreEqual(-1, old.PayTheYard(Ann, 0.0), "no yard, nothing paid");
    }

    [Test]
    public void AYardIsNotReadAgainstAnotherCity()
    {
        var asks = Begun();
        Assert.AreEqual(AsksSaved.Read.WillNotRead, AsksSaved.Parse(AsksSaved.Write(asks), 1, asks.sea, out _, null, new ShipCity(12, null, null)));
    }
}
