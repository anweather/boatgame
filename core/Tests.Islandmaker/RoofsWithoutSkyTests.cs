// The roofs of the squares' open halls (#1821): the chalk city's thatch is closed all along its ends, its cut face standing on the very edge of its underside; in the bone city's market the thatch hangs outside the ribs' legs, is whole from the roof's edge down and ends where the roof ends, and its courses lie along the slope they are on.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RoofsWithoutSkyTests
{
    static (int, int, int) Spot(Vector3 p) => (Mathf.RoundToInt(p.x * 1000f), Mathf.RoundToInt(p.y * 1000f), Mathf.RoundToInt(p.z * 1000f));

    static List<Vector3> OpenEdges(KitRecipe r, GrownShown shown, Predicate<Vector3> on)
    {
        var met = new Dictionary<((int, int, int), (int, int, int)), (int times, Vector3 at)>();
        foreach (var g in r.grown.Where(g => g.shown == shown && !g.within))
            for (int t = 0; t < g.triangles.Count; t += 3)
                for (int c = 0; c < 3; c++)
                {
                    Vector3 a = g.vertices[g.triangles[t + c]], b = g.vertices[g.triangles[t + (c + 1) % 3]];
                    if (!on(a) || !on(b)) continue;
                    var key = Spot(a).CompareTo(Spot(b)) < 0 ? (Spot(a), Spot(b)) : (Spot(b), Spot(a));
                    met[key] = (met.TryGetValue(key, out var was) ? was.times + 1 : 1, (a + b) * 0.5f);
                }
        return met.Values.Where(m => m.times == 1).Select(m => m.at).ToList();
    }

    [Test]
    public void AHippedThatchIsClosedAlongBothItsEnds([Values(GrownShown.Whole, GrownShown.Plain)] GrownShown shown, [Values(true, false)] bool alongZ)
    {
        var r = new KitRecipe("chalk", "roof", BuildingRole.Market, true, 12f, 8f, 1);
        var t = new ChalkParts.Thatch { alongZ = alongZ, a0 = 0.4f, a1 = 7.6f, l0 = 0.4f, l1 = 11.6f, y = 3.15f, rise = 3.6f, over = 0.7f, before = 0.7f, after = 0.7f, hipBefore = 0.85f, hipAfter = 0.85f, hipRun = 2.8f, thick = 0.4f };
        t.Lay(r, 5, false, 0.8f);
        foreach (float end in new[] { t.From, t.To })
        {
            var open = OpenEdges(r, shown, p => Mathf.Abs((alongZ ? p.z : p.x) - end) < 1e-3f);
            Assert.That(open, Is.Empty, $"sky through the thatch at the end {end:0.0}");
        }
    }

    [Test]
    public void TheMarketHallsThatchIsClosedAlongItsEnds([Values(1, 2, 3)] int seed)
    {
        var hall = ChalkSquares.Make(new SquareThing(SquareKind.Hall, new SquareOblong(Vector2.zero, Vector2.up, 11f, 7f), seed)).recipe;
        float lo = hall.grown.SelectMany(g => g.vertices).Min(p => p.x), hi = hall.grown.SelectMany(g => g.vertices).Max(p => p.x);
        foreach (float end in new[] { lo, hi }) Assert.That(OpenEdges(hall, GrownShown.Whole, p => Mathf.Abs(p.x - end) < 1e-3f), Is.Empty);
    }

    const float Eave = 2f, FringeLow = 1.46f;

    static readonly int[] Seeds = { 1, 7, 13, 26, 40, 91 };

    static (List<KitSolid> kelp, List<KitSolid> legs, List<KitSolid> roof, float mid) Row(int seed, int row)
    {
        var market = KitBuildings.Make(BoneKit.City, Array.Find(BoneKit.City.types, t => t.name == "rib bay market"), seed);
        float mid = row == 0 ? 2.8f : market.depth - 2.8f;
        var near = market.near.Where(s => Mathf.Abs(s.at.z - mid) < 2f).ToList();
        var kelp = near.Where(s => s.look == BoneCityParts.Kelp && s.at.y > 1.6f && !(s.size.x < 2.3f && s.size.z > 1f)).ToList();
        return (kelp, near.Where(s => s.look == BoneCityParts.Rib && s.shape == SolidShape.Box && Mathf.Abs(s.size.z - 0.16f) < 0.07f && s.size.x > 0.9f).ToList(), kelp.Where(s => Mathf.Abs(s.size.y - KitParts.RoofThick) < 1e-4f).ToList(), mid);
    }

    static bool Holds(KitSolid s, Vector3 p)
    {
        var d = Quaternion.Inverse(s.turn) * (p - s.at);
        return Mathf.Abs(d.x) <= s.size.x * 0.5f + 1e-3f && Mathf.Abs(d.y) <= s.size.y * 0.5f + 1e-3f && Mathf.Abs(d.z) <= s.size.z * 0.5f + 1e-3f;
    }

    [Test]
    public void TheMarketsLegsStandInsideItsThatch([ValueSource(nameof(Seeds))] int seed, [Values(0, 1)] int row)
    {
        var (kelp, legs, _, mid) = Row(seed, row);
        Assert.That(legs, Is.Not.Empty);
        var drawn = new KitMesh();
        foreach (var s in legs) drawn.Add(s, Vector3.zero, Quaternion.identity);
        float hangs = kelp.Where(s => Mathf.Abs(s.size.z - 0.03f) < 1e-3f).Max(s => Mathf.Abs(s.at.z - mid) + s.size.z * 0.5f);
        var at = drawn.skins.SelectMany(k => k.vertices).Where(p => p.y > FringeLow && p.y < Eave + 0.2f).ToList();
        Assert.That(at, Is.Not.Empty);
        Assert.That(at.Max(p => Mathf.Abs(p.z - mid)), Is.LessThan(hangs - 0.02f), "a white leg pokes through the thatch");
    }

    [Test]
    public void NoSkyBetweenTheMarketsRoofAndWhatHangsFromIt([ValueSource(nameof(Seeds))] int seed, [Values(0, 1)] int row)
    {
        var (kelp, _, roof, mid) = Row(seed, row);
        foreach (var run in roof.GroupBy(s => Mathf.RoundToInt(s.at.x * 100f)))
        {
            float lo = run.First().at.x - run.First().size.x * 0.5f, hi = lo + run.First().size.x;
            foreach (float side in new[] { -1f, 1f })
                for (float x = lo + 0.01f; x < hi; x += 0.03f)
                    for (float y = Eave - 0.15f; y < Eave + 0.06f; y += 0.02f)
                        Assert.IsTrue(Enumerable.Range(0, 30).Any(k => kelp.Exists(s => Holds(s, new Vector3(x, y, mid + side * (1.2f + 0.02f * k))))), $"sky at {x - lo:0.00} along, {y:0.00} up");
        }
    }

    [Test]
    public void TheMarketsThatchEndsWhereItsRoofEndsAndItsCoursesLieAlongIt([ValueSource(nameof(Seeds))] int seed, [Values(0, 1)] int row)
    {
        var (kelp, _, roof, mid) = Row(seed, row);
        var runs = roof.Select(s => (lo: s.at.x - s.size.x * 0.5f, hi: s.at.x + s.size.x * 0.5f)).Distinct().ToList();
        foreach (var s in kelp)
            Assert.IsTrue(runs.Exists(r => s.at.x - s.size.x * 0.5f > r.lo - 0.06f && s.at.x + s.size.x * 0.5f < r.hi + 0.06f), $"thatch at {s.at.x:0.00} stands out past the roof");
        var courses = kelp.Where(s => Mathf.Abs(s.size.z - 0.3f) < 1e-3f && Mathf.Abs(s.size.y - 0.1f) < 1e-3f).ToList();
        Assert.That(courses, Is.Not.Empty);
        foreach (var s in courses) Assert.That((s.turn * Vector3.forward).y * Mathf.Sign(s.at.z - mid), Is.LessThan(-0.1f), "a course stands across the slope it lies on");
    }
}
