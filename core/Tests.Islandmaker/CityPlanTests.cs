// The great cities' plans (C30), on seed 1's five cities and one each of the themes seed 1 does not draw on, those of the kinds in the game only (ThemesInPlay, the user's "Bone only, others off", T122), each laid once a run and shared (Settle) or laid afresh for a test that changes it (Lay): the island keeps its landing, the site rules and a quay the ship can reach; the giant's ground is untouched; every street keeps its rank's grade but where it climbs as steps; no plot in the sea (but the hulks', which float), on a cliff or across a street; every plot fronts a street; the major roads are joined and reach the quay, the market and the great building; every plot is a short walk from a major road and from the market; what needs the water touches it; what smokes or stinks lies downwind (or by the theme's own twist) of every house of high standing; the streets are one network, a walk between two doors is at the middle at most 1.4 times the straight line and most are within 1.5, and every street a home fronts has a name (C35); every city lays all its poor houses; the same seed lays the same plan; and as the user answered (C37): the giant's pontoon is laid on its floating quay, name signs stand on main and side streets only (a lane keeps its name, said, with no sign), and every city has quay landings along its waterfront and workshops among its houses, in rows of two where its houses stand in rows (not the hulks' pack or the caps' rings round their stems); and (C46) its street furniture stands clear of every street's width, doorway, quay mooring and walled building, every piece the plan asks for laid but its lamp posts and benches, of which MostOfTheRhythm of their places at the least; by each inn (K36) a table or more, two benches a table, at most one light.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class CityPlanTests
{
    static List<(string what, IslandShape shape, IslandSites sites)> cities;

    static readonly (int seed, string which)[] Chosen = { (1, "1"), (1, "2"), (1, "3"), (1, "4"), (1, "5"), (9, "grid"), (13, "bone"), (6, "chalk"), (5, "stilt"), (4, "caps") };

    public static readonly string[] ThemesInPlay = { "bone", "chalk" };

    public static bool InPlay(string theme) => ThemesInPlay.Contains(theme);

    public static bool InPlay(int seed, string which) => InPlay(ThemeOf(seed, which));

    public static (int seed, string theme)[] InPlay(IEnumerable<(int seed, string theme)> cities) => cities.Where(c => InPlay(c.seed, c.theme)).ToArray();

    public static void OnlyInPlay(int seed, string which)
    {
        string theme = ThemeOf(seed, which);
        if (!InPlay(theme)) Assert.Ignore($"the {theme} cities are left out until that kind is in the game (CityPlanTests.ThemesInPlay)");
    }

    public static (int seed, string theme)[] InPlayOrLeftOut((int seed, string theme)[] cities)
    {
        var kept = InPlay(cities);
        if (kept.Length == 0) Assert.Ignore($"its cities ({string.Join(", ", cities.Select(c => $"seed {c.seed} {c.theme}"))}) are left out until their kind is in the game (CityPlanTests.ThemesInPlay)");
        return kept;
    }

    static int KeyOf(WorldSites ws, string which) => int.TryParse(which, out int n) ? ws.cityKeys[n - 1] : ws.cityKeys.First(k => ws.ThemeOf(k).id == which);

    public static string ThemeOf(int seed, string which)
    {
        if (!int.TryParse(which, out _)) return which;
        var (_, ws) = CityThemesTests.World1(seed);
        return ws.ThemeOf(KeyOf(ws, which)).id;
    }

    static readonly Dictionary<(int seed, int key), (IslandShape shape, IslandSites sites)> laid = new();
    static readonly Dictionary<(int seed, int key), string> digests = new();

    static string Digest(IslandShape shape, CityPlan p) =>
        string.Join(";", p.plots.Select(x => $"{x.type.name}:{x.at.x:0.00},{x.at.y:0.00}:{x.standing}:{x.form}:{x.mirrored}"))
        + "|" + string.Join(";", p.streets.Select(s => $"{s.rank}:{s.kind}:{s.Length:0.00}:{s.name}:{s.way.points.Count}"))
        + $"|{p.waterfront.Count} {p.areas.Count} {p.open.Count} {p.people} {p.absent.Count} {p.furniture.Count} {p.signs.Count} {p.quayLandings.Count} {shape.works.Count} {shape.banks.Count} {p.wall?.runs.Count} {p.wall?.gates.Count} {p.wall?.towers.Count}";

    public static (IslandShape shape, IslandSites sites) Settle(int seed, string which)
    {
        var (_, ws) = CityThemesTests.World1(seed);
        var at = (seed, KeyOf(ws, which));
        lock (laid)
        {
            if (laid.TryGetValue(at, out var city))
            {
                Assert.AreEqual(digests[at], Digest(city.shape, city.sites.city), $"seed {seed} {which}: a test changed a city it shares; it lays its own with CityPlanTests.Lay");
                return city;
            }
            city = Lay(seed, which);
            laid[at] = city;
            digests[at] = Digest(city.shape, city.sites.city);
            return city;
        }
    }

    public static (IslandShape shape, IslandSites sites) Lay(int seed, string which)
    {
        var (placed, ws) = CityThemesTests.World1(seed);
        int key = KeyOf(ws, which);
        var p = placed.First(x => x.key == key);
        return IslandsKeptInTheCore.Settled(seed, p, SiteGrant.City, ws.OrderOf(p));
    }

    static List<(string what, IslandShape shape, IslandSites sites)> Cities()
    {
        if (cities != null) return cities;
        cities = new List<(string, IslandShape, IslandSites)>();
        foreach (var (seed, which) in Chosen.Where(c => InPlay(c.seed, c.which)))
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
        OnlyInPlay(1, "giant");
        var giant = Cities().First(c => c.sites.city.theme.id == "giant");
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

    const float LevelUnder = 0.3f;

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
                    if (p.type.floating) Assert.IsTrue(plan.floatingQuay, $"{what}: {p.type.name} floats only on a floating quay");
                    else if (plan.theme.afloat) Assert.LessOrEqual(h, -CityPlans.BerthDepth + 0.3f, $"{what}: {p.type.name} afloat");
                    else if (p.type.water) Assert.GreaterOrEqual(h, -CityPlans.WaterfrontDeep - 0.3f, $"{what}: {p.type.name} into the shallows");
                    else Assert.IsTrue(h >= 0f || lake && plan.theme.layout == CityLayout.StiltRings, $"{what}: {p.type.name} at {q} in the sea ({h:0.0} m)");
                    foreach (var s in plan.streets)
                        if (s.kind != CityStreetKind.Bridge && s.way.Near(q)) Assert.Greater(s.way.Nearest(q, out _), s.way.halfWidth - CityPlans.Cell, $"{what}: {p.type.name} across a {s.rank} {s.kind}");
                }
                if (plan.theme.afloat) continue;
                var under = p.Points(CityPlans.Cell, true).Select(q => shape.Height(q)).ToList();
                if (under.Max() - under.Min() > LevelUnder)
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
                Assert.IsTrue(CityFronting.Fronts(plan, p), $"{what}: {p.type.name} at {p.at} fronts no street");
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
            bool AtMarket(CityStreet s) => s.way.Nearest(plan.market, out _) <= plan.marketRadius + s.way.halfWidth + CityRoads.JoinWithin;
            Assert.AreEqual(1, CityRoads.MajorGroups(plan).Count, $"{what}: the major roads fall apart");
            Assert.IsTrue(majors.Any(AtMarket), what);
            bool squareAtTheQuay = plan.areas.Exists(a => CitySquares.IsSquare(a) && (plan.quay - a.at).magnitude <= a.radius + CityRoads.FrontWithin + 12f && majors.Any(s => s.way.Nearest(a.at, out _) <= a.radius + s.way.halfWidth + CityRoads.JoinWithin));
            Assert.IsTrue(majors.Any(s => s.way.Nearest(plan.quay, out _) <= s.way.halfWidth + CityRoads.FrontWithin + 12f) || squareAtTheQuay, $"{what}: no major road at the quay, nor a square a major road reaches");
            Assert.IsTrue(CityFronting.FrontsRank(plan, plan.great, RoadRank.Major), $"{what}: the great building is off the major roads");
            float fromQuay = (plan.market - plan.quay).magnitude;
            Assert.That(fromQuay, Is.InRange(CityLayouts.MarketFromQuayLeast, CityGreatGround.MarketFromQuayMost), what);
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
                if (p.type.water) Assert.IsTrue(CitySpots.TouchesWater(work, p), $"{what}: {p.type.name} is off the water");
                if (!p.type.smoky) continue;
                foreach (var r in rich)
                {
                    if (plan.theme.zoneBy == ZoneBy.Height) Assert.Greater(r.floor, p.floor, $"{what}: {p.type.name} above a house of high standing");
                    else Assert.Greater(CityStandings.Upwind(plan, r.at), CityStandings.Upwind(plan, p.at), $"{what}: {p.type.name} upwind of a house of high standing");
                }
                if (plan.theme.afloat) Assert.GreaterOrEqual((p.at - plan.market).magnitude, CitySpots.HulkOuter * plan.radius, $"{what}: {p.type.name} too far in to cut loose");
            }
            Assert.IsTrue(plan.plots.Any(p => p.type.name == "inn" && (p.at - plan.quay).magnitude <= CityStandings.InnFromQuay), $"{what}: an inn by the quay");
            Assert.GreaterOrEqual(CityGreatGround.SeaView(shape, plan.great.at, plan.great.floor + CityGreatGround.GreatHigh), CityGreatGround.LeastSeaBearings, $"{what}: the great building sees the sea");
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
                    var e = CityStreetEnds.End(s, first);
                    if (CityStreetEnds.Joined(plan, s, e) || CityStreetEnds.EndsByDesign(work, s, e)) continue;
                    Assert.LessOrEqual(s.Length, CityStreetEnds.DeadEndMost, $"{what}: a {s.rank} {s.kind} dead end of {s.Length:0} m at {e}");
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
            if (plan.Rules.mostHouseholds > 1) Assert.GreaterOrEqual(plan.plots.Where(CityPlans.Home).Sum(p => p.households.Length), plan.housesWanted, $"{what}: households housed");
            else Assert.GreaterOrEqual(plan.Houses, plan.housesWanted, $"{what}: houses for its people");
            Assert.AreEqual(plan.poorWanted, plan.Count(BuildingRole.PoorHouse), $"{what}: its poor houses");
            foreach (var b in plan.theme.buildings)
                if (plan.theme.Needed(b)) Assert.IsTrue(plan.plots.Exists(p => p.type == b), $"{what}: no {b.name} ({string.Join("; ", plan.absent)})");
            if (plan.theme.shipyard) Assert.IsNotNull(plan.shipyard, $"{what}: a yard the ship is ordered at (D34)");
            else Assert.IsTrue(plan.absent.Exists(x => x.StartsWith("shipyard: ")) && plan.theme.yardInstead != null, $"{what}: says what stands in for the yard");
            Assert.AreEqual(plan.theme.byDesign.Count + (plan.theme.shipyard ? 0 : 1), plan.absent.Count, $"{what}: {string.Join("; ", plan.absent)}");
        }
    }

    [Test]
    public void EveryRoleItsKitMustHaveIsLaidByItsPlan()
    {
        foreach (var (what, _, sites) in Cities())
        {
            var plan = sites.city;
            foreach (var role in KitBuildings.Face(plan.theme.kit).Must) Assert.IsTrue(plan.plots.Exists(p => p.type.role == role), $"{what}: its kit must have a {role} laid");
        }
    }

    [Test]
    public void TheGiantsPontoonIsLaidByThePlanOnItsFloatingQuay()
    {
        OnlyInPlay(1, "giant");
        var (_, shape, sites) = Cities().First(x => x.sites.city.theme.id == "giant");
        var plan = sites.city;
        var pontoon = plan.shipyard;
        Assert.IsNotNull(pontoon, "the giant's yard is its pontoon");
        Assert.AreEqual(CityThemes.Pontoon, pontoon.type.name);
        Assert.IsTrue(pontoon.type.floating && plan.floatingQuay);
        Assert.AreEqual(1, plan.plots.Count(p => p.type.floating));
        var along = (plan.quayEnd - plan.quay).normalized;
        var off = pontoon.at - plan.quay;
        Assert.Less(Mathf.Abs(Vector2.Dot(off, new Vector2(along.y, -along.x))), 0.5f, "its middle on the quay's line");
        Assert.AreEqual(-1f, Vector2.Dot(pontoon.front, along), 1e-3f, "its head to the shore");
        Assert.AreEqual(pontoon.depth * 0.5f + CityTrades.PontoonOff, Vector2.Dot(off, along), 1e-3f, "from the giant's flank out along the floating quay");
        Assert.Less(shape.Height(pontoon.at + along * (pontoon.depth * 0.5f - 1f)), 0f, "its far end on the water");
        Assert.IsFalse(plan.absent.Exists(x => x.StartsWith("shipyard")), string.Join("; ", plan.absent));
        TestContext.Out?.WriteLine($"{plan.name}: the {pontoon.type.name} {pontoon.width:0} x {pontoon.depth:0} m at {pontoon.at}, {(pontoon.at - plan.quay).magnitude:0.0} m out from the landing along the floating quay ({(plan.quayEnd - plan.quay).magnitude:0} m long), its far end over {-shape.Height(pontoon.at + along * (pontoon.depth * 0.5f - 1f)):0.0} m of water");
    }

    [Test]
    public void NameSignsStandOnMainAndSideStreetsOnlyAndALaneIsNamedWithoutOne()
    {
        foreach (var (what, _, sites) in Cities())
        {
            var plan = sites.city;
            var corners = plan.signs.Where(s => s.on == "street corner").ToList();
            foreach (var s in plan.streets.Where(s => s.name != null && !s.borrowed))
            {
                int signs = corners.Count(g => g.words == s.name && ((g.at - CityStreetEnds.End(s, true)).magnitude < 0.01f || (g.at - CityStreetEnds.End(s, false)).magnitude < 0.01f));
                Assert.AreEqual(s.rank == RoadRank.Lane ? 0 : 2, signs, $"{what}: the {s.rank} {s.name}");
            }
            Assert.IsTrue(plan.streets.Any(s => s.rank == RoadRank.Lane && s.name != null), $"{what}: its lanes keep their names");
            TestContext.Out?.WriteLine($"{what}: {corners.Count} corner signs on {plan.streets.Count(s => s.name != null && !s.borrowed && s.rank != RoadRank.Lane)} main and side streets; {plan.streets.Count(s => s.name != null && !s.borrowed && s.rank == RoadRank.Lane)} lanes named in speech only");
        }
    }

    [Test]
    public void EveryCityHasALongQuayOfQuayLandingsAndRowsOfWorkshopsAmongItsHouses()
    {
        foreach (var (what, shape, sites) in Cities())
        {
            var plan = sites.city;
            var shops = plan.plots.Where(p => p.type.workshop).ToList();
            Assert.That(shops.Count, Is.InRange(1, CityWorkshops.WorkshopsWanted(plan) + shops.Count(p => p.street != null && p.street.main)), what);
            foreach (var p in shops)
            {
                Assert.AreEqual(CityZone.Craft, p.zone, what);
                Assert.IsTrue(CityFronting.Fronts(plan, p), $"{what}: a workshop at {p.at} fronts no street");
                Assert.IsTrue(plan.plots.Any(h => h.type.zone == CityZone.Dwelling && (h.at - p.at).magnitude <= CityWorkshops.WorkshopAmong + CityWorkshops.WorkshopRow * (p.width + CityPlans.PlotGap + 1f)), $"{what}: a workshop at {p.at} stands among no houses");
            }
            int rows = shops.Count(p => shops.Any(q => q != p && (q.at - p.at).magnitude <= p.width + CityPlans.PlotGap + CityWorkshops.RowSlack[CityWorkshops.RowSlack.Length - 1] + 0.5f));
            if (plan.theme.layout != CityLayout.Hulks && plan.theme.layout != CityLayout.CapsAndBridges) Assert.Greater(rows, 0, $"{what}: no workshop stands in a row");
            Assert.LessOrEqual(plan.quayLandings.Count, CityLandings.LandingsMost, what);
            foreach (var l in plan.quayLandings)
            {
                Assert.GreaterOrEqual((l - plan.quay).magnitude, CityLandings.LandingApart - 1e-3f, what);
                Assert.IsTrue(plan.quayLandings.All(o => o == l || (o - l).magnitude >= CityLandings.LandingApart - 1e-3f), what);
                Assert.IsTrue(plan.streets.Any(s => s.kind != CityStreetKind.Bridge && s.way.Nearest(l, out _) < 0.5f), $"{what}: a landing at {l} is on no street");
            }
            TestContext.Out?.WriteLine($"{what}: {shops.Count} workshops ({rows} in rows) of {CityWorkshops.WorkshopsWanted(plan)} wanted; the quay and {plan.quayLandings.Count} quay landings");
        }
    }

    [Test]
    public void TheMarketIsWithinItsWalkOfTheQuay()
    {
        foreach (var (what, _, sites) in Cities())
            Assert.LessOrEqual((sites.city.market - sites.city.quay).magnitude, CityGreatGround.MarketFromQuayMost, what);
        Assert.AreEqual(250f, CityGreatGround.MarketFromQuayMost);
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
            Assert.Greater(ratios.Count, CityWalks.Pairs / 2, what);
            TestContext.Out?.WriteLine($"{what}: the middle walk {CityWalks.Middle(ratios):0.00} times the straight line, {CityWalks.Share(ratios, 1.5f):P0} within 1.5");
            Assert.LessOrEqual(CityWalks.Middle(ratios), 1.45f, what);
            Assert.GreaterOrEqual(CityWalks.Share(ratios, 1.5f), 0.55f, what);
        }
    }

    [Test]
    public void EveryStreetAHomeFrontsHasAName()
    {
        foreach (var (what, _, sites) in Cities())
        {
            Assert.IsEmpty(CityFronting.UnnamedFronted(sites.city).Select(s => $"a {s.rank} {s.kind} of {s.Length:0} m"), what);
            foreach (var s in sites.city.streets)
                if (CityNetwork.Belongs(sites.city, s)) Assert.IsNotNull(s.name, $"{what}: a {s.rank} {s.kind} of {s.Length:0} m");
        }
    }

    [Test]
    public void TheSameSeedLaysTheSamePlan()
    {
        var (seed, which) = Chosen.First(c => InPlay(c.seed, c.which));
        var (shape, sites) = Settle(seed, which);
        var (shape2, sites2) = Lay(seed, which);
        string Digest(CityPlan p) => string.Join(";", p.plots.Select(x => $"{x.type.name}:{x.at.x:0.0},{x.at.y:0.0}:{x.standing}")) + "|" + string.Join(";", p.streets.Select(s => $"{s.rank}:{s.Length:0.0}:{s.name}"));
        Assert.AreEqual(Digest(sites.city), Digest(sites2.city));
        Assert.AreEqual(shape.Height(sites.city.market), shape2.Height(sites2.city.market));
    }

    [Test]
    public void TheRouteBetweenTheCitysTwoFarthestPlacesIsItsWalk()
    {
        var (_, sites) = Settle(13, "bone");
        var net = new CityNetwork(sites.city);
        var (a, b, metres) = net.Farthest();
        var route = net.Route(a, b);
        float along = 0f;
        for (int k = 1; k < route.Count; k++) along += (route[k] - route[k - 1]).magnitude;
        TestContext.Out?.WriteLine($"bone's two farthest places {metres:0} m apart by its streets, the route {route.Count} points and {along:0} m");
        Assert.Greater(metres, 300f);
        Assert.AreEqual(net.Walk(a, b, float.PositiveInfinity), metres, 0.5f);
        Assert.AreEqual(metres, along, 1f);
    }

    [Test]
    public void StreetFurnitureStandsClearOfEveryWayDoorMooringAndWalledBuildingAndKeepsItsCounts()
    {
        foreach (var (what, _, sites) in Cities())
        {
            var plan = sites.city;
            foreach (var f in plan.furniture)
            {
                Assert.IsFalse(CityClear.OnAWay(plan, f.at), $"{what}: a {f.kind} at {f.at} within a street's width");
                Assert.IsFalse(CityClear.AtADoor(plan, f.at), $"{what}: a {f.kind} at {f.at} in a doorway");
                Assert.IsFalse(CityClear.AtAMooring(plan, f.at), $"{what}: a {f.kind} at {f.at} at a quay's mooring");
                Assert.IsFalse(CityClear.InABuilding(plan, f.at), $"{what}: a {f.kind} at {f.at} in a building");
                Assert.IsFalse(CityClear.AtTheWall(plan, f.at), $"{what}: a {f.kind} at {f.at} at the city's wall");
            }
            int Laid(string kind) => plan.furniture.Count(f => f.kind == kind);
            int AtTheMarket(string kind) => plan.furniture.Count(f => f.kind == kind && CityPlaces.PlaceAt(plan, f.at) == null);
            var majors = plan.streets.Where(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge).ToList();
            int Slots(float every) => majors.Sum(s => Mathf.Max(0, Mathf.CeilToInt((s.Length - every * 0.5f) / every)));
            int lamps = Laid("lamp post"), benches = Laid("bench");
            TestContext.Out?.WriteLine($"{what}: {plan.furniture.Count} pieces, {lamps} lamp posts of {Slots(CityPlans.LampEvery)}, {benches} benches of {Slots(CityPlans.BenchEvery)}");
            Assert.GreaterOrEqual(lamps, Slots(CityPlans.LampEvery) * MostOfTheRhythm, $"{what}: lamp posts");
            Assert.GreaterOrEqual(benches, Slots(CityPlans.BenchEvery) * MostOfTheRhythm, $"{what}: benches");
            Assert.AreEqual(1, AtTheMarket("well-head"), what);
            Assert.AreEqual(CityPlans.Stalls, AtTheMarket(plan.theme.layout == CityLayout.StiltRings ? "raft stall" : "stall"), what);
            Assert.AreEqual(CityPlans.Troughs, AtTheMarket("trough"), what);
            Assert.AreEqual(CityPlans.Bollards + 2 * plan.quayLandings.Count, Laid("bollard"), what);
            if (plan.theme.layout == CityLayout.CliffGalleries) Assert.AreEqual(plan.streets.Count(s => s.kind == CityStreetKind.Gallery), Laid("rope lift"), what);
            if (plan.theme.layout == CityLayout.CapsAndBridges) Assert.AreEqual(2 * plan.streets.Count(s => s.kind == CityStreetKind.Bridge), Laid("lantern"), what);
            if (plan.theme.afloat) Assert.AreEqual(plan.plots.Count(p => p.type.role != BuildingRole.Great), Laid("ladder"), what);
            int inns = plan.plots.Count(p => p.type.name == "inn");
            TestContext.Out?.WriteLine($"{what}: {Laid("inn table")} inn tables, {Laid("inn bench")} benches, {Laid("inn lamp") + Laid("inn fire")} lights by {inns} inns");
            Assert.AreEqual(Laid("inn table") * 2, Laid("inn bench"), $"{what}: two benches a table");
            Assert.That(Laid("inn table"), Is.InRange(inns > 0 ? 1 : 0, inns * CityFurnishing.InnTables), $"{what}: tables by the inn");
            Assert.That(Laid("inn lamp") + Laid("inn fire"), Is.LessThanOrEqualTo(inns), $"{what}: a light by the inn");
        }
    }

    const float MostOfTheRhythm = 0.8f;
}
