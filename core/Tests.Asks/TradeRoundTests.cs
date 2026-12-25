// A hand's deeds at the board, the stall and a heap of coins as the host does them (#1560, #1564): taken, given up, taken, done, paid once; what is laid is the village's and lies there for the day; two hands on one answer make one trade; too few coins take nothing; the raft's rack after two jobs, its shelter only with six flax on the mat, each once; the near stall by the same few lines; the whole written to a friend and to a save and read back; the coins the same at every step; and the gull, seen coming, once a day.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TradeRoundTests
{
    const string Ann = "ann", Bo = "bo";

    static double At(int day, double minutes = 1.0) => HomeBoardTests.At(day, minutes);

    static CrewAsks Begun(int day = 0, bool raft = false)
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1)) { givesTheRaft = raft };
        for (int d = 0; d <= day; d++) asks.Advance(At(d));
        return asks;
    }

    static TradeDeed Token(Ask a) => new(TradeAct.Token, HomeSea.Home, a.id, 0, 0, 0, 0);

    static void Lend(CrewAsks asks, string player, int coins) => asks.Home.chest.MoveCoins(asks.Purse(player), coins, "handed out");

    static CrewAsks Reread(CrewAsks asks, bool friend)
    {
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(AsksSaved.Write(asks, friend), 1, asks.sea, out var back));
        back.givesTheRaft = asks.givesTheRaft;
        Assert.AreEqual(AsksSaved.Write(asks, friend), AsksSaved.Write(back, friend));
        Assert.AreEqual(asks.Coins, back.Coins);
        return back;
    }

    [Test]
    public void ATokenIsTakenGivenUpTakenDoneAndPaidOnce([Values] bool savedBetween)
    {
        var asks = Begun(0, true);
        long coins = asks.Coins;
        double now = At(0);
        var id = CrewAsksTests.OfKind(asks, "gather").id;
        TradeDone Closes(string player)
        {
            var did = TradeRound.Do(asks, Token(asks.Find(id)), player, now);
            Assert.AreEqual(coins, asks.Coins);
            if (savedBetween) asks = Reread(asks, false);
            return did;
        }
        Assert.IsTrue(Closes(Ann).done);
        Assert.AreEqual((AskState.Taken, Ann), (asks.Find(id).state, asks.TakerOf(asks.Find(id))));
        Assert.IsTrue(Closes(Bo).done);
        Assert.AreEqual(AskState.Offered, asks.Find(id).state);
        Assert.IsTrue(Closes(Ann).done);
        int need = asks.Find(id).steps[0].need, pay = asks.Find(id).reward.coins;
        for (int k = 0; k < need; k++)
        {
            Assert.IsTrue(asks.HomesAsks.Wants("coconut", now));
            Assert.IsTrue(asks.Give("coconut", now, now, new Vector3(k, 1f, 2f), 30f));
            if (savedBetween) asks = Reread(asks, true);
        }
        Assert.IsFalse(asks.HomesAsks.Wants("coconut", now), "one more just lies there");
        Assert.AreEqual(need, asks.HomesAsks.given.Count);
        var paid = Closes(Bo);
        Assert.AreEqual((pay, RaftEarned.MatGood), (paid.coins, paid.handed));
        Assert.AreEqual((pay, 0, 1), (asks.Purse(Bo).coins, asks.Purse(Ann).coins, asks.jobs));
        Assert.IsFalse(Closes(Bo).done);
        asks.Advance(At(1));
        Assert.IsEmpty(asks.HomesAsks.given, "taken in as the day turns");
    }

    [Test]
    public void TwoHandsClosingAtOnceTenTimesMakeTenTrades()
    {
        var asks = Begun(3);
        long coins = asks.Coins;
        int trades = 0, paid = 0;
        for (int k = 0; k < 10; k++)
        {
            double now = At(3 + k);
            asks.Advance(now);
            asks.stall.Lay(100 + k, "flax", now);
            var answer = asks.stall.Answers(now).Single();
            var deed = TradeDeed.Of(TradeAct.Sell, HomeSea.Home, answer, 1);
            foreach (string player in new[] { Ann, Bo })
            {
                var did = TradeRound.Do(asks, deed, player, now);
                if (!did.done) continue;
                trades++;
                paid += did.coins;
                CollectionAssert.AreEqual(new[] { 100 + k }, did.gone);
            }
            Assert.AreEqual(coins, asks.Coins);
        }
        Assert.AreEqual(10, trades);
        Assert.AreEqual((paid, 0), (asks.Purse(Ann).coins, asks.Purse(Bo).coins));
    }

    [Test]
    public void TooFewCoinsTakeNothingAndTheThingTakenBackTakesTheAnswer()
    {
        var asks = Begun(3);
        var sail = asks.stall.ForSale()[0];
        Lend(asks, Ann, sail.coins - 1);
        Assert.IsFalse(TradeRound.Do(asks, TradeDeed.Of(TradeAct.Buy, HomeSea.Home, sail, 0), Ann, At(3)).done);
        Lend(asks, Ann, 1);
        var did = TradeRound.Do(asks, TradeDeed.Of(TradeAct.Buy, HomeSea.Home, sail, 0), Ann, At(3));
        Assert.AreEqual((true, HomeStall.Sail, 0), (did.done, did.bought, asks.Purse(Ann).coins));
        asks.stall.Lay(7, "flax", At(3));
        Assert.AreEqual(1, asks.stall.Answers(At(3)).Count);
        asks.stall.TakeBack(7);
        Assert.IsEmpty(asks.stall.Answers(At(3)));
    }

    [Test]
    public void TheRackIsSoldAfterTwoJobsAndTheShelterForSixFlaxBesides()
    {
        var asks = Begun(0, true);
        long coins = asks.Coins;
        StallOffer Offer(string good) => asks.stall.ForSale().Find(o => o.good == good);
        Assert.IsNull(Offer(RaftEarned.RackGood).good);
        asks.jobs = RaftEarned.SoldAfterJobs;
        Lend(asks, Ann, 150);
        var rack = TradeDeed.Of(TradeAct.Buy, HomeSea.Home, Offer(RaftEarned.RackGood), 0);
        Assert.AreEqual(RaftEarned.RackGood, TradeRound.Do(asks, rack, Ann, At(0)).bought);
        Assert.IsFalse(TradeRound.Do(asks, rack, Ann, At(0)).done, "each once");
        Assert.IsFalse(asks.raft.Has(RaftEarned.Rack), "not hers until it is on her deck");
        Assert.IsTrue(asks.raft.Fit(RaftEarned.Rack));
        Assert.IsFalse(asks.raft.Fit(RaftEarned.Rack));
        var shelter = Offer(RaftEarned.ShelterGood);
        Assert.AreEqual((RaftEarned.ShelterPrice, "flax", RaftEarned.ShelterFlax), (shelter.coins, shelter.with, shelter.withCount));
        for (int k = 0; k < RaftEarned.ShelterFlax; k++)
        {
            Assert.IsFalse(TradeRound.Do(asks, TradeDeed.Of(TradeAct.Buy, HomeSea.Home, shelter, 0), Ann, At(0)).done);
            asks.stall.Lay(40 + k, "flax", At(0));
        }
        asks.stall.Lay(50, "flax", At(0));
        var did = TradeRound.Do(asks, TradeDeed.Of(TradeAct.Buy, HomeSea.Home, shelter, 0), Ann, At(0));
        Assert.AreEqual((true, 6, 1, 0), (did.done, did.gone.Count, asks.stall.Mat.Count, asks.Purse(Ann).coins));
        Assert.AreEqual(coins, asks.Coins);
        Assert.IsTrue(Reread(asks, false).raft.Has(RaftEarned.Rack));
    }

    [Test]
    public void TheOtherStepsAreEarnedAndNoneIsForNothing()
    {
        var raft = new RaftEarned();
        Assert.AreEqual(0, raft.Mask());
        Assert.IsFalse(raft.FishLanded(), "no lamp's pole to hang a line from");
        Assert.IsFalse(raft.Landed(5, false));
        Assert.IsTrue(raft.Landed(5, true));
        Assert.IsTrue(raft.Has(RaftEarned.Lamp));
        Assert.AreEqual(new[] { false, false, true, false }, Enumerable.Range(0, 4).Select(_ => raft.FishLanded()).ToArray());
        Assert.IsTrue(raft.Landed(5, true));
        Assert.IsTrue(raft.Has(RaftEarned.Post));
        Assert.AreEqual(RaftEarned.Count, RaftEarned.Ways.Length);
    }

    [Test]
    public void HomeLendsItsLampTheFirstDarkEveningAshoreAndOnlyOnce()
    {
        var raft = new RaftEarned();
        Assert.IsFalse(raft.AtHome(false), "not by day");
        Assert.IsTrue(raft.AtHome(true));
        Assert.IsTrue(raft.Has(RaftEarned.Lamp));
        Assert.IsFalse(raft.AtHome(true));
        Assert.IsFalse(raft.Landed(5, true), "nobody elsewhere hangs a second");
        Assert.AreEqual(0, raft.Landings(HomeSea.Home), "an evening at home is no landing a carver counts");
    }

    [Test]
    public void TheLampFoundAtTheCampIsHungByHandAndHomeLendsNoSecond()
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        asks.Advance(At(0));
        Assert.AreEqual(RaftEarned.Lamp, RaftEarned.StepOf(RaftEarned.LampGood));
        Assert.IsTrue(asks.raft.HangTheFound());
        Assert.IsTrue(asks.raft.Has(RaftEarned.Lamp) && asks.raft.lampFound);
        Assert.IsFalse(asks.raft.AtHome(true), "she fills it and lends none");
        Assert.IsTrue(Reread(asks, false).raft.lampFound, "a save keeps whose lamp it is");
        Assert.IsTrue(Reread(asks, true).raft.lampFound, "and a friend who joins hears it");
        var lent = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        lent.Advance(At(0));
        Assert.IsTrue(lent.raft.AtHome(true));
        Assert.IsFalse(lent.raft.HangTheFound(), "a pole holds one lamp");
        Assert.IsFalse(Reread(lent, false).raft.lampFound);
    }

    [Test]
    public void TheNearStallTradesByTheSameLines()
    {
        var asks = Begun();
        var near = asks.OpenNear();
        long coins = asks.Coins;
        Assert.AreSame(near, asks.OpenNear());
        CollectionAssert.AreEqual(new[] { "flax" }, near.ForSale().Select(o => o.good), "salt is no thing in a hand yet");
        near.Mat.Lay(1, "resin", At(0));
        near.Mat.Lay(2, "resin", At(0));
        var answer = near.Answers(At(0)).Single();
        Assert.AreEqual(2, answer.count);
        var did = TradeRound.Do(asks, TradeDeed.Of(TradeAct.Sell, NearStall.Place, answer, 0), Ann, At(0));
        Assert.AreEqual((2, answer.coins), (did.gone.Count, asks.Purse(Ann).coins));
        Assert.IsFalse(TradeRound.Do(asks, TradeDeed.Of(TradeAct.Sell, NearStall.Place, answer, 0), Bo, At(0)).done);
        Assert.AreEqual("flax", TradeRound.Do(asks, TradeDeed.Of(TradeAct.Buy, NearStall.Place, near.ForSale()[0], 0), Ann, At(0)).bought);
        Assert.AreEqual(coins, asks.Coins);
        Assert.IsTrue(Reread(asks, true).stalls.ContainsKey(NearStall.Place));
    }

    [Test]
    public void AFriendAloneAtTheNearIsleTradesThoughTheHostIsFarAway()
    {
        const float hostsWayOff = 7400f, friendsWayOff = 90f;
        Assert.IsTrue(TradePlaces.StandsNear(raisedHere: false, keeper: true, Mathf.Min(hostsWayOff, friendsWayOff)), "the host keeps the stall the friend stands at");
        Assert.IsFalse(TradePlaces.StandsNear(raisedHere: false, keeper: true, hostsWayOff));
        Assert.IsFalse(TradePlaces.StandsNear(raisedHere: false, keeper: false, friendsWayOff), "only who keeps the asks");
        Assert.IsTrue(TradePlaces.StandsNear(raisedHere: true, keeper: false, friendsWayOff));
        var asks = Begun();
        Assert.IsFalse(Reread(asks, true).stalls.ContainsKey(NearStall.Place), "until the host's stall stands a friend is told of none");
        Assert.IsTrue(TradeDeed.Of(TradeAct.Buy, NearStall.Place, asks.OpenNear().ForSale()[0], 0).NeedsItsStall, "with no stall standing at the host nothing is paid");
        Assert.IsFalse(new TradeDeed(TradeAct.Coins, 0, "", 3, 0, 0, 0).NeedsItsStall, "a heap on a beach has none");
    }

    [Test]
    public void AFriendSeesWhatLiesOnTheMatAndASaveDoesNotKeepIt()
    {
        var asks = Begun(3);
        asks.stall.Lay(12, "fish", At(3));
        var friend = Reread(asks, true);
        Assert.AreEqual(asks.stall.Answers(At(3)).Single(), friend.stall.Answers(At(3)).Single());
        Assert.AreEqual(0, Reread(asks, false).stall.Mat.Count);
    }

    [Test]
    public void HalfAPurseFallsWhereOneWashesUpAndIsPickedUpAgain()
    {
        var asks = Begun();
        Lend(asks, Ann, 57);
        long coins = asks.Coins;
        asks.hoards.WashedUp(Ann, new[] { Vector3.zero, Vector3.one, Vector3.up });
        asks = Reread(asks, false);
        Assert.AreEqual((28, 3), (asks.Purse(Ann).coins, asks.hoards.piles.Count));
        foreach (int number in asks.hoards.piles.Select(p => p.number).ToList())
            Assert.IsTrue(TradeRound.Do(asks, new TradeDeed(TradeAct.Coins, 0, "", number, 0, 0, 0), Ann, At(0)).done);
        Assert.AreEqual((57, coins), (asks.Purse(Ann).coins, asks.Coins));
    }

    [Test]
    public void ADeedIsOneShortTextAndABrokenOneIsNoDeed()
    {
        var deed = new TradeDeed(TradeAct.Sell, 1, "woven sail", 2, 48, 3, 1);
        Assert.IsTrue(TradeDeed.Open(deed.Pack(), out var back));
        Assert.AreEqual(deed, back);
        foreach (string broken in new[] { null, "", "99 1 1 1 1 0 x", "2 1 1 1 1 5 x", "2 1 one 1 1 0 x", "2 1" }) Assert.IsFalse(TradeDeed.Open(broken, out _), broken);
    }

    [Test]
    public void TheGullIsSeenComingAndNeverJumps([NUnit.Framework.Range(1, 5)] int seed)
    {
        var fish = new Vector3(0.1f, 0.1f, 1.6f);
        Vector3? was = null;
        var does = new List<GullDoes>();
        for (float t = -1f; t < 60f; t += 0.05f)
        {
            var g = GullTax.At(t, fish, true);
            if (does.Count == 0 || does[^1] != g.does) does.Add(g.does);
            if (g.does == GullDoes.Away) continue;
            if (was is { } w) Assert.Less((g.at - w).magnitude, 1.1f, $"at {t:0.00} s");
            was = g.at;
        }
        CollectionAssert.AreEqual(new[] { GullDoes.Away, GullDoes.Circles, GullDoes.Stoops, GullDoes.Stands, GullDoes.Leaves, GullDoes.Away }, does);
        Assert.Greater(GullTax.CirclesFor, 20f);
        for (int day = 0; day < 20; day++) Assert.That(GullTax.Hour(seed, day), Is.InRange(GullTax.FromHour, GullTax.ToHour));
    }

    [Test]
    public void TheCoinsThatAnswerLieOnTheMatAndUnderNothing()
    {
        for (int k = 0; k < 400; k++)
        {
            var mat = TradePlaces.Trading;
            var things = Enumerable.Range(0, 1 + k % 4).Select(j => mat.middle + new Vector3((Seeded.Unit(k, j, 1) - 0.5f) * mat.wide, 0.05f, (Seeded.Unit(k, j, 2) - 0.5f) * mat.deep)).ToList();
            var at = TradePlaces.AnswerAt(mat, things);
            Assert.IsTrue(mat.Holds(at, 0f), $"{at}");
            if (things.Count == 1) Assert.Greater(new Vector2(things[0].x - at.x, things[0].z - at.z).magnitude, 0.1f);
        }
    }
}
