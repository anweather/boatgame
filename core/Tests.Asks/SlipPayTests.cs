using System.Linq;
using NUnit.Framework;

// Paying the wright by hand (SlipPay, #1655): two players lay their coins on the bench for the keel, nothing is taken until the whole price lies there, the tally is cut and only then is the keel paid for and what lay over given back; taken back before the knife the bargain is off, after it is not; a crew the city does not know yet pays for no ribs; a save in the middle gives every coin back; and through it all no coin is made or lost.
public class SlipPayTests
{
    const string Ann = "ann", Bo = "bo";

    static readonly ShipCity City = new(4711, new[] { "grain", "wool" }, new[] { "cod" });

    static CrewAsks Begun(int ann, int bo)
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1), null, City);
        asks.Advance(HomeBoardTests.At(0));
        asks.journal.standings[City.place] = 1;
        asks.Purse(Ann).coins = ann;
        asks.Purse(Bo).coins = bo;
        return asks;
    }

    static long All(CrewAsks a, SlipPay p) => a.Coins + p.Laid;

    [Test]
    public void TwoPlayersPayForTheKeelAndHaveTheRestBack()
    {
        var asks = Begun(3000, 3000);
        var pay = new SlipPay(asks);
        int price = pay.Price;
        long all = All(asks, pay);
        Assert.Greater(price, 100);
        Assert.AreEqual(SlipPay.Answer.NotYet, pay.Lay(Ann, price - 40, 10.0));
        Assert.AreEqual(0, asks.yard.paidAt.Count);
        Assert.AreEqual(SlipPay.Answer.Taken, pay.Lay(Bo, 100, 20.0));
        Assert.AreEqual(SlipPay.Answer.Refused, pay.Lay(Bo, 5, 20.5), "coins on a bargain struck");
        Assert.AreEqual(SlipPay.Answer.None, pay.Step(20.0 + SlipPay.Takes));
        Assert.AreEqual(all, All(asks, pay));
        Assert.AreEqual(0, pay.TakeBack(Ann, 20.0 + SlipPay.Takes + 0.1), "taken back under the knife");
        Assert.AreEqual(SlipPay.Answer.Cut, pay.Step(20.1 + SlipPay.Takes + SlipPay.Cuts));
        Assert.AreEqual(1, asks.yard.paidAt.Count);
        Assert.AreEqual((0, all), (pay.Laid, All(asks, pay)));
        Assert.AreEqual(6000 - price, asks.Purse(Ann).coins + asks.Purse(Bo).coins);
    }

    [Test]
    public void TakenBackBeforeTheKnifeNothingIsPaid()
    {
        var asks = Begun(3000, 0);
        var pay = new SlipPay(asks);
        Assert.AreEqual(SlipPay.Answer.Taken, pay.Lay(Ann, 3000, 10.0));
        Assert.AreEqual(3000, pay.TakeBack(Ann, 10.5));
        Assert.AreEqual(SlipPay.Answer.None, pay.Step(100.0));
        Assert.AreEqual((0, 3000, 0), (asks.yard.paidAt.Count, asks.Purse(Ann).coins, pay.Laid));
        Assert.AreEqual(SlipPay.Answer.Refused, pay.Lay(Bo, 50, 101.0), "an empty purse");
    }

    [Test]
    public void ACrewNotKnownYetPaysForNoRibs()
    {
        var asks = Begun(9000, 0);
        var pay = new SlipPay(asks);
        pay.Lay(Ann, pay.Price, 1.0);
        Assert.AreEqual(SlipPay.Answer.Cut, pay.Step(50.0));
        Assert.AreEqual(SlipPay.Answer.StandingLow, pay.Lay(Ann, 900, 60.0));
        Assert.AreEqual(SlipPay.Answer.None, pay.Step(200.0));
        long all = All(asks, pay);
        pay.GiveBack();
        Assert.AreEqual((0, all, 1), (pay.Laid, All(asks, pay), asks.yard.paidAt.Count));
    }

    [Test]
    public void SavedInTheMiddleOfAStageSheGoesOnRising()
    {
        var asks = Begun(3000, 0);
        var pay = new SlipPay(asks);
        pay.Lay(Ann, pay.Price, 10.0);
        pay.Step(20.0);
        double half = 20.0 + asks.yard.pieces[0].seconds * 0.5;
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(AsksSaved.Write(asks), 1, asks.sea, out var back, null, City));
        SlipDays was = new(asks.yard.paidAt, half), now = new(back.yard.paidAt, half);
        Assert.AreEqual((was.standing, was.rising, was.building), (now.standing, now.rising, now.building));
        Assert.AreEqual(0.5f, now.rising, 0.01f);
    }

    [Test]
    public void TheGameKeepingItselfWritesTheCoinsGivenBackAndLeavesThemLying()
    {
        var asks = Begun(3000, 500);
        string before = AsksSaved.Write(asks);
        var pay = new SlipPay(asks);
        pay.Lay(Bo, 40, 9.0);
        Assert.AreEqual(SlipPay.Answer.Taken, pay.Lay(Ann, 3000, 10.0));
        Assert.AreEqual(before, pay.AsIfGivenBack(() => AsksSaved.Write(asks)), "no coin only on a bench");
        Assert.AreEqual((3040, 0, 460), (pay.Laid, asks.Purse(Ann).coins, asks.Purse(Bo).coins), "and nobody noticed");
        int asked = KeepSoon.Asked;
        Assert.AreEqual(SlipPay.Answer.Cut, pay.Step(10.1 + SlipPay.Takes + SlipPay.Cuts), "the bargain goes on");
        Assert.Greater(KeepSoon.Asked, asked, "a piece paid is worth keeping at once");
    }

    [Test]
    public void AFriendsOpenPalmPaysAndTheirMachineSeesTheCoinsLie()
    {
        var host = Begun(100, 3000);
        CrewAsks Friends()
        {
            Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(AsksSaved.Write(host, true), 1, HomeBoardTests.SeaOf(1), out var read, null, City));
            return read;
        }
        TradeDone Does(TradeAct act, string player, double now)
        {
            Assert.IsTrue(TradeDeed.Open(new TradeDeed(act, 0, "", 0, 0, 0, 0).Pack(), out var deed));
            return TradeRound.Do(host, deed, player, now);
        }
        int price = host.bench.Price;
        long all = host.Coins;
        Assert.Greater(price, 100);
        Assert.IsTrue(Does(TradeAct.Bench, Ann, 10.0).done, "the host's hand");
        Assert.AreEqual((100, false, 0), (Friends().bench.Laid, Friends().bench.Bargained, Friends().Purse(Ann).coins));
        Assert.AreEqual(0, AsksSaved.Write(host).Split('\n').Count(l => l.StartsWith("bench")), "a save has no bench");
        Assert.IsTrue(AsksSaved.Write(host).Contains("'ann 100"), "but the coins in the purse they came from");
        Assert.AreEqual(100, host.bench.Laid, "and they lie there still");
        Assert.AreEqual(100, Does(TradeAct.Bench, Ann, 11.0).coins, "an empty purse's hand takes its own back");
        Does(TradeAct.Bench, Ann, 12.0);
        var paid = Does(TradeAct.BenchFromPalm, Bo, 13.0);
        Assert.AreEqual((true, -(price - 100)), (paid.done, paid.coins), "the friend's open palm pays what is wanting");
        Assert.AreEqual((price, true), (Friends().bench.Laid, Friends().bench.Bargained));
        Assert.IsFalse(Does(TradeAct.BenchFromPalm, Bo, 13.2).done, "no coin on a bargain struck");
        Assert.AreEqual(SlipPay.Answer.Cut, host.bench.Step(13.1 + SlipPay.Takes + SlipPay.Cuts));
        Assert.AreEqual((1, 0, 3100 - price), (Friends().yard.paidAt.Count, Friends().bench.Laid, Friends().Purse(Ann).coins + Friends().Purse(Bo).coins));
        Assert.AreEqual(all, host.Coins);
    }
}
