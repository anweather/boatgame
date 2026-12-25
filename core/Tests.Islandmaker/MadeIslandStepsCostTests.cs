using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// What each step of a generated island costs to make on a worker (I14): the outline from its recipe, the maker's shape, its sites, its far shape, the ground's tiles; time and memory allocated, for the table in the island maker's notes.
[Category("Long")]
public class MadeIslandStepsCostTests
{
    static readonly (string name, Vector2 centre)[] Islands =
    {
        ("city", new Vector2(-11471f, 18858f)),
        ("gorge", new Vector2(29635f, 260f)),
        ("pines", new Vector2(22580f, 9742f)),
        ("islet", new Vector2(-5370f, -6324f)),
    };

    static PlacedIsland Find(Vector2 centre)
    {
        var avoid = new List<Vector3>();
        foreach (var p in new[] { IslandPlan.Home(1), IslandPlan.Wreck(1), IslandPlan.Forest(1) }) avoid.Add(new Vector3(p.centre.x, p.centre.y, p.half));
        PlacedIsland best = null;
        foreach (var p in IslandLayout.All(1, avoid))
            if (best == null || (p.centre - centre).sqrMagnitude < (best.centre - centre).sqrMagnitude) best = p;
        return best;
    }

    static (double ms, double mb) Cost(System.Action step)
    {
        long before = System.GC.GetAllocatedBytesForCurrentThread();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        step();
        return (clock.Elapsed.TotalMilliseconds, (System.GC.GetAllocatedBytesForCurrentThread() - before) / 1048576.0);
    }

    [Test]
    public void EachStepsCost()
    {
        foreach (var (name, centre) in Islands)
        {
            var p = Find(centre);
            IslandPlan outline = null, coarse = null, whole = null;
            ForestFar.Shape outlineFar = default, coarseFar = default, wholeFar = default;
            IslandShape shape = null;
            MadeGround ground = null;
            var o = Cost(() => outline = MadeIslands.Outline(p));
            var of = Cost(() => outlineFar = IslandFar.For(new IslandSeen(outline), 1));
            var c = Cost(() => coarse = MadeIslands.CoarseOf(p, IslandMaker.Fitted(p.recipe, out _)));
            var cf = Cost(() => coarseFar = IslandFar.For(new IslandSeen(coarse), 1));
            var sh = Cost(() => shape = IslandMaker.Fitted(p.recipe, out _));
            var st = Cost(() => IslandMaker.Settle(shape, SiteGrant.None));
            whole = MadeIslands.Outline(p);
            whole.outline = false;
            int n = whole.GridPoints(out float step);
            var gr = Cost(() =>
            {
                ground = new MadeGround(shape, whole.half, step);
                ground.Warm();
            });
            whole.made = ground;
            var wf = Cost(() => wholeFar = IslandFar.For(new IslandSeen(whole), 1));
            TestContext.Out?.WriteLine($"{name} (half {whole.half:0} m, its ground's grid {n}x{n} at {step:0.0} m):");
            TestContext.Out?.WriteLine($"  stand-in: the recipe's outline {o.ms:0.0} ms; its far shape {of.ms:0} ms {of.mb:0.0} MB, {outlineFar.verts.Length} points, {outlineFar.highest:0} m high");
            TestContext.Out?.WriteLine($"  coarse: the maker's shape on {MadeIslands.CoarsePoints} points a side {c.ms:0} ms {c.mb:0.0} MB; its far shape {cf.ms:0} ms {cf.mb:0.0} MB, {coarseFar.verts.Length} points, {coarseFar.highest:0} m high");
            TestContext.Out?.WriteLine($"  whole: the shape {sh.ms:0} ms {sh.mb:0.0} MB, its sites and earthworks {st.ms:0} ms {st.mb:0.0} MB, its ground's {ground.TilesMade} tiles {gr.ms:0} ms {gr.mb:0.0} MB; its far shape {wf.ms:0} ms {wf.mb:0.0} MB, {wholeFar.verts.Length} points, {wholeFar.highest:0} m high");
            Assert.That(outlineFar.highest, Is.GreaterThan(0.5f * wholeFar.highest), name + ": the stand-in stands about as high as the whole island");
            Assert.That(coarseFar.highest, Is.EqualTo(wholeFar.highest).Within(0.2f * wholeFar.highest + 2f), name + ": the coarse island stands as high as the whole one");
        }
    }
}
