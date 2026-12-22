// A made island's ground pushed sideways (experiment #1544) on the three nearest made islands of seed 1 with high ground: off, the ground is as it was, bit for bit; on, smooth or cornered, the shore and the beach band do not move, the push is seeded and the same every time, the island keeps its recipe and passes its checks, its ways laid again keep their grade but where they climb as steps and are steeper than a walk off their steps for under 1% of their length, its ground's sums cost under a tenth more (and making and settling it under a fifth), and its high ground's slopes turn more from point to point.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "sets GroundWarp.Mode, which every island shape reads")]
public class GroundWarpTests
{
    const float Grid = 4f, MostSteepOffSteps = 0.01f;
    static readonly GroundWarp.Kind[] Pushed = { GroundWarp.Kind.Smooth, GroundWarp.Kind.Cells };
    static readonly ulong[] KeptGround = { 11221417432351527313UL, 6564088140505918369UL, 6881617974059393821UL };

    static List<PlacedIsland> three;

    static List<PlacedIsland> Three()
    {
        if (three != null) return three;
        var (placed, ws) = CityThemesTests.World1(1);
        three = placed.Where(p => ws.GrantOf(p) != SiteGrant.City && p.recipe.peak >= 60f).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).Take(3).ToList();
        return three;
    }

    static SiteGrant GrantOf(PlacedIsland p) => CityThemesTests.World1(1).ws.GrantOf(p);

    static T With<T>(GroundWarp.Kind kind, Func<T> make)
    {
        var was = GroundWarp.Mode;
        GroundWarp.Mode = kind;
        try { return make(); }
        finally { GroundWarp.Mode = was; }
    }

    static IEnumerable<Vector2> Over(IslandRecipe r)
    {
        float reach = r.Reach;
        for (float y = -reach; y <= reach; y += Grid)
            for (float x = -reach; x <= reach; x += Grid)
                yield return new Vector2(x, y);
    }

    static ulong Digest(IslandShape shape)
    {
        ulong h = 1469598103934665603UL;
        foreach (var p in Over(shape.recipe))
            h = (h ^ (uint)BitConverter.SingleToInt32Bits(shape.Natural(p))) * 1099511628211UL;
        return h;
    }

    [Test]
    public void OffTheGroundIsAsItWas()
    {
        var island = Three();
        var digests = new List<ulong>();
        foreach (var p in island)
        {
            ulong d = With(GroundWarp.Kind.None, () => Digest(new IslandShape(p.recipe)));
            TestContext.Out?.WriteLine($"{p.key} at {p.centre}, reach {p.recipe.Reach:0} m, {p.recipe.Line()}: ground digest {d}UL");
            digests.Add(d);
        }
        CollectionAssert.AreEqual(KeptGround, digests, "the ground off is the ground before the push, bit for bit");
        Assert.AreEqual("", With(GroundWarp.Kind.None, () => GroundWarp.FingerprintTag), "off, the island cache's fingerprint is as it was");
    }

    [Test]
    public void TheShoreAndTheBeachesStayPut()
    {
        foreach (var p in Three())
        {
            var off = With(GroundWarp.Kind.None, () => new IslandShape(p.recipe));
            foreach (var kind in Pushed)
            {
                var on = With(kind, () => new IslandShape(p.recipe));
                int band = 0, high = 0, moved = 0;
                float most = 0f;
                With(kind, () =>
                {
                    foreach (var at in Over(p.recipe))
                    {
                        float inland = off.Inland(at, out _);
                        float a = off.Natural(at), b = on.Natural(at);
                        if (inland < GroundWarp.FadeFrom)
                        {
                            band++;
                            Assert.AreEqual(BitConverter.SingleToInt32Bits(a), BitConverter.SingleToInt32Bits(b), $"{p.key} {kind}: the ground at {at}, {inland:0.0} m in from the shore, moved");
                            Assert.AreEqual(inland, on.Inland(at, out _), $"{p.key} {kind}: the shore moved at {at}");
                        }
                        else if (inland > GroundWarp.FadeTo)
                        {
                            high++;
                            if (Mathf.Abs(a - b) > 0.5f) moved++;
                            most = Mathf.Max(most, Mathf.Abs(a - b));
                        }
                    }
                    return 0;
                });
                TestContext.Out?.WriteLine($"{p.key} {kind}: {band} points in the shore and beach band unmoved; {moved} of {high} inland points moved by over 0.5 m, the most {most:0.0} m");
                Assert.Greater(moved, high / 4, $"{p.key} {kind}: the push moves the high ground");
            }
        }
    }

    [Test]
    public void ThePushIsSeededAndTheSameEveryTime()
    {
        foreach (var kind in Pushed)
        {
            float sum = 0f, most = 0f;
            int n = 0, differs = 0;
            for (int i = 0; i < 40; i++)
                for (int j = 0; j < 40; j++)
                {
                    var at = new Vector2(i * 37f - 700f, j * 41f - 800f);
                    var a = GroundWarp.Offset(kind, 1234, at);
                    Assert.AreEqual(a, GroundWarp.Offset(kind, 1234, at), $"{kind}: the same seed and point push the same way");
                    if ((a - GroundWarp.Offset(kind, 1235, at)).magnitude > 1f) differs++;
                    sum += a.magnitude;
                    most = Mathf.Max(most, a.magnitude);
                    n++;
                }
            TestContext.Out?.WriteLine($"{kind}: the push {sum / n:0.0} m on average, {most:0.0} m at most; another seed pushes {differs} of {n} points another way");
            Assert.LessOrEqual(most, GroundWarp.Reach * Mathf.Sqrt(2f) + 1e-3f);
            Assert.Greater(sum / n, GroundWarp.Reach * 0.2f, $"{kind}: a few tens of metres");
            Assert.Greater(differs, n * 3 / 4, $"{kind}: another seed, another push");
        }
    }

    [Test]
    public void PushedTheIslandsStillPassTheirChecksAndNoWayGrowsSteep()
    {
        var wrong = new List<string>();
        foreach (var p in Three())
        {
            var off = With(GroundWarp.Kind.None, () => OnWays(Settled(IslandMaker.Fitted(p.recipe, out _), GrantOf(p))));
            TestContext.Out?.WriteLine($"{p.key} off: {off.ways} ways {off.metres} m long, {off.steps} steps, {off.steep} m of them steeper than a walk ({HillPath.Walkable}), {off.unstepped} m of those off its steps, {off.overGrade} legs over their grade");
            foreach (var kind in Pushed)
            {
                var fitted = With(kind, () => IslandMaker.Fitted(p.recipe, out _));
                bool samePick = fitted.recipe.seed == off.shape.recipe.seed && fitted.recipe.Line() == off.shape.recipe.Line();
                var faults = With(kind, () => { IslandCheck.Fit(new IslandShape(off.shape.recipe), out var f); return f; });
                var on = With(kind, () => OnWays(Settled(fitted, GrantOf(p))));
                var under = With(kind, () => new IslandShape(off.shape.recipe));
                under.TakeWorks(off.shape);
                var kept = OnWays(under);
                TestContext.Out?.WriteLine($"{p.key} {kind}: the same recipe fitted {samePick}; its checks {(faults.Count == 0 ? "pass" : string.Join("; ", faults))}; the ways laid before on the pushed ground: {kept.steep} m steeper than a walk; laid again on it: {on.ways} ways {on.metres} m long, {on.steps} steps, {on.steep} m steeper than a walk, {on.unstepped} m of those off its steps, {on.overGrade} legs over their grade");
                if (!samePick) wrong.Add($"{p.key} {kind}: another recipe fitted");
                if (faults.Count > 0) wrong.Add($"{p.key} {kind}: fails its checks");
                if (on.overGrade > on.allowed) wrong.Add($"{p.key} {kind}: a way over its grade but where it climbs as steps");
                if (on.unstepped > on.metres * MostSteepOffSteps) wrong.Add($"{p.key} {kind}: {on.unstepped} m of its ways off their steps steeper than a walk");
            }
        }
        Assert.IsEmpty(wrong);
    }

    static IslandShape Settled(IslandShape shape, SiteGrant grant)
    {
        IslandMaker.Settle(shape, grant);
        return shape;
    }

    static (IslandShape shape, int ways, int metres, int steps, int steep, int unstepped, int overGrade, int allowed) OnWays(IslandShape shape)
    {
        int ways = 0, metres = 0, steps = 0, steep = 0, unstepped = 0, overGrade = 0, allowed = 0;
        foreach (var w in shape.ways)
        {
            if (w.kind == WayKind.Bridge) continue;
            ways++;
            steps += w.steps;
            allowed += w.steps + 2;
            for (int k = 1; k < w.points.Count; k++)
            {
                var a = new Vector2(w.points[k - 1].x, w.points[k - 1].z);
                var b = new Vector2(w.points[k].x, w.points[k].z);
                float run = (b - a).magnitude;
                if (run < 1e-3f) continue;
                bool stepped = Mathf.Abs(w.points[k].y - w.points[k - 1].y) > run * w.grade + 1e-3f;
                if (stepped) overGrade++;
                var along = (b - a) / run;
                for (float s = 0f; s < run; s += 1f)
                {
                    var at = a + along * s;
                    metres++;
                    if (Mathf.Abs(shape.Height(at + along * 0.5f) - shape.Height(at - along * 0.5f)) <= HillPath.Walkable) continue;
                    steep++;
                    if (!stepped) unstepped++;
                }
            }
        }
        return (shape, ways, metres, steps, steep, unstepped, overGrade, allowed);
    }

    [Test, Category("Long")]
    public void APushedIslandsGroundCostsUnderATenthMore()
    {
        var island = Three();
        double Make(GroundWarp.Kind kind) => With(kind, () =>
        {
            return Timed("e1544 made", () => { foreach (var p in island) IslandMaker.Settle(IslandMaker.Fitted(p.recipe, out _), GrantOf(p)); });
        });
        double Ground(GroundWarp.Kind kind) => With(kind, () =>
        {
            return Timed("e1544 ground", () => { for (int again = 0; again < 4; again++) foreach (var p in island) Digest(new IslandShape(p.recipe)); });
        });
        var kinds = new[] { GroundWarp.Kind.None, GroundWarp.Kind.Smooth, GroundWarp.Kind.Cells };
        var made = kinds.ToDictionary(k => k, k => double.MaxValue);
        var ground = kinds.ToDictionary(k => k, k => double.MaxValue);
        Make(GroundWarp.Kind.None);
        for (int round = 0; round < 8; round++)
            foreach (var kind in kinds)
            {
                made[kind] = Math.Min(made[kind], Make(kind));
                ground[kind] = Math.Min(ground[kind], Ground(kind));
            }
        string Said(Dictionary<GroundWarp.Kind, double> t) => $"off {t[GroundWarp.Kind.None]:0} ms, smooth {t[GroundWarp.Kind.Smooth]:0} ms ({t[GroundWarp.Kind.Smooth] / t[GroundWarp.Kind.None] - 1:+0.0%;-0.0%}), cells {t[GroundWarp.Kind.Cells]:0} ms ({t[GroundWarp.Kind.Cells] / t[GroundWarp.Kind.None] - 1:+0.0%;-0.0%})";
        TestContext.Out?.WriteLine($"the three islands made and settled, the best of 8: {Said(made)}; their bare ground read every {Grid} m four times: {Said(ground)}");
        foreach (var kind in Pushed)
        {
            Assert.Less(ground[kind], ground[GroundWarp.Kind.None] * 1.1, $"{kind}: the ground's own sums grow by under a tenth");
            Assert.Less(made[kind], made[GroundWarp.Kind.None] * 1.2, $"{kind}: making and settling, its ways laid again on the pushed ground, grows by under a fifth");
        }
    }

    static double Timed(string name, Action work)
    {
        Cost.CountThisThread();
        double before = Cost.SpentSince(Array.Empty<long>(), n => n == name);
        using (Cost.Of(name)) work();
        return Cost.SpentSince(Array.Empty<long>(), n => n == name) - before;
    }

    [Test]
    public void TheHighGroundsSlopesTurnMore()
    {
        foreach (var p in Three())
        {
            var said = new List<string>();
            var off = Bends(GroundWarp.Kind.None, p.recipe);
            said.Add($"off: turn {off.turn:0.0} deg, bend {off.bend:0.000}");
            foreach (var kind in Pushed)
            {
                var on = Bends(kind, p.recipe);
                said.Add($"{kind}: turn {on.turn:0.0} deg, bend {on.bend:0.000}");
                Assert.Greater(on.turn, off.turn, $"{p.key} {kind}: the slopes on the high ground turn more from point to point");
            }
            TestContext.Out?.WriteLine($"{p.key} {p.recipe.Line()}, high ground's slope turning between points {Grid} m apart and its mean bend (|laplacian|, 1/m): " + string.Join("; ", said));
        }
    }

    static (float turn, float bend) Bends(GroundWarp.Kind kind, IslandRecipe r) => With(kind, () =>
    {
        var shape = new IslandShape(r);
        float turn = 0f, bend = 0f;
        int n = 0;
        foreach (var at in Over(r))
        {
            if (shape.Inland(at, out _) <= GroundWarp.FadeFrom) continue;
            float h = shape.Natural(at);
            if (h < r.peak * 0.3f) continue;
            float e = shape.Natural(at + new Vector2(Grid, 0f)), w = shape.Natural(at - new Vector2(Grid, 0f));
            float nn = shape.Natural(at + new Vector2(0f, Grid)), s = shape.Natural(at - new Vector2(0f, Grid));
            var here = new Vector2(e - w, nn - s);
            float e2 = shape.Natural(at + new Vector2(2f * Grid, 0f)), n2 = shape.Natural(at + new Vector2(Grid, Grid)), s2 = shape.Natural(at + new Vector2(Grid, -Grid));
            var east = new Vector2(e2 - h, n2 - s2);
            if (here.sqrMagnitude < 1e-4f || east.sqrMagnitude < 1e-4f) continue;
            turn += Vector2.Angle(here, east);
            bend += Mathf.Abs(e + w + nn + s - 4f * h) / (Grid * Grid);
            n++;
        }
        return n == 0 ? (0f, 0f) : (turn / n, bend / n);
    });
}
