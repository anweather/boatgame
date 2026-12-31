// The stairs of a bird cliff's city (StairRooms, brief 630): each has room of its own, so it lies over no gallery at another height, starts and ends at the height of the ways it joins, comes level to both, and every gallery is one piece with the city; and past a gallery's edge the rock does not drop straight from it (BrokenLedges).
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
    public void NoGalleryIsCutOff() => Assert.That(City.streets.Pieces().Distinct().Count(), Is.EqualTo(1));

    [Test]
    public void TheRockDoesNotDropStraightFromAGallerysEdge()
    {
        int asked = 0, sheer = 0;
        foreach (var w in City.level.ways.Where(w => w.terrace))
            for (int k = 1; k < w.line.Count - 1; k++)
                for (int side = 0; side < 2; side++)
                {
                    var edge = w.Flat(k) + Levelled.Side(w, k, side) * (w.half + BrokenLedges.Keeps);
                    if (City.level.ways.Exists(o => o != w && o.Within(edge, o.half + 2f))) continue;
                    asked++;
                    if (City.level.ground[edge] - City.level.ground[edge + Levelled.Side(w, k, side) * 0.5f] > 1f) sheer++;
                }
        Assert.That(asked, Is.GreaterThan(200));
        Assert.That(sheer, Is.LessThan(asked / 20), $"{sheer} of {asked}");
    }
}
