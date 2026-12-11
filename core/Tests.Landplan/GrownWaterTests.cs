// The grown home island's running water (C159): every stream drawn as water in its bed from its head to the sea, and the hanging valley's fall leaving its lip in a sheet into a pool at the step's foot.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GrownWaterTests
{
    static IslandPlan Grown(int seed) => IslandPlan.MakeGrownHome(seed);

    [TestCase(1), TestCase(13)]
    public void EveryStreamIsWaterInItsBed(int seed)
    {
        var plan = Grown(seed);
        var f = FallsShape.OfGrown(plan, plan.Height);
        var points = plan.Grown.streams.Sum(s => s.at.Count);
        Assert.Greater(f.stream.tris.Count / 3, points, "two triangles a step for most of each stream");
        for (int v = 1; v < f.stream.at.Count; v += 3)
        {
            var p = f.stream.at[v];
            var xz = plan.centre + new Vector2(p.x, p.z);
            Assert.GreaterOrEqual(p.y, plan.Height(xz) + FallsShape.OverGround - 0.01f, $"seed {seed}: the water at {xz} is under the ground");
            Assert.Less(plan.Grown.StreamDistance(xz), 1f, $"seed {seed}: the water at {xz} is out of its stream");
        }
    }

    [TestCase(1), TestCase(13)]
    public void MostOfAStreamRunsClearAndOnlyItsSteepCascadesWhite(int seed)
    {
        var plan = Grown(seed);
        var f = FallsShape.OfGrown(plan, plan.Height);
        int white = 0, all = 0;
        for (int v = 1; v < f.stream.more.Count; v += 3, all++) if (f.stream.more[v].x > 0.5f) white++;
        TestContext.Out?.WriteLine($"seed {seed}: {white} of {all} stream points white");
        Assert.Less(white, all / 3);
        Assert.Greater(white, 0);
        Assert.AreEqual(0f, FallsShape.GrownWhite(0.5f, 5f));
        Assert.AreEqual(1f, FallsShape.GrownWhite(3f, 5f));
    }

    [TestCase(1), TestCase(13)]
    public void TheHangingValleyFallsIntoAPool(int seed)
    {
        var plan = Grown(seed);
        var g = plan.Grown;
        Assert.IsNotNull(g.falls, "a hanging valley");
        var f = FallsShape.OfGrown(plan, plan.Height);
        float drop = f.lip.y - f.poolLevel;
        TestContext.Out?.WriteLine($"seed {seed}: the fall drops {drop:0} m in {f.fallSeconds:0.0} s");
        Assert.Greater(drop, GrownHome.FallsDrop * 0.5f);
        Assert.Greater(f.sheet.at.Count, 0);
        Assert.Greater(f.pool.tris.Count, 0);
        Assert.AreEqual(f.poolLevel, f.strikes.y, 1e-3f);
        var lip = plan.centre + new Vector2(f.lip.x, f.lip.z);
        Assert.Less((lip - g.FallsAt).magnitude, 0.01f, "the sheet leaves the stream's lip");
    }

    [Test]
    public void TodaysHomeHasNoneAndTheForestsFallsAreAsTheyWere()
    {
        var forest = IslandPlan.MakeForest(1, IslandPlan.MakeHome(1));
        var f = FallsShape.Of(forest, forest.Height);
        Assert.AreEqual(forest.tall.poolLevel, f.poolLevel);
        Assert.AreEqual(1 + FallsShape.PoolRings * FallsShape.PoolRound, f.pool.at.Count);
        Assert.AreEqual(0, f.pool.tris.Min());
    }
}
