// Each of Tonos's quarters looks its own (C125, from C121's eye-height read; the user's town design by the five, "district"): its plan rules give each quarter a look (CityQuarterLook), and the plan lays it: the poor quarter's houses low and packed closer than the hill's on narrower lanes, the hill's flint houses tall where their plots hold them and standing apart with gardens between, the works' streets dressed with sheds by its works and the quay's with fish racks, nets and boats by the waterfront, every piece in its own quarter; the households still housed; and a city whose rules give no looks (bone) laid as before.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class CityQuartersTests
{
    static CityPlan Tonos()
    {
        CityPlanTests.OnlyInPlay(6, "chalk");
        return CityPlanTests.Settle(6, "chalk").sites.city;
    }

    static string KindAt(CityPlan plan, Vector2 at) => CityPlans.QuarterAt(plan, at)?.kind;

    [Test]
    public void ThePoorQuarterIsLowAndPackedOnNarrowLanesAndTheHillTallAndApart()
    {
        var plan = Tonos();
        Assert.IsTrue(plan.Rules.Quartered);
        var poor = plan.Rules.LookOf("poor");
        var hill = plan.Rules.LookOf("high");
        var poorRead = CityQuarterLooks.Read(plan, "poor");
        var hillRead = CityQuarterLooks.Read(plan, "high");
        TestContext.Out?.WriteLine($"{plan.name}: poor floors {poorRead.floors:0.00}, apart {poorRead.apart:0.0} m, lanes {poorRead.laneWidth:0.0} m; hill floors {hillRead.floors:0.00}, apart {hillRead.apart:0.0} m, lanes {hillRead.laneWidth:0.0} m; {plan.packed} packed, {plan.lanesNarrowed} lanes narrowed, {plan.gardens} gardens");
        foreach (var p in plan.plots.Where(p => CityPlans.Home(p) && KindAt(plan, p.at) == "poor")) Assert.LessOrEqual(p.storeys, poor.floors, $"a {p.type.name} at {p.at - plan.market} in the poor quarter");
        foreach (var p in plan.plots.Where(p => p.type.role == BuildingRole.House && KindAt(plan, p.at) == "high" && CityPlans.Holds(p) && p.depth + 0.01f >= plan.Rules.tallDepth)) Assert.AreEqual(hill.floors, p.storeys, $"a {p.type.name} at {p.at - plan.market} on the hill");
        Assert.Less(poorRead.floors, hillRead.floors, "the poor quarter lower than the hill");
        Assert.Less(poorRead.apart, hillRead.apart, "the poor quarter's houses closer than the hill's");
        Assert.Less(poorRead.laneWidth, hillRead.laneWidth, "the poor quarter's lanes narrower than the hill's");
        Assert.Greater(plan.packed, 0, "poor homes packed");
        Assert.Greater(plan.lanesNarrowed, 0, "poor lanes narrowed");
        Assert.Greater(plan.gardens, 0, "gardens on the hill");
        Assert.GreaterOrEqual(plan.open.Count(o => o.use == hill.gap && KindAt(plan, o.at) == "high"), plan.gardens, "every garden an open plot of the hill's gap use on the hill");
        foreach (var s in plan.streets.Where(s => s.rank == RoadRank.Lane && Mathf.Abs(s.way.halfWidth - poor.laneHalf) < 1e-4f)) Assert.AreEqual("poor", CityQuarterLooks.KindOf(plan, s), $"{s.name} narrowed");
        Assert.GreaterOrEqual(plan.plots.Where(CityPlans.Home).Sum(p => p.households.Length), plan.housesWanted, "the households housed");
        foreach (var p in plan.plots.Where(CityPlans.Home)) Assert.LessOrEqual(p.households.Length, plan.Rules.mostHouseholds, $"a {p.type.name} at {p.at - plan.market}");
    }

    [Test]
    public void TheWorksAndTheQuayAreDressedByTheirOwnWorkAndEveryPieceStandsInItsQuarter()
    {
        var plan = Tonos();
        var looks = plan.Rules.quarters.Where(l => l.Dressed).ToList();
        Assert.Greater(plan.dressed, 0);
        foreach (var look in looks)
        {
            var pieces = plan.furniture.Where(f => look.dressing.Contains(f.kind)).ToList();
            TestContext.Out?.WriteLine($"{plan.name} {look.kind}: {string.Join(", ", pieces.GroupBy(f => f.kind).Select(g => $"{g.Key} {g.Count()}"))}");
            Assert.Greater(pieces.Count, 0, $"the {look.kind} quarter dressed");
            foreach (var f in pieces)
            {
                Assert.AreEqual(look.kind, KindAt(plan, f.at), $"a {f.kind} at {f.at - plan.market} in its own quarter");
                Assert.IsTrue(CityQuarterLooks.ByItsWork(plan, look, f.at), $"a {f.kind} at {f.at - plan.market} by its quarter's work");
            }
        }
        Assert.AreEqual(plan.dressed, plan.furniture.Count(f => looks.Any(l => l.dressing.Contains(f.kind))));
    }

    [Test]
    public void ACityWhoseRulesGiveNoLooksLaysNone()
    {
        var bone = CityPlanRules.Of(CityLayout.SpineAndRibs);
        Assert.IsFalse(bone.Quartered);
        CityPlanTests.OnlyInPlay(13, "bone");
        var plan = CityPlanTests.Settle(13, "bone").sites.city;
        Assert.AreEqual(0, plan.packed + plan.lanesNarrowed + plan.gardens + plan.dressed);
    }
}
