// Which shore home sends a crew to (NextShore), on seeds 1 to 5: only home's own jobs until one of them is paid; then everything asked over the water in a day lies on one shore, never the one last been to; the first ones each to somewhere else and none nearer than the one before; the shore they were told of first, once; a parcel and a thing from the same isle together; what home has a week of not asked for; nothing far from a hand but from that shore; and all of it the same after a save.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class NextShoreTests
{
    const string Ann = "ann";
    const int Home = HomeSea.Home, Near = AskPlaces.Near;

    static double At(int day, double minutes = 1.0) => HomeBoardTests.At(day, minutes);

    static CrewAsks Begun(int seed)
    {
        var asks = new CrewAsks(seed, TwoBoardsTests.SeaOf(seed)) { eachToAnotherShore = true };
        asks.Advance(At(0));
        return asks;
    }

    static string What(Ask a) => a.steps[^1].what;

    static List<Ask> Far(CrewAsks asks) => asks.board.Where(a => asks.shore.OverTheWater(What(a))).ToList();

    static void Does(CrewAsks asks, Ask a, int day)
    {
        Assert.IsTrue(asks.Take(a, Ann, At(day)), a.ToString());
        int at = a.PaysAt;
        if (at == Near) asks.OpenNear();
        for (int k = 0; k < a.steps[0].need; k++) Assert.IsTrue(asks.AsksOf(at).Give(What(a), At(day), At(day), UnityEngine.Vector3.zero, 0f));
        Assert.Greater(asks.Collect(a, Ann, at), 0);
    }

    static CrewAsks Later(int seed)
    {
        var asks = Begun(seed);
        Does(asks, asks.board.First(a => a.archetype == "gather"), 0);
        asks.Advance(At(1));
        return asks;
    }

    static void TakesAParcel(CrewAsks asks) => Assert.IsTrue(asks.Take(asks.board.First(Parcels.Is), Ann, At(asks.day)));

    [Test]
    public void WhileAShoreNotWalkedIsToldOfNobodyIsSentToAnEmptyOneAgain([NUnit.Framework.Range(1, 5)] int seed)
    {
        var asks = Later(seed);
        bool waits = true;
        asks.shore.TaleWaits = () => waits;
        var been = new HashSet<int>();
        for (int day = 1; day < 14; day++)
        {
            asks.Advance(At(day));
            int today = asks.shore.today;
            if (today == NextShore.None) continue;
            Assert.IsTrue(asks.sea.Peopled(today) || been.Add(today), $"sent to {today} again on day {day}");
            asks.shore.sent[today] = day;
        }
        waits = false;
        bool again = false;
        for (int day = 14; day < 24; day++)
        {
            asks.Advance(At(day));
            again |= been.Contains(asks.shore.today);
            if (asks.shore.today != NextShore.None) asks.shore.sent[asks.shore.today] = day;
        }
        Assert.IsTrue(again || been.Count == 0, "with nothing told of the board sends them as before");
    }

    [Test]
    public void NothingIsAskedOverTheWaterUntilAJobIsDoneAtHome([NUnit.Framework.Range(1, 5)] int seed)
    {
        var asks = Begun(seed);
        for (int day = 0; day < 6; day++)
        {
            asks.Advance(At(day));
            Assert.IsEmpty(Far(asks), $"day {day}");
            Assert.IsNotEmpty(asks.board, $"day {day}");
            Assert.IsTrue(asks.board.All(a => What(a) != AskPlaces.FishGood || a.steps[0].need <= VillageAsks.FirstFish));
            CollectionAssert.IsSupersetOf(asks.NotFromAHand(), new[] { AskPlaces.FlaxGood, AskPlaces.ResinGood });
        }
        Does(asks, asks.board.First(a => a.archetype == "gather"), 5);
        var over = Far(asks);
        Assert.IsNotEmpty(over);
        Assert.IsTrue(over.All(a => asks.sea.GoodsOf(asks.shore.today).Contains(What(a)) || Parcels.Is(a)));
    }

    [Test]
    public void TheFirstPayAtHomeHangsOneOverTheWaterThatSameMoment([NUnit.Framework.Range(1, 5)] int seed)
    {
        var asks = Begun(seed);
        Does(asks, asks.board.First(a => a.archetype == "gather"), 0);
        var over = Far(asks);
        Assert.IsNotEmpty(over);
        Assert.AreEqual(asks.board.Count, asks.board.Select(a => a.id).Distinct().Count());
        Assert.LessOrEqual(asks.board.Sum(a => a.reward.coins), asks.economy.Spare(asks.Home));
        Assert.AreEqual(Near, asks.shore.today, "the village over the water first");
        CollectionAssert.AreEquivalent(new[] { Parcels.Good, AskPlaces.FlaxGood }, over.Select(What));
        int hung = asks.board.Count;
        Does(asks, over[0], 0);
        Assert.AreEqual(hung, asks.board.Count, "only the first pay hangs another");
    }

    [Test]
    public void TheFirstJobToAShoreWithNobodyOnItPaysTheWayThereAndBack([NUnit.Framework.Range(1, 5)] int seed)
    {
        var asks = Later(seed);
        TakesAParcel(asks);
        asks.Advance(At(2));
        int shore = asks.shore.today, way = asks.pace.Pays(asks.sea.KmBetween(Home, shore));
        Assert.AreNotEqual(Near, shore);
        Assert.Greater(Far(asks).Single().reward.coins, NextShore.ThereAndBack * way);
        asks.shore.Been(shore);
        Assert.AreEqual((1, NextShore.ThereAndBack), (asks.shore.Ways(shore), asks.shore.Ways(Near)));
    }

    [Test]
    public void AParcelPaysTheWayThereAndBackEveryTime([NUnit.Framework.Range(1, 5)] int seed)
    {
        var asks = Later(seed);
        int there = asks.pace.Pays(asks.sea.KmBetween(Home, Near));
        for (int day = 1, carried = 0; carried < 3; day++)
        {
            Assert.Less(day, 40);
            asks.Advance(At(day));
            if (asks.board.Find(Parcels.Is) is not { } parcel) { foreach (var a in Far(asks)) Does(asks, a, day); continue; }
            Assert.Greater(parcel.reward.coins, there, $"day {day}");
            Does(asks, parcel, day);
            carried++;
            asks.Purse(Ann).MoveCoins(asks.Home.chest, asks.Purse(Ann).coins);
        }
    }

    [Test]
    public void ACallAtTheVillageToSellDoesNotTakeItsTurn()
    {
        var asks = Later(1);
        asks.shore.Been(AskPlaces.Forest);
        asks.shore.Been(Near);
        CollectionAssert.AreEqual(new[] { AskPlaces.Forest }, asks.shore.sent.Keys);
        asks.Advance(At(2));
        Assert.AreEqual(Near, asks.shore.today);
        Assert.IsTrue(asks.board.Exists(Parcels.Is), "the parcel hangs until somebody takes it");
        TakesAParcel(asks);
        asks.Advance(At(3));
        Assert.AreNotEqual(Near, asks.shore.today);
    }

    [Test]
    public void AHomeShortOfCoinsPaysForWhatLiesOverTheWaterOutOfItsReserve([NUnit.Framework.Range(1, 5)] int seed)
    {
        var asks = Later(seed);
        int reserve = asks.economy.Reserve(asks.Home);
        asks.Home.chest.MoveCoins(new Hoard(HoardKind.Purse), asks.Home.chest.coins - reserve);
        Assert.AreEqual(0, asks.economy.Spare(asks.Home));
        asks.HomesAsks.day = -1;
        Assert.IsTrue(asks.HomesAsks.Turns(asks.day));
        CollectionAssert.IsNotEmpty(asks.board);
        Assert.IsTrue(asks.board.All(a => asks.shore.OverTheWater(What(a))), "its own shore's jobs wait");
        Assert.LessOrEqual(asks.board.Sum(a => a.reward.coins), reserve, "it promises no more than it has");
        Assert.AreEqual(CrewAsks.ReserveMilli, asks.economy.reserveMilli);
        Assert.AreEqual(0, asks.Unpromised);
    }

    [Test]
    public void EachJobOverTheWaterIsToAnotherShoreAndTheFirstEachNoNearerThanTheLast([NUnit.Framework.Range(1, 5)] int seed)
    {
        var asks = Later(seed);
        var been = new List<int>();
        for (int day = 1; been.Count < 8 && day < 80; day += 3)
        {
            asks.Advance(At(day));
            var far = Far(asks);
            if (far.Count == 0) continue;
            int shore = asks.shore.today;
            if (been.Count > 0) Assert.AreNotEqual(been[^1], shore, $"seed {seed}: {string.Join(" ", been)}");
            foreach (var a in far) Assert.IsTrue(Parcels.Is(a) ? shore == Near : asks.sea.GoodsOf(shore).Contains(What(a)), $"{a} and the shore is {shore}");
            foreach (var a in far) Does(asks, a, day);
            Assert.AreEqual(day, asks.shore.sent[shore]);
            been.Add(shore);
            asks.Purse(Ann).MoveCoins(asks.Home.chest, asks.Purse(Ann).coins);
        }
        Assert.GreaterOrEqual(been.Count, 8, string.Join(" ", been));
        int all = been.Distinct().Count();
        Assert.GreaterOrEqual(all, 2);
        for (int k = all; k < been.Count - 1; k++) Assert.IsTrue(been[k] == Near || been[k + 1] == Near, $"the village every second time: {string.Join(" ", been)}");
        Assert.AreEqual(all, been.Take(all).Distinct().Count(), $"each has its turn before any has another: {string.Join(" ", been)}");
        Assert.AreEqual(Near, been[0]);
        for (int k = 2; k < all; k++) Assert.LessOrEqual(asks.sea.KmBetween(Home, been[k - 1]), asks.sea.KmBetween(Home, been[k]));
    }

    [Test]
    public void TheVillageOverTheWaterFirstThenTheShoreTheyAreToldOfOnce()
    {
        var asks = Later(1);
        Assert.AreEqual(Near, asks.shore.today);
        CollectionAssert.AreEquivalent(new[] { AskPlaces.FlaxGood, Parcels.Good }, Far(asks).Select(What).Distinct(), "a thing from there and a parcel to there: one way for two");
        Assert.IsFalse(asks.NotFromAHand().Contains(AskPlaces.FlaxGood), "and somebody may ask for more of it from a hand");
        TakesAParcel(asks);
        asks.Advance(At(3));
        int nearest = asks.shore.today, farther = asks.sea.Near(Home, 99).First(p => p != nearest && p != Near && asks.sea.GoodsOf(p).Length > 0);
        asks.shore.Told = () => farther;
        asks.Advance(At(3, 10));
        Assert.AreEqual(nearest, asks.shore.today, "a day keeps its shore");
        asks.Advance(At(4));
        Assert.AreEqual(farther, asks.shore.today);
        asks.shore.Been(farther);
        asks.Advance(At(5));
        Assert.AreEqual(nearest, asks.shore.today);
        asks.shore.Told = () => AskPlaces.Wreck;
        asks.Advance(At(6));
        Assert.AreNotEqual(AskPlaces.Wreck, asks.shore.today, "nothing is to be had there");
    }

    [Test]
    public void WhatHomeHasAWeekOfIsNotAskedFor()
    {
        var asks = Later(1);
        foreach (int shore in asks.sea.Near(Home, 99)) asks.shore.Been(shore);
        Does(asks, asks.board.First(Parcels.Is), 1);
        asks.shore.sent[AskPlaces.Forest]++;
        foreach (string good in new[] { AskPlaces.FlaxGood, AskPlaces.ResinGood }) asks.Home.chest.Add(good, 60);
        asks.Advance(At(3));
        Assert.IsTrue(asks.shore.Enough(AskPlaces.ResinGood) && asks.shore.Enough(AskPlaces.FlaxGood));
        CollectionAssert.AreEqual(new[] { Parcels.Good }, Far(asks).Select(What));
        CollectionAssert.IsSupersetOf(asks.NotFromAHand(), new[] { AskPlaces.FlaxGood, AskPlaces.ResinGood });
    }

    [Test]
    public void WhereThereIsOnlyOneShoreItRestsBetween()
    {
        var places = AskPlaces.Of(1, null).Where(p => p.key is AskPlaces.Home or AskPlaces.Forest).ToList();
        var asks = new CrewAsks(1, new HomeSea(places)) { eachToAnotherShore = true };
        asks.Advance(At(0));
        Does(asks, asks.board.First(a => a.archetype == "gather"), 0);
        asks.Advance(At(1));
        Assert.AreEqual(AskPlaces.Forest, asks.shore.today);
        Does(asks, Far(asks).Single(), 1);
        for (int day = 2; day < 1 + NextShore.Rests; day++)
        {
            asks.Advance(At(day));
            Assert.AreEqual(NextShore.None, asks.shore.today, $"day {day}");
        }
        asks.Advance(At(1 + NextShore.Rests));
        Assert.AreEqual(AskPlaces.Forest, asks.shore.today);
    }

    [Test]
    public void ItIsTheSameAfterASaveAndAFriendHasItToo([Values] bool friend)
    {
        var asks = Later(1);
        foreach (var a in Far(asks)) Does(asks, a, 1);
        asks.Advance(At(4));
        string text = AsksSaved.Write(asks, friend);
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(text, 1, asks.sea, out var back));
        Assert.AreEqual(text, AsksSaved.Write(back, friend));
        back.eachToAnotherShore = true;
        Assert.AreEqual(asks.shore.today, back.shore.today);
        CollectionAssert.AreEqual(asks.shore.sent, back.shore.sent);
        foreach (var both in new[] { asks, back }) both.Advance(At(5));
        Assert.AreEqual(string.Join("|", asks.board), string.Join("|", back.board));
    }

    [Test]
    public void OffItIsTheBoardAsItWas()
    {
        var asks = new CrewAsks(1, TwoBoardsTests.SeaOf(1));
        asks.Advance(At(0));
        Assert.IsNotEmpty(Far(asks));
        Assert.AreEqual(NextShore.None, asks.shore.today);
        CollectionAssert.AreEquivalent(asks.Hanging().SelectMany(a => a.steps).Select(s => s.what).Distinct(), asks.NotFromAHand());
        StringAssert.DoesNotContain("\nsent ", AsksSaved.Write(asks));
    }
}
