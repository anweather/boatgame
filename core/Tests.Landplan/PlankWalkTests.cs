// The plank walk (brief 700) on a made-up cliff that goes in and out and round a corner: its boards leave gaps one sees through and never a hole one falls through, every beam reaches from the rock to the edge, everybody walks it there and back, two pass, whoever steps off falls clear of the rock into deep water and climbs out again, no board ever gives more than a finger, and nothing of it is rolled.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PlankWalkTests
{
    sealed class Wall : IPlankRock
    {
        public float Face(float along, float up) => 0.5f * Mathf.Sin(along * 0.31f) + 0.25f * Mathf.Sin(along * 1.3f + up * 0.4f) + 0.12f * Mathf.Sin(along * 4.1f - up * 2.3f) - 0.04f * Mathf.Max(0f, 24f - up);
    }

    const float Long = 78f, High = 28f;
    static readonly Wall Rock = new();

    static PlankLine Line()
    {
        var all = new List<Vector2>();
        var at = new Vector2(-30f, 0f);
        for (float s = -30f; s < 120f; s += 0.25f)
        {
            all.Add(at);
            float turned = -1.4f * Mathf.Clamp01((s - 50f) / 9f) + 0.4f * Mathf.Clamp01((s - 12f) / 9f) - 0.4f * Mathf.Clamp01((s - 28f) / 9f);
            at += new Vector2(Mathf.Cos(turned), Mathf.Sin(turned)) * 0.25f;
        }
        return new PlankLine(-30f, all);
    }

    static PlankWalk Walk(int seed = 7) => new(Line(), Rock, Long, High, seed);

    static PlankFeet Feet(PlankWalk walk)
    {
        var feet = new PlankFeet { shoreFrom = walk.line.from, shoreEvery = 0.5f, shore = Enumerable.Range(0, walk.line.at.Length).Select(k => Rock.Face(walk.line.from + 0.5f * k, 0f)).ToArray() };
        feet.Lay(walk);
        feet.floors.Add(PlankFeet.Piece(walk.line.Place(-6f, 0.7f, 0.4f), walk.line.Place(-3f, 0.7f, 0.4f), walk.line.Place(-3f, 0.7f, 2.4f), walk.line.Place(-6f, 0.7f, 2.4f), true, true));
        return feet;
    }

    static readonly int[] Seeds = { 1, 7, 23 };

    [TestCaseSource(nameof(Seeds))]
    public void TheGapsAreSeenThroughAndNoFootGoesDownOne(int seed)
    {
        var walk = Walk(seed);
        int seen = 0;
        for (float s = 0.4f; s < Long - 0.4f; s += 0.31f)
        {
            if (walk.Hewn(s - 0.3f) || walk.Hewn(s + 0.3f) || walk.boards.Any(b => b.kind == BoardKind.Across && s > b.from - 0.1f && s < b.to + 0.1f)) continue;
            var lie = walk.boards.Where(b => s >= b.from && s <= b.to).Select(b =>
            {
                float t = (s - b.from) / (b.to - b.from), m = walk.line.Near(Vector3.Lerp(b.a, b.b, t)).y;
                return (from: m + Mathf.Lerp(b.wideA.x, b.wideB.x, t), to: m + Mathf.Lerp(b.wideA.y, b.wideB.y, t));
            }).OrderBy(b => b.from).ToList();
            for (int k = 1; k < lie.Count; k++)
            {
                float gap = lie[k].from - lie[k - 1].to;
                Assert.That(gap, Is.InRange(0.008f, 0.1f), $"between boards {k - 1} and {k} at {s:0.0}");
                if (gap >= 0.02f) seen++;
            }
        }
        Assert.That(seen, Is.GreaterThan(80));
        var across = walk.boards.Where(b => b.kind == BoardKind.Across).OrderBy(b => b.from).ToList();
        for (int k = 1; k < across.Count; k++)
            if (across[k].from - across[k - 1].to < 0.3f) Assert.That(across[k].from - across[k - 1].to, Is.InRange(-0.001f, 0.085f));
    }

    [TestCaseSource(nameof(Seeds))]
    public void EveryBeamStandsInTheRockAndReachesTheEdgeAndNoTwoAreAlike(int seed)
    {
        var walk = Walk(seed);
        foreach (var b in walk.beams)
        {
            Assert.That(b.root, Is.LessThan(Rock.Face(b.along, b.up - 0.15f) - 0.2f));
            Assert.That(b.tip, Is.GreaterThan(walk.Outer(b.along)));
        }
        for (int k = 1; k < walk.beams.Count; k++) Assert.That(walk.beams[k].along - walk.beams[k - 1].along, Is.LessThan(3.3f));
        Assert.That(walk.beams.Select(b => (Mathf.RoundToInt(b.thick * 1000f), Mathf.RoundToInt((b.tip - b.root) * 100f), Mathf.RoundToInt(b.droop * 1000f))).Distinct().Count(), Is.EqualTo(walk.beams.Count));
        Assert.That(walk.beams.Count(b => b.Propped), Is.GreaterThan(walk.beams.Count / 5));
        foreach (var kind in new[] { BoardKind.Newer, BoardKind.Split, BoardKind.Roped }) Assert.That(walk.boards.Count(b => b.kind == kind), Is.EqualTo(1), kind.ToString());
        Assert.That(walk.holes.Count, Is.GreaterThan(20));
        Assert.That(walk.footholds.Count, Is.EqualTo(11));
    }

    [Test]
    public void TheChainHangsAtTheHandAndClearOfTheRock()
    {
        var walk = Walk();
        for (int k = 0; k + 1 < walk.pins.Count; k++)
            for (float t = 0f; t <= 1f; t += 0.1f)
            {
                var p = walk.ChainAt(k, t);
                var near = walk.line.Near(p);
                Assert.That(near.y, Is.GreaterThan(Rock.Face(near.x, p.y) - 0.02f));
                Assert.That(near.y, Is.LessThan(walk.Outer(near.x)));
                Assert.That(p.y - walk.Up(near.x), Is.InRange(0.3f, 1.6f), $"pin {k} at {near.x:0.0}");
            }
    }

    static float Goes(PlankWalk walk, PlankFeet feet, PlankBody body, float to, float most, PlankBody other = null, float side = 0.6f)
    {
        float gone = 0f;
        for (; gone < most; gone += 1f / 60f)
        {
            float s = walk.line.Near(body.at).x;
            if (Mathf.Abs(s - to) < 0.2f) break;
            float ahead = Mathf.Clamp(s + 0.6f * Mathf.Sign(to - s), 0.1f, walk.length - 0.1f);
            Vector3 goal = walk.line.Place(ahead, 0f, Mathf.Lerp(walk.Inner(ahead), walk.Outer(ahead), side));
            var wish = new Vector2(goal.x - body.at.x, goal.z - body.at.z).normalized * PlankBody.Pace;
            body.Step(1f / 60f, feet, walk.line, wish, 1f, 0f, other);
        }
        return gone;
    }

    static PlankBody Stood(PlankWalk walk, PlankFeet feet, float along)
    {
        var body = new PlankBody();
        body.Stand(feet, walk.line.Place(along, walk.Tread(along), (walk.Inner(along) + walk.Outer(along)) * 0.5f));
        return body;
    }

    [TestCaseSource(nameof(Seeds))]
    public void OneWalksItToTheEndAndTurnsRoundAnywhere(int seed)
    {
        var walk = Walk(seed);
        var feet = Feet(walk);
        var body = Stood(walk, feet, 0.4f);
        foreach (float to in new[] { 30f, 12f, Long - 0.5f, 0.5f })
            Assert.That(Goes(walk, feet, body, to, 90f), Is.LessThan(89f), $"to {to}, stopped at {walk.line.Near(body.at).x:0.0}");
        Assert.That(body.falls, Is.EqualTo(0));
    }

    [Test]
    public void TwoPassEachOtherAndNeitherFalls()
    {
        var walk = Walk();
        var feet = Feet(walk);
        PlankBody a = Stood(walk, feet, 8f), b = Stood(walk, feet, 14f);
        float least = 9f;
        for (int k = 0; k < 60 * 14; k++)
        {
            foreach (var (one, two, way) in new[] { (a, b, 1f), (b, a, -1f) })
            {
                float s = walk.line.Near(one.at).x + 0.5f * way;
                Vector3 goal = walk.line.Place(s, 0f, walk.line.Near(one.at).y);
                one.Step(1f / 60f, feet, walk.line, new Vector2(goal.x - one.at.x, goal.z - one.at.z).normalized, 1f, 0f, two);
            }
            least = Mathf.Min(least, new Vector2(a.at.x - b.at.x, a.at.z - b.at.z).magnitude);
        }
        Assert.That(walk.line.Near(a.at).x, Is.GreaterThan(walk.line.Near(b.at).x + 2f));
        Assert.That(least, Is.GreaterThan(0.4f));
        Assert.That(a.falls + b.falls, Is.EqualTo(0));
    }

    [TestCase(4f)]
    [TestCase(35f)]
    [TestCase(54f)]
    [TestCase(74f)]
    public void WhoeverStepsOffFallsClearIntoTheSeaAndClimbsOutAtTheLanding(float along)
    {
        var walk = Walk();
        var feet = Feet(walk);
        var body = Stood(walk, feet, along);
        int k = 0;
        for (; k < 60 * 4 && body.state == PlankIs.Walks; k++) body.Step(1f / 60f, feet, walk.line, walk.line.Seaward(along) * 1.5f, 1f, 0f, null);
        Assert.That(body.state, Is.EqualTo(PlankIs.Falls));
        float least = 99f;
        for (; k < 60 * 20 && body.state == PlankIs.Falls; k++)
        {
            body.Step(1f / 60f, feet, walk.line, Vector2.zero, 1f, 0f, null);
            var near = walk.line.Near(body.at);
            least = Mathf.Min(least, near.y - Rock.Face(near.x, body.at.y));
        }
        Assert.That(body.state, Is.EqualTo(PlankIs.Swims));
        Assert.That(least, Is.GreaterThan(0.8f));
        Assert.That(walk.line.Near(body.at).y - Rock.Face(along, 0f), Is.GreaterThan(3f));
        Assert.That(body.fallen, Is.InRange(1.8f, 3.2f));
        float s = along;
        for (int n = 0; n < 60 * 120 && body.state == PlankIs.Swims; n++)
        {
            s = walk.line.Near(body.at).x;
            Vector3 goal = walk.line.Place(Mathf.Max(-4.5f, s - 2f), 0f, s > -2f ? 5f : 1.4f);
            body.Step(1f / 60f, feet, walk.line, new Vector2(goal.x - body.at.x, goal.z - body.at.z), 1f, 0f, null);
        }
        Assert.That(body.state, Is.EqualTo(PlankIs.Walks), $"still swims at {s:0.0}");
        Assert.That(body.at.y, Is.EqualTo(0.7f).Within(0.01f));
    }

    [Test]
    public void TheEdgeHoldsWhoeverOnlyStraysAndTheWindPutsNobodyOver()
    {
        var walk = Walk();
        var feet = Feet(walk);
        var body = Stood(walk, feet, 6f);
        var aslant = walk.line.Onward(6f) * 1.4f + walk.line.Out(6f) * 0.5f;
        for (int k = 0; k < 60 * 8; k++) body.Step(1f / 60f, feet, walk.line, new Vector2(aslant.x, aslant.z), 1f, PlankWind.PressesOut(30f, false), null);
        for (int k = 0; k < 60 * 60; k++) body.Step(1f / 60f, feet, walk.line, Vector2.zero, 1f, PlankWind.PressesOut(30f, false), null);
        Assert.That(body.falls, Is.EqualTo(0));
    }

    static PlankTread Tread(PlankWalk walk)
    {
        var tread = new PlankTread(walk.boards.ToArray(), walk.beams.Select(b => b.along).ToArray());
        foreach (var p in walk.pebbles)
        {
            var near = walk.line.Near(p);
            tread.pebbles.Add(new PlankPebble { along = near.x, off = near.y, up = p.y });
        }
        return tread;
    }

    [Test]
    public void TheBoardsGiveAFingerAndTheOtherFeelsItAndNothingBreaks()
    {
        var walk = Walk();
        var tread = Tread(walk);
        float most = 0f, felt = 0f;
        int creaks = 0;
        for (int k = 0; k < 60 * 50; k++)
        {
            float s = 0.3f + k / 60f * 1.5f, off = walk.Inner(s) + 0.6f;
            var on = new List<PlankLoad> { new() { along = s, off = off, weight = 1f, lands = k % 27 == 0 }, new() { along = s + 0.4f, off = off + 0.2f, weight = 1f, lands = k % 27 == 13 } };
            tread.Step(1f / 60f, on);
            most = Mathf.Min(most, tread.Gives(s, off));
            felt = Mathf.Min(felt, tread.Gives(s + 1.1f, off));
            creaks += tread.told.Count(t => t.what == PlankSaid.Creak);
        }
        Assert.That(most, Is.InRange(-0.055f, -0.012f));
        Assert.That(felt, Is.LessThan(-0.003f));
        Assert.That(creaks, Is.GreaterThan(20));
        for (int k = 0; k < 60 * 4; k++) tread.Step(1f / 60f, new List<PlankLoad>());
        Assert.That(tread.boardAt.Concat(tread.beamAt).Max(Mathf.Abs), Is.LessThan(1e-4f));
    }

    [Test]
    public void APebbleRollsTheFirstTimeAndIsLongInFalling()
    {
        var walk = Walk();
        var tread = Tread(walk);
        var one = tread.pebbles[1];
        var on = new List<PlankLoad> { new() { along = one.along, off = one.off - 0.2f, weight = 1f, lands = true } };
        tread.Step(1f / 60f, on);
        Assert.That(tread.told.Any(t => t.what == PlankSaid.Rolls));
        float gone = 0f;
        while (!one.fallen && gone < 9f)
        {
            tread.Step(1f / 60f, new List<PlankLoad>());
            gone += 1f / 60f;
        }
        Assert.That(gone, Is.InRange(2.6f, 3.6f));
        tread.Step(1f / 60f, on);
        Assert.That(tread.told.All(t => t.what != PlankSaid.Rolls));
    }

    [Test]
    public void AStormAsksForAHandOnTheChainAndTheClothSaysSoBefore()
    {
        Assert.That(PlankWind.Pace(4f, 0f, false), Is.EqualTo(1f));
        Assert.That(PlankWind.Pace(20f, 1f, false), Is.EqualTo(0f));
        Assert.That(PlankWind.Pace(20f, 1f, true), Is.GreaterThan(0.2f));
        Assert.That(PlankWind.PressesOut(25f, true), Is.EqualTo(0f));
        Assert.That(PlankWind.ClothLifts(1f), Is.EqualTo(0f));
        Assert.That(PlankWind.ClothLifts(PlankWind.Strong), Is.EqualTo(1f));
    }

    [Test]
    public void TheSameWalkIsMadeEachTimeAndItsDrawingIsLight()
    {
        PlankWalk a = Walk(), b = Walk();
        Assert.That(a.boards.Select(x => x.a), Is.EqualTo(b.boards.Select(x => x.a)));
        int stretches = PlankShape.Stretches(a), near = 0, middle = 0;
        for (int k = 0; k < stretches; k++)
        {
            var p = PlankShape.Near(a, k);
            Assert.That(p.at.All(v => !float.IsNaN(v.x + v.y + v.z)) && p.normal.All(v => v.magnitude > 0.5f));
            near = Mathf.Max(near, p.tris.Count / 3);
            middle += PlankShape.Middle(a, k).tris.Count / 3;
        }
        Assert.That(near, Is.LessThan(16000));
        Assert.That(middle, Is.LessThan(8000));
        Assert.That(PlankShape.Far(a).tris.Count / 3, Is.LessThan(700));
    }

    static float Sheer(Vector2 p) => (p.magnitude < 160f + 6f * Mathf.Sin(3f * Mathf.Atan2(p.y, p.x)) ? 55f : -12f) + 0.02f * p.x;

    static float Sloping(Vector2 p) => Mathf.Clamp(60f - 0.6f * Mathf.Max(0f, p.magnitude - 90f), -12f, 60f);

    [Test]
    public void ASheerIslandHoldsAWalkAndASlopingOneDoesNot()
    {
        Assert.That(PlankSites.Of(Sloping, 260f, 28f, 9f), Is.Empty);
        var sites = PlankSites.Of(Sheer, 260f, 28f, 9f);
        Assert.That(sites, Is.Not.Empty);
        Assert.That(sites[0].length, Is.GreaterThan(400f));
        var points = PlankSites.Stretches(sites[0], Long)[0];
        Vector2 middle = points[points.Count / 2], on = points[^1] - points[0], left = new Vector2(-on.y, on.x).normalized;
        var line = new PlankLine(-PlankSites.Runs, points, Sheer(middle + left * 9f) < Sheer(middle - left * 9f));
        var walk = new PlankWalk(line, new PlankHeightRock(line, Sheer), Long, 28f, 7);
        var feet = new PlankFeet();
        feet.Lay(walk);
        var body = Stood(walk, feet, 0.4f);
        Assert.That(Goes(walk, feet, body, Long - 0.5f, 90f), Is.LessThan(89f));
        var end = walk.line.Place(40f, 0f, walk.Outer(40f) + 2f);
        Assert.That(Sheer(new Vector2(end.x, end.z)), Is.LessThan(0f));
    }

    [Test]
    public void NobodyIsCaughtBetweenBoardAndRock()
    {
        var walk = Walk();
        var solid = new PlankSolid(walk);
        bool Under(Vector3 p)
        {
            for (int k = 0; k < solid.tris.Count; k += 3)
            {
                Vector3 a = solid.at[solid.tris[k]], b = solid.at[solid.tris[k + 1]], c = solid.at[solid.tris[k + 2]];
                float whole = (b.x - a.x) * (c.z - a.z) - (b.z - a.z) * (c.x - a.x);
                if (Mathf.Abs(whole) < 1e-5f) continue;
                float u = ((b.x - p.x) * (c.z - p.z) - (b.z - p.z) * (c.x - p.x)) / whole, v = ((c.x - p.x) * (a.z - p.z) - (c.z - p.z) * (a.x - p.x)) / whole, w = 1f - u - v;
                if (u < -1e-3f || v < -1e-3f || w < -1e-3f) continue;
                float y = u * a.y + v * b.y + w * c.y;
                if (Mathf.Abs(y - p.y) < 0.12f) return true;
            }
            return false;
        }
        for (float s = 0.2f; s < Long - 0.2f; s += 0.17f)
        {
            if (walk.Hewn(s)) continue;
            float face = Rock.Face(s, walk.Up(s) + 0.1f), outer = walk.Outer(s) - 0.03f;
            for (float off = Mathf.Min(face, walk.Inner(s)); off < outer; off += 0.09f) Assert.That(Under(walk.line.Place(s, walk.Tread(s), off)), $"nothing under a foot at {s:0.0}, {off - face:0.00} m from the rock");
        }
        Assert.That(solid.tris.Count / 3, Is.LessThan(2400));
    }

    [Test]
    public void ARockAskedPlaceByPlaceIsTheSameWall()
    {
        var line = Line();
        var asked = new PlankAskedRock(line, p =>
        {
            var near = line.Near(p);
            return near.y < Rock.Face(near.x, p.y);
        });
        for (float s = 2f; s < 45f; s += 1.7f)
            for (float y = 20f; y < 32f; y += 1.3f) Assert.That(asked.Face(s, y), Is.EqualTo(Rock.Face(s, y)).Within(0.12f));
    }
}
