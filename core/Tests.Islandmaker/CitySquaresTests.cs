// Chalk's squares where its streets meet (C112, the user: the roads all collide in the middle, "pretty terrible"; lay it as European city maps do): on Tonos every meeting of three or more of its streets (CityPlanRules.squareArms, of squareRank or above) off the market is a square, a place of use Sarsen with its standing sarsen at its middle and smaller than the market; no street runs into a square or the market past its edge; the square's frontage is shops and works where the city has them to give; Tonos still houses its 239 households; a city whose rules ask for no squares lays none; and chalk's lanes are narrower and its flint houses taller where the plot holds the whole house (C114: and is deep enough, and the house of middle standing).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class CitySquaresTests
{
    static readonly (int seed, string which)[] Laid = { (6, "chalk"), (13, "bone"), (1, "bone") };

    const float OnTheEdge = 0.05f;

    static CityPlan Plan(int seed, string which)
    {
        CityPlanTests.OnlyInPlay(seed, which);
        return CityPlanTests.Settle(seed, which).sites.city;
    }

    static float Off(List<Vector2> line, Vector2 at)
    {
        float least = float.MaxValue;
        for (int k = 1; k < line.Count; k++)
        {
            var a = line[k - 1];
            var ab = line[k] - a;
            float t = Mathf.Clamp01(Vector2.Dot(at - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            least = Mathf.Min(least, (a + ab * t - at).magnitude);
        }
        return least;
    }

    [Test]
    public void EveryMeetingOfThreeOrMoreStreetsOnTonosIsASquareWithItsSarsen()
    {
        var plan = Plan(6, "chalk");
        Assert.IsTrue(plan.Rules.Squares, "chalk's rules ask for squares");
        var squares = plan.areas.Where(CitySquares.IsSquare).ToList();
        TestContext.Out?.WriteLine($"{plan.name}: {squares.Count} squares: {string.Join("; ", squares.Select(q => $"{q.name} at {q.at - plan.market} {q.radius:0.0} m"))}");
        Assert.Greater(squares.Count, 2, "squares beside the market");
        foreach (var m in CitySquares.Find(plan))
        {
            TestContext.Out?.WriteLine($"meeting at {m.at - plan.market} spread {m.spread:0.0}: {string.Join(", ", m.arms.Select(a => $"{a.street.name ?? a.street.rank.ToString()} {a.bearing:0}"))}; nearest square {squares.Select(q => (q.at - m.at).magnitude - q.radius).DefaultIfEmpty(999f).Min():0.0} m past its edge");
            if (m.atMarket) continue;
            var held = plan.areas.Find(a => CitySquares.IsSquare(a) && (a.at - m.at).magnitude <= a.radius);
            Assert.IsNotNull(held, $"the meeting of {string.Join(", ", m.arms.Select(a => a.street.name ?? a.street.rank.ToString()))} at {m.at - plan.market} is no square");
        }
        var streets = CitySquares.Streets(plan);
        var lines = streets.ConvertAll(CityStreetCrossings.Line);
        for (int i = 0; i < lines.Count; i++)
            for (int j = i + 1; j < lines.Count; j++)
                foreach (var (at, _) in CityStreetCrossings.Crossings(lines[i], lines[j]))
                    Assert.IsTrue(CitySquares.OnADisc(plan, at, 0f), $"{streets[i].name} crosses {streets[j].name} at {at - plan.market}, in no square");
        foreach (var q in squares)
        {
            Assert.IsFalse(string.IsNullOrEmpty(q.name), $"a square at {q.at - plan.market} has no name");
            Assert.Less(q.radius, plan.marketRadius, $"{q.name}: the market is the greatest");
            Assert.IsTrue(plan.furniture.Exists(f => f.kind == CitySquares.Stone && (f.at - q.at).magnitude <= q.radius * 0.5f), $"{q.name}: its sarsen at its middle");
        }
        Assert.IsTrue(plan.furniture.Exists(f => f.kind == CitySquares.Stone && (f.at - plan.market).magnitude <= plan.marketRadius * 0.5f), "the market's sarsen at its middle");
    }

    [Test]
    public void NoStreetRunsIntoASquareOrTheMarketPastItsEdge()
    {
        var plan = Plan(6, "chalk");
        var discs = CitySquares.Discs(plan);
        int ending = 0;
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge || plan.waterfront.Exists(e => e.street == s)) continue;
            var line = CityStreetCrossings.Line(s);
            foreach (var (at, r) in discs)
            {
                float off = Off(line, at);
                Assert.GreaterOrEqual(off, r - OnTheEdge, $"{s.name ?? s.rank.ToString()} ({s.rank}) runs {r - off:0.0} m into the square at {at - plan.market}");
                if (off <= r + 0.5f) ending++;
            }
        }
        TestContext.Out?.WriteLine($"{plan.name}: {ending} street ends on {discs.Count} squares' edges (the market's among them)");
    }

    [Test]
    public void TonosStillHousesItsPeopleAndItsSquaresAreFrontedByShopsAndWorks()
    {
        var plan = Plan(6, "chalk");
        int homes = plan.plots.Count(CityPlans.Home);
        int households = plan.plots.Where(CityPlans.Home).Sum(p => p.households.Length);
        TestContext.Out?.WriteLine($"{plan.name}: {households} households in {homes} homes ({plan.Count(BuildingRole.House)} houses, {plan.Count(BuildingRole.PoorHouse)} poor) of {plan.housesWanted} wanted");
        Assert.GreaterOrEqual(households, plan.housesWanted);
        var fronting = CitySquareFronts.Fronting(plan);
        int trades = fronting.Count(p => !CityPlans.Home(p));
        TestContext.Out?.WriteLine($"{plan.name}: {fronting.Count} plots front its squares, {trades} of them shops and works: {string.Join(", ", fronting.GroupBy(p => p.type.name).Select(g => $"{g.Key} {g.Count()}"))}");
        int giveable = plan.plots.Count(p => CitySquareFronts.Trades(p) && !fronting.Contains(p) && !CityWorkshops.RowMate(plan, p));
        if (giveable > 0) Assert.IsFalse(fronting.Exists(CityPlans.Home), $"{giveable} shops and works stand off the squares while a home fronts one");
    }

    [Test]
    public void ChalksLanesAreNarrowerAndItsFlintHousesTallerWhereThePlotHoldsThem()
    {
        var plan = Plan(6, "chalk");
        var bone = CityPlanRules.Of(CityLayout.SpineAndRibs);
        Assert.Less(plan.Rules.laneHalf, bone.laneHalf, "chalk's lanes narrower than bone's");
        foreach (var s in plan.streets.Where(s => s.rank == RoadRank.Lane && s.kind != CityStreetKind.Bridge && !s.island))
        {
            float quarters = plan.Rules.LaneHalfIn(CityQuarterLooks.KindOf(plan, s));
            Assert.IsTrue(Mathf.Abs(s.way.halfWidth - plan.Rules.laneHalf) < 1e-4f || Mathf.Abs(s.way.halfWidth - quarters) < 1e-4f, $"{s.name}: {s.way.halfWidth} of {plan.Rules.laneHalf} or its quarter's {quarters}");
        }
        var houses = plan.plots.Where(p => p.type.role == BuildingRole.House).ToList();
        int tall = houses.Count(p => p.storeys >= plan.Rules.tallFloors);
        TestContext.Out?.WriteLine($"{plan.name}: {tall} of {houses.Count} flint houses of {plan.Rules.tallFloors} floors");
        foreach (var p in houses) Assert.AreEqual(CityPlans.Tall(plan, p) ? Mathf.Max(plan.Rules.tallFloors, CityPlans.StoreysOf(p)) : CityPlans.StoreysOf(p), p.storeys, $"a {p.type.name} {p.width:0.0} x {p.depth:0.0}");
        Assert.Greater(tall, 0, "flint houses of three floors");
    }

    [Test]
    public void ACityWhoseRulesAskForNoSquaresLaysNone([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        var plan = Plan(city.seed, city.which);
        if (plan.Rules.Squares) return;
        Assert.AreEqual(0, plan.areas.Count(CitySquares.IsSquare), $"seed {city.seed}");
        Assert.IsFalse(plan.furniture.Exists(f => f.kind == CitySquares.Stone), $"seed {city.seed}");
        Assert.AreEqual(0, plan.squares + plan.squaresCut, $"seed {city.seed}");
    }
}
