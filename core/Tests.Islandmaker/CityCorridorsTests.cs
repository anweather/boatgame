// Chalk's squares read as squares and its lanes as corridors (C114, the user after C112's stills: the squares hardly read as squares, the paving patchy on the slope with grass through it, the three-floor houses standing back behind grass banks): on Tonos every plot on a square's edge is a shop or a works, the homes lost made up by two households to a home so it still houses its 239 households; its flint houses mix two and three floors, two on a shallow plot and for the poor, and (C125) by its quarter's look where it names floors (three on the hill, two at most in the poor quarter); every home's front stands within the building line of a street's or a square's edge with its floor within a door step of the street there; every square's ground is levelled at its top, or where it stood farther off stepped a step at a time (where two squares overlap, the first laid's ground; C115: the island's main street from the landing too ends on a square's edge); and a city whose rules ask for none of this lays its homes as before.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class CityCorridorsTests
{
    const float LevelWithin = 0.05f, Every = 1f;

    static (IslandShape shape, CityPlan plan) Tonos()
    {
        CityPlanTests.OnlyInPlay(6, "chalk");
        var settled = CityPlanTests.Settle(6, "chalk");
        return (settled.shape, settled.sites.city);
    }

    [Test]
    public void EveryPlotOnASquaresEdgeIsAShopOrAWorksAndTonosHousesItsHouseholds()
    {
        var (_, plan) = Tonos();
        Assert.IsTrue(plan.Rules.edgeTrades, "chalk's rules trade the squares' edges");
        var fronting = CitySquareFronts.Fronting(plan);
        TestContext.Out?.WriteLine($"{plan.name}: {fronting.Count} plots on its squares' edges: {string.Join(", ", fronting.GroupBy(p => p.type.name).Select(g => $"{g.Key} {g.Count()}"))}");
        Assert.Greater(fronting.Count, 0);
        foreach (var p in fronting) Assert.IsFalse(CityPlans.Home(p), $"a {p.type.name} on a square's edge at {p.at - plan.market}");
        var homes = plan.plots.Where(CityPlans.Home).ToList();
        int households = homes.Sum(p => p.households.Length), two = homes.Count(p => p.households.Length > 1);
        TestContext.Out?.WriteLine($"{plan.name}: {households} households of {plan.housesWanted} wanted in {homes.Count} homes, {two} of them holding two; {plan.people} people");
        Assert.GreaterOrEqual(households, plan.housesWanted);
        foreach (var p in homes) Assert.LessOrEqual(p.households.Length, plan.Rules.mostHouseholds, $"a {p.type.name} at {p.at - plan.market}");
        Assert.AreEqual(households - homes.Count, two, "a home holds one household or two");
    }

    [Test]
    public void FlintHousesMixTwoAndThreeFloors()
    {
        var (_, plan) = Tonos();
        var houses = plan.plots.Where(p => p.type.role == BuildingRole.House).ToList();
        foreach (var p in houses)
        {
            var look = CityPlans.LookAt(plan, p.at);
            bool tallHere = look != null && look.floors > 0 ? look.floors >= plan.Rules.tallFloors : p.standing == Standing.Middle;
            bool low = p.depth + 0.01f < plan.Rules.tallDepth || !tallHere || !CityPlans.Holds(p);
            Assert.AreEqual(low ? CityPlans.StoreysOf(p) : plan.Rules.tallFloors, p.storeys, $"a {p.type.name} {p.width:0.0} x {p.depth:0.0}, {p.standing}");
        }
        var mix = houses.GroupBy(p => p.storeys).OrderBy(g => g.Key).ToList();
        TestContext.Out?.WriteLine($"{plan.name}: {string.Join(", ", mix.Select(g => $"{g.Count()} of {g.Key} floors"))}; of two: {houses.Count(p => p.storeys < plan.Rules.tallFloors && p.depth + 0.01f < plan.Rules.tallDepth)} on a shallow plot, {houses.Count(p => p.storeys < plan.Rules.tallFloors && p.standing == Standing.High)} in the high quarter, {houses.Count(p => p.storeys < plan.Rules.tallFloors && p.standing == Standing.Low)} poor; {plan.Count(BuildingRole.PoorHouse)} lean-to cottages of {plan.theme.Of(BuildingRole.PoorHouse).floors}");
        Assert.Greater(houses.Count(p => p.storeys >= plan.Rules.tallFloors), 0, "three floors");
        Assert.Greater(houses.Count(p => p.storeys < plan.Rules.tallFloors), 0, "two floors");
    }

    [Test]
    public void EveryHomeFrontsItsStreetAtTheBuildingLineAndItsDoorStep()
    {
        var (shape, plan) = Tonos();
        Assert.IsTrue(plan.Rules.FrontsAtTheLine);
        var homes = plan.plots.Where(CityPlans.Home).ToList();
        var offs = new List<float>();
        var steps = new List<float>();
        foreach (var p in homes)
        {
            float off = CityPlotRules.FrontOff(plan, p);
            offs.Add(off);
            Assert.LessOrEqual(off, plan.Rules.buildingLine, $"a {p.type.name} at {p.at - plan.market} stands {off:0.0} m back from its street");
            Assert.IsTrue(CityOnTheBeds.DoorHeight(shape, plan, p, out float y), $"a {p.type.name} at {p.at - plan.market}: no street at its door");
            steps.Add(p.floor - y);
            Assert.LessOrEqual(Mathf.Abs(p.floor - y), plan.Rules.doorStep + 0.01f, $"a {p.type.name} at {p.at - plan.market}: its floor {p.floor:0.00} m, its street {y:0.00} m at its door");
        }
        offs.Sort();
        steps.Sort();
        TestContext.Out?.WriteLine($"{plan.name}: {homes.Count} homes, each front {offs[0]:0.0} to {offs[offs.Count - 1]:0.0} m off its street's edge (the building line {plan.Rules.buildingLine:0.0} m); floor less street at the door {steps[0]:0.00} to {steps[steps.Count - 1]:0.00} m; {plan.offTheLine} houses taken off the line and housed again, {plan.doorsSetDown} set down to their street, {plan.doorsRaised} raised to it");
    }

    [Test]
    public void EverySquaresGroundIsLevelledAtItsTopOrStepped()
    {
        var (shape, plan) = Tonos();
        var squares = plan.areas.Where(CitySquares.IsSquare).ToList();
        Assert.AreEqual(squares.Count, plan.levelled);
        int whole = 0;
        foreach (var a in squares)
        {
            Assert.IsFalse(float.IsNegativeInfinity(a.top), $"{a.name} has no top");
            int all = 0, level = 0, stepped = 0, banked = 0;
            for (float z = -a.radius; z <= a.radius; z += Every)
                for (float x = -a.radius; x <= a.radius; x += Every)
                {
                    var q = a.at + new Vector2(x, z);
                    if (x * x + z * z > a.radius * a.radius || (squares.FirstOrDefault(o => (q - o.at).sqrMagnitude <= o.radius * o.radius) ?? a) != a || plan.streets.Exists(s => s.way.Near(q) && s.way.Nearest(q, out _) <= s.way.halfWidth + StreetBeds.Shoulder)) continue;
                    float h = shape.Height(q);
                    all++;
                    float off = h - a.top, onStep = Mathf.Abs(off - Mathf.Round(off / plan.Rules.squareStep) * plan.Rules.squareStep);
                    if (Mathf.Abs(off) <= LevelWithin) level++;
                    else if (Mathf.Abs(off) > plan.Rules.squareRise && onStep <= LevelWithin) stepped++;
                    else
                    {
                        Assert.IsTrue(Banked(plan, q, h), $"{a.name}: {h:0.00} m at {q - a.at}, its top {a.top:0.00} m, neither level with it, nor on a step, nor on a lower street's bank");
                        banked++;
                    }
                }
            if (level == all) whole++;
            TestContext.Out?.WriteLine($"{a.name}: {a.radius:0.0} m round, its top {a.top:0.0} m, {level} of {all} square metres level, {stepped} stepped {plan.Rules.squareStep:0.0} m a step, {banked} banked down to a lower street");
        }
        TestContext.Out?.WriteLine($"{plan.name}: {whole} of {squares.Count} squares level whole");
    }

    static bool Banked(CityPlan plan, Vector2 q, float h)
    {
        foreach (var s in plan.streets)
        {
            if (!s.way.Near(q)) continue;
            float off = s.way.Nearest(q, out float y) - s.way.halfWidth - StreetBeds.Shoulder;
            if (h <= y + Mathf.Max(0f, off) * StreetBeds.Bank + LevelWithin) return true;
        }
        return false;
    }

    [Test]
    public void ACityWhoseRulesAskForNoneOfItLaysItsHomesAsBefore([Values(13, 1)] int seed)
    {
        CityPlanTests.OnlyInPlay(seed, "bone");
        var plan = CityPlanTests.Settle(seed, "bone").sites.city;
        Assert.IsFalse(plan.Rules.edgeTrades || plan.Rules.FrontsAtTheLine || plan.Rules.squareRise > 0f || plan.Rules.mostHouseholds > 1);
        Assert.AreEqual(0, plan.offTheLine + plan.doorsSetDown + plan.doorsRaised + plan.levelled, $"seed {seed}");
    }
}
