// A great city's landward edge (C52, the owner: "walls that can go around the land part of the city ... we don't want walls at the waterfront"): each kind has its edge, the bone city's rib wall and the chalk city's bank and ditch laid and the rest open until the owner rules; the bone wall's and gate's recipes are its own bone and leave the road open; a town, a small city and one whose built ground meets the water all round have none; and, laid on bone and chalk cities, the wall keeps 10 m off the water, crosses no plot, leaves room either side, lets every street through at a gate, keeps the open plots and play greens inside and takes the bone city's jaw gate from the market's way in to its gates (CityWalls.GatesAtTheWall, which play's CityFurniture asks).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityWallTests
{
    public static readonly (int seed, string theme)[] Walled = { (13, "bone"), (15, "bone"), (26, "bone"), (1, "chalk"), (2, "chalk"), (10, "chalk") };
    public static readonly (int seed, string theme, string why)[] Unwalled = { (9, "bone", "no landward side"), (8, "chalk", "too little landward side") };

    static List<(string what, IslandShape shape, CityPlan plan)> cities;

    static List<(string what, IslandShape shape, CityPlan plan)> Cities()
    {
        if (cities != null) return cities;
        cities = new List<(string, IslandShape, CityPlan)>();
        foreach (var (seed, theme) in Walled)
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
            var style = CityWalls.Of(t);
            var expected = t.id == "bone" ? WallKind.Wall : t.id == "chalk" ? WallKind.Bank : WallKind.Open;
            Assert.AreEqual(expected, style.kind, t.id);
        }
        Assert.AreEqual(BoneWall.RibTop, CityWalls.Bone.high);
        Assert.AreEqual(BoneWall.PierWide, CityWalls.Bone.pierWide);
        Assert.Greater(CityWalls.Chalk.outer, 0f, "the chalk bank has its ditch outside");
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
        foreach (var (seed, theme, why) in Unwalled)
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
        foreach (var (what, shape, plan) in Cities())
        {
            var w = plan.wall;
            Assert.IsTrue(w.Stands, $"{what}: {w.none}");
            Assert.GreaterOrEqual(w.Length, CityWalls.LengthLeast, what);
            float sea = CityShore.Line(shape, plan);
            int samples = 0;
            foreach (var run in w.runs)
                foreach (var (a, b) in run.Segments())
                    for (float t = 0f; t < 1f; t += 0.25f)
                    {
                        var p = Vector2.Lerp(a, b, t);
                        samples++;
                        foreach (float r in new[] { 0f, 2.5f, 5f, 7.5f, CityWalls.ShoreClear - 0.1f })
                            for (int k = 0; k < (r == 0f ? 1 : 32); k++)
                                Assert.IsFalse(CityWalls.Wet(shape, p + IslandShape.Compass(k * 11.25f) * r, sea), $"{what}: the wall at {p} within {r} m of the water");
                    }
            TestContext.Out?.WriteLine($"{what}: {w.style.name} {w.Length:0} m in {w.runs.Count} runs, {w.gates.Count} gates, {samples} points 10 m or more off the water");
        }
    }

    [Test, Category("Long")]
    public void TheWallCrossesNoPlotLeavesItsRoomEitherSideAndLetsEveryStreetThroughAtAGate()
    {
        foreach (var (what, _, plan) in Cities())
        {
            var w = plan.wall;
            var pts = new List<Vector2>();
            foreach (var run in w.runs)
                foreach (var (a, b) in run.Segments())
                    for (float t = 0f; t < 1f; t += 0.25f) pts.Add(Vector2.Lerp(a, b, t));
            float room = w.style.Inner + w.style.clear - 0.5f, nearest = float.MaxValue;
            foreach (var (at, front, width, depth, kind) in WallToolRectangles(plan))
                foreach (var p in pts)
                {
                    if ((p - at).magnitude > Mathf.Max(width, depth) + room + 2f) continue;
                    float d = FromRectangle(p, at, front, width, depth);
                    nearest = Mathf.Min(nearest, d);
                    Assert.GreaterOrEqual(d, room, $"{what}: a {kind} at {at} {d:0.0} m from the wall at {p}");
                }
            int crossings = 0;
            foreach (var s in plan.streets)
                for (int k = 1; k < s.way.points.Count; k++)
                {
                    var a = new Vector2(s.way.points[k - 1].x, s.way.points[k - 1].z);
                    var b = new Vector2(s.way.points[k].x, s.way.points[k].z);
                    foreach (var run in w.runs)
                        foreach (var (p, q) in run.Segments())
                            if (CityWalls.Cross(a, b, p, q, out var x))
                            {
                                crossings++;
                                Assert.IsTrue(w.gates.Any(g => g.streets.Contains(s) && Mathf.Abs(Vector2.Dot(x - g.at, g.along)) <= g.width * 0.5f + 0.5f), $"{what}: {s.name} ({s.rank}) crosses the wall at {x} with no gate");
                            }
                }
            foreach (var g in w.gates) Assert.GreaterOrEqual(g.width, g.street.way.halfWidth * 2f - 0.01f, $"{what}: a gate narrower than its road");
            TestContext.Out?.WriteLine($"{what}: nearest plot {nearest:0.0} m (its room {room:0.0}), {crossings} street crossings in {w.gates.Count} gates");
        }
    }

    [Test, Category("Long")]
    public void TheOpenPlotsAndPlayGreensStayInsideAndTheBoneJawGateIsAtTheWall()
    {
        foreach (var (what, _, plan) in Cities())
        {
            var w = plan.wall;
            bool Inside(Vector2 p) => w.Inside(p);
            foreach (var a in plan.areas.Where(a => a.kind == CityOpen.Green)) Assert.IsTrue(Inside(a.at), $"{what}: the play green at {a.at} outside the wall");
            foreach (var p in plan.open) Assert.IsTrue(Inside(p.at), $"{what}: the open plot at {p.at} outside the wall");
            foreach (var p in plan.plots) Assert.IsTrue(Inside(p.at), $"{what}: a {p.type.name} at {p.at} outside the wall");
            foreach (var f in plan.furniture) Assert.IsFalse(CityClear.AtTheWall(plan, f.at), $"{what}: a {f.kind} at {f.at} at the wall");
            if (plan.theme.id != "bone") continue;
            Assert.AreEqual(w.gates.Count > 0, CityWalls.GatesAtTheWall(plan), $"{what}: the jaw gate goes to the wall's gates when it has any");
            foreach (var g in w.gates) Assert.AreEqual(0f, w.Nearest(g.at), 0.5f, $"{what}: a gate off the wall's line");
        }
    }

    static IEnumerable<(Vector2 at, Vector2 front, float width, float depth, string kind)> WallToolRectangles(CityPlan plan)
    {
        foreach (var p in plan.plots) yield return (p.at, p.front, p.width, p.depth, p.type.name);
        foreach (var p in plan.open) yield return (p.at, p.front, p.width, p.depth, "open plot");
        foreach (var a in plan.areas.Where(a => a.radius <= 0f)) yield return (a.at, a.front, a.width, a.depth, a.kind);
    }

    static float FromRectangle(Vector2 p, Vector2 at, Vector2 front, float width, float depth)
    {
        var f = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(f.y, -f.x);
        var d = p - at;
        float x = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, side)) - width * 0.5f), y = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, f)) - depth * 0.5f);
        return Mathf.Sqrt(x * x + y * y);
    }
}
