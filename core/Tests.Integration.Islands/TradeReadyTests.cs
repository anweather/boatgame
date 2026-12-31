// Home's board and stall stand without holding a picture (brief 638): a worker makes what they look like, the thread that draws is given one mesh a picture, each of them small, and what it still works out itself, the asks begun, the board laid, the offers and the tokens read, a purse or a chest made, is under two thousandths of a second a picture by .NET. What a worker made is what was made at once before.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using UnityEngine;

public class TradeReadyTests
{
    const int Seed = 1;
    const double MostMs = 2.0;

    HomeVillagePlan village;
    HomeSea sea;

    [OneTimeSetUp]
    public void AWorkerGoesThroughIt()
    {
        var home = IslandPlan.Home(Seed);
        var places = AskPlaces.Of(Seed, null);
        village = HomeVillageLaid.PlanOf(home);
        sea = HomeSea.Of(places);
        TradeFrame board = VillageTrade.Board(village), stall = VillageTrade.Stall(village);
        System.Threading.Tasks.Task.Run(() => TradeReady.GoneThrough(Seed, HomeSea.Of(places), stall, VillageTrade.Laid(village, stall, TradePlaces.Trading), board, VillageTrade.Laid(village, board, TradePlaces.Giving))).Wait();
    }

    static double Ms(Action work)
    {
        const string Part = "a part timed by a test";
        Cost.CountThisThread();
        double Spent() => Cost.SpentSince(Array.Empty<long>(), name => name == Part);
        double before = Spent();
        using (Cost.Of(Part)) work();
        return Spent() - before;
    }

    static double LeastMs(Action work)
    {
        double least = double.MaxValue;
        for (int k = 0; k < 7; k++) least = Math.Min(least, Ms(work));
        return least;
    }

    KitMesh Board(CrewAsks asks)
    {
        TradeFrame board = VillageTrade.Board(village), stall = VillageTrade.Stall(village);
        var trading = VillageTrade.Laid(village, stall, TradePlaces.Trading);
        return TradeShapes.Things(stall, asks.stall.ForSale(), 0, trading, new[] { (12, trading.middle) }, board, asks.Hanging().ConvertAll(a => (asks.Token(a, 600.0), (string)null)), 5, new List<(string, Vector3, float)>());
    }

    [Test]
    public void TheThreadThatDrawsTakesOneSmallMeshAPictureForAllThingsTogether()
    {
        var asks = new CrewAsks(Seed, sea);
        asks.Advance(600.0);
        var pictures = new KitComing.Pictures();
        KitComing one = new(pictures), other = new(pictures);
        one.Ask(() => Board(asks));
        other.Ask(() => TradeShapes.Heaps(new[] { (1, 7, Vector3.zero), (2, 31, Vector3.right) }));
        int meshes = 0;
        for (int picture = 1000; !one.Whole || !other.Whole; picture++)
        {
            var took = new[] { one.Next(picture), other.Next(picture) }.Where(g => g != null).ToList();
            Assert.That(took.Count, Is.LessThanOrEqualTo(1));
            foreach (var g in took)
            {
                meshes++;
                Assert.That(HandedOver.Ms(g.skins.Sum(k => k.vertices.Count * 32L + k.triangles.Count * 4L)), Is.LessThan(0.1), g.Look);
            }
            if (took.Count == 0) Thread.Sleep(1);
            Assert.That(picture, Is.LessThan(60000));
        }
        Assert.That(meshes, Is.EqualTo(KitComing.Made(() => Board(asks)).Count + KitComing.Made(() => TradeShapes.Heaps(new[] { (1, 7, Vector3.zero), (2, 31, Vector3.right) })).Count));
    }

    [Test]
    public void OfManyAskingsTheNewestIsMadeAndWhatStoodStaysTillItIsWhole()
    {
        var made = new List<int>();
        var coming = new KitComing(new KitComing.Pictures());
        KitMesh Of(int which)
        {
            lock (made) made.Add(which);
            return TradeShapes.Heaps(new[] { (which, which, Vector3.zero) });
        }
        coming.Ask(() => Of(1));
        int picture = 200000;
        coming.Next(picture++);
        for (int k = 2; k <= 9; k++)
        {
            int which = k;
            coming.Ask(() => Of(which));
        }
        for (int wholes = 0; wholes < 2; picture++)
        {
            coming.Next(picture);
            Thread.Sleep(1);
            if (!coming.Whole) continue;
            wholes++;
            coming.Taken();
        }
        Assert.That(made, Is.EqualTo(new[] { 1, 9 }));
        Assert.That(coming.Waits, Is.False);
    }

    [Test]
    public void WhatIsStillWorkedOutWhileDrawingIsUnderTwoThousandths()
    {
        var purse = new (string what, Action<KitRecipe> make)[]
        {
            ("the chest", r => PurseThings.Chest(r, 0, false, CityLooks.WornPlank, CityLooks.Drift)),
            ("the chest open and full", r => PurseThings.Chest(r, 260, true, CityLooks.WornPlank, CityLooks.Drift)),
            ("a purse", r => PurseThings.Purse(r, 2)),
            ("a palm of coins", r => PurseThings.Palm(r, 30)),
        };
        var took = new List<(string what, double ms)>();
        foreach (var (what, make) in purse) took.Add((what, LeastMs(() => KitComing.Made(() => TradeShapes.One(what, make)))));
        var asks = new CrewAsks(Seed, sea);
        asks.Advance(600.0);
        took.Add(("the asks begun and the board laid", LeastMs(() => new CrewAsks(Seed, sea).Advance(600.0))));
        took.Add(("the board and the stall read", LeastMs(() => { asks.stall.ForSale(); asks.Hanging().ConvertAll(a => asks.Token(a, 600.0)); })));
        took.Add(("the asks written for the friends", LeastMs(() => AsksSaved.Into(asks, new System.Text.StringBuilder(), true))));
        took.Add(("a token in a palm", LeastMs(() => KitComing.Made(() => TradeShapes.One("a token", r => TradeThings.InAPalm(r, asks.Token(asks.Hanging()[0], 600.0)))))));
        foreach (var (what, ms) in took) TestContext.Out.WriteLine($"{what}: {ms:0.00} ms");
        foreach (var (what, ms) in took) Assert.That(ms, Is.LessThan(MostMs), what);
    }
}
