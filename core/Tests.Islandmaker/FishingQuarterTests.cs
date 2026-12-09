// The valley's poor fishing quarter (C145): its road follows the river's curve within its bank, dry and level across; every home stands on its own levelled pad, the front row on the road and the rows behind climbing the hill on terraces held by walls; no two homes overlap; it has its boats on the bank, its net racks, its fences, its lanes up the hill and its green.
using NUnit.Framework;
using UnityEngine;

public class FishingQuarterTests
{
    static ITestGround Valley => TestGrounds.Of(TestGrounds.Valley);
    static WorkedGround Quarter => (WorkedGround)TestGrounds.Of(FishingQuarter.Key);

    [Test]
    public void TheRoadFollowsTheRiverWithinItsBankDryAndLevelAcross()
    {
        var plan = FishingQuarter.Plan(Valley);
        var g = Quarter;
        float nearest = float.MaxValue, farthest = 0f;
        for (int i = 0; i < plan.road.Count; i++)
        {
            var p = plan.road[i];
            var r = TestGround.RiverAt(p.x, p.y);
            nearest = Mathf.Min(nearest, r.PastEdge);
            farthest = Mathf.Max(farthest, r.PastEdge);
            Assert.Greater(g.Height(p.x, p.y), g.Water + 0.4f, $"dry at {p}");
            if (i == 0) continue;
            var d = (p - plan.road[i - 1]).normalized;
            var across = new Vector2(-d.y, d.x) * (FishingQuarter.RoadWide * 0.45f);
            Assert.AreEqual(g.Height(p.x + across.x, p.y + across.y), g.Height(p.x - across.x, p.y - across.y), 0.06f, $"level across at {p}");
        }
        TestContext.Out?.WriteLine($"road: {plan.road.Count * 2} m, from the water's edge {nearest:0.0} to {farthest:0.0} m; the green at {plan.green}, the landing {plan.landing.from} to {plan.landing.to}");
        Assert.Greater(plan.road.Count * 2f, 180f);
        Assert.Greater(nearest, 4f);
        Assert.Less(farthest, 30f);
    }

    [Test]
    public void EveryHomeStandsOnItsLevelledPadAndTheRowsClimbOnTerraces()
    {
        var plan = FishingQuarter.Plan(Valley);
        var g = Quarter;
        int[] rows = new int[FishingQuarter.Rows];
        foreach (var h in plan.houses)
        {
            rows[h.row]++;
            for (float a = -0.45f; a <= 0.45f; a += 0.15f)
                for (float b = -0.45f; b <= 0.45f; b += 0.15f)
                {
                    var p = h.pad.World(new Vector2(a * h.pad.wide, b * h.pad.deep));
                    Assert.AreEqual(h.pad.floor, g.Height(p.x, p.y), 0.02f, $"house {h.seed} at {p}");
                }
            foreach (var o in plan.houses)
                if (o.seed != h.seed) Assert.Greater(Vector2.Distance(o.pad.centre, h.pad.centre), 3f, $"houses {h.seed} and {o.seed}");
        }
        float wall = 0f;
        foreach (var w in g.Works.walls) wall = Mathf.Max(wall, w.Highest);
        TestContext.Out?.WriteLine($"homes by row: {string.Join(", ", rows)}; {g.Works.walls.Count} walls, the highest {wall:0.00} m");
        Assert.Greater(plan.houses.Count, 50);
        Assert.Greater(rows[0], 10);
        Assert.Greater(rows[3], 4, "the hill is climbed");
        Assert.Greater(wall, 1.5f);
    }

    [Test]
    public void ItHasItsBoatsRacksFencesLanesAndGreen()
    {
        var plan = FishingQuarter.Plan(Valley);
        TestContext.Out?.WriteLine($"{plan.boats.Count} boats, {plan.racks.Count} racks, {plan.fences.Count} fences, {plan.lanes.Count} lanes, {plan.things.Count} things");
        foreach (var l in plan.lanes) if (l.Length > 10) TestContext.Out?.WriteLine($"lane {l[1]} {l[5]} {l[l.Length - 1]}");
        Assert.Greater(plan.boats.Count, 5);
        Assert.Greater(plan.racks.Count, 3);
        Assert.Greater(plan.fences.Count, 20);
        Assert.Greater(plan.things.Count, 60);
        foreach (var (at, _, _) in plan.boats) Assert.Less(TestGround.RiverAt(at.x, at.y).PastEdge, 14f, "a boat by the water");
        foreach (var h in plan.houses) Assert.Greater(Vector2.Distance(h.pad.centre, plan.green), 8f, "the green open");
        Assert.Greater(Quarter.Built().skins.Count, 4);
    }
}
