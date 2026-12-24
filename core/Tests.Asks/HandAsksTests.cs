// The jobs from people's own hands as the host keeps them (#1567): laid once a day, each with its pay already in its giver's purse; taken, given back, taken, done and paid once out of that purse, never the village's chest; nothing laid that home cannot spare; one not taken gone with the day, one taken kept past it; a gift going the same way; and the whole of it in the save and a friend's text, the coins the same at every step.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class HandAsksTests
{
    const string Ann = "ann", Bo = "bo";
    const int Nek = 5, Sukir = 15;

    static double At(int day, double minutes = 1.0) => HomeBoardTests.At(day, minutes);

    static Ask Job(int day, int person, string good, int need, int pay, double lasts = 2.0)
    {
        var a = new Ask { id = $"hand/{day}/{person}", archetype = "hand", giver = HomeSea.Home, by = "somebody", offered = At(day), until = At(day) + lasts * AskPace.Default.DaySeconds, words = $"{need} {good}" };
        a.steps.Add(new AskStep { kind = DeedKind.Gave, what = good, where = HomeSea.Home, need = need });
        a.reward.coins = pay;
        return a;
    }

    static CrewAsks Begun()
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        asks.Advance(At(0));
        return asks;
    }

    static CrewAsks Reread(CrewAsks asks, bool friend)
    {
        string text = AsksSaved.Write(asks, friend);
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(text, 1, asks.sea, out var back));
        Assert.AreEqual(text, AsksSaved.Write(back, friend));
        Assert.AreEqual(asks.Coins, back.Coins);
        return back;
    }

    static TradeDeed Closes(string id) => new(TradeAct.Hand, 0, id, 0, 0, 0, 0);

    [Test]
    public void AJobIsTakenGivenBackTakenDoneAndPaidOnceOutOfTheirOwnPurse([Values] bool savedBetween, [Values] bool friend)
    {
        var asks = Begun();
        long coins = asks.Coins;
        int village = asks.Home.chest.coins, flax = asks.Home.chest.Has("flax");
        double now = At(0);
        void Kept()
        {
            Assert.AreEqual(coins, asks.Coins);
            if (savedBetween) asks = Reread(asks, friend);
        }
        TradeDone Does(string who)
        {
            var did = TradeRound.Do(asks, Closes("hand/0/5"), who, now);
            Kept();
            return did;
        }
        Assert.IsTrue(asks.hands.Lay(0, new[] { Job(0, Nek, "flax", 2, 16) }));
        Kept();
        Assert.AreEqual((16, village - 16), (asks.hands.Purse(Nek).coins, asks.Home.chest.coins));
        Assert.IsFalse(asks.hands.Lay(0, new[] { Job(0, Sukir, "resin", 1, 12) }), "once a day");
        Assert.IsFalse(asks.Hanging().Exists(a => HandAsks.PersonOf(a) >= 0), "never on the board");
        Assert.IsFalse(asks.hands.Give(Nek, "flax", now, now), "not taken yet");
        Assert.AreEqual((true, Nek), (Does(Ann).done, HandAsks.PersonOf(asks.hands.all[0])));
        Assert.AreEqual(Ann, asks.TakerOf(asks.hands.all[0]));
        Assert.IsTrue(Does(Ann).done);
        Assert.AreEqual(AskState.Offered, asks.hands.all[0].state);
        Assert.IsTrue(Does(Bo).done);
        Assert.IsFalse(asks.hands.Give(Sukir, "flax", now, now), "another's hand");
        Assert.IsFalse(asks.hands.Give(Nek, "resin", now, now), "another thing");
        for (int k = 0; k < 2; k++)
        {
            Assert.IsTrue(asks.hands.Give(Nek, "flax", now, now));
            Kept();
        }
        Assert.IsFalse(asks.hands.Give(Nek, "flax", now, now), "she has what she asked for");
        Assert.AreEqual(flax + 2, asks.Home.chest.Has("flax"));
        village = asks.Home.chest.coins;
        var paid = Does(Ann);
        Assert.AreEqual((true, 16, Nek), (paid.done, paid.coins, paid.person));
        Assert.AreEqual((16, 0, village, 1), (asks.Purse(Ann).coins, asks.hands.Purse(Nek).coins, asks.Home.chest.coins, asks.jobs));
        Assert.IsFalse(Does(Ann).done, "paid once");
        Assert.AreEqual(1, asks.journal.Standing(HomeSea.Home));
    }

    [Test]
    public void NothingIsPromisedThatIsNotInThePurseAndNothingHomeCannotSpare()
    {
        var asks = Begun();
        long coins = asks.Coins;
        int spare = asks.Unpromised;
        asks.hands.Lay(0, new[] { Job(0, Nek, "flax", 1, spare + 1), Job(0, Sukir, "resin", 1, 12), Job(0, Sukir, "torch", 1, 4) });
        Assert.AreEqual(1, asks.hands.all.Count, "one they cannot pay, and one person asks one thing at a time");
        Assert.AreEqual((12, 0), (asks.hands.Purse(Sukir).coins, asks.hands.Purse(Nek).coins));
        Assert.GreaterOrEqual(asks.Unpromised, 0);
        Assert.AreEqual(coins, asks.Coins);
    }

    [Test]
    public void OneNotTakenGoesWithTheDayAndOneTakenStaysUntilItsTime()
    {
        var asks = Begun();
        asks.hands.Lay(0, new[] { Job(0, Nek, "flax", 1, 8, 3.0), Job(0, Sukir, "resin", 1, 12, 2.0) });
        asks.hands.Take(asks.hands.Of(Nek), Ann, At(0));
        asks.Advance(At(1));
        asks.hands.Lay(1, new[] { Job(1, Nek, "torch", 1, 4), Job(1, 7, "coconut", 1, 3) });
        CollectionAssert.AreEquivalent(new[] { "hand/0/5", "hand/1/7" }, asks.hands.all.Select(a => a.id));
        Assert.AreEqual(12, asks.hands.Purse(Sukir).coins, "his coins stay his");
        asks = Reread(asks, false);
        Assert.IsTrue(asks.hands.Give(Nek, "flax", At(2), At(2)));
        Assert.AreEqual(8, asks.hands.Pay(asks.hands.Of(Nek), Bo));
        asks.hands.Take(asks.hands.Of(7), Ann, At(1));
        asks.Advance(At(4));
        Assert.IsNull(asks.hands.Of(7), "its time is out");
        Assert.IsFalse(asks.hands.Give(7, "coconut", At(4), At(4)));
    }

    [Test]
    public void ASpoiledFishIsNotTakenAndATorchGoesIntoNoStore()
    {
        var asks = Begun();
        asks.hands.Lay(0, new[] { Job(0, 2, "fish", 1, 8), Job(0, Nek, "torch", 1, 4) });
        foreach (var a in asks.hands.all.ToList()) asks.hands.Take(a, Ann, At(0));
        Assert.IsFalse(asks.hands.Give(2, "fish", At(0) - Goods.FreshFishMinutes * 60.0 - 60.0, At(0)));
        Assert.IsTrue(asks.hands.Give(2, "fish", At(0), At(0)));
        Assert.IsTrue(asks.hands.Give(Nek, "torch", At(0), At(0)));
        Assert.AreEqual(0, asks.Home.chest.Has("torch"));
    }

    [Test]
    public void AGiftIsAHandfulIntoTheirPurseAndIsWhatTheyPayFrom()
    {
        var asks = Begun();
        long coins = asks.Coins;
        asks.Home.chest.MoveCoins(asks.Purse(Ann), 130, "handed out");
        var did = TradeRound.Do(asks, new TradeDeed(TradeAct.Gift, 0, "", Nek, 0, 0, 0), Ann, At(0));
        Assert.AreEqual((true, 100, 30, 100), (did.done, did.coins, asks.Purse(Ann).coins, asks.hands.Purse(Nek).coins));
        int village = asks.Home.chest.coins;
        asks.hands.Lay(0, new[] { Job(0, Nek, "flax", 1, 8) });
        Assert.AreEqual(village, asks.Home.chest.coins, "she has it already");
        Assert.AreEqual(coins, Reread(asks, true).Coins);
    }

    [Test]
    public void ItsDaysAreCountedFromTheHandThatTakesItAndNotAgainFromEach()
    {
        var asks = Begun();
        var job = Job(0, Nek, "flax", 1, 8, 3.0);
        asks.hands.Lay(0, new[] { job });
        double lasts = 3.0 * AskPace.Default.DaySeconds;
        Assert.IsTrue(asks.hands.Take(job, Ann, At(2)));
        Assert.AreEqual(At(2) + lasts, job.until, 1.0);
        asks.hands.GiveUp(job);
        Assert.IsTrue(asks.hands.Take(job, Bo, At(3)));
        Assert.AreEqual(At(3) + lasts, job.until, 1.0);
        Assert.IsFalse(asks.hands.Give(Nek, "flax", At(3), job.until + 1.0));
    }

    [Test]
    public void AJobIsDoneWhateverNumberTheTalkHasForTheirVillage()
    {
        var asks = Begun();
        var job = Job(0, Nek, "torch", 1, 4);
        job.steps[0].where = job.giver = 0;
        Assert.IsTrue(asks.hands.Lay(0, new[] { job }));
        Assert.IsTrue(asks.hands.Take(job, "ann", At(0)));
        Assert.IsTrue(asks.hands.Give(Nek, "torch", At(0), At(0)));
        Assert.AreEqual(4, asks.hands.Pay(job, "ann"));
    }
}
