// Chalk's squares whole (C119, the user after C115's stills: Towa, Fapath and Pegok ran together into one torn paved field at the landing): on Tonos no two squares overlap, nor any the market, two that would have overlapping merged into one with one sarsen and its ring of shops; and the quay opens straight into the landing's harbour square; and (C119; brief 489, #1769) every square is levelled whole, and every street that reaches it from another terrace has its stair, or comes up or down to its height.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class CitySquaresWholeTests
{
    public const float QuayOpens = 2f;

    static (IslandShape shape, CityPlan plan) Tonos()
    {
        CityPlanTests.OnlyInPlay(6, "chalk");
        var settled = CityPlanTests.Settle(6, "chalk");
        return (settled.shape, settled.sites.city);
    }

    [Test]
    public void NoTwoSquaresOverlapNorAnyTheMarketAndEachHasOneSarsen()
    {
        var (_, plan) = Tonos();
        var squares = plan.areas.Where(CitySquares.IsSquare).ToList();
        var discs = squares.Select(a => (name: a.name, at: a.at, r: a.radius)).Prepend((name: "the market", at: plan.market, r: plan.marketRadius)).ToList();
        int overlaps = 0;
        for (int i = 0; i < discs.Count; i++)
            for (int j = i + 1; j < discs.Count; j++)
            {
                float d = (discs[i].at - discs[j].at).magnitude, by = discs[i].r + discs[j].r - d;
                if (by <= 0.01f) continue;
                overlaps++;
                TestContext.Out?.WriteLine($"{discs[i].name} ({discs[i].r:0.0} m) and {discs[j].name} ({discs[j].r:0.0} m) overlap by {by:0.0} m");
            }
        TestContext.Out?.WriteLine($"{plan.name}: {squares.Count} squares, {plan.places?.merged ?? 0} merged into another, {overlaps} overlapping");
        Assert.AreEqual(0, overlaps);
        foreach (var a in squares)
            Assert.AreEqual(1, plan.furniture.Count(t => t.kind == CitySquares.Stone && (t.at - a.at).magnitude <= a.radius), $"{a.name}'s sarsens");
    }

    [Test]
    public void TheQuayOpensStraightIntoTheHarbourSquare()
    {
        var (_, plan) = Tonos();
        var harbour = plan.areas.Where(CitySquares.IsSquare).OrderBy(a => (a.at - plan.quay).magnitude - a.radius).First();
        float off = (harbour.at - plan.quay).magnitude - harbour.radius;
        TestContext.Out?.WriteLine($"{plan.name}: the quay at {plan.quay - plan.market} is {off:0.0} m off {harbour.name}'s edge ({harbour.radius:0.0} m round, at {harbour.at - plan.market})");
        Assert.LessOrEqual(off, QuayOpens);
    }

    [Test]
    public void EverySquareIsLevelledWholeAndEveryStreetComesToItOrHasItsStair()
    {
        var (_, plan) = Tonos();
        var squares = plan.areas.Where(CitySquares.IsSquare).ToList();
        foreach (var a in squares)
        {
            Assert.IsTrue(a.whole, a.name);
            foreach (var s in plan.streets.Where(s => s.way.points.Count >= 2))
                foreach (var p in new[] { s.way.points[0], s.way.points[^1] })
                    if (SquareStairs.OnEdge(a, p)) Assert.AreEqual(a.top, p.y, 0.02f, $"{s.name} reaches {a.name} off its height with no stair");
        }
        var said = plan.squareStairs;
        Assert.IsNotNull(said);
        foreach (var s in said.held) Assert.IsTrue(plan.stairs.Exists(t => t.street == s), $"{s.name} lost its stair down to the square it reaches");
        TestContext.Out?.WriteLine($"{plan.name}: {said.whole} of {said.squares} squares levelled whole; {said.streets} streets reach a square from another terrace: {said.stairs} with a stair on the whole squares ({said.carried} carried along their terrace, {said.fromItsEdge} a square's own from its edge down to a lower street's end), {said.fromBelow} from a lower terrace in all, {said.unfit} with no stair that fits, {said.lanesCut} lanes cut back to a stair's head; {plan.stairs.Count} stairs kept in the plan, {plan.cutBack.Count} cut back with none");
    }
}
