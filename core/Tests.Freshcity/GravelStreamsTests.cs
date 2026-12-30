// The gravel along the streams (#1819, -gravel-streams): with the switch no height and no look of the ground but the stream's own stain changes, and without it nothing is said; the lines are written with the island and read back; the finer map has water in a stream's middle, gravel on both sides of it, neither on a beach; the sea is told of ground where such a stream's bed dips below it, and nowhere else.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable]
public sealed class GravelStreamsTests
{
    const float Half = 720f, Step = 4f;

    static (IslandShape shape, FreshLand land) laid;

    [OneTimeSetUp]
    public void Laid()
    {
        var recipe = CityRecipes.Kept("chalk");
        var land = new FreshLand(FreshIsland.Shape(recipe.land, 21), WorldSites.WeatherFrom(WorldSites.GameSeed), recipe);
        var read = new LandRead(land);
        var shape = land.shape;
        shape.given = p => land.worn[p];
        shape.givenWet = p => land.worn.Holds(p) && read.toStream[p] < 0.8f && read.overStream[p] < 1f;
        shape.runs = land.Runs;
        laid = (shape, land);
    }

    static MadeGround Ground(bool on) => new(laid.shape, Half, Step) { gravel = on };

    static IEnumerable<Vector2> Places()
    {
        for (float x = -700f; x <= 700f; x += Step)
            for (float y = -700f; y <= 700f; y += Step) yield return new Vector2(x, y);
    }

    static GravelFine Fine(MadeGround ground) => GravelFine.On(ground, p => laid.land.worn[p], Half);

    [Test]
    public void OnlyTheStreamsOwnStainIsDrawnAnotherColour()
    {
        var said = Places().ToArray();
        var off = Ground(false);
        Assert.IsNull(off.Stations);
        Assert.IsNull(Fine(off));
        var was = said.Select(p => (h: off.Shape(p, out _, out _, out _), look: off.UnderAt(p, out _), c: MadeLooks.Drawn(off, p, out bool w, out var over), w, over)).ToArray();
        var on = Ground(true);
        int stained = 0;
        for (int k = 0; k < said.Length; k++)
        {
            Assert.AreEqual(was[k].h, on.Shape(said[k], out _, out _, out _));
            Assert.AreEqual(was[k].look, on.UnderAt(said[k], out _));
            var c = MadeLooks.Drawn(on, said[k], out bool water, out var over);
            Assert.AreEqual((was[k].w, was[k].over), (water, over));
            if (c.Equals(was[k].c)) continue;
            Assert.AreEqual(MadeLook.River, was[k].look);
            stained++;
        }
        Assert.Greater(stained, 200);
    }

    [Test]
    public void WaterRunsInTheMiddleBetweenGravelAndStopsAtTheSand()
    {
        var ground = Ground(true);
        var fine = Fine(ground);
        int inland = 0, both = 0, shore = 0;
        for (int k = 1; k + 1 < ground.Stations.Count; k++)
        {
            var s = ground.Stations[k];
            if (s.first || ground.Stations[k + 1].first) continue;
            if (s.inland <= 0f)
            {
                shore++;
                if (fine.Reads(s.at, out var there)) Assert.Less(there.inland, 1f);
                continue;
            }
            if (s.inland < 1f || s.half < 1.5f) continue;
            inland++;
            Assert.IsTrue(fine.Reads(s.at, out var middle));
            Assert.Greater(middle.within, 0.8f);
            var way = (ground.Stations[k + 1].at - ground.Stations[k - 1].at).normalized;
            var side = new Vector2(-way.y, way.x) * (s.half + 0.4f);
            if (fine.Reads(s.at + side, out var left) && fine.Reads(s.at - side, out var right) && left.gravel > 0.3f && right.gravel > 0.3f) both++;
        }
        Assert.Greater(inland, 700);
        Assert.Greater(shore, 50);
        Assert.Greater(both, inland * 0.8f);
        foreach (var p in Places())
            if (fine.Reads(p, out var here) && here.gravel > 0.3f && here.within < -0.5f) Assert.IsFalse(ground.UnderAt(p, out float sand) is MadeLook.Beach or MadeLook.Sea or MadeLook.Road or MadeLook.Field && sand > 0f);
    }

    [Test]
    public void TheSeaEndsAtTheStreamAndNowhereElse()
    {
        int n = Mathf.RoundToInt(2f * Half / Step) + 1;
        Vector2 At(int k) => new(k % n * Step - Half, k / n * Step - Half);
        var ground = Ground(true);
        var heights = Enumerable.Range(0, n * n).Select(k => ground.Shape(At(k), out _, out _, out _)).ToArray();
        CollectionAssert.IsEmpty(GravelFine.OverTheSea(Ground(false), heights, n, Step, Half));
        var told = GravelFine.OverTheSea(ground, heights, n, Step, Half);
        Assert.Greater(told.Count, 10);
        Assert.Less(told.Count, 400);
        Assert.IsTrue(told.Any(t => heights[t.at] < 0f));
        foreach (var (at, high) in told)
        {
            Assert.Less(heights[at], high);
            var nearest = ground.Stations.OrderBy(s => (s.at - At(at)).sqrMagnitude).First();
            Assert.Less((nearest.at - At(at)).magnitude, 3f * Step + nearest.half);
        }
        foreach (var s in ground.Stations.Where(s => s.inland >= 1f))
        {
            int i = Mathf.RoundToInt((s.at.x + Half) / Step), k = Mathf.RoundToInt((s.at.y + Half) / Step) * n + i;
            if (heights[k] < 0f) Assert.IsTrue(told.Any(t => t.at == k));
        }
    }

    [Test]
    public void WaterBreaksWhereTheGroundDrops()
    {
        var ground = Ground(true);
        float High(Vector2 p) => Mathf.Floor(laid.land.worn[p] / 0.4f) * 0.4f;
        var fine = GravelFine.On(ground, High, Half);
        int lips = 0, quick = 0;
        for (int k = 0; k + 3 < ground.Stations.Count; k++)
        {
            var (s, to) = (ground.Stations[k], ground.Stations[k + 2]);
            if (s.inland < 1f || ground.Stations[k + 1].first || to.first || High(s.at) - High(to.at) < 0.39f) continue;
            lips++;
            if (fine.Reads(ground.Stations[k + 1].at, out var here) && here.quick > 0.5f) quick++;
        }
        Assert.Greater(lips, 20);
        Assert.Greater(quick, lips * 0.9f);
    }

    [Test]
    public void TheLinesAreKeptWithTheIsland()
    {
        var back = (StreamRuns)KeptGraph.Read(KeptGraph.Write(laid.shape.runs));
        Assert.AreEqual(laid.shape.runs.x, back.x);
        Assert.AreEqual(laid.shape.runs.bend, back.bend);
        Assert.AreEqual(laid.land.streams.all.Sum(s => s.many), back.Many);
        Assert.AreEqual(laid.land.streams.all.Count, back.first.Length);
    }
}
