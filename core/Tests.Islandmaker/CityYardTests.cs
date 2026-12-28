// A great city's yard reaches the water, its market is a square and no door opens over water (C42): on four seeds of each of the nine themes, every yard's foot stands in water of the ship's draught with a way of that depth out to the open sea, a slip's ground running down from its head to its foot with the ship lying on it; a yard not laid is said in the plan; every city lays the squares its own design promises (docs/design/cities/<kit>/plan.md); no door's step lies under the sea's reach but on a quay or a boardwalk; and each check finds the fault on a plan left without its mending.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class CityYardTests
{
    static List<(string what, IslandShape shape, CityPlan plan)> cities;

    static List<(string what, IslandShape shape, CityPlan plan)> Cities()
    {
        if (cities != null) return cities;
        cities = new List<(string, IslandShape, CityPlan)>();
        foreach (var (seed, theme) in CityShoreTests.InPlay)
        {
            var (shape, sites) = CityPlanTests.Settle(seed, theme);
            cities.Add(($"seed {seed} {theme} {sites.city.name}", shape, sites.city));
        }
        return cities;
    }

    static string Faults(CityPlan plan, IslandShape shape)
    {
        var slip = plan.slip;
        if (slip == null) return "no slip in the plan";
        float depth = CityYard.Depth(shape, slip.foot);
        if (depth < ShipAccess.Draft - 1e-3f) return $"{depth:0.00} m of water at its foot";
        if (CityYard.WayOut(shape, plan, slip.foot).Count == 0) return "no way of her draught out to the open sea";
        return null;
    }

    [Test]
    public void EveryYardsFootStandsInWaterOfTheShipsDraughtWithAWayOutToTheOpenSea()
    {
        int yards = 0;
        foreach (var (what, shape, plan) in Cities())
        {
            if (plan.shipyard == null)
            {
                Assert.That(plan.absent.Exists(a => a.StartsWith(plan.theme.Of(BuildingRole.Shipyard).name + ":") || a.StartsWith("shipyard:")), $"{what}: no yard, and the plan does not say why");
                continue;
            }
            yards++;
            Assert.IsNull(Faults(plan, shape), $"{what}: its {plan.shipyard.type.name}");
            Assert.IsTrue(plan.slip.Holds, what);
            TestContext.Out?.WriteLine($"{what}: {plan.shipyard.type.name}, {CityYard.Depth(shape, plan.slip.foot):0.0} m at its foot, {(plan.slip.dredged ? "dredged" : "its own water")}, the ship lies {(plan.slip.afloat ? "afloat" : $"with her keel {plan.slip.keelFrom:0.0} to {plan.slip.keelTo:0.0} m")}");
        }
        Assert.GreaterOrEqual(yards, CityShoreTests.InPlay.Length - 1, "a yard in every city but one");
    }

    [Test]
    public void ASlipIsGroundThatRunsDownIntoTheWaterWithTheShipOnIt()
    {
        foreach (var (what, shape, plan) in Cities())
        {
            var slip = plan.slip;
            if (slip == null || slip.afloat) continue;
            var yard = plan.shipyard;
            Assert.GreaterOrEqual(slip.headHeight, CityPlans.Freeboard - 1e-3f, $"{what}: its head at the quay's height or over it");
            Assert.AreEqual(slip.headHeight, shape.Height(slip.head + slip.along * 0.5f), 0.1f, $"{what}: the ground at its head");
            Assert.AreEqual(-CityYard.FootDepth, slip.footHeight, 1e-3f, what);
            float run = (slip.foot - slip.head).magnitude, last = float.MaxValue;
            Assert.Greater(run, yard.depth, $"{what}: the ways run on past the yard into the water");
            for (float t = 1f; t < run; t += 2f)
            {
                float h = shape.Height(slip.head + slip.along * t);
                Assert.LessOrEqual(h, last + 1e-3f, $"{what}: the slip runs down, {t:0} m from its head");
                last = h;
            }
            Assert.Less(shape.Height(slip.head + slip.along * (run - 1f)), -ShipAccess.Draft, $"{what}: under her draught at its foot");
            Assert.GreaterOrEqual(CityYard.GradeOf(slip.headHeight, yard.depth), CityYard.BedGrade - 1e-5f, what);
            Assert.LessOrEqual(CityYard.GradeOf(slip.headHeight, yard.depth), CityYard.BedSteepest + 1e-5f, what);
            float from = Vector2.Dot(slip.shipFrom - slip.head, slip.along), to = Vector2.Dot(slip.shipTo - slip.head, slip.along);
            Assert.That(from, Is.GreaterThanOrEqualTo(0f), $"{what}: the ship lies on the bed");
            Assert.LessOrEqual(to, yard.depth + 1e-3f, $"{what}: the ship lies on the bed");
            Assert.GreaterOrEqual(to - from, ShipBerth.Needs.z - 0.1f, $"{what}: the ship's length on it");
            Assert.Greater(slip.keelFrom, slip.keelTo, $"{what}: her keel falls toward the water");
            Assert.Greater(slip.keelFrom, 0f, $"{what}: her bow over the sea");
        }
    }

    [Test]
    public void TheCheckFindsAYardsEndInShallowsWithoutItsSlip()
    {
        var (shape, sites) = CityPlanTests.Lay(13, "bone");
        var plan = sites.city;
        Assert.IsNull(Faults(plan, shape), "Mawas");
        var end = CityYard.Back(plan.shipyard);
        float laid = CityYard.Depth(shape, end);
        CityYard.Undo(shape);
        float natural = CityYard.Depth(shape, end);
        TestContext.Out?.WriteLine($"Mawas's {plan.shipyard.type.name}: the water at its bed's end {laid:0.00} m on its slip, {natural:0.00} m on the island's own ground");
        Assert.Less(natural, ShipAccess.Draft, "the ground left as it was holds no ship at the yard's end");
        Assert.IsNotNull(Faults(new CityPlan { theme = plan.theme, anchorage = plan.anchorage, centre = plan.centre, radius = plan.radius, slip = new CitySlip { foot = end } }, shape));
    }

    [Test]
    public void AYardWithNoWayOutHasOneDredged()
    {
        var (shape, sites) = CityPlanTests.Lay(13, "bone");
        var plan = sites.city;
        var slip = plan.slip;
        CityYard.Undo(shape);
        for (int k = 0; k < 16; k++)
        {
            float a = k * Mathf.PI / 8f, b = (k + 1) * Mathf.PI / 8f;
            var p = slip.foot + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 30f;
            var q = slip.foot + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * 30f;
            shape.works.Add(new Earthwork { kind = EarthworkKind.Slip, at = p - (q - p).normalized * 4f, to = q + (q - p).normalized * 4f, radius = 6f, level = -1.5f, terrace = 30f, depth = 1.5f, rim = 0f });
        }
        var shoal = shape.works.Count;
        Assert.IsEmpty(CityYard.WayOut(shape, plan, slip.foot), "the shoal closes the way out");
        var laid = CityYard.Lay(shape, plan);
        TestContext.Out?.WriteLine($"Mawas behind a shoal: dredged {laid.dredged}, {laid.depth:0.0} m at the foot, a way out of {laid.wayOut.Count} points; {shape.works.Count - shoal - 1} cuts dredged");
        Assert.IsTrue(laid.dredged);
        Assert.IsTrue(laid.Holds);
        Assert.Greater(shape.works.Count(w => w.kind == EarthworkKind.Dredge), 0);
    }

    static string PlanOf(CityTheme theme)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "docs", "design", "cities"))) d = d.Parent;
        Assert.That(d, Is.Not.Null);
        return File.ReadAllText(Path.Combine(d.FullName, "docs", "design", "cities", CityThemes.KitOf(theme).id, "plan.md"));
    }

    [Test]
    public void EveryCityLaysTheSquaresItsDesignPromises()
    {
        foreach (var theme in CityThemes.All) Assert.GreaterOrEqual(CityYard.PromisedSquares(PlanOf(theme)), 1, $"{theme.id}'s plan.md says how many squares it promises");
        foreach (var (what, shape, plan) in Cities())
        {
            Assert.AreEqual(CityYard.PromisedSquares(PlanOf(plan.theme)), CityYard.SquaresLaid(plan), what);
            var square = plan.areas.Find(a => a.kind == CityYard.Square);
            Assert.IsNotNull(square, $"{what}: the market is a square");
            Assert.AreEqual(plan.market, square.at, what);
            Assert.AreEqual(plan.marketRadius, square.radius, 1e-3f, what);
            foreach (var p in plan.plots.Where(p => !(plan.theme.afloat && p == plan.great)))
                foreach (var q in p.Points(CityPlans.Cell, true))
                    Assert.Greater((q - square.at).magnitude, square.radius * 0.9f, $"{what}: {p.type.name} stands in the square");
        }
    }

    [Test]
    public void NoDoorOpensOverWaterButOntoAQuay()
    {
        int quays = 0;
        foreach (var (what, shape, plan) in Cities())
        {
            Assert.IsEmpty(CityYard.DoorsOverWater(shape, plan).Select(p => $"{p.type.name} at {p.at}, its step {shape.Height(CityYard.DoorStepAt(p)):0.00} m"), what);
            foreach (var e in plan.waterfront.Where(e => e.door))
            {
                Assert.AreEqual(CityPlans.Freeboard, e.top, 1e-3f, what);
                Assert.AreEqual(CityShore.Boards(plan), e.kind == CityEdgeKind.Boardwalk, what);
            }
            quays += plan.doorQuays;
        }
        TestContext.Out?.WriteLine($"{quays} doors open onto a quay laid before them");
    }

    [Test]
    public void TheCheckFindsADoorOverWaterOnAPlanLeftWithoutItsQuays()
    {
        int found = 0;
        foreach (var (what, _, shared) in Cities().Where(c => c.plan.doorQuays > 0 && !CityShore.Boards(c.plan)).Take(3))
        {
            var (shape, sites) = CityPlanTests.Lay(int.Parse(what.Split(' ')[1]), what.Split(' ')[2]);
            var plan = sites.city;
            var kept = shape.banks.All.Take(shape.banks.Count - plan.doorQuays).ToList();
            var all = shape.banks.All.ToList();
            var doors = plan.waterfront.Where(e => e.door).ToList();
            shape.banks.Clear();
            foreach (var b in kept) shape.banks.Add(b);
            plan.waterfront.RemoveAll(e => e.door);
            var over = CityYard.DoorsOverWater(shape, plan);
            TestContext.Out?.WriteLine($"{what} without its door quays: {string.Join(", ", over.Select(p => p.type.name))}");
            found += over.Count;
            shape.banks.Clear();
            foreach (var b in all) shape.banks.Add(b);
            plan.waterfront.AddRange(doors);
        }
        Assert.Greater(found, 0);
    }
}
