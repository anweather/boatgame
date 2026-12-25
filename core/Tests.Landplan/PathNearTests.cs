// The hill path handed to the path kit (F63, C172): its near map is a third of a metre a cell; on the path's line it reads about 0, beside the path the distance to it, past Range and off the map Range; an island with no path has none. Its stones lie on the path, more at its sides than down its middle, each a closed faceted shape of rock, the same every time.
using NUnit.Framework;
using UnityEngine;

public class PathNearTests
{
    [Test]
    public void ItReadsTheDistanceToThePath()
    {
        var plan = IslandPlan.MakeKeptHome(1);
        var map = PathNear.Of(plan.WornPaths(), plan.centre);
        Assert.AreEqual(PathNear.Cell, map.cell);
        Assert.That(map.WideAt(new Vector2(plan.path.points[3].x, plan.path.points[3].z) - plan.centre), Is.EqualTo(HillPath.Worn).Within(0.01f));
        Assert.IsNotNull(map);
        var p = plan.path.points[plan.path.points.Count / 2];
        var a = new Vector2(p.x, p.z);
        var q = plan.path.points[plan.path.points.Count / 2 + 1];
        var along = (new Vector2(q.x, q.z) - a).normalized;
        var side = new Vector2(-along.y, along.x);
        Assert.That(map.At(a - plan.centre), Is.LessThan(PathNear.Cell));
        foreach (float d in new[] { 1f, 2f, 3f })
        {
            var at = a + side * d;
            Assert.That(map.At(at - plan.centre), Is.EqualTo(plan.path.From(at)).Within(PathNear.Cell), $"{d} m beside it");
        }
        Assert.That(map.At(a - plan.centre + side * 50f), Is.EqualTo(PathNear.Range));
    }

    [Test]
    public void AnIslandWithNoPathHasNone()
    {
        var plan = IslandPlan.MakeKeptHome(1);
        var wreck = IslandPlan.MakeWreck(1, plan);
        if (wreck.path == null) Assert.IsNull(PathNear.Of(wreck.WornPaths(), wreck.centre));
        Assert.IsNull(PathNear.Of(null, Vector2.zero));
    }

    [Test]
    public void ThePathsStonesLieOnItMoreAtItsSides()
    {
        var plan = IslandPlan.MakeKeptHome(1);
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        System.Func<Vector2, float> ground = local => IslandRocks.GroundAt(heights, n, step, plan.half, local);
        var stones = PathStones.Of(plan.WornPaths(), ground, plan.centre);
        Assert.Greater(stones.stones.Count, 50);
        int middle = 0, sides = 0;
        foreach (var s in stones.stones)
        {
            float from = plan.path.From(new Vector2(s.x, s.z) + plan.centre);
            Assert.LessOrEqual(from, HillPath.Worn * 1.2f + 1e-3f);
            if (from < HillPath.Worn * 0.4f) middle++;
            else sides++;
        }
        Assert.Greater(sides, middle);
        Assert.AreEqual(stones.verts.Count, stones.tris.Count);
        Assert.AreEqual(stones.verts.Count, PathStones.Of(plan.WornPaths(), ground, plan.centre).verts.Count);
    }
}
