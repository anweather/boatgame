// Crossing between Tonos's quarters the player sees an edge (C126, from C121's eye-height read; the user's town design by the five, "edge"): its plan rules give each quarter's edge a kit piece (the quay's and the works' flint yard wall, the market's chalk step, the poor quarter's and the hill's quickset hedge, a chalk step where the ground steps), and the plan lays them where the quarters meet, among the houses: the harbour, the market, the works and the poor quarter each edged; every piece on its divide or at a street's mouth by it, on dry ground that is no cliff, clear of every street, doorway, building and the wall; nearly every street that crosses a divide passes an edge; and a city whose rules give no edges (bone) lays none.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class CityQuarterEdgesTests
{
    const float OnTheDivide = 1.5f, MostUnedged = 0.1f;

    static CityPlan Tonos(out IslandShape shape)
    {
        CityPlanTests.OnlyInPlay(6, "chalk");
        var settled = CityPlanTests.Settle(6, "chalk");
        shape = settled.shape;
        return settled.sites.city;
    }

    [Test]
    public void TheHarbourTheMarketTheWorksAndThePoorQuarterAreEachEdgedByTheirOwnPieces()
    {
        var plan = Tonos(out _);
        Assert.IsTrue(plan.Rules.Edged);
        TestContext.Out?.WriteLine($"{plan.name}: {plan.edged} pieces in {plan.quarterEdges.Count} runs, {plan.quarterEdges.Sum(e => e.Length):0} m; {string.Join(", ", plan.quarterEdges.GroupBy(e => e.piece).Select(g => $"{g.Key} {g.Sum(e => e.Length):0} m"))}");
        Assert.AreEqual(plan.edged, plan.quarterEdges.Sum(e => e.line.Count));
        Assert.AreEqual(plan.edged, plan.furniture.Count(f => CityQuarterEdges.IsPiece(plan, f.kind)));
        foreach (var kind in new[] { "harbour", "market", "works", "poor" })
        {
            var names = plan.quarters.Where(q => q.kind == kind).Select(q => q.name).ToList();
            Assert.IsTrue(plan.quarterEdges.Any(e => names.Contains(e.from) || names.Contains(e.to)), $"the {kind} quarter edged");
        }
        foreach (var e in plan.quarterEdges)
        {
            var a = plan.quarters.First(q => q.name == e.from);
            var b = plan.quarters.First(q => q.name == e.to);
            if (e.step) Assert.AreEqual(plan.Rules.edgeStep, e.piece, $"{e.from} | {e.to}");
            else Assert.AreEqual(plan.Rules.EdgeBetween(a.kind, b.kind), e.piece, $"{e.from} | {e.to}");
            if (e.mouth) continue;
            foreach (var p in e.line) Assert.Less(Mathf.Abs((p - a.at).magnitude - (p - b.at).magnitude), OnTheDivide, $"a {e.piece} at {p - plan.market} on the divide of {e.from} and {e.to}");
        }
    }

    [Test]
    public void EveryPieceStandsClearOnDryGroundThatIsNoCliff()
    {
        var plan = Tonos(out var shape);
        float line = CityShore.Line(shape, plan);
        foreach (var f in plan.furniture.Where(f => CityQuarterEdges.IsPiece(plan, f.kind)))
        {
            string what = $"a {f.kind} at {f.at - plan.market}";
            Assert.IsFalse(CityClear.OnAWay(plan, f.at, CityQuarterEdges.StreetRoom), $"{what} in a street");
            Assert.IsFalse(CityClear.AtADoor(plan, f.at), $"{what} in a doorway");
            Assert.IsFalse(CityClear.InABuilding(plan, f.at), $"{what} in a building");
            Assert.IsFalse(CityClear.AtTheWall(plan, f.at), $"{what} at the bank");
            Assert.IsFalse(CityClear.InTheSquare(plan, f.at), $"{what} in a square");
            Assert.AreNotEqual(IslandGround.Cliff, shape.GroundAt(f.at), $"{what} on a cliff");
            Assert.GreaterOrEqual(shape.Height(f.at), line + CityQuarterEdges.Above, $"{what} by the sea");
        }
    }

    [Test]
    public void NearlyEveryStreetCrossingADividePassesAnEdge()
    {
        var plan = Tonos(out _);
        var crossings = CityQuarterEdges.Crossings(plan);
        var bare = crossings.Where(c => !c.Edged).ToList();
        TestContext.Out?.WriteLine($"{plan.name}: {crossings.Count - bare.Count} of {crossings.Count} crossings edged; bare: {string.Join(", ", bare.Select(c => $"{c.street.name} {c.from.name} to {c.to.name}"))}");
        Assert.Greater(crossings.Count, 0);
        Assert.LessOrEqual(bare.Count, crossings.Count * MostUnedged);
        foreach (var c in crossings.Where(c => c.street.rank == RoadRank.Major)) Assert.IsTrue(c.Edged, $"{c.street.name} from {c.from.name} to {c.to.name}");
    }

    [Test]
    public void ACityWhoseRulesGiveNoEdgesLaysNone()
    {
        Assert.IsFalse(CityPlanRules.Of(CityLayout.SpineAndRibs).Edged);
        CityPlanTests.OnlyInPlay(13, "bone");
        var plan = CityPlanTests.Settle(13, "bone").sites.city;
        Assert.AreEqual(0, plan.edged);
        Assert.AreEqual(0, plan.quarterEdges.Count);
    }
}
