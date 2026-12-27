// The shelf a city's square stands on, and what holds it (#1783, brief 491): on a made hill a shelf follows the hill's line, its low side steps down in walls no higher than one and a bit, its high side up in faces with benches, and no more than a bank where the hill lies near its height; a street's line is no steeper than it is asked to be and passes through every height it is held at; and in thirteen cities of eight kinds the ground of every shelf lies level but for the streets that leave it, no building on one has a corner more than CornerOff over or under its ground, every retaining wall and cut face laid stands on ground at its foot with its shelf behind it, none higher than the walls and faces are, no main or side street within ByTheSquare of a square is steeper than Steep but for a share, and every stretch of a street steeper than 1 in 4 is in steps. The numbers of each city are written out.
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
    public void TheHillIsMetInWallsAndTerracesBelowAndInFacesAndBenchesAbove()
    {
        var shelf = OnTheHill(Hill);
        float down = Highest(shelf, Vector2.down, false), up = Highest(shelf, Vector2.up, true);
        Assert.That(down, Is.InRange(2f, SquareShelf.WallHigh + SquareShelf.Leftover + 0.01f), "the highest wall");
        Assert.That(up, Is.InRange(2f, SquareShelf.FaceHigh + SquareShelf.Leftover + 0.01f), "the highest face");
        for (float off = 0.1f; off < 5f; off += 0.3f) Assert.AreEqual(20f, shelf.Shaped(-off, 26f), 1e-4f);
        Assert.AreEqual(20.4f, shelf.Shaped(3f, 20.4f), 1e-4f, "a little higher is a bank to the hill");
        Assert.AreEqual(20f + SquareShelf.BankSlope, shelf.Shaped(1f, 20.6f), 1e-4f, "as steep as a bank");
    }

    static float Highest(SquareShelf shelf, Vector2 way, bool up)
    {
        float r = shelf.Reach(way), most = 0f, foot = shelf.y, before = shelf.y;
        for (float off = 0.02f; off < SquareShelf.Beyond; off += 0.02f)
        {
            float h = shelf.Shaped(off, Hill(way * (r + off)));
            if (Mathf.Abs(h - before) < 0.02f) foot = h;
            most = Mathf.Max(most, up ? h - foot : foot - h);
            before = h;
        }
        return most;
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
                if (s.look != looks.coping && s.size.z < 0.4f && s.at.y + s.size.y * 0.5f < -0.4f) feet.Add(Mathf.Round((s.at.y - s.size.y * 0.5f + ground) * 100f) / 100f);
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
    const float CornerOff = 0.3f, LevelWithin = 0.06f, ByTheSquare = 35f, Steep = 1f / 7f + 0.01f, SteepShare = 0.4f, FootOver = 0.6f, WallsOffShare = 0.04f, OnTheShelf = 0.55f;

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
        int houses = 0;
        foreach (var p in plan.plots.Where(p => !p.type.floating && !p.type.water && shelves.Any(a => a.shelf.Off(p.Building) <= 4f)))
        {
            var under = p.Points(CityPlans.Cell, true).Select(ground).ToList();
            float off = under.Max() - under.Min();
            houses++;
            if (off > worst) (worst, whose) = (off, $"a {p.type.name} at {p.Building}");
        }
        var blocks = new CityBlocks();
        var works = EarthworksLaid.Lay(plan, blocks, ground);
        int hanging = 0;
        float tallest = 0f;
        foreach (var w in works.pieces)
        {
            float foot = w.foot, stands = ground(w.mid + w.front * (w.face ? 0.5f : w.street ? EarthworksLaid.SideOut : EarthworksLaid.OutsideBy));
            if (w.high > EarthworksLaid.TallestSide - 0.05f) tallest += w.length;
            else if (foot - stands > FootOver) hanging++;
        }
        TestContext.Out?.WriteLine($"{city} {plan.theme.id} {plan.name}: {shelves.Count} shelves, {level * 100f / Mathf.Max(1, looked):0.0}% of {looked} places on them level; {houses} buildings on or by them, the worst corner {worst:0.00} m off ({whose}); {works.Said()}; {hanging} hanging, {tallest:0} m as tall as they come, the rock under them");
        Assert.GreaterOrEqual(level, looked * 0.97f, "the shelves' ground");
        Assert.LessOrEqual(worst, CornerOff, whose);
        Assert.LessOrEqual(hanging, works.pieces.Count * WallsOffShare, "walls that stand on no ground");
        Assert.LessOrEqual(works.Highest(true), SquareShelf.FaceHigh + SquareShelf.Leftover + 0.7f);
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
}
