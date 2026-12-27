// A city's open places lie level and its streets come to them (#1769, brief 489: the chalk city's flags climbed a mound in the market, and a raised street's kerb folded across a small square): on a made hillside a place's disc is cut and filled to one height, its edge banked to the hill no steeper than StreetBeds.Bank, and a street over the bank is not undercut; and in thirteen cities of eight kinds the plan's ground lies at each market's, square's, well's and yard's one height all over it but by the quay, the ground as drawn falls under Falls over it and nearly all of it lies within Near of that plane, every street in a place or at a small square where streets meet is at that place's height, and no more than EndsOver of the streets' ends stand more than EndStep over or under the street they run into but by a stair (a lane of a few metres between two heights; the cliff city's galleries lie over one another and are left out). The city of hulks floats: it has no ground to level.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CitySquaresLevelTests
{
    static float Hill(Vector2 p) => 20f + 0.4f * p.y;

    static StreetBeds Square(float y, bool fillsTheSea = false)
    {
        var beds = new StreetBeds();
        beds.Level(Vector2.zero, 12f, y, fillsTheSea);
        return beds;
    }

    [Test]
    public void ASquareOnAHillIsCutAndFilledLevelAndBankedToTheHill()
    {
        var beds = Square(20f);
        for (float x = -11.9f; x <= 12f; x += 1.7f)
            for (float z = -11.9f; z <= 12f; z += 1.7f)
                if (x * x + z * z <= 144f) Assert.AreEqual(20f, beds.Apply(new Vector2(x, z), Hill(new Vector2(x, z))), 1e-4f, $"at {x}, {z}");
        float before = 20f;
        for (float z = 12.5f; z <= 20f; z += 0.5f)
        {
            float up = beds.Apply(new Vector2(0f, z), Hill(new Vector2(0f, z)));
            Assert.LessOrEqual(up - before, StreetBeds.Bank * 0.5f + 1e-3f, $"{z} m up the hill");
            Assert.AreEqual(40f - up, beds.Apply(new Vector2(0f, -z), Hill(new Vector2(0f, -z))), 1e-3f, "the fill below as the cut above");
            before = up;
        }
        Assert.AreEqual(Hill(new Vector2(0f, 60f)), beds.Apply(new Vector2(0f, 60f), Hill(new Vector2(0f, 60f))), 1e-4f, "the hill beyond");
    }

    [Test]
    public void ItsDrawnGroundIsLevelToItsEdgeOnACoarseGridAndItFillsTheSeaOnlyWhereTold()
    {
        var beds = Square(20f);
        const float grid = 4f;
        for (float x = -16f; x <= 16f; x += grid)
            for (float z = -16f; z <= 16f; z += grid)
            {
                var p = new Vector2(x, z);
                if (StreetBeds.FromAround(p, grid, Vector2.zero, Vector2.zero) <= 12f) Assert.AreEqual(20f - StreetBeds.DrawnUnder, beds.Drawn(p, beds.Apply(p, Hill(p)), grid), 1e-4f, $"the grid's point {p}");
            }
        Assert.AreEqual(-0.5f, Square(2f).Apply(Vector2.zero, -0.5f));
        Assert.AreEqual(2f, Square(2f, true).Apply(Vector2.zero, -0.5f));
    }

    [Test]
    public void AStreetOverItsBankIsNotUndercut()
    {
        var beds = Square(10f);
        var bed = new StreetBed { half = 2f };
        bed.path.Add(new Vector3(-40f, 27f, 17f));
        bed.path.Add(new Vector3(40f, 27f, 17f));
        beds.Add(bed);
        Assert.AreEqual(27f, beds.Apply(new Vector2(0f, 17f), Hill(new Vector2(0f, 17f))), 1e-3f);
    }
}

[Category("Long")]
public class CitySquaresLevelCityTests
{
    const float Falls = 0.03f, Near = 0.15f, MostOff = 0.03f, OffInAll = 0.1f, OffInOne = 0.4f, EndsOver = 0.03f, OnIt = 0.035f, EndStep = 0.15f;

    static readonly (int seed, string which)[] Cities = { (6, "chalk"), (4, "chalk"), (24, "chalk"), (13, "bone"), (1, "bone"), (3, "bone"), (9, "bone"), (9, "grid"), (5, "stilt"), (4, "caps"), (1, "cone"), (1, "cliff"), (1, "giant") };

    static Func<Vector2, float> Drawn(IslandShape shape)
    {
        var grid = new IslandPlan { half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
        grid.GridPoints(out float step);
        var drawn = new MadeGround(shape, grid.half, step);
        return p => Mathf.Max(drawn.Shape(p, out _, out _, out _), shape.banks.Masonry(p));
    }

    static IEnumerable<Vector2> Over(CityPlan plan, CityArea a)
    {
        float r = LevelPlaces.Round(a);
        for (float z = -r; z <= r; z += 1f)
            for (float x = -r; x <= r; x += 1f)
                if (x * x + z * z <= r * r && (LevelPlaces.Middle(a) + new Vector2(x, z) - plan.quay).magnitude > StreetBedLaying.QuayClear + StreetBeds.KeptFade && (a.shelf == null || a.shelf.Off(LevelPlaces.Middle(a) + new Vector2(x, z)) <= 0f)) yield return LevelPlaces.Middle(a) + new Vector2(x, z);
    }

    static (float fall, float share) Plane(CityPlan plan, Func<Vector2, float> ground, CityArea a)
    {
        var at = Over(plan, a).Select(p => new Vector3(p.x, ground(p), p.y)).ToList();
        var mid = new Vector3(at.Average(p => p.x), at.OrderBy(p => p.y).ElementAt(at.Count / 2).y, at.Average(p => p.z));
        var kept = at.Where(p => Mathf.Abs(p.y - mid.y) <= Near + Falls * a.radius).Select(p => p - mid).ToList();
        float xx = kept.Sum(p => p.x * p.x), zz = kept.Sum(p => p.z * p.z), xz = kept.Sum(p => p.x * p.z), xy = kept.Sum(p => p.x * p.y), zy = kept.Sum(p => p.z * p.y), d = xx * zz - xz * xz;
        float gx = d > 1e-6f ? (xy * zz - zy * xz) / d : 0f, gz = d > 1e-6f ? (zy * xx - xy * xz) / d : 0f;
        return (Mathf.Sqrt(gx * gx + gz * gz), at.Count(p => Mathf.Abs(p.y - mid.y - gx * (p.x - mid.x) - gz * (p.z - mid.z)) > Near) / (float)at.Count);
    }

    static bool LeavesHere(IslandShape shape, Vector2 p, float top)
    {
        foreach (var bed in shape.beds.All)
            for (int k = 0; k < bed.Segments; k++)
            {
                bed.Nearest(k, p, out float off, out float y);
                if (off <= 0f && y < top - 0.01f) return true;
            }
        return false;
    }

    static bool ByAStair(CityPlan plan, CityStreet s, Vector3 p) => plan.stairs.Exists(t => t.street == s && Mathf.Min((new Vector2(t.top.x - p.x, t.top.z - p.z)).magnitude, (new Vector2(t.foot.x - p.x, t.foot.z - p.z)).magnitude) < 3f);

    [Test]
    public void EverySquareLiesLevelAndEveryStreetComesToIt([ValueSource(nameof(Cities))] (int seed, string which) city)
    {
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var plan = sites.city;
        var ground = Drawn(shape);
        int places = 0, meets = 0;
        float worst = 0f, steepest = 0f, sum = 0f;
        string rough = "";
        foreach (var a in LevelPlaces.All(plan).Where(LevelPlaces.Set))
        {
            foreach (var s in plan.streets.Where(s => s.level && LevelPlaces.Reaches(s, a)))
                foreach (var p in s.way.points.Where(p => (new Vector2(p.x, p.z) - LevelPlaces.Middle(a)).magnitude <= LevelPlaces.Round(a) && !ByAStair(plan, s, p)))
                {
                    if (LevelPlaces.Small(a) && plan.areas.Exists(o => o != a && LevelPlaces.Set(o) && (LevelPlaces.Middle(o) - a.at).magnitude < LevelPlaces.Round(o) + a.radius + LevelPlaces.HoldPast)) continue;
                    meets++;
                    Assert.AreEqual(a.top, p.y, OnIt, $"{s.name} at {p} in the {a.kind} {a.name}");
                }
            if (LevelPlaces.Small(a)) continue;
            places++;
            foreach (var p in Over(plan, a))
                if (!shape.beds.OnTheSlip(p) && !LeavesHere(shape, p, a.top) && !plan.areas.Exists(o => o != a && LevelPlaces.Set(o) && o.top != a.top && (LevelPlaces.Middle(o) - p).magnitude <= LevelPlaces.Round(o)) && (shape.Height(p) > 0f || !CityShore.Boards(plan))) Assert.AreEqual(a.top, shape.Height(p), 0.01f, $"{a.kind} {a.name} at {p}");
            var (fall, off) = Plane(plan, ground, a);
            sum += off;
            steepest = Mathf.Max(steepest, fall);
            if (off > worst) worst = off;
            if (off > MostOff) rough += $"\n  {a.kind} {a.name} ({LevelPlaces.Round(a):0} m round): {off * 100f:0}% of its drawn ground off its plane";
        }
        TestContext.Out?.WriteLine($"{city} {plan.theme.id} {plan.name}: {places} places, the steepest falls {steepest * 100f:0.0}%, {sum / Mathf.Max(1, places) * 100f:0.0}% of their drawn ground more than {Near} m off, the worst {worst * 100f:0}%; {meets} street points at places{rough}");
        Assert.LessOrEqual(steepest, Falls, rough);
        Assert.LessOrEqual(sum, OffInAll * places, rough);
        Assert.LessOrEqual(worst, OffInOne, rough);
    }

    [Test]
    public void NoStreetEndsOverOrUnderTheOneItRunsInto([ValueSource(nameof(Cities))] (int seed, string which) city)
    {
        var plan = CityPlanTests.Settle(city.seed, city.which).sites.city;
        int ends = 0;
        float worst = 0f;
        var bad = new List<string>();
        foreach (var s in plan.streets.Where(s => s.level && s.kind != CityStreetKind.Gallery && !StreetBedLaying.Held(plan, s)))
            foreach (var p in new[] { s.way.points[0], s.way.points[^1] })
            {
                if (ByAStair(plan, s, p)) continue;
                var at = new Vector2(p.x, p.z);
                var into = plan.streets.Where(o => o != s && o.level && o.rank <= s.rank && o.way.Near(at)).Select(o => (o, off: o.way.Nearest(at, out float y) - o.way.halfWidth, y)).Where(o => o.off <= 0.5f && !ByAStair(plan, o.o, p)).OrderBy(o => o.off).FirstOrDefault();
                if (into.o == null) continue;
                ends++;
                float step = Mathf.Abs(into.y - p.y);
                worst = Mathf.Max(worst, step);
                if (step > EndStep) bad.Add($"{s.name} ends {p.y - into.y:0.00} m over {into.o.name} at {at}");
            }
        TestContext.Out?.WriteLine($"{city} {plan.theme.id} {plan.name}: {ends} ends, the worst step {worst:0.00} m, {bad.Count} over {EndStep}\n  {string.Join("\n  ", bad)}");
        Assert.LessOrEqual(bad.Count, EndsOver * ends, string.Join("; ", bad));
    }
}
