// The brooks of ordinary islands (#1819, -gravel-streams): each lies in a notch along a low line of the drawn ground, never climbs and never goes over a hump, is half a metre to two wide and wider the more drains into it; the ground is as it was three metres from its water; what grows is out of its bed and most of it close by; the same island gives the same brooks; the steep island whose stream ran down its peak has none there; and with the switch off the island is the maker's own.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable]
public sealed class BrooksTests
{
    static readonly Dictionary<int, (IslandPlan was, BrookGround now)> kept = new();

    static (IslandPlan was, BrookGround now) Island(int seed, int key)
    {
        if (kept.TryGetValue(key, out var known)) return known;
        var source = MadeIslands.Use(new IslandWorld());
        source.Only = key;
        source.brooked = false;
        var placed = source.PlacedIn(seed).First(p => p.key == key);
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        return kept[key] = (into[0], Brooked(into[0]));
    }

    static BrookGround Brooked(IslandPlan plan)
    {
        var maker = HomesLand.Under(plan.made);
        int n = plan.GridPoints(out float step);
        return IslandBrooks.Of(maker.shape, plan.made, maker, n, step, plan.half, plan.planted, plan.bare);
    }

    [TestCase(1, 537460770)]
    [TestCase(1, 537591776)]
    [TestCase(2, 536805488)]
    [TestCase(2, 537067472)]
    public void WaterRunsDownALowLineAndKeepsToItsNotch(int seed, int key)
    {
        var (was, now) = Island(seed, key);
        Assert.That(was.made, Is.Not.InstanceOf<BrookGround>());
        Assert.Greater(now.land.brooks.Sum(b => b.Length), 40f);
        int all = 0, beside = 0;
        foreach (var brook in now.land.brooks)
            for (int k = 0; k < brook.steps.Length; k++)
            {
                var s = brook.steps[k];
                if (k > 0) Assert.LessOrEqual(s.level, brook.steps[k - 1].level + 1e-4f);
                Assert.Less(2f * s.half, Mathf.Lerp(2.4f, 6.5f, s.sand));
                float ground = now.land.before(s.at);
                Assert.Less(s.level, Mathf.Max(ground, 0f) + 0.35f);
                Assert.Less(ground - s.level, 2.2f);
                all++;
                if (ground - s.level < 1.1f) beside++;
            }
        Assert.Greater(beside, all * 0.97f);
        Assert.AreEqual(2f, now.land.brooks.Average(b => b.steps.Average(s => 2f * s.half)), 1.6f);
    }

    [TestCase(1, 537460770)]
    [TestCase(2, 536805488)]
    public void ThreeMetresFromTheWaterTheGroundIsAsItWas(int seed, int key)
    {
        var (was, now) = Island(seed, key);
        int cut = 0;
        foreach (var brook in now.land.brooks)
            for (int k = 0; k < brook.steps.Length; k += 5)
            {
                var side = new Vector2(-brook.steps[k].way.y, brook.steps[k].way.x);
                for (float aside = -9f; aside <= 9f; aside += 0.5f)
                {
                    var p = brook.steps[k].at + side * aside;
                    float before = was.made.Shape(p, out _, out _, out _), after = now.Shape(p, out _, out _, out _);
                    if (!now.land.Beside(p, out var here)) Assert.AreEqual(before, after);
                    else if (here.beyond < 0f && after < before - 0.05f) cut++;
                }
            }
        Assert.Greater(cut, 200);
    }

    [TestCase(1, 537460720, 11)]
    [TestCase(2, 537198560, 2)]
    [TestCase(2, 536805488, 1)]
    public void AStreamIsAFewLongBrooksAndNotManyShortOnes(int seed, int key, int most)
    {
        var (_, now) = Island(seed, key);
        Assert.LessOrEqual(now.land.brooks.Count, most);
        foreach (var brook in now.land.brooks) Assert.GreaterOrEqual(brook.Length, brook.goesUnder ? Brook.LeastLong - 1f : Brook.LeastToTheSea - 1f);
    }

    [Test]
    public void WhereThereIsMoreWaterThanAnIslandMayHaveTheShortestBrooksGo()
    {
        var (_, now) = Island(1, 537460720);
        var all = now.land.brooks;
        var kept = new List<Brook>(all);
        IslandBrooks.LongestFirst(kept, 300f);
        Assert.LessOrEqual(kept.Sum(b => b.Length), 300f);
        Assert.IsNotEmpty(kept);
        Assert.GreaterOrEqual(kept.Min(b => b.Length), all.Except(kept).Max(b => b.Length));
        kept = new List<Brook>(all);
        IslandBrooks.LongestFirst(kept, 1e6f);
        CollectionAssert.AreEqual(all, kept);
    }

    [Test]
    public void BesideARiverTheOldPaintedStreamIsTurfToo()
    {
        var source = MadeIslands.Use(new IslandWorld());
        (source.Only, source.brooked, source.rivered) = (537460770, true, true);
        var placed = source.PlacedIn(1).First(p => p.key == 537460770);
        var into = new List<IslandPlan>();
        source.In(1, placed.i, placed.j, into);
        var made = (BrookGround)into[0].made;
        Assert.IsNotNull(RiverGround.In(made));
        Assert.IsNotEmpty(made.land.brooks);
        int painted = 0;
        foreach (var s in made.land.brooks.SelectMany(b => b.steps))
            for (float aside = -6f; aside <= 6f; aside += 1f)
            {
                var p = s.at + new Vector2(-s.way.y, s.way.x) * aside;
                if (made.before.GroundAt(p) == MadeLook.River) painted++;
                Assert.AreNotEqual(MadeLook.River, made.GroundAt(p));
                Assert.AreNotEqual(MadeLook.River, made.UnderAt(p, out _));
            }
        Assert.Greater(painted, 200);
    }

    [Test]
    public void OverABeachItSpreadsThinWithNoRaisedRim()
    {
        var (_, now) = Island(2, 537067472);
        var sandy = now.land.brooks.SelectMany(b => b.steps).Where(s => s.sand > 0.95f).ToList();
        Assert.Greater(sandy.Count, 100);
        Assert.Greater(sandy.Average(s => 2f * s.half), 2.2f);
        Assert.Less(sandy.Max(s => s.deep), 0.12f);
        foreach (var s in sandy)
            for (float aside = -4f; aside <= 4f; aside += 0.5f)
            {
                var p = s.at + new Vector2(-s.way.y, s.way.x) * aside;
                if (now.land.Beside(p, out var here)) Assert.LessOrEqual(now.land.At(p).ground, Mathf.Max(now.land.before(p), here.level + 0.013f) + 0.1f);
            }
        var bed = new RiverPieces.Piece();
        foreach (var brook in now.land.brooks) BrookBed.Into(bed, now.land, brook, 0, brook.steps.Length - 1, 1, Color.white);
        Assert.IsTrue(bed.more.TrueForAll(m => m.w <= BrookLand.BareSand));
    }

    [Test]
    public void WhatGrowsStandsAtItsEdgeAndNotInIt()
    {
        var (_, now) = Island(1, 537460770);
        var grown = BrookGrowth.Grow(now.land);
        Assert.Greater(grown.Count, 400);
        foreach (var p in grown)
        {
            Assert.IsTrue(now.land.Beside(p.Local, out var here));
            Assert.Greater(here.beyond, 0f);
        }
        Assert.Greater(grown.Count(p => now.land.Grows(p.Local, 1f)), grown.Count * 0.7f);
        Assert.IsEmpty(BrookGrowth.Grow(new BrookLand(1, now.land.brooks, now.land.before) { biome = "glass" }));
    }

    [Test]
    public void TheSameIslandHasTheSameBrooks()
    {
        var (was, now) = Island(1, 537460770);
        var again = Brooked(was);
        Assert.AreEqual(now.land.brooks.Count, again.land.brooks.Count);
        for (int b = 0; b < again.land.brooks.Count; b++) CollectionAssert.AreEqual(now.land.brooks[b].steps, again.land.brooks[b].steps);
    }

    [Test]
    public void NoWaterRunsDownAPeak()
    {
        var (was, now) = Island(1, 537067520);
        foreach (var brook in now?.land.brooks ?? new List<Brook>()) Assert.Less(brook.steps[0].level, was.made.Peak * 0.4f);
    }

    [Test]
    public void MoreWaterIsWider()
    {
        Assert.AreEqual(Brook.Narrowest, Brook.WideFor(0f));
        Assert.AreEqual(Brook.Widest, Brook.WideFor(1e7f));
        Assert.Greater(Brook.WideFor(30000f), Brook.WideFor(5000f));
    }

    [Test]
    public void RainRunsOffAPlaneAndOutOfAHollow()
    {
        const int N = 12;
        var high = new float[N * N];
        for (int k = 0; k < high.Length; k++) high[k] = k % N - 0.5f;
        high[5 * N + 6] = 2f;
        high[7 * N + 6] = -0.5f;
        var flow = new BrookFlow(high, N, 4f, 22f);
        Assert.AreEqual(4.5f, flow.filled[5 * N + 6]);
        Assert.IsFalse(flow.sea[7 * N + 6]);
        Assert.AreEqual(16f * (N * N - N), Enumerable.Range(0, N).Sum(j => flow.area[j * N]), 1f);
        for (int k = 0; k < high.Length; k++)
            if (!flow.sea[k]) Assert.LessOrEqual(flow.filled[flow.down[k]], flow.filled[k]);
    }

    [Test]
    public void TheWaterIsWhole()
    {
        var (_, now) = Island(2, 536805488);
        foreach (var piece in BrookWater.Of(now.land))
        {
            Assert.AreEqual(piece.at.Count, piece.run.Count);
            Assert.AreEqual(piece.at.Count, piece.more.Count);
            Assert.AreEqual(piece.at.Count, piece.way.Count);
            foreach (var p in piece.at) Assert.IsFalse(float.IsNaN(p.x + p.y + p.z));
        }
    }
}
