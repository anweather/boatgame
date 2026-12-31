// The stairs of a bird cliff's city (StairRooms, brief 630): each has room of its own, so it lies over no gallery at another height, starts and ends at the height of the ways it joins, comes level to both, and every gallery is one piece with the city; and a gallery is level up to the line of its edge (LedgeLine) and the rock falls from there (BrokenLedges).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StairRoomsTests
{
    const float Step = 0.35f;

    static FreshCity laid;

    static FreshCity City => laid ??= new FreshCity(FreshIsland.Shape(CityRecipes.Kept("cliff").land, 3), new Vector2(0.6f, 0.8f), 3, CityRecipes.Kept("cliff"), true);

    static IEnumerable<FreshWay> Stairs => City.level.ways.Where(w => w.landed);

    static IEnumerable<(Vector2 at, float y, float gone)> Walked(FreshWay w)
    {
        float gone = 0f;
        for (int k = 1; k < w.line.Count; k++)
        {
            float far = (w.Flat(k) - w.Flat(k - 1)).magnitude;
            for (float t = 0f; t < far; t += 0.5f)
                if (Vector3.Lerp(w.line[k - 1], w.line[k], t / far) is var p) yield return (new Vector2(p.x, p.z), p.y, gone + t);
            gone += far;
        }
    }

    [Test]
    public void AStairLiesOverNoOtherWayAtAnotherHeight()
    {
        Assert.That(Stairs.Count(), Is.GreaterThan(10));
        foreach (var s in Stairs)
            foreach (var (at, y, _) in Walked(s))
                foreach (var o in City.level.ways.Where(o => o != s && o.Within(at, o.half + s.half)))
                    if (o.Nearest(at, out float on) >= 0f) Assert.That(Mathf.Abs(on - y), Is.LessThan(StairLandings.OtherHeight), $"{s.name} over {o.name} at {at}");
    }

    [Test]
    public void AStairComesLevelToTheWaysItJoins()
    {
        foreach (var s in Stairs)
            foreach (int k in new[] { 0, s.line.Count - 1 })
            {
                var ends = City.level.ways.Where(o => o != s && o.Within(s.Flat(k), o.half + 0.5f)).ToList();
                Assert.That(ends, Is.Not.Empty, $"{s.name} ends at nothing");
                Assert.That(ends.Min(o => o.Nearest(s.Flat(k), out float y) >= 0f ? Mathf.Abs(y - s.line[k].y) : float.MaxValue), Is.LessThan(Step), $"{s.name} ends over its street at {s.Flat(k)}");
            }
    }

    [Test]
    public void AStairIsLaidInShortStretchesSoThatNoneIsTakenForAHouseAndGivenWindows()
    {
        foreach (var s in Stairs)
            for (int k = 1; k < s.line.Count; k++) Assert.That((s.Flat(k) - s.Flat(k - 1)).magnitude, Is.LessThan(StairRooms.Stretch * 1.6f), s.name);
    }

    [Test]
    public void MostLongStairsHaveALandingToRestOnAndNoneRunsStraightFurtherThanItMust()
    {
        var long_ = Stairs.Where(s => Mathf.Abs(s.line[0].y - s.line[^1].y) > 8f).ToList();
        int rested = long_.Count(s => Enumerable.Range(2, s.line.Count - 3).Count(k => Mathf.Abs(s.line[k].y - s.line[k - 1].y) < 0.01f && (s.Flat(k) - s.Flat(k - 1)).magnitude > StairBends.LandingLong * 0.9f && Climbed(s, 1, k) > 2f && Climbed(s, k, s.line.Count - 1) > 2f) > 0);
        Assert.That(long_.Count, Is.GreaterThan(8));
        Assert.That(rested, Is.GreaterThanOrEqualTo(long_.Count * 0.6f), $"{rested} of {long_.Count}");
        foreach (var s in Stairs)
            for (int k = 1; k < s.line.Count; k++) Assert.That(Mathf.Abs(s.line[k].y - s.line[k - 1].y), Is.LessThan((s.Flat(k) - s.Flat(k - 1)).magnitude * 0.8f), s.name);
    }

    static float Climbed(FreshWay s, int from, int to) => Mathf.Abs(s.line[from].y - s.line[to].y);

    [Test]
    public void NoGalleryIsCutOff() => Assert.That(City.streets.Pieces().Distinct().Count(), Is.EqualTo(1));

    [Test]
    public void AGalleryIsLevelUpToTheLineOfItsEdgeAndTheRockFallsFromThere()
    {
        var ground = City.level.ground;
        int onTheLine = 0, wrong = 0, falls = 0, asked = 0;
        foreach (var w in City.level.ways.Where(w => w.terrace))
            for (int k = 1; k < w.line.Count; k++)
            {
                Vector2 a = w.Flat(k - 1), b = w.Flat(k);
                foreach (int o in City.level.Round((a + b) * 0.5f, 5f))
                {
                    var p = ground.At(o);
                    if (w.Nearest(p, out float y, out int by, out _) > w.half + 2f || by != k) continue;
                    if (City.level.ways.Exists(q => q != w && q.Within(p, q.half + 3f)) || City.level.CourtAt(p, 3f) != null || City.level.corners.Exists(c => c.Off(p) < 3f) || City.plots.all.Exists(h => (h.at - p).magnitude < h.wide)) continue;
                    float off = LedgeLine.Off(a, b - a, w.half, p, out var away, out _);
                    if (Mathf.Abs(off) <= LedgeLine.Reaches(away, ground.cell))
                    {
                        onTheLine++;
                        if (Mathf.Abs(ground.v[o] - y) > 0.05f) wrong++;
                    }
                    else if (off > 1f && City.level.before[p + away * 3f] < y - 6f)
                    {
                        asked++;
                        if (ground.v[o] < y - 1f) falls++;
                    }
                }
            }
        Assert.That(onTheLine, Is.GreaterThan(500));
        Assert.That(wrong, Is.Zero, $"of {onTheLine}");
        Assert.That(asked, Is.GreaterThan(50));
        Assert.That(falls, Is.GreaterThan(asked * 0.9f), $"{falls} of {asked}");
    }
}
