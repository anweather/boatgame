// The great cities' plans (C30), on seed 1's five cities and one each of the themes seed 1 does not draw on: the island keeps its landing, the site rules and a quay the ship can reach; the giant's ground is untouched; every street keeps its rank's grade but where it climbs as steps; no plot in the sea (but the hulks', which float), on a cliff or across a street; every plot fronts a street; the major roads are joined and reach the quay, the market and the great building; every plot is a short walk from a major road and from the market; what needs the water touches it; what smokes or stinks lies downwind (or by the theme's own twist) of every house of high standing; the streets are one network, a walk between two doors is at the middle at most 1.4 times the straight line and most are within 1.5, and every street a home fronts has a name (C35); every city lays all its poor houses; the same seed lays the same plan.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class CityPlanTests
{
    static List<(string what, IslandShape shape, IslandSites sites)> cities;

    static readonly (int seed, string which)[] Chosen = { (1, "1"), (1, "2"), (1, "3"), (1, "4"), (1, "5"), (9, "grid"), (13, "bone"), (5, "stilt"), (4, "caps") };

    public static (IslandShape shape, IslandSites sites) Settle(int seed, string which)
    {
        var (placed, ws) = CityThemesTests.World1(seed);
        int key = int.TryParse(which, out int n) ? ws.cityKeys[n - 1] : ws.cityKeys.First(k => ws.ThemeOf(k).id == which);
        var p = placed.First(x => x.key == key);
        var shape = IslandMaker.Fitted(p.recipe, out _);
        return (shape, IslandMaker.Settle(shape, SiteGrant.City, ws.OrderOf(p)));
    }

    static List<(string what, IslandShape shape, IslandSites sites)> Cities()
    {
        if (cities != null) return cities;
        cities = new List<(string, IslandShape, IslandSites)>();
        foreach (var (seed, which) in Chosen)
        {
            var (shape, sites) = Settle(seed, which);
            cities.Add(($"seed {seed} {which} {sites.city.theme.id} {sites.city.name}", shape, sites));
        }
        return cities;
    }

    [Test]
    public void EveryCityKeepsItsLandingTheSiteRulesAndAQuay()
    {
        foreach (var (what, shape, sites) in Cities())
        {
            Assert.IsEmpty(SiteRules.Faults(sites), what);
            Assert.Greater(IslandCheck.Landings(shape).Count, 0, what);
            var best = ShipAccess.Best(shape);
            Assert.IsNotNull(best, what);
            Assert.IsTrue(best.quay, what);
            Assert.IsNotNull(sites.city.great, what + ": a great building");
            Assert.Greater(sites.city.plots.Count, 80, what);
        }
    }

    [Test]
    public void TheGiantsGroundIsUnchanged()
    {
        var giant = Cities().First(c => c.sites.city.theme.id == CityThemes.Giant);
        Assert.IsEmpty(giant.shape.works, "no earthwork on the giant");
        Assert.IsTrue(giant.sites.city.floatingQuay);
        float reach = giant.shape.recipe.Reach;
        for (float y = -reach; y <= reach; y += 7f)
            for (float x = -reach; x <= reach; x += 7f)
            {
                var p = new Vector2(x, y);
                Assert.AreEqual(giant.shape.Natural(p), giant.shape.Height(p), 1e-6f, $"{p}");
            }
    }

    [Test]
    public void EveryStreetKeepsItsRanksGradeButWhereItClimbsAsSteps()
    {
        foreach (var (what, _, sites) in Cities())
            foreach (var s in sites.city.streets)
            {
                if (s.kind == CityStreetKind.Bridge) continue;
                float grade = s.way.grade;
                Assert.LessOrEqual(grade, s.island ? Way.GradeOf(s.way.kind) + 1e-4f : CityLayouts.GradeOf(s.rank) + 1e-4f, what);
                int over = 0;
                for (int k = 1; k < s.way.points.Count; k++)
                {
                    var a = s.way.points[k - 1];
                    var b = s.way.points[k];
                    float run = new Vector2(b.x - a.x, b.z - a.z).magnitude;
                    if (run > 1e-3f && Mathf.Abs(b.y - a.y) / run > grade + 1e-3f) over++;
                }
                Assert.LessOrEqual(over, 2 * s.way.steps + 2, $"{what}: a {s.rank} {s.kind} of {s.Length:0} m");
            }
    }

    [Test]
    public void NoPlotInTheSeaOnACliffOrAcrossAStreet()
    {
        foreach (var (what, shape, sites) in Cities())
        {
            var plan = sites.city;
            foreach (var p in plan.plots)
            {
                foreach (var q in p.Points(CityPlans.Cell))
                {
                    float h = shape.Height(q, out _, out bool lake);
                    if (plan.theme.afloat) Assert.LessOrEqual(h, -CityPlans.BerthDepth + 0.3f, $"{what}: {p.type.name} afloat");
                    else if (p.type.water) Assert.GreaterOrEqual(h, -CityPlans.WaterfrontDeep - 0.3f, $"{what}: {p.type.name} into the shallows");
                    else Assert.IsTrue(h >= 0f || lake && plan.theme.layout == CityLayout.StiltRings, $"{what}: {p.type.name} at {q} in the sea ({h:0.0} m)");
                    foreach (var s in plan.streets)
                        if (s.kind != CityStreetKind.Bridge && s.way.Near(q)) Assert.Greater(s.way.Nearest(q, out _), s.way.halfWidth - CityPlans.Cell, $"{what}: {p.type.name} across a {s.rank} {s.kind}");
                }
                if (plan.theme.afloat) continue;
                foreach (var q in p.Points(CityPlans.Cell * 2f, true))
                    Assert.AreNotEqual(IslandGround.Cliff, shape.GroundAt(q), $"{what}: {p.type.name} on a cliff at {q}");
            }
        }
    }

    [Test]
    public void EveryPlotFrontsAStreetAndIsAShortWalkFromAMajorRoadAndTheMarket()
    {
        foreach (var (what, _, sites) in Cities())
        {
            var plan = sites.city;
            var majors = plan.streets.Where(s => s.rank == RoadRank.Major).ToList();
            foreach (var p in plan.plots)
            {
                Assert.IsTrue(CityLayouts.Fronts(plan, p), $"{what}: {p.type.name} at {p.at} fronts no street");
                Assert.LessOrEqual(majors.Min(s => s.way.Nearest(p.at, out _)), CityLayouts.MajorWalk, $"{what}: {p.type.name} at {p.at}");
                Assert.LessOrEqual((p.at - plan.market).magnitude, CityLayouts.MarketWalk, $"{what}: {p.type.name} at {p.at}");
            }
        }
    }

    [Test]
    public void TheMajorRoadsAreJoinedAndReachTheQuayTheMarketAndTheGreatBuilding()
    {
        foreach (var (what, _, sites) in Cities())
        {
            var plan = sites.city;
            var majors = plan.streets.Where(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge).ToList();
            bool AtMarket(CityStreet s) => s.way.Nearest(plan.market, out _) <= plan.marketRadius + s.way.halfWidth + CityLayouts.JoinWithin;
            Assert.AreEqual(1, CityLayouts.MajorGroups(plan).Count, $"{what}: the major roads fall apart");
            Assert.IsTrue(majors.Any(AtMarket), what);
            Assert.IsTrue(majors.Any(s => s.way.Nearest(plan.quay, out _) <= s.way.halfWidth + CityLayouts.FrontWithin + 12f), $"{what}: no major road at the quay");
            Assert.IsTrue(CityLayouts.FrontsRank(plan, plan.great, RoadRank.Major), $"{what}: the great building is off the major roads");
            float fromQuay = (plan.market - plan.quay).magnitude;
            Assert.That(fromQuay, Is.InRange(CityLayouts.MarketFromQuayLeast, CityLayouts.MarketFromQuayMost), what);
        }
    }

    [Test]
    public void WhatNeedsTheWaterTouchesItAndWhatStinksLiesDownwindOfTheRich()
    {
        foreach (var (what, shape, sites) in Cities())
        {
            var plan = sites.city;
            var work = new CityWork(shape, plan, 0) { afloat = plan.theme.afloat };
            var rich = plan.plots.Where(p => p.type.zone == CityZone.Dwelling && p.standing == Standing.High).ToList();
            foreach (var p in plan.plots)
            {
                if (p.type.water) Assert.IsTrue(CityLayouts.TouchesWater(work, p), $"{what}: {p.type.name} is off the water");
                if (!p.type.smoky) continue;
                foreach (var r in rich)
                {
                    if (plan.theme.zoneBy == ZoneBy.Height) Assert.Greater(r.floor, p.floor, $"{what}: {p.type.name} above a house of high standing");
                    else Assert.Greater(CityLayouts.Upwind(plan, r.at), CityLayouts.Upwind(plan, p.at), $"{what}: {p.type.name} upwind of a house of high standing");
                }
                if (plan.theme.afloat) Assert.GreaterOrEqual((p.at - plan.market).magnitude, CityLayouts.HulkOuter * plan.radius, $"{what}: {p.type.name} too far in to cut loose");
            }
            Assert.IsTrue(plan.plots.Any(p => p.type.name == "inn" && (p.at - plan.quay).magnitude <= CityLayouts.InnFromQuay), $"{what}: an inn by the quay");
            Assert.GreaterOrEqual(CityLayouts.SeaView(shape, plan.great.at, plan.great.floor + CityLayouts.GreatHigh), CityLayouts.LeastSeaBearings, $"{what}: the great building sees the sea");
        }
    }

    [Test]
    public void NoDeadEndIsLongerThanItsRuleButByDesign()
    {
        foreach (var (what, shape, sites) in Cities())
        {
            var plan = sites.city;
            var work = new CityWork(shape, plan, 0) { afloat = plan.theme.afloat };
            foreach (var s in plan.streets)
            {
                if (s.rank == RoadRank.Major || s.kind == CityStreetKind.Bridge) continue;
                foreach (bool first in new[] { true, false })
                {
                    var e = CityLayouts.End(s, first);
                    if (CityLayouts.Joined(plan, s, e) || CityLayouts.EndsByDesign(work, s, e)) continue;
                    Assert.LessOrEqual(s.Length, CityLayouts.DeadEndMost, $"{what}: a {s.rank} {s.kind} dead end of {s.Length:0} m at {e}");
                }
            }
        }
    }

    [Test]
    public void EveryCityHousesItsPeopleAndLaysEveryWorkOrSaysWhyNot()
    {
        foreach (var (what, _, sites) in Cities())
        {
            var plan = sites.city;
            Assert.GreaterOrEqual(plan.Houses, plan.housesWanted, $"{what}: houses for its people");
            Assert.AreEqual(plan.poorWanted, plan.Count(BuildingRole.PoorHouse), $"{what}: its poor houses");
            foreach (var b in plan.theme.buildings)
                if (plan.theme.Needed(b)) Assert.IsTrue(plan.plots.Exists(p => p.type == b), $"{what}: no {b.name} ({string.Join("; ", plan.absent)})");
            if (plan.theme.shipyard) Assert.IsNotNull(plan.shipyard, $"{what}: a yard the ship is ordered at (D34)");
            else Assert.IsTrue(plan.absent.Exists(x => x.StartsWith("shipyard: ")) && plan.theme.yardInstead != null, $"{what}: says what stands in for the yard");
            Assert.AreEqual(plan.theme.byDesign.Count + (plan.theme.shipyard ? 0 : 1), plan.absent.Count, $"{what}: {string.Join("; ", plan.absent)}");
        }
    }

    [Test]
    public void TheMarketIsWithinItsWalkOfTheQuay()
    {
        foreach (var (what, _, sites) in Cities())
            Assert.LessOrEqual((sites.city.market - sites.city.quay).magnitude, CityLayouts.MarketFromQuayMost, what);
        Assert.AreEqual(250f, CityLayouts.MarketFromQuayMost);
    }

    [Test]
    public void EveryPlotsBuildingHasAKitRecipe()
    {
        foreach (var (what, _, sites) in Cities())
            foreach (var p in sites.city.plots)
                Assert.IsTrue(CityThemes.HasRecipe(sites.city.theme, p.type), $"{what}: {p.type.name} ({p.type.kit}) has no recipe");
    }

    [Test]
    public void EveryPlanIsOneJoinedNetwork()
    {
        foreach (var (what, _, sites) in Cities())
        {
            var net = new CityNetwork(sites.city);
            var apart = net.PiecesApart();
            Assert.AreEqual(0, apart.Count, $"{what}: {string.Join("; ", apart.Select(q => $"{net.StreetsOf(q).Count} streets {net.Gap(q):0} m off"))}");
            Assert.AreEqual(0, net.HomesApart(), what);
        }
    }

    [Test]
    public void AWalkBetweenTwoDoorsIsAtMostAboutHalfAgainTheStraightLine()
    {
        foreach (var (what, _, sites) in Cities())
        {
            var ratios = new CityNetwork(sites.city).DoorRatios();
            Assert.Greater(ratios.Count, CityNetwork.Pairs / 2, what);
            TestContext.Out?.WriteLine($"{what}: the middle walk {CityNetwork.Middle(ratios):0.00} times the straight line, {CityNetwork.Share(ratios, 1.5f):P0} within 1.5");
            Assert.LessOrEqual(CityNetwork.Middle(ratios), 1.4f, what);
            Assert.GreaterOrEqual(CityNetwork.Share(ratios, 1.5f), 0.6f, what);
        }
    }

    [Test]
    public void EveryStreetAHomeFrontsHasAName()
    {
        foreach (var (what, _, sites) in Cities())
        {
            Assert.IsEmpty(CityLayouts.UnnamedFronted(sites.city).Select(s => $"a {s.rank} {s.kind} of {s.Length:0} m"), what);
            foreach (var s in sites.city.streets)
                if (CityNetwork.Belongs(sites.city, s)) Assert.IsNotNull(s.name, $"{what}: a {s.rank} {s.kind} of {s.Length:0} m");
        }
    }

    [Test]
    public void TheSameSeedLaysTheSamePlan()
    {
        var (shape, sites) = Settle(1, "3");
        var (shape2, sites2) = Settle(1, "3");
        string Digest(CityPlan p) => string.Join(";", p.plots.Select(x => $"{x.type.name}:{x.at.x:0.0},{x.at.y:0.0}:{x.standing}")) + "|" + string.Join(";", p.streets.Select(s => $"{s.rank}:{s.Length:0.0}:{s.name}"));
        Assert.AreEqual(Digest(sites.city), Digest(sites2.city));
        Assert.AreEqual(shape.Height(sites.city.market), shape2.Height(sites2.city.market));
    }
}
