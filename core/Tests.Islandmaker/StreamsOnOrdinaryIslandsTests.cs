// The streams of an island not made land first, for the gravel along them (#1819, -gravel-streams): its lines are its river works', two metres a station, in their beds; the ground is today's to the bit but for the stream's own stain; water runs in the bed and neither up a rock wall nor over a lake; and with the switch off nothing is said.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable]
public sealed class StreamsOnOrdinaryIslandsTests
{
    static readonly Dictionary<int, IslandShape> kept = new();

    static IslandShape Shape(int seed, int key)
    {
        if (kept.TryGetValue(key, out var known)) return known;
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == key);
        var source = MadeIslands.Use(new IslandWorld());
        source.Only = key;
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        return kept[key] = HomesLand.Under(into[0].made).shape;
    }

    static MadeGround Ground(IslandShape shape, bool on) => new(shape, shape.recipe.Reach, 4f) { gravel = on };

    [TestCase(1, 537067520)]
    [TestCase(1, 537460770)]
    [TestCase(1, 537591776)]
    [TestCase(2, 536805488)]
    public void TheStreamIsInItsBedAndTheGroundIsTodays(int seed, int key)
    {
        var shape = Shape(seed, key);
        Assert.IsNull(shape.Runs);
        MadeGround off = Ground(shape, false), on = Ground(shape, true);
        Assert.IsNull(off.Stations);
        Assert.IsFalse(off.Graveled);
        var told = on.Stations;
        Assert.Greater(told.Count(s => s.inland >= 1f), 40);
        for (int k = 1; k < told.Count; k++)
            if (!told[k].first) Assert.Less((told[k].at - told[k - 1].at).magnitude, 1.6f * StreamRuns.Every);
        Assert.Greater(told.Count(s => shape.rivers.Any(r => r.Nearest(s.at, out _, out _, out _) < 0.1f)), told.Count * 0.99f);
        float half = shape.recipe.Reach;
        int stained = 0;
        for (float x = -half; x < half; x += 4f)
            for (float y = -half; y < half; y += 4f)
            {
                var p = new Vector2(x, y);
                Assert.AreEqual(off.Shape(p, out _, out _, out _), on.Shape(p, out _, out _, out _));
                var was = MadeLooks.Drawn(off, p, out _, out _);
                if (was.Equals(MadeLooks.Drawn(on, p, out _, out _))) continue;
                Assert.AreEqual(MadeLook.River, off.UnderAt(p, out _));
                stained++;
            }
        Assert.Greater(stained, 20);
        float High(Vector2 p) => on.Shape(p, out _, out _, out _);
        var fine = GravelFine.On(on, High, half);
        int wet = 0;
        foreach (var s in told.Where(s => s.inland >= 1f && High(s.at) < s.top))
            if (fine.Reads(s.at, out var here) && here.within > 0f) wet++;
        Assert.Greater(wet, told.Count(s => s.inland >= 1f && High(s.at) < s.top) * 0.85f);
        for (int k = 0; k < told.Count; k++)
            for (int side = -1; side <= 1; side += 2)
            {
                if (told[k].first || k + 1 >= told.Count || told[k + 1].first) continue;
                var way = (told[k + 1].at - told[k - 1].at).normalized;
                var p = told[k].at + new Vector2(-way.y, way.x) * (side * told[k].half);
                if (High(p) > told[k].top + 4f && fine.Reads(p, out var here)) Assert.Less(here.within, 0.5f);
            }
    }

    [Test]
    public void AStreamThatFallsOverALipIsTwo()
    {
        var plan = new GorgePlan { falls = 1 };
        foreach (var (x, bed) in new[] { (0f, 30f), (20f, 29f), (21f, 10f), (60f, 9f) }) plan.river.Add(new RiverPoint { at = new Vector2(x, 0f), bed = bed, ground = bed + 1f, halfWidth = 2.5f, wall = 1f });
        var runs = StreamRuns.On(new[] { new RiverWork(plan) });
        Assert.AreEqual(2, runs.first.Length);
        Assert.AreEqual(20f, runs.x[runs.first[1] - 1]);
        Assert.AreEqual(21f, runs.x[runs.first[1]]);
        Assert.IsNull(StreamRuns.On(new RiverWork[0]));
    }
}
