// The shelf a city's square stands on, and what holds it (#1783, brief 491): on a made hill a shelf follows the hill's line, its low side falls and its high side rises in a bank of turf but where a wall or the one clean face stands, which run in lines with no gap and no short end; a street's line is no steeper than it is asked to be and passes through every height it is held at; and in thirteen cities of eight kinds the ground of every shelf lies level but for the streets that leave it, no building on one has a corner more than CornerOff over or under its ground, every retaining wall and cut face laid stands on ground at its foot with its shelf behind it, none higher than the walls and faces are, no main or side street within ByTheSquare of a square is steeper than Steep but for a share, every stretch of a street steeper than 1 in 4 is in steps that are solid, none over TallestRiser, and hardly any is steeper than 1 in 1; no wall is shorter than EarthRuns.Shortest, stands by a lane or near another; what stands of them round the eye at the market and by the shore is under Budget triangles; and the fine ground meets the wide one at its height. The numbers of each city are written out.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SquareShelfTests
{
    static float Hill(Vector2 p) => 20f + 0.35f * p.y;

    static SquareShelf OnTheHill(Func<Vector2, float> hill, float top = 20f)
    {
        var plan = new CityPlan { theme = CityThemes.Find("chalk"), quay = new Vector2(0f, -900f), market = new Vector2(500f, 0f) };
        var square = new CityArea { kind = CityYard.Square, radius = 15f, top = top };
        plan.areas.Add(square);
        return SquareShelf.Found(hill, plan, square, new List<CityStreet>(), new List<SquareShelf>());
    }

    [Test]
    public void AShelfIsLongAlongTheHillAndNarrowUpAndDownIt()
    {
        var shelf = OnTheHill(Hill);
        Assert.AreEqual(15f + SquareShelf.Most, shelf.Reach(Vector2.right), 0.6f, "along the hill");
        Assert.AreEqual(15f + SquareShelf.Least, shelf.Reach(Vector2.up), 0.6f, "up it");
        Assert.AreEqual(15f + SquareShelf.Least, shelf.Reach(Vector2.down), 0.6f, "down it");
    }

    [Test]
    public void TheHillIsMetByABankOfTurfAndByWallsAndOneFaceOnlyWhereTheyStand()
    {
        var shelf = OnTheHill(Hill);
        for (float off = 0.1f; off < 5f; off += 0.3f) Assert.AreEqual(20f, shelf.Shaped(Vector2.up, -off, 26f), 1e-4f);
        Assert.AreEqual(20f + TurfBank.Slope, shelf.Shaped(Vector2.up, 1f, 26f), 1e-3f, "a bank up");
        Assert.AreEqual(20f - TurfBank.Slope, shelf.Shaped(Vector2.down, 1f, 12f), 1e-3f, "a bank down");
        Assert.AreEqual(20.4f, shelf.Shaped(Vector2.up, 3f, 20.4f), 1e-4f, "and no higher than the hill");
        for (int b = 0; b < SquareShelf.Bearings; b++) shelf.cut[0][b] = shelf.walled[0][b] = 1f;
        Assert.AreEqual(20f - SquareShelf.WallHigh, shelf.Shaped(Vector2.down, 0.1f, 5f), 1e-3f, "sheer under a wall");
        Assert.AreEqual(20f - SquareShelf.WallHigh, shelf.Shaped(Vector2.down, SquareShelf.TerraceWide - 0.1f, 5f), 1e-3f, "level to the terrace's edge");
        float face = SquareShelf.FaceHigh * SquareShelf.Lean, before = 20f;
        Assert.AreEqual(20f + SquareShelf.FaceHigh, shelf.Shaped(Vector2.up, face, 40f), 1e-3f, "one clean face");
        for (float off = face; off < 20f; off += 0.5f)
        {
            float h = shelf.Shaped(Vector2.up, off, 60f);
            Assert.GreaterOrEqual(h, before, "never a bench or a step down over it");
            before = h;
        }
    }

    [Test]
    public void ALineOfWallHasNoGapAndNoShortEnd()
    {
        bool[] Of(string s) => s.Select(c => c == '#').ToArray();
        string Said(string s, bool round)
        {
            var stands = Of(s);
            EarthRuns.Whole(stands, stands.Select(_ => 1f).ToArray(), round);
            return new string(stands.Select(x => x ? '#' : '.').ToArray());
        }
        Assert.AreEqual("..##############...", Said("..####....######...", false), "a gap of four metres closed");
        Assert.AreEqual("...................", Said("..####.............", false), "three metres is no wall");
        Assert.AreEqual("..#######.............#######", Said("..#######.............#######", false), "a wide gap stays");
        Assert.AreEqual("####..............####", Said("####..............####", true), "round a square a line runs on over the first bearing");
    }

    [Test]
    public void AStreetIsNoSteeperThanAskedAndPassesThroughWhatItIsHeldAt()
    {
        int n = 60;
        float[] y = new float[n], hill = new float[n], held = new float[n], run = new float[n];
        for (int k = 0; k < n; k++)
        {
            (run[k], held[k]) = (3f, float.NaN);
            y[k] = hill[k] = 5f + 2.5f * Mathf.Clamp01((k - 25) / 8f);
        }
        held[0] = 8f;
        held[n - 1] = 7f;
        StreetGrades.Graded(y, hill, held, run, 1f / 7f, true, 2.2f, 5f);
        Assert.AreEqual(8f, y[0], 1e-3f);
        Assert.AreEqual(7f, y[n - 1], 1e-3f);
        for (int k = 1; k < n; k++) Assert.LessOrEqual(Mathf.Abs(y[k] - y[k - 1]) / run[k], 1f / 7f + 1e-3f, $"at {k}");
    }

    [Test]
    public void TheCoursesOfAWallAndTheBedsOfAFaceLieAtOneHeightAllOverTheCity()
    {
        var looks = EarthworkLooks.Plain;
        var wear = new EarthworkWear(0.5f, 1f);
        float[] drops = { 2.4f, 2.4f, 2.4f };
        HashSet<float> Feet(float ground)
        {
            var feet = new HashSet<float>();
            foreach (var s in EarthworkWall.Make("chalk", looks, 3f, drops, 0f, ground, false, wear, 7).near)
                if (s.look != looks.coping && s.size.z < 0.32f && s.at.y + s.size.y * 0.5f < -0.4f) feet.Add(Mathf.Round((s.at.y - s.size.y * 0.5f + ground) * 100f) / 100f);
            return feet;
        }
        var low = Feet(10f);
        Assert.That(low.Count, Is.GreaterThan(3));
        Assert.That(low.Intersect(Feet(10.5f)).Count(), Is.GreaterThanOrEqualTo(low.Count - 3), "a wall half a metre higher has its courses at the same heights");
        for (int b = -20; b < 20; b++) Assert.Greater(EarthworkFace.BedFoot(b + 1), EarthworkFace.BedFoot(b));
    }
}

[Category("Long")]
public class SquareShelfCityTests
{
    const float CornerOff = 0.3f, SunkMost = 4f, MostOff = 1f, LevelWithin = 0.06f, ByTheSquare = 35f, Steep = 1f / 7f + 0.01f, SteepShare = 0.44f, FootOver = 0.6f, WallsOffShare = 0.05f, OnTheShelf = 0.55f;

    static readonly (int seed, string which)[] Cities = { (6, "chalk"), (4, "chalk"), (24, "chalk"), (13, "bone"), (1, "bone"), (3, "bone"), (9, "bone"), (9, "grid"), (5, "stilt"), (4, "caps"), (1, "cone"), (1, "cliff"), (1, "giant") };

    static Func<Vector2, float> Drawn(IslandShape shape)
    {
        var grid = new IslandPlan { half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
        grid.GridPoints(out float step);
        var drawn = new MadeGround(shape, grid.half, step);
        return p => Mathf.Max(drawn.Shape(p, out _, out _, out _), shape.banks.Masonry(p));
    }

    static bool ByAStreet(CityPlan plan, Vector2 p, float within) => plan.streets.Exists(s => s.way.Near(p) && s.way.Nearest(p, out _) <= s.way.halfWidth + within);

    [Test]
    public void EveryShelfIsLevelItsHousesStandOnItAndItsWallsStandOnGround([ValueSource(nameof(Cities))] (int seed, string which) city)
    {
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var plan = sites.city;
        var ground = Drawn(shape);
        var shelves = plan.areas.Where(a => a.shelf != null).ToList();
        Assert.IsNotEmpty(shelves);
        int looked = 0, level = 0;
        foreach (var a in shelves)
        {
            int on = 0, all = 0;
            for (int k = 0; k < SquareShelf.Bearings; k++)
                for (float r = 1f; r < a.shelf.reach[k] - 0.8f; r += 1.5f)
                {
                    var p = a.shelf.at + SquareShelf.Way(k) * r;
                    if ((p - plan.quay).magnitude <= StreetBedLaying.QuayClear + StreetBeds.KeptFade || shape.beds.OnTheSlip(p) || ByAStreet(plan, p, 1f) || shape.Hill(p) <= 0.3f || shelves.Any(o => o != a && o.shelf.Off(p) < 1f)) continue;
                    looked++;
                    if (Mathf.Abs(ground(p) - a.top) <= LevelWithin + 0.05f) level++;
                }
            for (float z = -a.radius; z <= a.radius; z += 1f)
                for (float x = -a.radius; x <= a.radius; x += 1f)
                    if (x * x + z * z <= LevelPlaces.Round(a) * LevelPlaces.Round(a))
                    {
                        all++;
                        if (a.shelf.Off(LevelPlaces.Middle(a) + new Vector2(x, z)) <= 0f) on++;
                    }
            Assert.Greater(on / (float)all, OnTheShelf, $"{a.name}: how much of it is left");
        }
        float worst = 0f;
        string whose = "";
        int houses = 0, sunk = 0;
        foreach (var p in plan.plots.Where(p => !p.type.floating && !p.type.water && shelves.Any(a => a.shelf.Off(p.Building) <= 4f)))
        {
            var under = p.Points(CityPlans.Cell, true).Select(ground).ToList();
            float off = under.Max() - under.Min();
            houses++;
            if (off > CornerOff) sunk++;
            if (off > worst) (worst, whose) = (off, $"a {p.type.name} at {p.Building}");
        }
        var blocks = new CityBlocks();
        var works = EarthworksLaid.Lay(plan, blocks, shape.beds.runs, ground);
        int hanging = 0;
        float tallest = 0f;
        foreach (var w in works.pieces)
        {
            float foot = w.foot, stands = ground(w.mid + w.front * (w.face ? 0.5f : w.street ? EarthworksLaid.SideOut : EarthworksLaid.OutsideBy));
            if (w.high <= 0.4f) continue;
            if (w.high > EarthworksLaid.TallestSide - 0.05f) tallest += w.length;
            else if (foot - stands > FootOver) hanging++;
        }
        TestContext.Out?.WriteLine($"{city} {plan.theme.id} {plan.name}: {shelves.Count} shelves, {level * 100f / Mathf.Max(1, looked):0.0}% of {looked} places on them level; {houses} buildings on or by them, {sunk} with a corner over {CornerOff} m off, the worst {worst:0.00} m ({whose}); {works.Said()}; {hanging} hanging, {tallest:0} m as tall as they come, the rock under them");
        Assert.GreaterOrEqual(level, looked * 0.965f, "the shelves' ground");
        Assert.LessOrEqual(sunk, SunkMost, $"{whose}, {worst} m");
        Assert.LessOrEqual(worst, MostOff, whose);
        Assert.LessOrEqual(hanging, works.pieces.Count * WallsOffShare, "walls that stand on no ground");
        Assert.LessOrEqual(works.Highest(true), SquareShelf.FaceHigh + 0.01f);
        Assert.LessOrEqual(works.Highest(false), EarthworksLaid.TallestSide + 0.01f);
    }

    [Test]
    public void TheStreetsClimbBehindTheShelfAndTheSteepOnesAreInSteps([ValueSource(nameof(Cities))] (int seed, string which) city)
    {
        var plan = CityPlanTests.Settle(city.seed, city.which).sites.city;
        float near = 0f, steep = 0f, worst = 0f, asked = 0f;
        string whose = "";
        foreach (var s in plan.streets.Where(s => s.level && s.kind != CityStreetKind.Bridge && s.kind != CityStreetKind.Walkway))
            for (int k = 1; k < s.way.points.Count; k++)
            {
                Vector3 a = s.way.points[k - 1], b = s.way.points[k];
                var mid = new Vector2(a.x + b.x, a.z + b.z) * 0.5f;
                float run = new Vector2(b.x - a.x, b.z - a.z).magnitude, grade = Mathf.Abs(b.y - a.y) / Mathf.Max(run, 1e-3f);
                if (run < 0.05f) continue;
                if (grade > StreetGrades.StepsFrom + 0.01f) asked += run;
                if (s.rank == RoadRank.Lane || s.kind == CityStreetKind.Gallery || !plan.areas.Exists(q => q.shelf != null && q.shelf.Off(mid) <= ByTheSquare)) continue;
                near += run;
                if (grade <= Steep) continue;
                steep += run;
                if (grade > worst) (worst, whose) = (grade, $"{s.name} at {mid}");
            }
        var steps = StreetSteps.Lay(plan, new CityBlocks());
        TestContext.Out?.WriteLine($"{city} {plan.theme.id} {plan.name}: {near:0} m of main and side street within {ByTheSquare} m of a square, {steep:0} m of it steeper than 1 in 7, the steepest {worst:0.00} ({whose}); {asked:0} m of street steeper than 1 in 4, {steps.metres:0} m of it in {steps.steps} steps");
        Assert.LessOrEqual(steep, near * SteepShare + 5f, whose);
        Assert.GreaterOrEqual(steps.metres, asked * 0.9f - 5f, "steps where it is steep");
    }

    const float StreetsWalls = 4438f, RunsApart = 0.05f, Budget = 150000f, FineBudget = 250000f, SeamOff = 0.1f, SeamsOffShare = 0.002f, CornerApart = 0.02f, OverOneInOne = 0.008f;

    static IEnumerable<Vector2> Spots(EarthRun r)
    {
        for (int k = 1; k < r.line.Count; k++)
            for (int i = 0; i < 4; i++) yield return Vector2.Lerp(new Vector2(r.line[k - 1].x, r.line[k - 1].z), new Vector2(r.line[k].x, r.line[k].z), i / 4f);
    }

    [Test]
    public void WallsAreFewAndLongAndNoneStandsByALaneOrCloseByAnother([ValueSource(nameof(Cities))] (int seed, string which) city)
    {
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var runs = shape.beds.runs;
        TestContext.Out?.WriteLine($"{city} {sites.city.name}: {runs.Count} runs, {runs.Where(r => r.street).Sum(r => r.Length):0} m by streets, {runs.Where(r => !r.street).Sum(r => r.Length):0} m round squares, the shortest {(runs.Count == 0 ? 0f : runs.Min(r => r.Length)):0.0} m");
        foreach (var r in runs)
        {
            Assert.GreaterOrEqual(r.Length, EarthRuns.Shortest * 0.95f, $"{r.name} at {r.line[0]}");
            foreach (var p in Spots(r)) Assert.IsFalse(CityLines.Segment(p, sites.city.quay, sites.city.quayEnd) < 4f, $"{r.name} stands across the quay at {p}");
            if (r.street) Assert.That(r.of.rank != RoadRank.Lane && r.of.kind != CityStreetKind.Lane, $"{r.name} at {r.line[0]} is a lane");
        }
        for (int a = 0; a < runs.Count; a++)
            for (int b = 0; b < a; b++)
                if (runs[a].street ? runs[a].of != runs[b].of : runs[a].area != runs[b].area)
                    foreach (var p in Spots(runs[a]))
                        foreach (var q in Spots(runs[b])) Assert.GreaterOrEqual((p - q).magnitude, EarthRuns.Apart - 1f - RunsApart, $"{runs[a].name} and {runs[b].name} at {p}");
        if (city == (6, "chalk")) Assert.Less(runs.Where(r => r.street).Sum(r => r.Length), StreetsWalls / 3f, "less than a third of what stood along Tonos's streets");
    }

    [Test]
    public void TheChalkCitysPavedStreetsMeetAtOneHeightAndNoGroundLiesOverItsQuay()
    {
        var (shape, sites) = CityPlanTests.Settle(6, "chalk");
        var plan = sites.city;
        var grid = new IslandPlan { half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
        grid.GridPoints(out float step);
        var made = new MadeGround(shape, grid.half, step);
        float Ground(Vector2 p) => Mathf.Max(made.Shape(p, out _, out _, out _), shape.banks.Masonry(p));
        var meetings = new PavedStreets(plan, Ground, new (Vector2, Vector2, float, float)[0], new (Vector2, Vector2)[0]).Meetings().ToList();
        int apart = meetings.Count(m => Mathf.Abs(m.apart) > 0.15f);
        TestContext.Out?.WriteLine($"{meetings.Count} meetings, {apart} over 15 cm apart");
        Assert.LessOrEqual(apart, meetings.Count / 50, string.Join(" ", meetings.OrderByDescending(m => Mathf.Abs(m.apart)).Take(9)));
        var (from, to) = CityPaving.QuayLine(plan);
        var side = new Vector2(plan.seaward.y, -plan.seaward.x);
        for (float t = 0f; t <= 1f; t += 0.02f)
            for (float x = -4f; x <= 4f; x += 0.5f)
                Assert.Less(Ground(Vector2.Lerp(from, to, t) + side * x), CityPaving.QuayDeck(0f), $"sand over the quay's boards {t:0.00} along, {x} across");
    }

    [Test]
    public void WhatStandsRoundTheEyeIsCheapAndTheFineGroundMeetsTheWideOne([ValueSource(nameof(Cities))] (int seed, string which) city)
    {
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var plan = sites.city;
        var grid = new IslandPlan { half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
        grid.GridPoints(out float step);
        var made = new MadeGround(shape, grid.half, step);
        float Ground(Vector2 p) => Mathf.Max(made.Shape(p, out _, out _, out _), shape.banks.Masonry(p));
        var blocks = new CityBlocks();
        EarthworksLaid.Lay(plan, blocks, shape.beds.runs, Ground);
        StreetSteps.Lay(plan, blocks);
        var shore = plan.areas.Where(a => a.shelf != null).OrderBy(a => (a.at - plan.quay).magnitude).First();
        int dearest = 0;
        foreach (var at in new[] { plan.market, shore.at }) dearest = Math.Max(dearest, Round(blocks, new Vector3(at.x, Ground(at) + 1.65f, at.y)));
        var areas = made.Fine(Vector2.zero);
        int fine = areas.Count * 128, looked = 0, off = 0;
        var cells = new HashSet<(int, int)>(areas.Select(a => (Mathf.RoundToInt(a.centre.x / step * 2f), Mathf.RoundToInt(a.centre.y / step * 2f))));
        foreach (var a in areas)
            foreach (var way in new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right })
            {
                if (cells.Contains((Mathf.RoundToInt((a.centre.x + way.x * step) / step * 2f), Mathf.RoundToInt((a.centre.y + way.y * step) / step * 2f)))) continue;
                foreach (float hand in new[] { -0.5f, 0.5f })
                {
                    var corner = a.centre + (way * 0.5f + new Vector2(way.y, way.x) * hand) * step;
                    Assert.GreaterOrEqual(CornerApart + shape.beds.Drawn(corner, shape.banks.Drawn(corner, shape.Height(corner), FineGround.Step), FineGround.Step, shape.banks.ByAWall(corner, FineGround.Step)), made.Shape(corner + (way - new Vector2(way.y, way.x) * hand) * 0.001f, out _, out _, out _), $"the wide ground's corner at {corner} stands over the fine ground");
                }
                for (float along = -0.25f; along <= 0.25f; along += 0.25f)
                {
                    var on = a.centre + (way * 0.5f + new Vector2(way.y, way.x) * along) * step;
                    looked++;
                    if (Mathf.Abs(made.Shape(on + way * 0.01f, out _, out _, out _) - made.Shape(on - way * 0.01f, out _, out _, out _)) > SeamOff) off++;
                }
            }
        TestContext.Out?.WriteLine($"{city} {plan.name}: at the dearest {dearest} triangles of walls, cuts and steps round the eye; {fine} of fine ground; {off} of {looked} places along its seam more than {SeamOff} m apart");
        Assert.LessOrEqual(dearest, Budget);
        if (city == (6, "chalk")) Assert.LessOrEqual(fine, FineBudget);
        Assert.LessOrEqual(off, looked * SeamsOffShare + 2f);
    }

    [Test]
    public void NobodyWalksInsideAStreet([Values(6, 24)] int seed)
    {
        var (shape, sites) = CityPlanTests.Settle(seed, "chalk");
        var plan = sites.city;
        var grid = new IslandPlan { half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
        grid.GridPoints(out float step);
        var made = new MadeGround(shape, grid.half, step);
        float Ground(Vector2 p) => Mathf.Max(made.Shape(p, out _, out _, out _), shape.banks.Masonry(p));
        var blocks = new CityBlocks();
        var steps = StreetSteps.Lay(plan, blocks);
        steps.Ramps(plan, Ground);
        var solid = new List<(Vector3 centre, Vector3 size, Quaternion turn)>(steps.ramps);
        foreach (var (k, boxes) in blocks.held)
            foreach (var (centre, size, turn) in boxes) solid.Add((blocks.kits[k].corner + blocks.kits[k].turn * centre, size, blocks.kits[k].turn * turn));
        var about = solid.ToLookup(b => (Mathf.FloorToInt(b.centre.x / 16f), Mathf.FloorToInt(b.centre.z / 16f)));
        int looked = 0, inside = 0;
        foreach (var s in plan.streets.Where(s => s.level && s.kind != CityStreetKind.Bridge && s.kind != CityStreetKind.Walkway))
            for (int k = 1; k < s.way.points.Count; k++)
            {
                var on = (s.way.points[k - 1] + s.way.points[k]) * 0.5f;
                float foot = Ground(new Vector2(on.x, on.z));
                int x = Mathf.FloorToInt(on.x / 16f), z = Mathf.FloorToInt(on.z / 16f);
                for (int i = -1; i <= 1; i++)
                    for (int j = -1; j <= 1; j++)
                        foreach (var (centre, size, turn) in about[(x + i, z + j)])
                        {
                            var up = turn * Vector3.up;
                            float top = centre.y + (size.y * 0.5f - up.x * (on.x - centre.x) - up.z * (on.z - centre.z)) / up.y;
                            var off = Quaternion.Inverse(turn) * (new Vector3(on.x, top, on.z) - centre);
                            if (Mathf.Abs(off.x) <= size.x * 0.5f && Mathf.Abs(off.z) <= size.z * 0.5f + 0.01f) foot = Mathf.Max(foot, top);
                        }
                looked++;
                if (foot < on.y - 0.3f) inside++;
            }
        TestContext.Out?.WriteLine($"{plan.name}: {inside} of {looked} places where the feet are over 30 cm under the street");
        Assert.LessOrEqual(inside, looked / 200);
    }

    static int Round(CityBlocks blocks, Vector3 eye)
    {
        KitMesh whole = new(), plain = new() { plain = true, plainBones = true, leavesWithin = true }, block = new();
        foreach (var k in blocks.kits)
        {
            float away = (k.corner - eye).magnitude;
            if (away < EarthworksLaid.WholeTo) whole.Add(k.recipe, k.corner, k.turn, k.mirrored);
            else if (away < EarthworksLaid.PaintedTo) plain.Add(k.recipe, k.corner, k.turn, k.mirrored);
            else block.AddBlock(k.recipe, k.corner, k.turn, k.mirrored);
        }
        return whole.Triangles + plain.Triangles + block.Triangles;
    }

    [Test]
    public void AStreetSteeperThanOneInFourHasStepsUnderTheFeetAndNoneIsSteeperThanOneInOne([ValueSource(nameof(Cities))] (int seed, string which) city)
    {
        var plan = CityPlanTests.Settle(city.seed, city.which).sites.city;
        float all = 0f, over = 0f, highest = 0f;
        string whose = "";
        foreach (var s in plan.streets.Where(s => s.level && s.kind != CityStreetKind.Gallery))
            for (int k = 1; k < s.way.points.Count; k++)
            {
                Vector3 a = s.way.points[k - 1], b = s.way.points[k];
                float run = new Vector2(b.x - a.x, b.z - a.z).magnitude;
                all += run;
                if (run < 0.05f || Mathf.Abs(b.y - a.y) / run <= 1f) continue;
                over += run;
                whose += $"\n  {s.name} at {b}: {Mathf.Abs(b.y - a.y) / run:0.00}";
            }
        var blocks = new CityBlocks();
        var steps = StreetSteps.Lay(plan, blocks);
        Assert.AreEqual(blocks.kits.Count, blocks.held.Count, "every stretch of steps is solid");
        foreach (var (kit, solid) in blocks.held)
        {
            float before = 0f, slope = 0f;
            foreach (var (centre, size, turn) in solid)
            {
                float top = centre.y + size.y * 0.5f;
                Assert.AreEqual(Quaternion.identity, turn);
                slope = Mathf.Max(slope, (top - before) / size.z);
                if (slope <= 1.2f) highest = Mathf.Max(highest, top - before - (before == 0f ? StreetSteps.Over : 0f));
                before = top;
            }
        }
        TestContext.Out?.WriteLine($"{city} {plan.name}: {over:0} m of {all:0} m of street steeper than 1 in 1; {steps.steps} steps, the highest riser {highest:0.000} m{whose}");
        Assert.LessOrEqual(highest, StreetSteps.TallestRiser + 1e-3f);
        Assert.LessOrEqual(over, all * OverOneInOne, whose);
    }
}
