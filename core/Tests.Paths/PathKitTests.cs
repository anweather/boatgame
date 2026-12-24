// The path kit (C172), a test a part: the near map (smooth, the nearer edge wins, its channels), the verge (the grass
// whole beyond the edge, no blade out on the earth), the earth by ground (a lawn's is the hill path's, each other its own),
// the stones (on the path, fewer on sand, a fist to a hand and a half, half sunk, in groups and more where steep, an area's toward its rim), the far line (as wide as the near earth on the mean)
// and a trodden area (a path of one point and its reach).
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PathKitTests
{
    static WornPath Bend(float halfWide = 0.85f, PathGround ground = PathGround.Lawn) =>
        WornPath.Along(new[] { new Vector2(100f, 100f), new Vector2(130f, 104f), new Vector2(150f, 125f) }, halfWide, 1f, ground, 7);

    [Test]
    public void TheNearMapIsSmoothAndReadsTheDistance()
    {
        var path = Bend();
        var frame = new Vector2(90f, 90f);
        var map = PathNear.Of(new List<WornPath> { path }, frame);
        Assert.AreEqual(PathNear.Cell, map.cell);
        for (int j = 1; j < map.deep; j++)
            for (int i = 1; i < map.wide; i++)
            {
                int here = map.cells[(j * map.wide + i) * 4];
                Assert.LessOrEqual(Mathf.Abs(here - map.cells[(j * map.wide + i - 1) * 4]), Mathf.CeilToInt(map.cell / PathNear.Range * 255f) + 1);
                Assert.LessOrEqual(Mathf.Abs(here - map.cells[((j - 1) * map.wide + i) * 4]), Mathf.CeilToInt(map.cell / PathNear.Range * 255f) + 1);
            }
        foreach (var at in new[] { new Vector2(115f, 103f), new Vector2(116f, 104.5f), new Vector2(140f, 110f), new Vector2(160f, 130f) })
            Assert.That(map.At(at - frame), Is.EqualTo(Mathf.Min(path.From(at), PathNear.Range)).Within(map.cell), $"at {at}");
        Assert.That(map.WideAt(new Vector2(115f, 102f) - frame), Is.EqualTo(0.85f).Within(0.01f));
        Assert.That(map.WearAt(new Vector2(115f, 102f) - frame), Is.EqualTo(1f).Within(0.01f));
        Assert.AreEqual(PathGround.Lawn, map.GroundAt(new Vector2(115f, 102f) - frame));
    }

    [Test]
    public void WhereTwoPathsMeetTheNearerEdgeWins()
    {
        var narrow = WornPath.Along(new[] { new Vector2(0f, 0f), new Vector2(40f, 0f) }, 0.5f, 0.4f, PathGround.Sand, 1);
        var wide = WornPath.Along(new[] { new Vector2(0f, 3f), new Vector2(40f, 3f) }, 1.8f, 1f, PathGround.Rock, 2);
        var map = PathNear.Of(new List<WornPath> { narrow, wide }, Vector2.zero);
        Assert.AreEqual(PathGround.Sand, map.GroundAt(new Vector2(20f, 0.2f)));
        Assert.AreEqual(PathGround.Rock, map.GroundAt(new Vector2(20f, 1.6f)));
        Assert.That(map.At(new Vector2(20f, 1.6f)), Is.EqualTo(1.4f).Within(map.cell));
        Assert.That(map.WideAt(new Vector2(20f, 1.6f)), Is.EqualTo(1.8f).Within(0.02f));
    }

    [Test]
    public void AWideSpreadOfPathsWidensTheCellNotTheMap()
    {
        var far = WornPath.Along(new[] { new Vector2(0f, 0f), new Vector2(1200f, 900f) }, 1f, 0.6f, PathGround.Lawn, 3);
        var map = PathNear.Of(new List<WornPath> { far }, Vector2.zero);
        Assert.LessOrEqual(Mathf.Max(map.wide, map.deep), PathNear.MostCells);
        Assert.Greater(map.cell, PathNear.Cell);
    }

    [Test]
    public void TheGrassComesWholeToTheVergeAndNoBladeStandsOutOnTheEarth()
    {
        for (int k = 0; k < 4000; k++)
        {
            var q = new Vector2(k * 0.913f, k * 0.271f);
            float from = (k % 40) * 0.1f;
            var v = PathVerge.At(q, from, 0.85f);
            if (v.edge < PathVerge.FringeFrom) Assert.AreEqual(0f, v.grows, 1e-5f, $"a blade out on the earth at {q}, {from} m");
            if (v.edge > PathVerge.CoverOver + 0.1f) Assert.AreEqual(1f, v.grows, 1e-4f, $"the grass broken past the edge at {q}");
            if (v.grows <= 0f) Assert.Greater(v.Earth, 0.99f);
        }
    }

    [Test]
    public void TheVergeIsRaggedAndBreathesAlongThePath()
    {
        var edges = new List<float>();
        for (int k = 0; k < 400; k++)
        {
            var q = new Vector2(k * 0.25f, 3f);
            float lo = 0f, hi = 4f;
            for (int s = 0; s < 20; s++)
            {
                float mid = (lo + hi) * 0.5f;
                if (PathVerge.At(q, mid, 0.85f).Earth > 0.5f) lo = mid;
                else hi = mid;
            }
            edges.Add(lo);
        }
        edges.Sort();
        Assert.Greater(edges[380] - edges[20], 0.3f, "the edge as straight as a ruled line");
        Assert.Less(edges[380] - edges[20], 1.2f, "the path's width lost");
    }

    [Test]
    public void ALawnsEarthIsTheHillPathsAndEachGroundItsOwn()
    {
        var lawn = PathEarthLook.Of(PathGround.Lawn);
        Assert.AreEqual(Vector3.one, lawn.tint);
        Assert.AreEqual(0f, lawn.dust);
        Assert.AreEqual(1f, lawn.cracks);
        Assert.AreEqual(1f, lawn.rut);
        Assert.AreEqual(0f, lawn.damp);
        var seen = new HashSet<string>();
        foreach (PathGround g in System.Enum.GetValues(typeof(PathGround)))
        {
            var k = PathEarthLook.Of(g);
            Assert.IsTrue(seen.Add($"{k.tint} {k.dust} {k.cracks} {k.rut} {k.damp} {k.stones}"), $"{g} looks as another");
        }
        Assert.Greater(PathEarthLook.Of(PathGround.Sand).dust, 0.5f);
        Assert.Greater(PathEarthLook.Of(PathGround.ForestFloor).damp, 0.3f);
        Assert.Less(PathEarthLook.Of(PathGround.ForestFloor).tint.x, 0.9f);
        var bytes = PathEarthLook.Bytes();
        Assert.AreEqual(PathNear.Kinds * PathEarthLook.Rows * 4, bytes.Length);
        Assert.AreEqual(255, bytes[0]);
        Assert.AreEqual(0, bytes[3]);
        Assert.AreEqual(255, bytes[PathNear.Kinds * 4]);
        int sandHue = (PathNear.Kinds * 2 + (int)PathGround.Sand) * 4, lawnHue = (PathNear.Kinds * 2 + (int)PathGround.Lawn) * 4;
        Assert.Greater(bytes[sandHue] - bytes[sandHue + 2], bytes[lawnHue] - bytes[lawnHue + 2], "a sandy path's dust is yellower than a lawn path's");
        Assert.AreEqual(1.3f, bytes[lawnHue] / 255f * PathEarthLook.HueMost, 0.01f);
    }

    [Test]
    public void TheStonesLieOnThePathFewerOnSand()
    {
        var lawn = PathStones.Of(new List<WornPath> { Bend() }, _ => 0f, Vector2.zero);
        var sand = PathStones.Of(new List<WornPath> { Bend(ground: PathGround.Sand) }, _ => 0f, Vector2.zero);
        Assert.Greater(lawn.stones.Count, 20);
        Assert.Less(sand.stones.Count, lawn.stones.Count / 2);
        foreach (var s in lawn.stones) Assert.LessOrEqual(Bend().From(new Vector2(s.x, s.z)), 0.85f * 1.2f + 1e-3f);
        var again = PathStones.Of(new List<WornPath> { Bend() }, _ => 0f, Vector2.zero);
        Assert.AreEqual(lawn.verts.Count, again.verts.Count);
        Assert.AreEqual(lawn.verts[17], again.verts[17]);
    }

    [Test]
    public void TheStonesAreAFistToAHandAndAHalfHalfSunkGroupedAndMoreWhereSteep()
    {
        var path = WornPath.Along(new[] { new Vector2(0f, 0f), new Vector2(120f, 0f) }, 0.85f, 1f, PathGround.Lawn, 11);
        var flat = PathStones.Of(new List<WornPath> { path }, _ => 0f, Vector2.zero);
        foreach (var s in flat.stones) Assert.That(s.y, Is.EqualTo(0f).Within(PathStones.Largest * PathStones.Sunk + 1e-4f));
        float least = float.MaxValue, most = 0f;
        foreach (var v in flat.verts)
            if (v.y > 1e-4f) most = Mathf.Max(most, v.y);
        Assert.Greater(most, PathStones.Smallest * 0.3f);
        Assert.Less(most, PathStones.Largest * 0.9f, "half sunk: no stone stands taller than its width");
        Assert.GreaterOrEqual(PathStones.Smallest * 2f, 0.08f, "a fist across");
        Assert.LessOrEqual(PathStones.Largest * 2f, 0.3f, "a hand and a half across");
        var counts = new int[24];
        foreach (var s in flat.stones) counts[Mathf.Clamp((int)(s.x / 5f), 0, 23)]++;
        foreach (int c in counts) least = Mathf.Min(least, c);
        int fullest = 0;
        foreach (int c in counts) fullest = Mathf.Max(fullest, c);
        Assert.Greater(fullest, 2f * least + 2f, "stones gathered in groups, not even down the path");
        var steep = PathStones.Of(new List<WornPath> { path }, p => p.y * 0.6f, Vector2.zero);
        Assert.Greater(steep.stones.Count, flat.stones.Count * 1.3f, "more where the ground is steep across the path");
        Assert.Greater(flat.stones.Count, 120f / PathStones.Apart * 0.1f);
    }

    [Test]
    public void FromFarThePathIsALineAsWideAsItsEarth()
    {
        Assert.Greater(PathFar.Over, 0f);
        Assert.Less(PathFar.Over, 0.5f);
        Assert.That(PathFar.Beyond(0.6f), Is.EqualTo(PathFar.Over).Within(0.08f));
        Assert.That(PathFar.Beyond(1.6f), Is.EqualTo(PathFar.Over).Within(0.08f));
        Assert.Greater(PathFar.Till, PathFar.From);
    }

    [Test]
    public void ATroddenAreaIsAPathOfOnePointAndItsReach()
    {
        var yard = WornPath.Trodden(new Vector2(50f, 50f), 2.5f, 1f, PathGround.Lawn, 9);
        Assert.IsTrue(yard.Area);
        Assert.AreEqual(3f, yard.From(new Vector2(53f, 50f)), 1e-4f);
        var map = PathNear.Of(new List<WornPath> { yard }, Vector2.zero);
        Assert.That(map.At(new Vector2(51f, 50f)), Is.EqualTo(1f).Within(map.cell));
        Assert.That(map.WideAt(new Vector2(51f, 50f)), Is.EqualTo(2f).Within(0.02f), "past MostHalfWide the reach is held to it");
        var stones = PathStones.Of(new List<WornPath> { yard }, _ => 0f, Vector2.zero);
        int inner = 0, outer = 0;
        foreach (var s in stones.stones)
        {
            float d = (new Vector2(s.x, s.z) - yard.line[0]).magnitude;
            Assert.LessOrEqual(d, 2.5f * 1.1f + 0.3f);
            if (d < 1.25f) inner++;
            else outer++;
        }
        Assert.Greater(outer, inner);
    }

    [Test]
    public void TheStonesOfEverySquareAreThePathsOwn()
    {
        var paths = new List<WornPath> { Bend(), Bend(1.6f, PathGround.Rock), WornPath.Trodden(new Vector2(150f, 125f), 6f, 1f, PathGround.Lawn, 5) };
        var frame = new Vector2(120f, 110f);
        float Ground(Vector2 p) => 2f + 0.3f * p.x + Mathf.Sin(p.y);
        var whole = new HashSet<Vector3>(PathStones.Of(paths, Ground, frame).stones);
        var by = new List<Vector3>();
        for (int z = -4; z < 4; z++)
            for (int x = -4; x < 4; x++) by.AddRange(PathStones.In(paths, Ground, frame, new Vector2(x, z) * 12f, 12f).stones);
        Assert.Greater(by.Count, 60);
        Assert.AreEqual(by.Count, new HashSet<Vector3>(by).Count, "no stone in two squares");
        Assert.IsTrue(whole.SetEquals(by));
    }
}
