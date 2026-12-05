// How well a city's core lanes read as corridors (C118): on a made lane opening off a chalk market, Fronted counts the metres of its two sides a building stands at the building line of, leaves out where the market meets it, and finds the widest gap, a row of houses with a 16 m gap on one side read as such; the core is the ground within the plan rules' rowCore of the market's edge, a lane far off is not in it, and a kind whose rules name no core has none.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityRowsTests
{
    const float Reach = 60f, Front = 8.7f;

    static (CityPlan plan, CityStreet lane) Made()
    {
        var chalk = CityThemes.Find("chalk");
        var house = chalk.Of(BuildingRole.House);
        var plan = new CityPlan { theme = chalk, name = "made", radius = CityPlans.Radius, marketRadius = 10f, market = Vector2.zero, centre = Vector2.zero };
        CityStreet Lane(Vector2 from, Vector2 to)
        {
            var way = new Way { kind = WayKind.Path, halfWidth = plan.Rules.laneHalf };
            for (float t = 0f; t <= (to - from).magnitude + 1e-3f; t += 2f) way.points.Add(new Vector3(Vector2.Lerp(from, to, t / (to - from).magnitude).x, 0f, Vector2.Lerp(from, to, t / (to - from).magnitude).y));
            var s = new CityStreet { kind = CityStreetKind.Lane, rank = RoadRank.Lane, way = way, name = "Made Lane" };
            plan.streets.Add(s);
            return s;
        }
        var lane = Lane(new Vector2(10f, 0f), new Vector2(60f, 0f));
        Lane(new Vector2(10f, 500f), new Vector2(60f, 500f));
        for (float x = 16f; x <= 56f; x += 8f) plan.plots.Add(new CityPlot { type = house, at = new Vector2(x, Front), front = Vector2.down, width = 8f, depth = house.depth, street = lane });
        for (float x = 16f; x <= 40f; x += 8f) plan.plots.Add(new CityPlot { type = house, at = new Vector2(x, -Front), front = Vector2.up, width = 8f, depth = house.depth, street = lane });
        return (plan, lane);
    }

    [Test]
    public void ARowWithAGapOnOneSideIsMeasuredAsSuch()
    {
        var (plan, lane) = Made();
        var f = CityRows.Fronted(plan, lane, Reach);
        TestContext.Out?.WriteLine($"measured {f.measured:0} m, fronted {f.fronted:0} m ({f.Share * 100f:0}%), widest gap {f.widestGap:0} m at {f.gapAt.x:0},{f.gapAt.y:0}");
        Assert.That(f.measured, Is.InRange(90f, 96f), "the two sides from the market's edge and the building line to the lane's end");
        Assert.That(f.Share, Is.InRange(0.68f, 0.78f));
        Assert.That(f.widestGap, Is.InRange(15f, 18f));
        Assert.That(f.gapAt.x, Is.InRange(43f, 45f));
        Assert.Less(f.gapAt.y, 0f);
        Assert.AreEqual(2f * (plan.Rules.laneHalf + plan.Rules.buildingLine), CityRows.Mouth(plan), 1e-4f);
    }

    [Test]
    public void TheCoreIsTheGroundRoundTheMarketAndOnlyAKindThatNamesOneHasIt()
    {
        var (plan, lane) = Made();
        Assert.IsTrue(CityRows.InPlay(plan));
        Assert.Greater(plan.Rules.rowCore, 0f);
        Assert.AreEqual(new[] { lane }, CityRows.CoreStreets(plan, plan.Rules.rowCore).ToArray());
        Assert.IsTrue(CityRows.Core(plan, new Vector2(10f + plan.Rules.rowCore - 0.5f, 0f)));
        Assert.IsFalse(CityRows.Core(plan, new Vector2(10f + plan.Rules.rowCore + 0.5f, 0f)));
        foreach (var rules in CityPlanRules.All.Where(r => r.layout != CityLayout.StreetAndPlots))
        {
            Assert.AreEqual(0f, rules.rowCore, $"{rules.layout} names no core");
            Assert.IsFalse(rules.Blocks, $"{rules.layout} lays no blocks");
        }
        Assert.IsTrue(plan.Rules.Blocks, "chalk lays its core in blocks");
    }
}
