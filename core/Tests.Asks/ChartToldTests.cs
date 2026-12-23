// The crew's chart told as deeds (#228): on a voyage past ten islands each is sighted once and its shore's hundredths come to what is drawn, a hundred when all of it is and never more, whatever order the eyes looked in; saved half way and read back the rest tells the same; a landing is reached each time, at home as anywhere; the chart held up is given once a holding; the places are numbered as home's asks number them; and a look costs next to nothing.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ChartToldTests
{
    const int Seed = 1, Islands = 10;
    const float See = 60000f;

    static List<Action<Chart, ChartDeeds>> Voyage()
    {
        var eyes = new List<Action<Chart, ChartDeeds>>();
        void Look(Vector2 from, float high) => eyes.Add((c, _) => c.Look(from, high, See));
        void Land(Vector2 at) => eyes.Add((c, d) =>
        {
            c.Landed(at);
            d.Landed(at);
        });
        var home = IslandPlan.Home(Seed);
        var at = IslandPlan.Wreck(Seed).centre;
        var been = new HashSet<long> { Chart.KeyOf(at) };
        var found = new List<IslandPlan>();
        Look(at, 3f);
        for (int k = 0; k <= Islands; k++)
        {
            var next = home;
            if (k > 0)
            {
                IslandPlan.Near(Seed, at, 20000f, found);
                next = found.Where(p => !been.Contains(Chart.KeyOf(p.centre)) && p.radius > 0f).OrderBy(p => World.Distance(p.centre, at)).First();
            }
            been.Add(Chart.KeyOf(next.centre));
            var shore = next.centre + (at - next.centre).normalized * next.radius;
            for (float t = 0f; t < 1f; t += 0.02f) Look(Vector2.Lerp(at, shore, t), 3f);
            Land(shore);
            if (k % 2 == 0) eyes.Add((c, _) => c.Walked(next.centre, next.peak));
            at = shore;
        }
        return eyes;
    }

    static List<Deed> Told(IEnumerable<Action<Chart, ChartDeeds>> eyes, Chart chart, ChartDeeds deeds)
    {
        var told = new List<Deed>();
        foreach (var eye in eyes)
        {
            eye(chart, deeds);
            told.AddRange(deeds.Look(told.Count));
        }
        return told;
    }

    static List<string> Sums(IEnumerable<Deed> deeds) => deeds.GroupBy(d => (d.kind, d.where)).Select(g => $"{g.Key.kind} {g.Key.where}: {g.Sum(d => d.count)}").OrderBy(s => s, StringComparer.Ordinal).ToList();

    [Test]
    public void EachIslandIsSightedOnceAndItsShoreComesToWhatIsDrawn()
    {
        var chart = new Chart(Seed);
        var deeds = new ChartDeeds(chart);
        var told = Told(Voyage(), chart, deeds);
        var sighted = told.Where(d => d.kind == DeedKind.Sighted).Select(d => d.where).ToList();
        CollectionAssert.AllItemsAreUnique(sighted);
        CollectionAssert.AreEquivalent(chart.islands.Keys.Select(deeds.PlaceOf), sighted);
        int whole = 0;
        foreach (var island in chart.islands.Values)
        {
            int hundredths = told.Where(d => d.kind == DeedKind.Charted && d.where == deeds.PlaceOf(island.key)).Sum(d => d.count);
            Assert.AreEqual(ChartDeeds.ShoreDrawn(island), hundredths);
            bool all = island.sides.All(s => s >= Charted.Aloft);
            Assert.AreEqual(all, hundredths == 100);
            Assert.LessOrEqual(hundredths, 100);
            if (all) whole++;
        }
        Assert.AreEqual(Islands + 1, told.Count(d => d.kind == DeedKind.Reached));
        TestContext.Out?.WriteLine($"{sighted.Count} islands sighted, {whole} drawn whole, {told.Count} deeds");
        Assert.GreaterOrEqual(whole, Islands / 2);
        Assert.Less(whole, sighted.Count);
        Assert.IsEmpty(deeds.Look(1.0), "nothing is told again");
    }

    [Test]
    public void TheSameInAnyOrderOfEyes([Values(1, 2, 3)] int shuffle)
    {
        var eyes = Voyage();
        var chart = new Chart(Seed);
        var other = new Chart(Seed);
        var shuffled = eyes.Select((eye, k) => (eye, k)).OrderBy(e => Seeded.Unit(shuffle, e.k, 5)).Select(e => e.eye);
        CollectionAssert.AreEqual(Sums(Told(eyes, chart, new ChartDeeds(chart))), Sums(Told(shuffled, other, new ChartDeeds(other))));
    }

    [Test]
    public void SavedHalfWayTheRestTellsTheSame()
    {
        var eyes = Voyage();
        int half = eyes.Count / 2;
        var chart = new Chart(Seed);
        var deeds = new ChartDeeds(chart);
        Told(eyes.Take(half), chart, deeds);
        ChartSaved.Parse(ChartSaved.Write(chart), Seed, null, out var back);
        var again = new ChartDeeds(back);
        Assert.IsEmpty(again.Look(0.0), "what the chart holds is not told again");
        CollectionAssert.AreEqual(Told(eyes.Skip(half), chart, deeds).Select(d => d.ToString()), Told(eyes.Skip(half), back, again).Select(d => d.ToString()));
        Assert.AreEqual(ChartSaved.Write(chart), ChartSaved.Write(back));
    }

    [Test]
    public void AnIslandGoneRoundComesToAHundred()
    {
        var forest = IslandPlan.Forest(Seed);
        var chart = new Chart(Seed);
        var deeds = new ChartDeeds(chart);
        int sum = 0;
        var steps = new List<int>();
        for (int k = 0; k < 64; k++)
        {
            float a = k * Mathf.PI / 32f;
            chart.Look(forest.centre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (chart.WidthOf(forest) * 0.5f + 1000f), 3f, See);
            int more = deeds.Look(k).Where(d => d.kind == DeedKind.Charted && d.where == HomePlaces.Forest).Sum(d => d.count);
            if (more > 0) steps.Add(more);
            sum += more;
        }
        TestContext.Out?.WriteLine($"the forest island gone round from 1 km off: {string.Join(" ", steps)}");
        Assert.AreEqual(100, sum);
        Assert.Greater(steps.Count, 3);
    }

    [Test]
    public void EveryLandingIsReachedAndHomeIsPlaceOne()
    {
        var home = IslandPlan.Home(Seed);
        var chart = new Chart(Seed);
        var deeds = new ChartDeeds(chart);
        for (int k = 0; k < 2; k++)
        {
            chart.Landed(home.DockHead);
            deeds.Landed(home.DockHead);
            Assert.AreEqual(HomeSea.Home, deeds.Look(k).Single(d => d.kind == DeedKind.Reached).where, $"landing {k + 1}");
        }
        deeds.Landed(home.centre + new Vector2(0f, 3000f));
        Assert.IsEmpty(deeds.Look(3.0), "the open sea is no place");
    }

    [Test]
    public void ThePlacesAreNumberedAsHomesAsksNumberThemAndNoTwoAlike([NUnit.Framework.Range(1, HomeBoardTests.Seeds)] int seed)
    {
        var deeds = new ChartDeeds(new Chart(seed));
        foreach (var p in HomePlaces.Of(seed, null, 13f)) Assert.AreEqual(p.key, deeds.PlaceOf(p.island));
        var all = new List<IslandPlan>();
        IslandPlan.NearInWorld(seed, World.HomeCentre, 100000f, all);
        CollectionAssert.AllItemsAreUnique(all.Select(p => deeds.PlaceOf(Chart.KeyOf(p.centre))));
    }

    [Test]
    public void HomesSeaReadsTheChart()
    {
        var chart = new Chart(Seed);
        var sea = new HomeSea(HomePlaces.Of(Seed, null), 8f, chart);
        var forest = IslandPlan.Forest(Seed);
        Assert.AreEqual((false, false), (sea.Sighted(HomePlaces.Forest), sea.Charted(HomePlaces.Forest)));
        chart.Landed(forest.centre + Vector2.down * forest.radius);
        Assert.AreEqual((true, false), (sea.Sighted(HomePlaces.Forest), sea.Charted(HomePlaces.Forest)));
        chart.Walked(forest.centre, forest.peak);
        Assert.AreEqual((true, true), (sea.Sighted(HomePlaces.Forest), sea.Charted(HomePlaces.Forest)));
    }

    [Test]
    public void AChartAskIsDoneByItsShoreAndTheChartHeldUpOnce()
    {
        var chart = new Chart(Seed);
        var deeds = new ChartDeeds(chart);
        var asks = new CrewAsks(Seed, new HomeSea(HomePlaces.Of(Seed, null), 8f, chart));
        asks.Advance(HomeBoardTests.At(0));
        var ask = new Ask { id = "a chart ask", archetype = "chart", giver = HomeSea.Home };
        ask.steps.Add(new AskStep { kind = DeedKind.Charted, where = HomePlaces.Forest, need = 100 });
        ask.steps.Add(new AskStep { kind = DeedKind.Gave, what = ChartDeeds.ChartGood, where = HomeSea.Home });
        ask.reward.coins = 20;
        asks.board.Add(ask);
        Assert.IsTrue(asks.Take(ask, "ann", HomeBoardTests.At(0)));
        var forest = IslandPlan.Forest(Seed);
        chart.Walked(forest.centre, forest.peak);
        foreach (var d in deeds.Look(HomeBoardTests.At(0, 5))) asks.Tell(d);
        Assert.AreEqual((100, AskState.Taken), (ask.steps[0].done, ask.state));
        Assert.IsTrue(deeds.ChartShown(HomeSea.Home, HomeBoardTests.At(0, 6), out var gave));
        Assert.AreEqual(1, asks.Tell(gave));
        Assert.IsFalse(deeds.ChartShown(HomeSea.Home, HomeBoardTests.At(0, 6), out _), "once a holding");
        Assert.AreEqual(20, asks.Collect(ask, "ann"));
        Assert.AreEqual(0, asks.Home.Stock(ChartDeeds.ChartGood), "the chart stays the crew's");
        deeds.ChartPutAway();
        Assert.IsTrue(deeds.ChartShown(HomeSea.Home, HomeBoardTests.At(0, 7), out _));
    }

    [Test]
    public void ALookCostsNextToNothing()
    {
        var chart = new Chart(Seed);
        foreach (var eye in Voyage()) eye(chart, new ChartDeeds(chart));
        var found = new List<IslandPlan>();
        IslandPlan.Near(Seed, World.HomeCentre, See, found);
        foreach (var p in found.Where(p => p.radius > 0f).OrderBy(p => World.Distance(p.centre, World.HomeCentre)))
            if (chart.islands.Count < 60) chart.Landed(p.centre + Vector2.down * p.radius);
        var deeds = new ChartDeeds(chart);
        const int Looks = 5000;
        double best = double.MaxValue;
        for (int round = 0; round < 10; round++)
        {
            double before = Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;
            for (int k = 0; k < Looks; k++) deeds.Look(k);
            best = Math.Min(best, (Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds - before) / Looks);
        }
        TestContext.Out?.WriteLine($"a look at {chart.islands.Count} islands: {best:0.0000} ms");
        Assert.GreaterOrEqual(chart.islands.Count, 60);
        Assert.Less(best, 0.02);
    }
}
