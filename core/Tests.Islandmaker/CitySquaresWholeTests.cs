// Chalk's squares whole (C119, the user after C115's stills: Towa, Fapath and Pegok ran together into one torn paved field at the landing): on Tonos no two squares overlap, nor any the market, two that would have overlapping merged into one with one sarsen and its ring of shops; and the quay opens straight into the landing's harbour square.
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
}
