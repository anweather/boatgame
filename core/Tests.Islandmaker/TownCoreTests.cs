// Chalk's town core laid in blocks before its houses (C118, the user, 2026-12-04, "Lay blocks first"): on Tonos the core's lanes run along the market's terrace on its contour a block apart (round 3, 2026-12-05) with rows of houses along them, each row's houses side wall to side wall at the building line, no two buildings over one another, no lane but the blocks' own laid inside the core after them; and the rows measure (CityRows) printed, each core lane's share fronted and its widest gap; the market's terrace's lanes (the user, 2026-12-05: the 80% is theirs alone), their gaps filled last, round the bends and to the lanes' ends (C135), over 80% fronted in all, a lane's metres beside the market's stalls and the small squares left out, each lane's share printed, the homes still as many as the households.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class TownCoreTests
{
    const float Touching = 0.05f;

    static CityPlan Tonos()
    {
        CityPlanTests.OnlyInPlay(6, "chalk");
        return CityPlanTests.Settle(6, "chalk").sites.city;
    }

    [Test]
    public void TonosCoreIsLaidInBlocksAndItsRowsStandSideWallToSideWall()
    {
        var plan = Tonos();
        Assert.IsTrue(TownCore.InPlay(plan));
        var rows = plan.plots.Where(p => p.row).ToList();
        int touching = rows.Count(p => rows.Any(q => q != p && Mathf.Abs((q.at - p.at).magnitude - p.width) < Touching && Mathf.Abs(Vector2.Dot(q.front, p.front) - 1f) < 1e-3f));
        TestContext.Out?.WriteLine($"{plan.name}: {rows.Count} buildings in the core's rows, {touching} of them wall to wall with a neighbour; {plan.plots.Count(CityPlans.Home)} homes");
        Assert.GreaterOrEqual(rows.Count, 40);
        Assert.Greater(touching, rows.Count / 2);
        foreach (var p in rows)
        {
            Assert.IsTrue(TownCore.InCore(plan, p.at) || p.street != null && p.street.main, $"a row's {p.type.name} at {p.at - plan.market} is in the core or on the main street");
            if (CityPlans.Home(p)) Assert.LessOrEqual(CityPlotRules.FrontOff(plan, p), plan.Rules.buildingLine + 1e-3f, $"a row's {p.type.name} at {p.at - plan.market} fronts at the building line");
        }
        foreach (var p in plan.plots)
            foreach (var q in plan.plots)
                if (p.row && p != q && (p.at - q.at).magnitude < p.width + p.depth && TownCore.Overlaps(p, q)) Assert.Fail($"a {p.type.name} at {p.at - plan.market} over a {q.type.name} at {q.at - plan.market}");
        float mouth = CityRows.Mouth(plan);
        var core = CityRows.CoreStreets(plan, plan.Rules.rowCore);
        int over = 0, closed = 0;
        foreach (var s in core)
        {
            var f = CityRows.Fronted(plan, s);
            if (f.Share > 0.8f) over++;
            if (f.widestGap <= mouth) closed++;
        }
        TestContext.Out?.WriteLine($"{core.Count} core lanes: {over} fronted over 80%, {closed} with no gap wider than a lane's mouth ({mouth:0.0} m)");
    }

    [Test]
    public void TonosMarketTerracesLanesAreMeasuredAndItsGapsHousesAreAsManyHomesLeftOpen()
    {
        var plan = Tonos();
        var lanes = CityRows.TerraceLanes(plan);
        float measured = 0f, fronted = 0f, mouth = CityRows.Mouth(plan);
        int over = 0, closed = 0;
        foreach (var s in lanes)
        {
            var f = CityRows.Fronted(plan, s);
            measured += f.measured;
            fronted += f.fronted;
            if (f.Share > 0.8f) over++;
            if (f.widestGap <= mouth) closed++;
            TestContext.Out?.WriteLine($"  {s.name} ({s.Length:0} m): fronted {f.Share * 100f:0}% of {f.measured:0} m, widest gap {f.widestGap:0} m");
        }
        TestContext.Out?.WriteLine($"{lanes.Count} lanes on the market's terrace: {over} fronted over 80%, {closed} with no gap wider than a lane's mouth; in all {fronted / measured * 100f:0}% of {measured:0} m; {plan.plots.Count(CityPlans.Home)} homes");
        Assert.GreaterOrEqual(lanes.Count, 6);
        Assert.Greater(fronted / measured, 0.8f, "the market's terrace's lanes are fronted over 80%, beside the market's stalls and the small squares left out");
        Assert.AreEqual(plan.housesWanted, plan.plots.Count(CityPlans.Home) + plan.gardens, "the gaps' houses are as many homes left open on the outskirts, and the hill's gardens (C125) as many homes more");
    }
}
