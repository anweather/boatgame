// The hill path's near map (F63): on the path's line it reads about 0, beside the path the distance to it, past Range and off the map Range; an island with no path has none.
using NUnit.Framework;
using UnityEngine;

public class PathNearTests
{
    [Test]
    public void ItReadsTheDistanceToThePath()
    {
        var plan = IslandPlan.MakeHome(1);
        var map = PathNear.Of(plan);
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
        var plan = IslandPlan.MakeHome(1);
        var wreck = IslandPlan.MakeWreck(1, plan);
        if (wreck.path == null) Assert.IsNull(PathNear.Of(wreck));
        Assert.IsNull(PathNear.Of(null));
    }
}
