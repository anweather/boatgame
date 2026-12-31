using System.Linq;
using NUnit.Framework;

// The ship on the slip in the crew's save (#1655): a keel paid for by one player and logs left by the slip read back as they were, the piece goes on rising by the world's clock, the next one is quoted for what is still wanted, and a save from before the yard reads as an empty slip; a text with a yard in another city gives this world's yard what was paid there, and loses nothing else.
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
        Assert.AreEqual(133, asks.Quote(Ann).Total);
        Assert.AreEqual(133, asks.PayTheYard(Ann, At(0, 2)));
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
    public void AYardInAnotherCityMovesToThisWorldsWithAllThatWasPaidThere()
    {
        var asks = Begun();
        asks.Purse(Ann).coins = 900;
        asks.journal.Stands(City.place, 3);
        Assert.Greater(asks.PayTheYard(Ann, At(0, 2.0)), 0);
        asks.yard.slip.Add("oak log", 2);
        string text = AsksSaved.Write(asks);
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(text, 1, asks.sea, out var moved, null, new ShipCity(12, null, null)));
        Assert.AreEqual((12, 1, 2), (moved.yard.city, moved.yard.paidAt.Count, moved.yard.slip.Has("oak log")));
        Assert.AreEqual((asks.Purse(Ann).coins, asks.board.Count, asks.journal.Standing(City.place)), (moved.Purse(Ann).coins, moved.board.Count, moved.journal.Standing(12)));
        Assert.AreEqual(text.Replace(" 4711 ", " 12 "), AsksSaved.Write(moved), "and nothing else has changed");
    }

    [Test]
    public void InAWorldWithNoYardTheCoinsAndTheJobsAreReadAndTheYardAloneIsPassedBy()
    {
        var asks = Begun();
        asks.Purse(Ann).coins = 900;
        asks.journal.Stands(City.place, 3);
        Assert.Greater(asks.PayTheYard(Ann, At(0, 2.0)), 0);
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(AsksSaved.Write(asks), 1, asks.sea, out var read));
        Assert.IsNull(read.yard);
        Assert.AreEqual((asks.Purse(Ann).coins, asks.board.Count), (read.Purse(Ann).coins, read.board.Count));
    }

    [Test]
    public void AGoodWordFromHomeCountsAtTheWrightsBench()
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1), null, City);
        asks.Purse(Ann).coins = 900;
        var pay = new SlipPay(asks);
        Assert.AreEqual(SlipPay.Answer.StandingLow, pay.Lay(Ann, 900, 1.0), "a crew nobody knows");
        pay.GiveBack();
        asks.journal.Stands(HomeSea.Home, 1);
        Assert.AreEqual(SlipPay.Answer.Taken, pay.Lay(Ann, pay.Price, 2.0));
        Assert.AreEqual(0, asks.journal.Standing(City.place), "it is home's word, and hers is still to be won");
    }

    [Test]
    public void ATradeShipBringsHomeCoinsAndHersAreInTheSave()
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1), null, City);
        long all = asks.Coins;
        int earned = 0, bare = 0;
        for (int day = 0; day < 30; day++)
        {
            double now = HomeBoardTests.At(day);
            asks.Advance(now);
            bare += asks.board.Count == 0 ? 1 : 0;
            foreach (var a in asks.board.ToArray())
            {
                asks.Take(a, Ann, now);
                foreach (var s in a.steps)
                    for (int k = 0; k < s.need; k++) asks.Give(s.what, now, now, UnityEngine.Vector3.zero, 0f);
                earned += System.Math.Max(0, asks.Collect(a, Ann));
            }
            Assert.AreEqual(all, asks.Coins, "no coin made or lost");
        }
        Assert.Greater(earned, asks.yard.Quote(asks.economy, City.place, asks.journal, null, 5).Total, "home can pay a crew the price of a ship in a month");
        Assert.AreEqual(0, bare, "and always has something to ask");
        var back = Reread(asks);
        Assert.AreEqual((asks.economy.traders[0].strongbox.coins, all), (back.economy.traders[0].strongbox.coins, back.Coins));
    }

    [Test]
    public void NothingIsAskedWhileTheBoardIsStill()
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1), null, City);
        asks.Advance(HomeBoardTests.At(0));
        Assert.Greater(asks.Hanging().Count, 0);
        asks.still = true;
        Assert.AreEqual(0, asks.Hanging().Count);
        asks.Advance(HomeBoardTests.At(1));
        Assert.AreEqual(0, asks.board.Count);
        asks.still = false;
        asks.Advance(HomeBoardTests.At(2));
        Assert.Greater(asks.board.Count, 0);
    }
}
