// Two villages with a board each (#1728; VillageAsks, Parcels, HomeSea, AsksSaved): each lays its own within what its own chest can spare, for thirty days on five seeds, and asks for nothing no hand can bring; a parcel is taken at one board, given on the other's mat and paid there once out of the chest that sent it, both ways, alone and as a friend reads it, before and after a load; laid back or owned up to nothing is lost but the parcel; a token is closed on at its own board only; a text from before the second board lays it anew; the stall there leaves its asks' coins alone; and a world with one village has the boards it had.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TwoBoardsTests
{
    const string Ann = "ann", Bo = "bo";
    const int Days = 30, Home = HomeSea.Home, Near = AskPlaces.Near;

    public static HomeSea SeaOf(int seed)
    {
        var places = AskPlaces.Of(seed, HomeBoardTests.FlaxGrows).FindAll(p => p.key != Near);
        places.Add(new AskPlace(Near, IslandPlan.NearIsleCentre, new[] { AskPlaces.FlaxGood }, new[] { AskPlaces.FishGood }, 0, true));
        return new HomeSea(places);
    }

    static double At(int day, double minutes = 1.0) => HomeBoardTests.At(day, minutes);

    static CrewAsks Begun(int seed = 1, int day = 0)
    {
        var asks = new CrewAsks(seed, SeaOf(seed));
        asks.OpenNear();
        asks.Advance(At(day));
        return asks;
    }

    static Ask ParcelOf(CrewAsks asks, int from) => asks.AsksOf(from).board.Single(Parcels.Is);

    static CrewAsks Reread(CrewAsks asks, bool friend)
    {
        string text = AsksSaved.Write(asks, friend);
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(text, asks.worldSeed, asks.sea, out var back));
        Assert.AreEqual(text, AsksSaved.Write(back, friend));
        return back;
    }

    static TradeDone Closes(CrewAsks asks, int place, string id, string who, double now, bool parcel = false) => TradeRound.Do(asks, new TradeDeed(TradeAct.Token, place, id, 0, 0, 0, 0), who, now, parcel);

    [Test]
    public void EachVillageLaysABoardOfItsOwnThatItCanPayAndHandsCanDo([NUnit.Framework.Range(1, 5)] int seed)
    {
        var asks = new CrewAsks(seed, SeaOf(seed));
        asks.OpenNear();
        var parcels = new Dictionary<int, int> { [Home] = 0, [Near] = 0 };
        int coconuts = 0;
        for (int day = 0; day < Days; day++)
        {
            asks.Advance(At(day));
            foreach (var village in asks.villages.Values)
            {
                string board = $"seed {seed} day {day} place {village.place}: {string.Join(" | ", village.board)}";
                Assert.That(village.board.Count, Is.InRange(2, 6), board);
                Assert.LessOrEqual(village.board.Sum(a => a.reward.coins), asks.economy.Spare(village.Village), board);
                foreach (var a in village.board)
                {
                    var wanted = a.steps.Single();
                    Assert.AreEqual(village.place, a.giver, board);
                    Assert.AreEqual(Parcels.Is(a) ? village.place == Home ? Near : Home : village.place, wanted.where, board);
                    CollectionAssert.Contains(new[] { AskPlaces.CoconutGood, AskPlaces.FishGood, AskPlaces.FlaxGood, AskPlaces.ResinGood, Parcels.Good }, wanted.what, board);
                    Assert.Greater(a.reward.coins, 0, board);
                    if (Parcels.Is(a)) parcels[village.place]++;
                    if (village.place == Near && wanted.what == AskPlaces.CoconutGood) coconuts++;
                }
            }
        }
        Assert.Greater(parcels[Home], Days / 2);
        Assert.Greater(parcels[Near], Days / 2);
        Assert.Greater(coconuts, 5, "the village with no coconuts asks for some");
    }

    [Test]
    public void WhileNobodyIsAtHomeItsBoardIsBareAndNoParcelIsAskedForUntilTheyAreBack()
    {
        var asks = Begun();
        Assert.IsNotEmpty(asks.board);
        asks.still = true;
        Assert.IsEmpty(asks.board);
        for (int day = 1; day < 8; day++)
        {
            asks.Advance(At(day));
            Assert.IsEmpty(asks.board, $"day {day}");
            Assert.IsNotEmpty(asks.AsksOf(Near).board, $"day {day}");
            Assert.IsFalse(asks.AsksOf(Near).board.Exists(Parcels.Is), $"day {day}");
        }
        asks.still = false;
        asks.Advance(At(8));
        Assert.IsNotEmpty(asks.board);
    }

    [Test]
    public void AParcelIsTakenAtOneBoardAndPaidOnceAtTheOther([Values(Home, Near)] int from, [Values] bool loadedBetween, [Values] bool friend)
    {
        int to = from == Home ? Near : Home;
        var asks = Begun();
        long coins = asks.Coins;
        string id = ParcelOf(asks, from).id;
        int pay = ParcelOf(asks, from).reward.coins, chest = asks.AsksOf(from).Village.chest.coins, others = asks.AsksOf(to).Village.chest.coins;
        double now = At(0);
        void Kept()
        {
            Assert.AreEqual(coins, asks.Coins);
            if (loadedBetween) asks = Reread(asks, friend);
        }
        Assert.IsFalse(Closes(asks, to, id, Ann, now).done, "it hangs on the other board");
        var took = Closes(asks, from, id, Ann, now);
        Assert.AreEqual((true, Parcels.Good), (took.done, took.inHand));
        Kept();
        Assert.IsTrue(asks.AsksOf(from).Hanging().Exists(a => a.id == id));
        Assert.IsFalse(asks.AsksOf(to).Hanging().Exists(a => a.id == id));
        Assert.IsFalse(asks.AsksOf(from).Wants(Parcels.Good, now));
        Assert.AreEqual(id, asks.AsksOf(to).ParcelComing(now).id);
        now = At(1);
        asks.Advance(now);
        Kept();
        Assert.IsFalse(asks.AsksOf(from).board.Exists(Parcels.Is), "one on its way at a time");
        chest = asks.AsksOf(from).Village.chest.coins;
        Assert.IsTrue(asks.AsksOf(to).Give(Parcels.Good, now, now, Vector3.one, 0f));
        Kept();
        Assert.AreEqual(0, asks.AsksOf(to).Village.chest.Has(Parcels.Good), "it is somebody's, not the village's");
        Assert.AreEqual(Parcels.Good, asks.AsksOf(to).given.Single().good);
        Assert.IsFalse(asks.AsksOf(from).Hanging().Exists(a => a.id == id));
        Assert.IsTrue(asks.AsksOf(to).Hanging().Exists(a => a.id == id), "its pay lies where it came");
        Assert.AreEqual(-1, asks.Collect(asks.Find(id), Bo, from));
        Assert.IsFalse(Closes(asks, from, id, Bo, now).done);
        var paid = Closes(asks, to, id, Bo, now);
        Kept();
        Assert.AreEqual((true, pay), (paid.done, paid.coins));
        Assert.AreEqual((pay, chest - pay, others, 1), (asks.Purse(Bo).coins, asks.AsksOf(from).Village.chest.coins, asks.AsksOf(to).Village.chest.coins, asks.jobs));
        Assert.IsFalse(Closes(asks, to, id, Ann, now).done, "paid once");
        Assert.AreEqual(1, asks.journal.Standing(from));
    }

    [Test]
    public void AParcelLaidBackHangsAgainAndALostOneIsOwnedUpToAndHeldAgainstNobody()
    {
        var asks = Begun();
        var village = asks.AsksOf(Home);
        var a = ParcelOf(asks, Home);
        int spare = village.Unpromised;
        Closes(asks, Home, a.id, Ann, At(0));
        Assert.AreSame(a, village.ParcelSent);
        Assert.IsTrue(asks.GiveUp(village.ParcelSent));
        Assert.AreEqual(AskState.Offered, a.state);
        Closes(asks, Home, a.id, Ann, At(0));
        var back = Closes(asks, Home, a.id, Ann, At(0), true);
        Assert.AreEqual((true, true, AskState.Offered), (back.done, back.tookBack, a.state));
        Closes(asks, Home, a.id, Bo, At(0));
        var lost = Closes(asks, Home, a.id, Bo, At(0));
        Assert.AreEqual((true, 0, AskState.Failed), (lost.done, lost.coins, a.state));
        Assert.IsFalse(village.Hanging().Contains(a));
        Assert.IsNull(asks.AsksOf(Near).ParcelComing(At(0)));
        Assert.Greater(village.Unpromised, spare);
        Assert.AreEqual((0, 0), (asks.journal.Standing(Home), asks.Purse(Bo).coins));
        asks = Reread(asks, false);
        asks.Advance(At(1));
        Assert.IsTrue(asks.AsksOf(Home).board.Exists(Parcels.Is), "and there is another the day after");
        Assert.AreEqual(0, asks.journal.Standing(Home));
    }

    [Test]
    public void AJobOfTheOtherVillagesIsDoneOnItsOwnMatAndPaidFromItsOwnChest([Values] bool loadedBetween)
    {
        var asks = Begun(1, 1);
        var a = asks.AsksOf(Near).board.First(x => x.archetype == FetchAsk.Kind && x.steps[0].what == AskPlaces.CoconutGood);
        string id = a.id;
        int need = a.steps[0].need, pay = a.reward.coins, home = asks.Home.chest.coins, near = asks.AsksOf(Near).Village.chest.coins;
        Assert.IsTrue(Closes(asks, Near, id, Ann, At(1)).done);
        for (int k = 0; k < need; k++)
        {
            Assert.IsFalse(asks.HomesAsks.Give(AskPlaces.CoconutGood, At(1), At(1), Vector3.zero, 0f), "nothing home wants");
            Assert.IsTrue(asks.AsksOf(Near).Give(AskPlaces.CoconutGood, At(1), At(1), Vector3.zero, 0f));
            if (loadedBetween) asks = Reread(asks, true);
        }
        Assert.AreEqual(need, asks.AsksOf(Near).Village.Stock(AskPlaces.CoconutGood));
        Assert.AreEqual(pay, Closes(asks, Near, id, Ann, At(1)).coins);
        Assert.AreEqual((home, near - pay), (asks.Home.chest.coins, asks.AsksOf(Near).Village.chest.coins));
        Assert.AreEqual(need, asks.AsksOf(Near).given.Count);
        asks.Advance(At(2));
        Assert.IsEmpty(asks.AsksOf(Near).given);
    }

    [Test]
    public void ATextFromBeforeTheSecondBoardLaysItAnewAndKeepsHomes()
    {
        var asks = Begun();
        asks.Take(ParcelOf(asks, Home), Ann, At(0));
        string home = string.Join("|", asks.board);
        var lines = AsksSaved.Write(asks).Split('\n').ToList();
        int board = lines.FindIndex(l => l.StartsWith("board "));
        lines.RemoveAt(board);
        for (int k = lines.Count - 1; k >= 0; k--)
            if (lines[k].StartsWith("ask ") && lines[k].Contains("'5%3A"))
                do lines.RemoveAt(k); while (k < lines.Count && (lines[k].StartsWith("step ") || lines[k].StartsWith("pays ")));
        string old = string.Join("\n", lines).Replace($"asks {AsksSaved.Version}", "asks 4");
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(old, 1, asks.sea, out var back));
        Assert.AreEqual(home, string.Join("|", back.board));
        Assert.IsEmpty(back.AsksOf(Near).board);
        Assert.IsTrue(back.Advance(At(0, 2)));
        Assert.IsNotEmpty(back.AsksOf(Near).board);
        Assert.AreEqual(home, string.Join("|", back.board));
        Assert.AreEqual(AsksSaved.Read.Newer, AsksSaved.Parse($"asks {AsksSaved.Version + 1}\n", 1, asks.sea, out _));
    }

    [Test]
    public void TheStallLeavesWhatTheAsksArePromised()
    {
        var asks = Begun();
        var village = asks.AsksOf(Near);
        var stall = asks.OpenNear();
        int owed = village.board.Sum(a => a.reward.coins);
        for (int k = 0; k < 400 && stall.stall.Answer("timber", 1) is { } offer; k++)
        {
            var hand = new Hoard(HoardKind.Purse);
            hand.Add("timber", 1);
            Assert.Greater(stall.stall.Sell(offer, hand, asks.Purse(Ann)), 0);
        }
        Assert.GreaterOrEqual(asks.economy.Spare(village.Village), owed);
        Assert.Less(village.Unpromised, Goods.Value("timber") * 4);
    }

    [Test]
    public void WithNobodyOverTheWaterThereIsNoParcelAndTheBoardIsAsItWas()
    {
        var sea = HomeBoardTests.SeaOf(1);
        var asks = new CrewAsks(1, sea);
        for (int day = 0; day < Days; day++)
        {
            asks.Advance(At(day));
            Assert.IsFalse(asks.board.Exists(Parcels.Is));
        }
        Assert.AreEqual(1, asks.villages.Count);
        Assert.IsTrue(SeaOf(1).Sighted(Near) && SeaOf(1).Peopled(Near));
        Assert.IsFalse(sea.Peopled(AskPlaces.Forest) || sea.Sighted(AskPlaces.Forest));
    }

    [Test]
    public void AParcelIsWetByRainOnlyWhereItLiesInTheOpen()
    {
        Assert.IsTrue(Parcels.RainWets(0.8f, false, false));
        Assert.IsFalse(Parcels.RainWets(0.8f, true, false), "under an arm");
        Assert.IsFalse(Parcels.RainWets(0.8f, false, true), "in the raft's shelter");
        Assert.IsFalse(Parcels.RainWets(0.1f, false, false));
    }
}
