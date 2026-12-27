// A great city's landward edge (C52, the owner: "walls that can go around the land part of the city ... we don't want walls at the waterfront"): each kind has its edge, the bone city's rib wall and the chalk city's bank and ditch laid and the rest open until the owner rules; the bone wall's and gate's recipes are its own bone and leave the road open; a town, a small city and one whose built ground meets the water all round have none; and, laid on bone and chalk cities, the wall's landward part keeps 10 m off the water, each end toward the shore is carried down to the water's edge and ends in a coastal tower under 3 m from it, never along the waterfront, the quay or the yard (C55, the owner: "run to the water and end in a coastal tower"), the bone city's tower its own bone under 8,000 triangles in four shapes, and the wall crosses no plot, leaves room either side, lets every street through at a gate, keeps the open plots and play greens inside and takes the bone city's jaw gate from the market's way in to its gates (CityWallGates.GatesAtTheWall, which play's CityFurniture asks); and (C56) the houses a road leads out to beyond the main built ground stand outside and walk to the market in through a gate or round the wall's end, every walled city has a gate on its land side whose way leads out, a land gate's lane runs from a street inside through the wall's land side out to the island's paths over no plot, water or cliff, and a wall in several runs keeps coastal towers only at its two outermost ends; and (C58, the owner: "carry it to the water", "small turrets") an end stopped by outlying houses is carried beside them to the water and its tower, their road through a gate and they outside, and an inner end at the water ends in its kind's turret, the bone turret its own bone under 4,000 triangles with no look-out, about half the tower's height; and (C60, the owner: "a tower on the cliff top") an end below a cliff whose top meets the sea over 8 m has the full coastal tower on that top, back from the edge on safe ground, and one whose cliffs step down to a low shore has none; and (K37, the owner: "carry it down to the water") an end above low terraces to a beach steps down them, each cliff 8 m or less and its foot the next terrace, to a coastal tower at the water, off the waterfront, and no other city's wall does. And (C138) Tonos's roads leave by one gate each: no road goes out of one gate and back in by another, three gates at most, each on a main road. And (C90, #832) no street turns back on itself by over 90 degrees within 40 m of a gate, but one chalk city's main road (seed 30's Peloth, the plan's own way out, listed until it is laid again).
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityWallTests
{
    static readonly string[] TurnedAwaySinceTheSmoothing = { "seed 15 bone Nelo: the tower at (484, -397) faces the water by -0.29" };

    static readonly string[] MainRoadsTurningBackByAGate = { "seed 30 chalk Peloth: Nel Road (Major) turns 115 degrees back at 380,-201 from the market" };

    public static readonly (int seed, string theme)[] Walled = { (13, "bone"), (15, "bone"), (18, "bone"), (22, "bone"), (26, "bone"), (1, "bone"), (2, "chalk"), (10, "chalk"), (15, "chalk") };
    public static readonly (int seed, string theme)[] NoRoadThrough = { (22, "bone"), (9, "chalk") };
    public static readonly (int seed, string theme)[] Outlying = { (15, "bone"), (18, "bone"), (1, "bone"), (25, "chalk") };
    public static readonly (int seed, string theme)[] Turreted = { (48, "bone"), (8, "chalk") };
    public static readonly (int seed, string theme)[] CliffTopped = { (1, "bone"), (39, "chalk"), (3, "bone"), (24, "chalk"), (30, "chalk") };
    public static readonly (int seed, string theme)[] Terraced = { (5, "chalk") };
    public static readonly (int seed, string theme, string why)[] Unwalled = { (9, "bone", "too little landward side"), (4, "chalk", "no landward side") };

    static List<(string what, IslandShape shape, CityPlan plan)> cities;

    static IEnumerable<(string what, IslandShape shape, CityPlan plan)> Some((int seed, string theme)[] which)
    {
        var kept = CityPlanTests.InPlayOrLeftOut(which);
        var laid = Cities().Where(c => kept.Any(w => c.what.StartsWith($"seed {w.seed} {w.theme} "))).ToList();
        Assert.AreEqual(kept.Distinct().Count(), laid.Count, $"every city asked for is laid: {string.Join(", ", kept.Select(w => $"seed {w.seed} {w.theme}"))}");
        return laid;
    }

    static List<(string what, IslandShape shape, CityPlan plan)> Cities()
    {
        if (cities != null) return cities;
        cities = new List<(string, IslandShape, CityPlan)>();
        foreach (var (seed, theme) in CityPlanTests.InPlay(Walled.Concat(NoRoadThrough).Concat(Outlying).Concat(Turreted).Concat(CliffTopped).Concat(Terraced).Distinct()))
        {
            var (shape, sites) = CityPlanTests.Settle(seed, theme);
            cities.Add(($"seed {seed} {theme} {sites.city.name}", shape, sites.city));
        }
        return cities;
    }

    static (Vector3 lo, Vector3 hi) Bounds(KitSolid s)
    {
        Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        for (int k = 0; k < 8; k++)
        {
            var c = new Vector3((k & 1) == 0 ? -0.5f : 0.5f, (k & 2) == 0 ? -0.5f : 0.5f, (k & 4) == 0 ? -0.5f : 0.5f);
            var p = s.at + s.turn * Vector3.Scale(c, s.size);
            lo = Vector3.Min(lo, p);
            hi = Vector3.Max(hi, p);
        }
        return (lo, hi);
    }

    [Test]
    public void EachKindHasItsEdgeAndOnlyTheBoneAndChalkCitiesAreLaid()
    {
        foreach (var t in CityThemes.All)
        {
            var style = CityWallStyles.Of(t);
            var expected = t.id == "bone" ? WallKind.Wall : t.id == "chalk" ? WallKind.Bank : WallKind.Open;
            Assert.AreEqual(expected, style.kind, t.id);
        }
        Assert.AreEqual(BoneWall.RibTop, CityWallStyles.Bone.high);
        Assert.AreEqual(BoneWall.PierWide, CityWallStyles.Bone.pierWide);
        Assert.Greater(CityWallStyles.Chalk.outer, 0f, "the chalk bank has its ditch outside");
    }

    [Test]
    public void TheBoneWallAndItsGateAreItsOwnBoneAndTheGateLeavesItsRoadOpen()
    {
        var own = new HashSet<string> { "bone.rib", "bone.vertebra", "bone.baleen" };
        var wall = BoneWall.Make("rib wall");
        Assert.IsNotEmpty(wall.near);
        Assert.IsTrue(wall.near.All(s => own.Contains(s.look)), string.Join(", ", wall.near.Select(s => s.look).Distinct()));
        wall.Footprint(out var lo, out var hi);
        Assert.AreEqual(BoneWall.RibTop, hi.y, 0.2f);
        Assert.LessOrEqual(hi.z - lo.z, BoneWall.Deep + BoneWall.RibBow + 0.2f);
        Assert.AreEqual(BoneWall.Stretch / BoneWall.RibEvery, wall.near.Count(s => s.look == "bone.rib" && Bounds(s).lo.y < BoneWall.Courses * BoneWall.Course), "a rib every two metres stood in the courses");
        foreach (var (road, bays) in new[] { (2.4f, 1), (4f, 1), (8f, 2), (12f, 2), (13f, 3) })
        {
            Assert.AreEqual(bays, BoneWall.Bays(road), $"{road} m");
            var gate = BoneWall.Make("great jaw gate", BoneWall.GateFrontage(road));
            Assert.IsTrue(gate.near.All(s => own.Contains(s.look)), $"{road} m");
            gate.Footprint(out var glo, out var ghi);
            Assert.GreaterOrEqual(ghi.y, BoneWall.JawRise - 0.1f, $"{road} m");
            float open = road / bays, x = BoneWall.PierWide;
            for (int b = 0; b < bays; b++)
            {
                float mid = x + open * 0.5f;
                foreach (var s in gate.near)
                {
                    var (slo, shi) = Bounds(s);
                    if (slo.x < mid && shi.x > mid) Assert.Greater(slo.y, 3f, $"{road} m: a {s.look} across bay {b}'s middle under 3 m");
                }
                x += open + BoneWall.MidPier;
            }
        }
    }

    [Test]
    public void ATownASmallCityAndAnOpenKindHaveNoWall()
    {
        var bone = CityThemes.All.First(t => t.id == "bone");
        var giant = CityThemes.All.First(t => t.id == "giant");
        Assert.AreEqual("its kind is open", CityWalls.Lay(null, new CityPlan { theme = giant, radius = CityPlans.Radius }).none);
        Assert.AreEqual("a town", CityWalls.Lay(null, new CityPlan { theme = bone, radius = 110f }).none);
        StringAssert.StartsWith("too small", CityWalls.Lay(null, new CityPlan { theme = bone, radius = CityPlans.Radius }).none);
    }

    [Test, Category("Long")]
    public void ACityWhoseBuiltGroundMeetsTheWaterAllRoundOrHasLittleLandwardSideHasNone()
    {
        foreach (var (seed, theme, why) in Unwalled.Where(u => CityPlanTests.InPlay(u.theme)))
        {
            var (_, sites) = CityPlanTests.Settle(seed, theme);
            var w = sites.city.wall;
            TestContext.Out?.WriteLine($"seed {seed} {theme} {sites.city.name}: {w.none}");
            Assert.IsFalse(w.Stands, $"seed {seed} {theme}");
            StringAssert.StartsWith(why, w.none, $"seed {seed} {theme}");
        }
    }

    [Test, Category("Long")]
    public void TheWallStandsOnlyOnTheLandwardSideTenMetresOrMoreOffTheWater()
    {
        foreach (var (what, shape, plan) in Some(Walled))
        {
            var w = plan.wall;
            Assert.IsTrue(w.Stands, $"{what}: {w.none}");
            Assert.GreaterOrEqual(w.Length, CityWalls.LengthLeast, what);
            float sea = CityShore.Line(shape, plan);
            int samples = 0;
            foreach (var run in w.runs)
                foreach (var (a, b) in run.Landward())
                    for (float t = 0f; t < 1f; t += 0.25f)
                    {
                        var p = Vector2.Lerp(a, b, t);
                        samples++;
                        foreach (float r in new[] { 0f, 2.5f, 5f, 7.5f, CityWallWater.ShoreClear - 0.1f })
                            for (int k = 0; k < (r == 0f ? 1 : 32); k++)
                                Assert.IsFalse(CityWallWater.Wet(shape, p + IslandShape.Compass(k * 11.25f) * r, sea), $"{what}: the wall at {p} within {r} m of the water");
                    }
            TestContext.Out?.WriteLine($"{what}: {w.style.name} {w.Length:0} m in {w.runs.Count} runs, {w.gates.Count} gates, {samples} points 10 m or more off the water");
        }
    }

    [Test]
    public void EachWalledKindHasItsCoastalTower()
    {
        foreach (var style in new[] { CityWallStyles.Bone, CityWallStyles.Chalk })
        {
            Assert.AreEqual("coastal tower", style.tower, style.name);
            Assert.Greater(style.towerHigh, style.high * 2f, $"{style.name}: its tower stands well over the wall");
            Assert.Greater(style.towerWide, style.thick, $"{style.name}: its tower is broader than the wall");
        }
        Assert.AreEqual(BoneWall.TowerHigh, CityWallStyles.Bone.towerHigh);
        Assert.AreEqual(BoneWall.TowerWide, CityWallStyles.Bone.towerWide);
        Assert.IsNull(CityWallStyles.Open.tower);
    }

    [Test]
    public void EachWalledKindHasItsTurretAboutHalfItsTowersHeight()
    {
        foreach (var style in new[] { CityWallStyles.Bone, CityWallStyles.Chalk })
        {
            Assert.AreEqual("turret", style.turret, style.name);
            Assert.That(style.turretHigh / style.towerHigh, Is.InRange(0.4f, 0.6f), $"{style.name}: its turret about half its tower");
            Assert.Greater(style.turretHigh, style.high, $"{style.name}: its turret stands over the wall");
            Assert.Less(style.turretWide, style.towerWide, $"{style.name}: its turret narrower than its tower");
            Assert.Greater(style.turretWide, style.thick, $"{style.name}: its turret broader than the wall");
        }
        Assert.AreEqual(BoneWall.TurretHigh, CityWallStyles.Bone.turretHigh);
        Assert.AreEqual(BoneWall.TurretWide, CityWallStyles.Bone.turretWide);
        Assert.IsNull(CityWallStyles.Open.turret);
    }

    [Test]
    public void TheBoneTurretIsItsOwnBoneUnderFourThousandTrianglesWithNoLookOutInFourShapes()
    {
        var own = new HashSet<string> { "bone.vertebra", "bone.shingle" };
        var shapes = new HashSet<string>();
        var heights = new HashSet<int>();
        for (int seed = 1; seed <= 4; seed++)
        {
            var r = BoneWall.Make(BoneWall.TurretName, 0f, seed);
            Assert.IsNotEmpty(r.near, $"seed {seed}");
            Assert.IsTrue(r.near.All(s => own.Contains(s.look)), $"seed {seed}: no rib stakes, jaws, ladder or lamp: {string.Join(", ", r.near.Select(s => s.look).Distinct())}");
            r.Footprint(out var lo, out var hi);
            Assert.LessOrEqual(hi.x - lo.x, BoneWall.TurretWide + 0.2f, $"seed {seed}");
            Assert.LessOrEqual(hi.z - lo.z, BoneWall.TurretWide + 0.2f, $"seed {seed}");
            Assert.LessOrEqual(hi.y, BoneWall.TurretHigh + 0.2f, $"seed {seed}");
            Assert.That(hi.y / BoneWall.TowerHigh, Is.InRange(0.4f, 0.6f), $"seed {seed}: {hi.y:0.0} m, about half the coastal tower");
            float drum = BoneWall.TurretCourses(seed) * BoneWall.GreatCourse;
            Assert.GreaterOrEqual(r.near.Count(s => s.look == "bone.vertebra" && s.at.y < drum), BoneWall.TurretCourses(seed) * 6, $"seed {seed}: a drum of great vertebrae in courses");
            Assert.IsTrue(r.near.Any(s => s.look == "bone.vertebra" && s.at.y > drum + BoneWall.PlatformThick), $"seed {seed}: a coping on its cap");
            int tris = KitMesh.Of(r).Triangles;
            TestContext.Out?.WriteLine($"seed {seed}: {BoneWall.TurretCourses(seed)} courses, {hi.y:0.0} m high, {tris} triangles");
            Assert.Less(tris, 4000, $"seed {seed}");
            shapes.Add(string.Join(";", r.near.Select(s => $"{s.at.x:0.00},{s.at.y:0.00},{s.at.z:0.00}")));
            heights.Add(BoneWall.TurretCourses(seed));
        }
        Assert.AreEqual(4, shapes.Count, "four shapes");
        Assert.GreaterOrEqual(heights.Count, 2, "drums of more than one height");
    }

    [Test, Category("Long")]
    public void AnInnerEndOfAWallInSeveralRunsEndsAtTheWaterInATurret()
    {
        foreach (var (what, shape, plan) in Some(Turreted))
        {
            var w = plan.wall;
            float sea = CityShore.Line(shape, plan);
            Assert.AreEqual(2, w.towers.Count, $"{what}: towers at its two flanks");
            Assert.IsNotEmpty(w.seaEnds, $"{what}: no inner end at the water");
            Assert.IsNotEmpty(w.turrets, $"{what}: no turret");
            foreach (var e in w.seaEnds)
            {
                Assert.IsTrue(CityWallTowers.AtATurret(w, e), $"{what}: the inner end at {e} has no turret");
                Assert.IsFalse(w.piers.Any(p => (p - e).magnitude < 0.01f), $"{what}: a bare pier at the inner end at {e}");
            }
            foreach (var t in w.turrets)
            {
                Assert.AreEqual(w.style.turretHigh, t.high, what);
                Assert.AreEqual(w.style.turretWide, t.wide, what);
                Assert.Less(CityWallWater.FromWater(shape, t.at, sea, 5f), 3f, $"{what}: the turret at {t.at} away from the water");
                Assert.IsFalse(CityWallWater.Wet(shape, t.at, sea), $"{what}: the turret at {t.at} in the water");
                Assert.LessOrEqual(t.foot, shape.Height(t.at) + 0.01f, $"{what}: the turret's foot over its ground");
                Assert.IsFalse(w.towers.Any(x => (x.at - t.at).magnitude < (x.wide + t.wide) * 0.5f), $"{what}: the turret at {t.at} on a tower");
                Assert.IsFalse(w.turrets.Any(x => x != t && (x.at - t.at).magnitude < t.wide), $"{what}: two turrets at {t.at} overlap");
            }
            TestContext.Out?.WriteLine($"{what}: {w.seaEnds.Count} inner ends at the water at {w.turrets.Count} turrets ({string.Join("; ", w.turrets.Select(t => $"{t.fromWater:0.0} m off the water, {t.carried:0} m carried"))}), {w.piers.Count} piers");
        }
    }

    [Test, Category("Long")]
    public void TheBoneWallHasAWatchtowerAboutEvery150MetresOnItsLandwardLineClearOfItsGatesTowersAndEnds()
    {
        int laid = 0;
        foreach (var (what, shape, plan) in Some(Walled))
        {
            var w = plan.wall;
            if (w.style.watchtower == null)
            {
                Assert.IsEmpty(w.watchtowers, $"{what}: a watchtower on a wall of another kind");
                continue;
            }
            float landward = w.runs.Sum(r => r.Landward().Sum(s => (s.b - s.a).magnitude));
            foreach (var t in w.watchtowers)
            {
                float half = t.wide * 0.5f;
                Assert.Less(w.Nearest(t.at), 0.01f, $"{what}: the watchtower at {t.at} off the wall's line");
                Assert.Less(t.run.Landward().Min(s => CityLines.Segment(t.at, s.a, s.b)), 0.01f, $"{what}: the watchtower at {t.at} not on the landward side");
                Assert.IsFalse(CityClear.OnAWay(plan, t.at, half), $"{what}: the watchtower at {t.at} on a street");
                foreach (var g in w.gates)
                    Assert.GreaterOrEqual((t.at - g.at).magnitude - g.width * 0.5f - w.style.pierWide - half, CityWatchtowers.WatchClear - 1f, $"{what}: the watchtower at {t.at} within 40 m of a gate");
                foreach (var u in w.towers.Concat(w.turrets))
                    Assert.GreaterOrEqual((t.at - u.at).magnitude - u.wide * 0.5f - half, CityWatchtowers.WatchClear - 1f, $"{what}: the watchtower at {t.at} within 40 m of a tower or turret");
                if (!t.run.closed) Assert.GreaterOrEqual(t.fromEnd - half, CityWatchtowers.WatchClear - 1f, $"{what}: the watchtower at {t.at} within 40 m of its run's end");
                Assert.IsFalse(w.watchtowers.Any(x => x != t && (x.at - t.at).magnitude < CityWatchtowers.WatchEvery * 0.5f), $"{what}: two watchtowers within 75 m at {t.at}");
                Assert.LessOrEqual(t.foot, shape.Height(t.at) + 0.01f, $"{what}: the watchtower's foot over its ground");
                Assert.IsFalse(w.Inside(t.at + t.facing * 3f), $"{what}: the watchtower at {t.at} faces into the city (its ladder outside)");
                Assert.IsTrue(w.Inside(t.at - t.facing * 3f), $"{what}: the watchtower at {t.at}: its ladder's side not inside");
            }
            if (landward > CityWatchtowers.WatchEvery * 3f) Assert.GreaterOrEqual(w.watchtowers.Count + w.gates.Count + w.towers.Count + w.turrets.Count, Mathf.FloorToInt(landward / (CityWatchtowers.WatchEvery * 2.5f)), $"{what}: too few watchtowers, gates and towers along {landward:0} m");
            Assert.LessOrEqual(w.watchtowers.Count, Mathf.CeilToInt(landward / (CityWatchtowers.WatchEvery * 0.6f)), $"{what}: too many watchtowers along {landward:0} m");
            laid += w.watchtowers.Count;
            TestContext.Out?.WriteLine($"{what}: {w.watchtowers.Count} watchtowers along {landward:0} m of landward wall ({w.Length:0} m in all), {w.gates.Count} gates, {w.towers.Count} towers, {w.turrets.Count} turrets");
        }
        Assert.Greater(laid, 0, "no watchtower on any bone wall");
    }

    [Test, Category("Long")]
    public void AnEndBelowACliffWhoseTopMeetsTheSeaHasItsCoastalTowerOnTheCliffTopItsFootSafe()
    {
        foreach (var (what, shape, plan) in Some(CliffTopped))
        {
            var w = plan.wall;
            float sea = CityShore.Line(shape, plan);
            Assert.AreEqual(2, w.towers.Count, $"{what}: a tower at both flanks");
            var tops = w.towers.Where(t => t.cliffTop).ToList();
            Assert.IsNotEmpty(tops, $"{what}: no tower on a cliff top");
            foreach (var top in tops)
            {
                var end = top.atStart ? top.run.line[0] : top.run.line[top.run.line.Count - 1];
                Assert.IsTrue(w.inland.Any(i => (i.at - end).magnitude < 0.01f), $"{what}: the end below the cliff at {end} not kept with its reason");
                Assert.IsTrue(w.piers.Any(p => (p - end).magnitude < 0.01f), $"{what}: the end below the cliff at {end} has no pier");
                Assert.AreEqual((top.at - end).magnitude, top.fromEnd, 0.01f, $"{what}: its way from the end");
                Assert.AreEqual(0f, top.carried, $"{what}: the wall carried to a cliff-top tower");
                Assert.AreEqual(w.style.towerHigh, top.high, what);
                Assert.AreEqual(w.style.towerWide, top.wide, what);
                Assert.Greater(top.overSea, CityWallShore.RockMost, $"{what}: the cliff-top tower {top.overSea:0.0} m over the sea");
                Assert.AreEqual(shape.Height(top.at) - sea, top.overSea, 0.01f, $"{what}: its height over the sea");
                Assert.GreaterOrEqual(top.fromEdge, CityWallCliffTops.CliffBack - 0.01f, $"{what}: the tower {top.fromEdge:0.0} m back from the edge");
                Assert.LessOrEqual(top.fromEdge, CityWallCliffTops.CliffBackMost, $"{what}: the tower {top.fromEdge:0.0} m back from the edge");
                Assert.Less(top.ground - top.foot, 1f, $"{what}: the ground under the drum falls {top.ground - top.foot:0.0} m");
                Assert.IsTrue(CityWallCliffTops.SafeFoot(shape, plan, top.at, top.wide * 0.5f, sea), $"{what}: the tower at {top.at} on a cliff, a road, a street, a plot or the water");
                float half = top.wide * 0.5f, edge = -1f, water = -1f;
                for (float t = 0f; t <= half + CityWallCliffTops.CliffBackMost + CityWallShore.CliffAcross + 2f; t += 0.5f)
                {
                    var p = top.at + top.facing * t;
                    if (edge < 0f && shape.GroundAt(p) == IslandGround.Cliff) edge = t;
                    if (CityWallWater.Wet(shape, p, sea))
                    {
                        water = t;
                        break;
                    }
                }
                Assert.Greater(edge, half, $"{what}: no cliff's edge before the tower at {top.at}");
                Assert.GreaterOrEqual(water, edge, $"{what}: no sea below the cliff before the tower at {top.at}");
                Assert.LessOrEqual(water - edge, CityWallShore.CliffAcross + 0.5f, $"{what}: the cliff before the tower at {top.at} is no sea cliff");
                TestContext.Out?.WriteLine($"{what}: a coastal tower on the cliff top {top.overSea:0.0} m over the sea, {top.fromEdge:0.0} m back from the edge, the cliff falling to the water {water - edge:0.0} m out, {top.fromEnd:0} m from the wall's end below it (why: {w.inland.First(i => (i.at - end).magnitude < 0.01f).why})");
            }
            foreach (var q in w.outside) Assert.IsFalse(w.Inside(q.at), $"{what}: the outlying {q.type.name} at {q.at} inside");
        }
    }

    [Test, Category("Long")]
    public void AnEndAboveLowTerracesToABeachStepsDownThemToACoastalTowerAtTheWater()
    {
        foreach (var (what, shape, plan) in Some(Terraced))
        {
            var w = plan.wall;
            float sea = CityShore.Line(shape, plan);
            Assert.IsEmpty(w.inland, $"{what}: an end left inland");
            Assert.AreEqual(2, w.towers.Count, $"{what}: a tower at both flanks");
            Assert.IsFalse(w.towers.Any(t => t.cliffTop), $"{what}: a tower on a cliff top");
            var downs = w.towers.Where(t => t.terraces > 0).ToList();
            Assert.IsNotEmpty(downs, $"{what}: no tower down its terraces");
            foreach (var down in downs)
            {
                Assert.IsFalse(down.past, what);
                Assert.AreEqual(w.style.towerHigh, down.high, what);
                Assert.Less(CityWallWater.FromWater(shape, down.at, sea, 5f), 3f, $"{what}: the tower at {down.at} away from the water");
                Assert.IsFalse(CityWallWater.Wet(shape, down.at, sea), $"{what}: the tower at {down.at} in the water");
                var run = down.run;
                int n = down.atStart ? run.shoreStart : run.shoreEnd;
                var carried = down.atStart ? run.line.Take(n + 1).Reverse().ToList() : run.line.Skip(run.line.Count - 1 - n).ToList();
                int steps = 0;
                float above = shape.Height(carried[0]), top = float.NaN;
                for (int k = 1; k < carried.Count; k++)
                    for (float t = 0f; t < 1f; t += 0.05f)
                    {
                        var p = Vector2.Lerp(carried[k - 1], carried[k], t);
                        Assert.IsFalse(CityWallWater.NearTheWaterfront(plan, p), $"{what}: the wall at {p} by the waterfront");
                        Assert.IsFalse(CityWallWater.Wet(shape, p, sea), $"{what}: the wall at {p} in the water");
                        float h = shape.Height(p);
                        if (shape.GroundAt(p) == IslandGround.Cliff)
                        {
                            top = float.IsNaN(top) ? h : Mathf.Max(top, h);
                            continue;
                        }
                        if (!float.IsNaN(top))
                        {
                            if (h > sea + CityWallShore.CliffFoot)
                            {
                                Assert.Less(h, above, $"{what}: a cliff at {p} climbs");
                                Assert.LessOrEqual(top - h, CityWallShore.RockMost, $"{what}: a cliff at {p} of {top - h:0.0} m");
                                steps++;
                            }
                            top = float.NaN;
                        }
                        above = h;
                    }
                Assert.Greater(steps, 0, $"{what}: no terrace stepped down");
                TestContext.Out?.WriteLine($"{what}: carried {down.carried:0} m down {down.terraces} terraces ({steps} cliffs crossed, the end {shape.Height(carried[0]) - sea:0.0} m over the sea) to a coastal tower {down.fromWater:0.0} m from the water; wall {w.Length:0} m, {w.piers.Count} piers");
            }
        }
    }

    [Test, Category("Long")]
    public void OnlyAnEndWithNoOtherWayStepsDownTerraces()
    {
        foreach (var (what, _, plan) in Some(Walled.Concat(CliffTopped).Concat(Turreted).ToArray()))
            Assert.IsFalse(plan.wall.towers.Any(t => t.terraces > 0), $"{what}: a tower down terraces");
    }

    const float MadeShore = 5000f;

    static Vector2 OnTheMadeShore(float x, float up) => new Vector2(x, up - MadeShore);

    static (IslandShape shape, CityPlan plan) MadeCityWithOutlyingHousesByItsQuay()
    {
        var recipe = new IslandRecipe { seed = 1, biome = Biomes.All.First(b => b.id == "whalefall"), form = Landform.Dome, radius = MadeShore, stretch = 1f, rough = 0f, peak = 10f, cliffs = 0f };
        var shape = new IslandShape(recipe);
        var bone = CityThemes.All.First(t => t.id == "bone");
        var house = bone.Of(BuildingRole.House);
        var market = OnTheMadeShore(0f, 110f);
        var plan = new CityPlan { theme = bone, name = "made", radius = CityPlans.Radius, marketRadius = CityPlans.MarketRadius, market = market, centre = market, quay = OnTheMadeShore(0f, 4f), seaward = Vector2.down, reach = -0.2f };
        CityStreet Street(CityStreetKind kind, RoadRank rank, bool island, Vector2 from, Vector2 to)
        {
            var way = new Way { kind = island ? WayKind.Path : rank == RoadRank.Major ? WayKind.MainStreet : WayKind.Street, halfWidth = island ? Way.HalfWidthOf(WayKind.Path) : plan.Rules.HalfOf(rank) };
            float length = (to - from).magnitude;
            for (float t = 0f; t <= length; t += 2f)
            {
                var p = Vector2.Lerp(from, to, t / length);
                way.points.Add(new Vector3(p.x, shape.Height(p), p.y));
            }
            var street = new CityStreet { kind = kind, rank = rank, island = island, way = way };
            plan.streets.Add(street);
            return street;
        }
        void House(CityStreet street, float x, float up, Vector2 front) => plan.plots.Add(new CityPlot { type = house, at = OnTheMadeShore(x, up), front = front, width = 7f, depth = 9f, street = street });
        Street(CityStreetKind.Main, RoadRank.Major, false, OnTheMadeShore(0f, 8f), OnTheMadeShore(0f, 230f));
        for (float up = 50f; up <= 200f; up += 30f)
        {
            var street = Street(CityStreetKind.Street, RoadRank.Minor, false, OnTheMadeShore(-200f, up), OnTheMadeShore(100f, up));
            for (float x = -195f; x <= 95f; x += 8f)
                if (Mathf.Abs(x) >= 12f)
                {
                    House(street, x, up - 9.5f, Vector2.up);
                    House(street, x, up + 9.5f, Vector2.down);
                }
        }
        var quay = new CityEdge { kind = CityEdgeKind.Quay };
        for (float x = -200f; x <= 125f; x += 2f) quay.line.Add(OnTheMadeShore(x, 3f));
        plan.waterfront.Add(quay);
        const float pathUp = 24f, off = 6.2f;
        var path = Street(CityStreetKind.Street, RoadRank.Lane, true, OnTheMadeShore(0f, pathUp), OnTheMadeShore(340f, pathUp));
        for (float x = 126f; x <= 300f; x += 8f)
        {
            House(path, x, pathUp + off, Vector2.down);
            if (x >= 158f) House(path, x, pathUp - off, Vector2.up);
        }
        plan.wall = CityWalls.Lay(shape, plan);
        return (shape, plan);
    }

    [Test]
    public void AnEndStoppedByOutlyingHousesIsCarriedBesideThemToTheWaterAndItsTowerAndTheyStayOutside()
    {
        var (shape, plan) = MadeCityWithOutlyingHousesByItsQuay();
        const string what = "a made city with outlying houses beside its quay";
        var w = plan.wall;
        Assert.IsTrue(w.Stands, $"{what}: {w.none}");
        float sea = CityShore.Line(shape, plan);
        Assert.AreEqual(2, w.towers.Count, $"{what}: a tower at both flanks");
        Assert.IsEmpty(w.inland, $"{what}: an end left inland");
        var past = w.towers.SingleOrDefault(t => t.past);
        Assert.IsNotNull(past, $"{what}: no tower carried past its outlying houses");
        var run = past.run;
        int n = past.atStart ? run.shoreStart : run.shoreEnd;
        var carried = past.atStart ? run.line.Take(n + 1).Reverse().ToList() : run.line.Skip(run.line.Count - 1 - n).ToList();
        Assert.Less(CityWallWater.FromWater(shape, past.at, sea, 5f), 3f, $"{what}: the tower at {past.at} away from the water");
        var near = w.outside.Where(q => (q.at - carried[0]).magnitude < CityWallPast.PastNear).ToList();
        Assert.IsNotEmpty(near, $"{what}: no outlying houses by the end carried past them");
        var ring = new List<Vector2>(carried);
        foreach (var q in w.outside)
        {
            bool odd = false;
            for (int i = 0, j = ring.Count - 1; i < ring.Count; j = i++)
                if ((ring[i].y > q.at.y) != (ring[j].y > q.at.y) && q.at.x < (ring[j].x - ring[i].x) * (q.at.y - ring[i].y) / (ring[j].y - ring[i].y) + ring[i].x) odd = !odd;
            Assert.IsFalse(odd, $"{what}: the outlying {q.type.name} at {q.at} is wrapped in by the way to the water");
            Assert.IsFalse(w.Inside(q.at), $"{what}: the outlying {q.type.name} at {q.at} inside");
        }
        Assert.LessOrEqual(w.backIn.Count, CityWallPast.PastTakeMost, $"{what}: {w.backIn.Count} outlying plots taken back in");
        foreach (var t in w.backIn) Assert.IsTrue(w.Inside(t is CityPlot q ? q.at : ((CityArea)t).at), $"{what}: a plot taken back in stands outside");
        int roads = 0;
        for (int k = 1; k < carried.Count; k++)
            foreach (var s in plan.streets)
                for (int m = 1; m < s.way.points.Count; m++)
                {
                    var a = new Vector2(s.way.points[m - 1].x, s.way.points[m - 1].z);
                    var b = new Vector2(s.way.points[m].x, s.way.points[m].z);
                    if (!CityLines.Cross(carried[k - 1], carried[k], a, b, out var x)) continue;
                    roads++;
                    Assert.IsTrue(w.gates.Any(g => g.streets.Contains(s) && Mathf.Abs(Vector2.Dot(x - g.at, g.along)) <= g.width * 0.5f + 0.5f), $"{what}: the outlying houses' road crosses the carried wall at {x} with no gate");
                }
        Assert.Greater(roads, 0, $"{what}: the way past the outlying houses crosses no road of theirs");
        TestContext.Out?.WriteLine($"{what}: carried {past.carried:0} m past {near.Count} outlying plots to a tower {past.fromWater:0.0} m off the water, through {roads} road crossings at a gate, {w.backIn.Count} plots at the root taken back in; {w.outside.Count} still outside");
    }

    [Test]
    public void TheBoneCoastalTowerIsBiggerThanC55sAboutAFifthTallerAndAQuarterWider()
    {
        Assert.That(BoneWall.TowerHigh, Is.InRange(10.5f, 11.5f), "C87: about 11 m at most, 9.1 m before");
        Assert.That(BoneWall.DrumRadius * 2f, Is.InRange(4.4f, 4.6f), "C87: a drum 4.5 m across, 3.5 m before");
    }

    [Test]
    public void TheBoneWatchtowerIsItsOwnBoneAstrideTheWallWithALookOutInTwoCrownsAndFourShapes()
    {
        var own = new HashSet<string> { "bone.rib", "bone.vertebra", "bone.baleen", "bone.soot", "bone.shingle", "bone.kelp", CityLooks.Rope };
        var shapes = new HashSet<string>();
        var crowns = new HashSet<bool>();
        for (int seed = 1; seed <= 4; seed++)
        {
            var r = BoneWall.Make(BoneWall.WatchtowerName, 0f, seed);
            Assert.IsNotEmpty(r.near, $"seed {seed}");
            Assert.IsTrue(r.near.All(s => own.Contains(s.look)), string.Join(", ", r.near.Select(s => s.look).Distinct()));
            r.Footprint(out var lo, out var hi);
            Assert.LessOrEqual(hi.x - lo.x, BoneWall.WatchWide + 0.2f, $"seed {seed}");
            Assert.LessOrEqual(hi.z - lo.z, BoneWall.WatchWide + 0.2f, $"seed {seed}");
            Assert.Greater(BoneWall.WatchBase, BoneWall.Deep + BoneWall.RibBow, $"seed {seed}: its pier wider than the wall it stands astride");
            Assert.Greater(hi.y, BoneWall.RibTop * 2.5f, $"seed {seed}: it stands well over the wall's ribs");
            Assert.LessOrEqual(hi.y, BoneWall.WatchHigh + 0.3f, $"seed {seed}");
            Assert.Less(hi.y, BoneWall.TowerHigh, $"seed {seed}: lower than the coastal tower");
            float deck = BoneWall.WatchDeckHigh(seed);
            Assert.IsTrue(r.near.Any(s => s.look == "bone.baleen" && s.at.y > deck), $"seed {seed}: a breastwork of baleen on its deck");
            Assert.GreaterOrEqual(r.near.Count(s => s.look == "bone.vertebra" && s.at.y < BoneWall.WatchBaseHigh), 40, $"seed {seed}: a pier of coursed vertebrae");
            bool hooded = BoneWall.WatchHooded(seed);
            Assert.AreEqual(hooded, r.near.Any(s => s.look == "bone.kelp"), $"seed {seed}: a kelp hood or none");
            Assert.AreEqual(!hooded, r.near.Any(s => s.look == "bone.soot"), $"seed {seed}: the open crown's lamp");
            crowns.Add(hooded);
            int tris = KitMesh.Of(r).Triangles;
            TestContext.Out?.WriteLine($"seed {seed}: deck {deck:0.0} m, {(hooded ? "hooded" : "open")}, {hi.y:0.0} m high, {tris} triangles");
            Assert.Less(tris, 8000, $"seed {seed}");
            shapes.Add(string.Join(";", r.near.Select(s => $"{s.at.x:0.00},{s.at.y:0.00},{s.at.z:0.00}")));
        }
        Assert.AreEqual(4, shapes.Count, "four shapes");
        Assert.AreEqual(2, crowns.Count, "both crowns among the four");
    }

    [Test]
    public void TheBoneCoastalTowerIsItsOwnBoneUnderTwelveThousandTrianglesInFourShapes()
    {
        var own = new HashSet<string> { "bone.rib", "bone.vertebra", "bone.baleen", "bone.soot", "bone.shingle", CityLooks.Rope };
        var shapes = new HashSet<string>();
        var heights = new HashSet<int>();
        for (int seed = 1; seed <= 4; seed++)
        {
            var r = BoneWall.Make(BoneWall.TowerName, 0f, seed);
            Assert.IsNotEmpty(r.near, $"seed {seed}");
            Assert.IsTrue(r.near.All(s => own.Contains(s.look)), string.Join(", ", r.near.Select(s => s.look).Distinct()));
            r.Footprint(out var lo, out var hi);
            Assert.LessOrEqual(hi.x - lo.x, BoneWall.TowerWide + 0.2f, $"seed {seed}");
            Assert.LessOrEqual(hi.z - lo.z, BoneWall.TowerWide + 0.3f, $"seed {seed}");
            Assert.LessOrEqual(hi.y, BoneWall.TowerHigh + 0.3f, $"seed {seed}");
            float drum = BoneWall.DrumCourses(seed) * BoneWall.GreatCourse;
            Assert.Greater(hi.y, drum + BoneWall.CrownRise, $"seed {seed}: the jaws' crown over the platform");
            Assert.GreaterOrEqual(r.near.Count(s => s.look == "bone.vertebra" && s.at.y < drum), BoneWall.DrumCourses(seed) * 8, $"seed {seed}: a drum of great vertebrae in courses");
            Assert.IsTrue(r.near.Any(s => s.look == "bone.soot" && s.at.y > drum), $"seed {seed}: the lamp's oil burns up on the crown");
            int tris = KitMesh.Of(r).Triangles;
            TestContext.Out?.WriteLine($"seed {seed}: {BoneWall.DrumCourses(seed)} courses, {hi.y:0.0} m high, {tris} triangles");
            Assert.Less(tris, 12000, $"seed {seed}");
            shapes.Add(string.Join(";", r.near.Select(s => $"{s.at.x:0.00},{s.at.y:0.00},{s.at.z:0.00}")));
            heights.Add(BoneWall.DrumCourses(seed));
        }
        Assert.AreEqual(4, shapes.Count, "four shapes");
        Assert.GreaterOrEqual(heights.Count, 2, "drums of more than one height");
    }

    [Test, Category("Long")]
    public void EachEndTowardTheShoreRunsToTheWaterAndEndsInACoastalTowerNeverAlongTheWaterfront()
    {
        var turnedAway = new List<string>();
        foreach (var (what, shape, plan) in Some(Walled))
        {
            var w = plan.wall;
            float sea = CityShore.Line(shape, plan);
            Assert.GreaterOrEqual(w.towers.Count, 1, $"{what}: no tower");
            int ends = 0;
            foreach (var run in w.runs.Where(r => !r.closed))
                foreach (bool start in new[] { true, false })
                {
                    ends++;
                    var end = start ? run.line[0] : run.line[run.line.Count - 1];
                    var tower = w.towers.FirstOrDefault(t => t.run == run && t.atStart == start && !t.cliffTop);
                    bool carried = (start ? run.shoreStart : run.shoreEnd) > 0;
                    if (tower == null)
                    {
                        bool atSea = w.seaEnds.Any(e => (e - end).magnitude < 0.01f);
                        if (atSea)
                        {
                            Assert.IsTrue(carried, $"{what}: an end at the sea at {end} not carried to it");
                            Assert.Less(CityWallWater.FromWater(shape, end, sea, 5f), 3f, $"{what}: an end at the sea at {end} away from the water");
                            Assert.IsTrue(CityWallTowers.AtATurret(w, end), $"{what}: an end at the sea at {end} with no turret");
                            Assert.IsFalse(w.piers.Any(p => (p - end).magnitude < 0.01f), $"{what}: a pier at the turret at {end}");
                        }
                        else Assert.IsTrue(w.inland.Any(i => i.why == "joins another run" ? carried : (i.at - end).magnitude < 0.01f), $"{what}: an end at {end} with no tower nor reason");
                        continue;
                    }
                    Assert.IsTrue(carried, $"{what}: a tower at an end not carried to the shore");
                    Assert.AreEqual(0f, (tower.at - end).magnitude, 0.01f, $"{what}: the tower at {tower.at} is not at its run's end {end}");
                    float from = CityWallWater.FromWater(shape, tower.at, sea, 5f);
                    Assert.Less(from, 3f, $"{what}: the tower at {tower.at} {from:0.0} m from the water");
                    Assert.IsFalse(CityWallWater.Wet(shape, tower.at, sea), $"{what}: the tower at {tower.at} stands in the water");
                    Assert.LessOrEqual(tower.foot, shape.Height(tower.at) + 0.01f, $"{what}: the tower's foot over its ground");
                    Assert.AreEqual(w.style.towerHigh, tower.high, $"{what}");
                    float facing = Vector2.Dot(tower.facing, CityWallWater.NearestWater(shape, tower.at, sea, out var toWater, 5f) < 5f ? toWater : tower.facing);
                    if (facing <= 0.5f) turnedAway.Add(string.Format(CultureInfo.InvariantCulture, "{0}: the tower at ({1:0}, {2:0}) faces the water by {3:0.00}", what, tower.at.x, tower.at.y, facing));
                    Assert.IsFalse(w.piers.Any(p => (p - end).magnitude < 0.01f), $"{what}: a pier at a tower");
                }
            foreach (var run in w.runs)
            {
                int k = 0;
                foreach (var (a, b) in run.Segments())
                {
                    bool shore = run.ToTheShore(k++);
                    float len = (b - a).magnitude;
                    var d = (b - a) / Mathf.Max(len, 1e-3f);
                    for (float t = 0f; t < len; t += 1f)
                    {
                        var p = a + d * t;
                        Assert.IsFalse(CityWallWater.NearTheWaterfront(plan, p), $"{what}: the wall at {p} along the waterfront, the quay or the yard");
                        Assert.IsFalse(CityWallWater.Wet(shape, p, sea), $"{what}: the wall at {p} in the water");
                        if (!shore) continue;
                        float here = CityWallWater.FromWater(shape, p, sea, CityWallWater.ShoreClear + 1f);
                        if (here >= CityWallWater.ShoreClear) continue;
                        float fall = Mathf.Abs(CityWallWater.FromWater(shape, p - d * 0.5f, sea, CityWallWater.ShoreClear + 1f) - CityWallWater.FromWater(shape, p + d * 0.5f, sea, CityWallWater.ShoreClear + 1f));
                        Assert.GreaterOrEqual(fall, 0.5f, $"{what}: the wall at {p}, {here:0.0} m off the water, runs along the shore, not down to it");
                    }
                }
            }
            TestContext.Out?.WriteLine($"{what}: {ends} ends, {w.towers.Count} coastal towers ({string.Join("; ", w.towers.Select(t => $"{t.fromWater:0.0} m off the water, {t.carried:0} m carried, on {t.stands}"))}), inland: {string.Join(", ", w.inland.Select(i => i.why))}");
        }
        Assert.That(turnedAway, Is.EqualTo(TurnedAwaySinceTheSmoothing), "every coastal tower faced the water before B380 smoothed the ground round the island's middle");
    }

    [Test, Category("Long")]
    public void TheWallCrossesNoPlotLeavesItsRoomEitherSideAndLetsEveryStreetThroughAtAGate()
    {
        foreach (var (what, _, plan) in Some(Walled))
        {
            var w = plan.wall;
            var pts = new List<Vector2>();
            foreach (var run in w.runs)
                foreach (var (a, b) in run.Segments())
                    for (float t = 0f; t < 1f; t += 0.25f) pts.Add(Vector2.Lerp(a, b, t));
            float inner = w.style.Inner + w.style.clear - 0.5f, outer = CityWallOutside.OutsideRoom(w.style) - 0.5f, nearest = float.MaxValue;
            foreach (var (at, front, width, depth, kind, outside) in WallToolRectangles(plan))
                foreach (var p in pts)
                {
                    float room = outside ? outer : inner;
                    if ((p - at).magnitude > Mathf.Max(width, depth) + room + 2f) continue;
                    float d = FromRectangle(p, at, front, width, depth);
                    nearest = Mathf.Min(nearest, d);
                    Assert.GreaterOrEqual(d, room, $"{what}: a {kind}{(outside ? " outside" : "")} at {at} {d:0.0} m from the wall at {p}");
                }
            int crossings = 0;
            foreach (var s in plan.streets)
                for (int k = 1; k < s.way.points.Count; k++)
                {
                    var a = new Vector2(s.way.points[k - 1].x, s.way.points[k - 1].z);
                    var b = new Vector2(s.way.points[k].x, s.way.points[k].z);
                    foreach (var run in w.runs)
                        foreach (var (p, q) in run.Segments())
                            if (CityLines.Cross(a, b, p, q, out var x))
                            {
                                crossings++;
                                Assert.IsTrue(w.gates.Any(g => g.streets.Contains(s) && Mathf.Abs(Vector2.Dot(x - g.at, g.along)) <= g.width * 0.5f + 0.5f), $"{what}: {s.name} ({s.rank}) crosses the wall at {x} with no gate");
                            }
                }
            foreach (var g in w.gates) Assert.GreaterOrEqual(g.width, g.street.way.halfWidth * 2f - 0.01f, $"{what}: a gate narrower than its road");
            TestContext.Out?.WriteLine($"{what}: nearest plot {nearest:0.0} m (its room {inner:0.0} inside, {outer:0.0} outside), {crossings} street crossings in {w.gates.Count} gates");
        }
    }

    [Test, Category("Long")]
    public void TheOpenPlotsAndPlayGreensStayInsideAndTheBoneJawGateIsAtTheWall()
    {
        foreach (var (what, _, plan) in Some(Walled))
        {
            var w = plan.wall;
            bool Inside(Vector2 p) => w.Inside(p);
            foreach (var a in plan.areas.Where(a => a.kind == CityOpen.Green)) Assert.AreEqual(!w.outsideAreas.Contains(a), Inside(a.at), $"{what}: the play green at {a.at} on the wrong side of the wall");
            foreach (var p in plan.open) Assert.AreEqual(!w.outside.Contains(p), Inside(p.at), $"{what}: the open plot at {p.at} on the wrong side of the wall");
            foreach (var p in plan.plots) Assert.AreEqual(!w.outside.Contains(p), Inside(p.at), $"{what}: a {p.type.name} at {p.at} on the wrong side of the wall");
            foreach (var f in plan.furniture) Assert.IsFalse(CityClear.AtTheWall(plan, f.at), $"{what}: a {f.kind} at {f.at} at the wall");
            if (plan.theme.id != "bone") continue;
            Assert.AreEqual(w.gates.Count > 0, CityWallGates.GatesAtTheWall(plan), $"{what}: the jaw gate goes to the wall's gates when it has any");
            foreach (var g in w.gates) Assert.AreEqual(0f, w.Nearest(g.at), 0.5f, $"{what}: a gate off the wall's line");
        }
    }

    [Test, Category("Long")]
    public void HousesARoadLeadsOutToBeyondTheMainBuiltGroundStayOutsideAndTheirWalksGoThroughAGate()
    {
        foreach (var (what, shape, plan) in Some(Outlying))
        {
            var w = plan.wall;
            Assert.IsNotEmpty(w.outside, $"{what}: no houses outside");
            var routes = new TownRoutes(new StreetGraph(TalkTowns.From(1, 0, plan), TalkSettings.Default)) { straightMetres = PeopleSettings.Default.straightWalkMetres };
            int walks = 0, through = 0;
            foreach (var q in w.outside)
            {
                Assert.IsFalse(w.Inside(q.at), $"{what}: the {q.type.name} at {q.at} counted outside is inside");
                var path = routes.Walk(q.Building, plan.market, false);
                walks++;
                bool crossed = false;
                for (int k = 1; k < path.Count; k++)
                    foreach (var run in w.runs)
                        foreach (var (a, b) in run.Segments())
                            if (CityLines.Cross(path[k - 1], path[k], a, b, out var x))
                            {
                                crossed = true;
                                Assert.IsTrue(w.InAGate(x, 1f), $"{what}: the walk from the {q.type.name} at {q.at} to the market crosses the wall at {x}, not in a gate");
                            }
                if (crossed) through++;
            }
            Assert.Greater(through, 0, $"{what}: no walk from outside comes in through a gate");
            TestContext.Out?.WriteLine($"{what}: {w.outside.Count} plots and {w.outsideAreas.Count} greens outside ({w.outside.Count(p => p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse)} homes), {through} of {walks} walks to the market through a gate and the rest round the wall's end, the wall {w.Length:0} m");
        }
    }

    [Test, Category("Long")]
    public void EveryWalledCityHasAGateOnItsLandSideWhoseWayLeadsOutIntoTheIsland()
    {
        foreach (var (what, shape, plan) in Some(Walled))
        {
            var w = plan.wall;
            var land = w.gates.Where(g => CityWallGates.OnTheLandSide(w, g.at)).ToList();
            Assert.IsNotEmpty(land, $"{what}: no gate on its land side");
            Assert.IsTrue(land.Any(g => g.streets.Any(s => CityWalls.Along(s.way, 2f).Any(p => !w.Inside(p) && w.Nearest(p) >= 20f))), $"{what}: no land gate's way leads 20 m out from the wall");
            TestContext.Out?.WriteLine($"{what}: {w.gates.Count} gates, {land.Count} on the land side{(w.landGate != null ? $", one laid with its lane of {w.landGate.Length:0} m" : "")}");
        }
    }

    [Test, Category("Long")]
    public void TonosGatesStandOnItsMainRoadsAndEachMainRoadAtTheWallHasAGate()
    {
        CityPlanTests.OnlyInPlay(6, "chalk");
        var plan = CityPlanTests.Settle(6, "chalk").sites.city;
        var w = plan.wall;
        Assert.IsTrue(w.Stands, w.none);
        foreach (var g in w.gates) TestContext.Out?.WriteLine($"{plan.name}: a gate at {g.at - plan.market}, {g.width:0.#} m, {string.Join(", ", g.streets.Select(s => $"{s.name} ({s.rank})"))}");
        Assert.IsNotEmpty(w.gates);
        Assert.IsEmpty(CityWallGates.GatesOffTheMainRoads(plan).Select(g => g.at - plan.market), "every gate stands on a main road");
        Assert.IsEmpty(CityWallGates.MainRoadsUngated(plan).Select(u => $"{u.street.name} at {u.at - plan.market}"), "every main road at the wall leaves through a gate");
    }

    [Test, Category("Long")]
    public void TonosRoadsLeaveByOneGateEachAndItHasThreeGatesAtMost()
    {
        CityPlanTests.OnlyInPlay(6, "chalk");
        var plan = CityPlanTests.Settle(6, "chalk").sites.city;
        var w = plan.wall;
        Assert.IsTrue(w.Stands, w.none);
        TestContext.Out?.WriteLine($"{plan.name}: {w.gates.Count} gates, {w.loopsIn} roads out and back in taken inside, the wall {w.Length:0} m");
        Assert.That(w.gates.Count, Is.InRange(1, 3), "three gates at most");
        Assert.IsEmpty(CityWallGates.GatesOffTheMainRoads(plan).Select(g => g.at - plan.market), "every gate stands on a main road");
        Assert.AreEqual(0, CityWallLoops.RoadsOutAndBackIn(plan), "no road goes out of one gate and back in by another");
    }

    [Test, Category("Long")]
    public void WhereNoRoadCrossesTheWallALandGateIsLaidWithALaneFromAStreetInsideOutToTheIslandsPaths()
    {
        foreach (var (what, shape, plan) in Some(NoRoadThrough))
        {
            var w = plan.wall;
            float sea = CityShore.Line(shape, plan);
            var kept = w.landGate;
            CityStreet laid = null;
            Assert.IsTrue(CityLandGate.Lay(new CityWallSite(shape, plan, w, null), line =>
            {
                var way = WayFinder.Along(shape.Height, line, WayKind.Path);
                way.halfWidth = plan.Rules.laneHalf;
                way.laid = true;
                way.Seal();
                return laid = new CityStreet { kind = CityStreetKind.Lane, rank = RoadRank.Lane, way = way };
            }), $"{what}: no land gate laid");
            Assert.AreSame(laid, w.landGate, what);
            var pts = CityWalls.Along(laid.way, 1f).ToList();
            Assert.IsTrue(w.Inside(pts[0]), $"{what}: the lane starts outside the wall");
            Assert.IsTrue(plan.streets.Any(s => !s.island && s.way.Nearest(pts[0], out _) <= s.way.halfWidth + 0.01f), $"{what}: the lane does not start on a street");
            Assert.IsFalse(w.Inside(pts[pts.Count - 1]), $"{what}: the lane ends inside the wall");
            int crossings = 0;
            for (int k = 1; k < pts.Count; k++)
                foreach (var run in w.runs)
                    foreach (var (a, b) in run.Segments())
                        if (CityLines.Cross(pts[k - 1], pts[k], a, b, out var x))
                        {
                            crossings++;
                            Assert.IsTrue(CityWallGates.OnTheLandSide(w, x), $"{what}: the lane crosses the wall at {x}, not on its land side");
                        }
            Assert.AreEqual(1, crossings, $"{what}: the lane crosses the wall {crossings} times");
            foreach (var p in pts)
            {
                Assert.IsFalse(CityWallWater.Wet(shape, p, sea), $"{what}: the lane at {p} in the water");
                Assert.AreNotEqual(IslandGround.Cliff, shape.GroundAt(p), $"{what}: the lane at {p} on a cliff");
                foreach (var q in plan.plots.Concat(plan.open)) Assert.GreaterOrEqual(CityWallOutside.FromPlot(q, p), plan.Rules.laneHalf, $"{what}: the lane at {p} across the {q.type.name} at {q.at}");
            }
            var end = pts[pts.Count - 1];
            bool joins = plan.streets.Any(s => s.island && s.way.Nearest(end, out _) < 1f);
            w.landGate = kept;
            TestContext.Out?.WriteLine($"{what}: a lane of {laid.Length:0} m from {pts[0]} through the wall out to {end}, {(joins ? "on an island path" : $"{CityLandGate.GateOut:0} m out")}");
        }
    }

    [Test, Category("Long")]
    public void AWallInSeveralRunsHasCoastalTowersOnlyAtItsTwoOutermostEndsTowardTheSea()
    {
        foreach (var (what, shape, plan) in Some(Walled))
        {
            var w = plan.wall;
            Assert.LessOrEqual(w.towers.Count, 2, $"{what}: {w.towers.Count} towers");
            if (w.seaEnds.Count == 0) continue;
            Assert.AreEqual(2, w.towers.Count, $"{what}: ends at the sea with no tower but not two towers");
            var inland = -plan.seaward.normalized;
            float a = Vector2.SignedAngle(inland, w.towers[0].at - plan.market), b = Vector2.SignedAngle(inland, w.towers[1].at - plan.market);
            foreach (var e in w.seaEnds)
            {
                float c = Vector2.SignedAngle(inland, e - plan.market);
                Assert.IsTrue(c > Mathf.Min(a, b) && c < Mathf.Max(a, b), $"{what}: the end at the sea at {e} ({c:0} degrees) lies beyond the towers ({a:0}, {b:0})");
            }
            TestContext.Out?.WriteLine($"{what}: {w.runs.Count} runs, towers at {a:0} and {b:0} degrees from inland, {w.seaEnds.Count} ends at the sea between them at {w.turrets.Count} turrets");
        }
    }

    static IEnumerable<(Vector2 at, Vector2 front, float width, float depth, string kind, bool outside)> WallToolRectangles(CityPlan plan)
    {
        foreach (var p in plan.plots) yield return (p.at, p.front, p.width, p.depth, p.type.name, plan.wall.outside.Contains(p));
        foreach (var p in plan.open) yield return (p.at, p.front, p.width, p.depth, "open plot", plan.wall.outside.Contains(p));
        foreach (var a in plan.areas.Where(a => a.radius <= 0f)) yield return (a.at, a.front, a.width, a.depth, a.kind, plan.wall.outsideAreas.Contains(a));
    }

    static float FromRectangle(Vector2 p, Vector2 at, Vector2 front, float width, float depth)
    {
        var f = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(f.y, -f.x);
        var d = p - at;
        float x = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, side)) - width * 0.5f), y = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, f)) - depth * 0.5f);
        return Mathf.Sqrt(x * x + y * y);
    }

    [Test, Category("Long")]
    public void NoStreetTurnsBackByAGate()
    {
        const float by = 40f, back = 90f;
        var turned = new List<string>();
        int gates = 0;
        foreach (var (what, _, plan) in Cities())
        {
            if (plan.wall == null) continue;
            gates += plan.wall.gates.Count;
            foreach (var s in plan.streets.Where(s => !s.island && s.aside.Count == 0))
            {
                var line = s.way.points.Select(p => new Vector2(p.x, p.z)).ToList();
                for (int i = 1; i + 1 < line.Count; i++)
                {
                    Vector2 before = line[i] - line[i - 1], after = line[i + 1] - line[i];
                    if (before.sqrMagnitude < 1e-4f || after.sqrMagnitude < 1e-4f) continue;
                    float turn = Vector2.Angle(before, after);
                    if (turn > back && plan.wall.gates.Any(g => (g.at - line[i]).magnitude <= by)) turned.Add($"{what}: {s.name} ({s.rank}) turns {turn:0} degrees back at {line[i].x - plan.market.x:0},{line[i].y - plan.market.y:0} from the market");
                }
            }
        }
        TestContext.Out?.WriteLine($"{gates} gates, {turned.Count} streets turning back by one");
        Assert.Greater(gates, 0);
        Assert.AreEqual(string.Join("; ", MainRoadsTurningBackByAGate), string.Join("; ", turned));
    }
}
