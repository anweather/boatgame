// The path kit's rules its CLAUDE.md and its files' heads say, a test a rule: every ground and a fainter wear come back from the near map, each point keeps its own half width, off the map is as far as the map reaches, no path makes no map and no stones, a more worn path and a stonier ground lay more stones, more at a path's sides than down its trodden line, a stone bedded by another as a path's, a root in the earth's colour thinning to its tip, the shader's verge the same sums as PathVerge, each ground's look whole in the shader's table, tufts at the grass's edge and no seam in it, stones the path's whole length and on both its sides, more whichever way the ground is steep, each a closed lump, and a path that ends at its end.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using NUnit.Framework;
using UnityEngine;

public class PathKitRulesTests
{
    static WornPath Straight(float halfWide = 0.85f, float wear = 1f, PathGround ground = PathGround.Lawn, int seed = 11) =>
        WornPath.Along(new[] { new Vector2(0f, 0f), new Vector2(120f, 0f) }, halfWide, wear, ground, seed);

    [Test]
    public void EveryGroundAndAFainterWearComeBackFromTheNearMap()
    {
        foreach (PathGround g in System.Enum.GetValues(typeof(PathGround)))
        {
            var path = WornPath.Along(new[] { new Vector2(0f, 0f), new Vector2(20f, 0f) }, 0.8f, 0.4f, g, 3);
            var map = PathNear.Of(new List<WornPath> { path }, Vector2.zero);
            Assert.AreEqual(g, map.GroundAt(new Vector2(10f, 0.1f)), g.ToString());
            Assert.That(map.WearAt(new Vector2(10f, 0.1f)), Is.EqualTo(0.4f).Within(1f / 255f), g + "'s wear");
        }
        Assert.LessOrEqual(System.Enum.GetValues(typeof(PathGround)).Length, PathNear.Kinds, "every ground has a row in the earth's table");
    }

    [Test]
    public void EachPointKeepsItsOwnHalfWidth()
    {
        var path = WornPath.Along(new[] { new Vector2(0f, 0f), new Vector2(20f, 0f) }, 0.5f, 1f, PathGround.Lawn, 1);
        path.halfWide[1] = 1.5f;
        Assert.AreEqual(0f, path.From(new Vector2(10f, 0f), out float wide), 1e-5f);
        Assert.AreEqual(1f, wide, 1e-5f, "halfway along, halfway between its points' widths");
        var map = PathNear.Of(new List<WornPath> { path }, Vector2.zero);
        Assert.That(map.WideAt(new Vector2(2f, 0.1f)), Is.EqualTo(0.6f).Within(0.02f));
        Assert.That(map.WideAt(new Vector2(18f, 0.1f)), Is.EqualTo(1.4f).Within(0.02f));
    }

    [Test]
    public void OffTheMapIsAsFarAsTheMapReaches()
    {
        var map = PathNear.Of(new List<WornPath> { Straight() }, Vector2.zero);
        var off = new Vector2(-500f, -500f);
        Assert.AreEqual(PathNear.Range, map.At(off));
        Assert.AreEqual(0f, map.WearAt(off));
        Assert.AreEqual(0f, map.WideAt(off));
        Assert.That(map.At(new Vector2(60f, PathNear.Range + 1f)), Is.EqualTo(PathNear.Range).Within(1e-4f), "past Range the map reads Range");
    }

    [Test]
    public void NoPathMakesNoMapAndNoStones()
    {
        Assert.IsNull(PathNear.Of(null, Vector2.zero));
        Assert.IsNull(PathNear.Of(new List<WornPath>(), Vector2.zero));
        Assert.IsNull(PathStones.Of(null, _ => 0f, Vector2.zero));
        Assert.IsNull(PathStones.Of(new List<WornPath>(), _ => 0f, Vector2.zero));
    }

    [Test]
    public void AMoreWornPathAndAStonierGroundLayMoreStones()
    {
        int Count(float wear, PathGround ground) => PathStones.Of(new List<WornPath> { Straight(wear: wear, ground: ground) }, _ => 0f, Vector2.zero).stones.Count;
        Assert.Greater(Count(1f, PathGround.Lawn), Count(0.2f, PathGround.Lawn) * 1.3f, "the more the path is worn, the more stones");
        var byStones = new List<PathGround>((PathGround[])System.Enum.GetValues(typeof(PathGround)));
        byStones.Sort((a, b) => PathEarthLook.Of(a).stones.CompareTo(PathEarthLook.Of(b).stones));
        for (int i = 0; i + 1 < byStones.Count; i++)
        {
            var fewer = byStones[i];
            var more = byStones[i + 1];
            if (PathEarthLook.Of(more).stones - PathEarthLook.Of(fewer).stones < 0.2f) continue;
            Assert.Greater(Count(1f, more), Count(1f, fewer), $"{more} shows more stones than {fewer}");
        }
    }

    [Test]
    public void MoreStonesLieAtAPathsSidesThanDownItsTroddenLine()
    {
        const float half = 0.85f;
        var stones = PathStones.Of(new List<WornPath> { Straight(half) }, _ => 0f, Vector2.zero);
        int middle = 0, sides = 0;
        foreach (var s in stones.stones)
        {
            if (Mathf.Abs(s.z) < half * 0.5f) middle++;
            else sides++;
        }
        Assert.Greater(sides, middle * 1.5f, $"{sides} at the sides, {middle} down the middle");
    }

    [Test]
    public void AStoneBeddedByAnotherIsSetAsAPathsAre()
    {
        var made = new PathStones();
        var surface = new Vector3(3f, 2f, -1f);
        made.Bedded(surface, 0.1f, 5, 2);
        Assert.AreEqual(1, made.stones.Count);
        Assert.That((made.stones[0] - (surface - Vector3.up * 0.1f * PathStones.Sunk)).magnitude, Is.LessThan(1e-5f), "sunk Sunk of its size below the surface");
        var again = new PathStones();
        again.Bedded(surface, 0.1f, 5, 2);
        CollectionAssert.AreEqual(made.verts, again.verts, "the same seed and stone the same shape");
        var other = new PathStones();
        other.Bedded(surface, 0.1f, 6, 2);
        CollectionAssert.AreNotEqual(made.verts, other.verts, "another seed another shape");
        foreach (var c in made.colors) Assert.AreEqual(new Color(0f, 1f, 0f, 1f), c, "a stone drawn as rock");
    }

    [Test]
    public void ARootHangsInTheEarthsColourAndThinsToItsTip()
    {
        var made = new PathStones();
        var line = new List<Vector3> { new(0f, 2f, 0f), new(0.2f, 1.6f, 0.1f), new(0.3f, 1.1f, 0.15f) };
        made.Root(line, 0.05f);
        Assert.IsEmpty(made.stones, "a root is no stone");
        Assert.Greater(made.verts.Count, 0);
        foreach (var c in made.colors) Assert.AreEqual(new Color(0f, 0f, 1f, 1f), c, "a root in the worn earth's channel");
        float Reach(Vector3 at)
        {
            float most = 0f;
            foreach (var v in made.verts)
                if ((v - at).magnitude < 0.1f) most = Mathf.Max(most, (v - at).magnitude);
            return most;
        }
        Assert.That(Reach(line[0]), Is.EqualTo(0.05f).Within(1e-4f), "as thick as asked at its lip");
        Assert.Less(Reach(line[2]), Reach(line[0]) * 0.5f, "thinner at its tip");
    }

    [Test]
    public void EachGroundsLookReachesTheShaderAsItsOwn()
    {
        var bytes = PathEarthLook.Bytes();
        foreach (PathGround g in System.Enum.GetValues(typeof(PathGround)))
        {
            var look = PathEarthLook.Of(g);
            void Reads(int row, int channel, float asked, string what) =>
                Assert.AreEqual(asked, bytes[(PathNear.Kinds * row + (int)g) * 4 + channel] / 255f, 1f / 255f, $"{g}'s {what}");
            Reads(0, 0, look.tint.x, "red");
            Reads(0, 2, look.tint.z, "blue");
            Reads(0, 3, look.dust, "dust");
            Reads(1, 0, look.cracks, "cracks");
            Reads(1, 1, look.rut, "rut");
            Reads(1, 2, look.damp, "damp");
            Reads(1, 3, look.stones, "stones");
        }
    }

    [Test]
    public void TuftsReachOverTheGrasssEdgeHereAndThere()
    {
        int by = 0, tufts = 0;
        for (int k = 0; k < 20000; k++)
        {
            var v = PathVerge.At(new Vector2(k * 0.613f, k * 0.197f), 0.6f + k % 40 * 0.02f, 0.85f);
            if (v.edge < -0.1f || v.edge > -0.03f || v.cover > 0f) continue;
            by++;
            if (v.grows > 0.05f) tufts++;
        }
        Assert.Greater(by, 500);
        Assert.Greater(tufts, by * 0.2f, "a bare line, no tufts over it");
        Assert.Less(tufts, by * 0.95f, "a solid hedge, no gaps between the tufts");
    }

    [Test]
    public void TheGrasssEdgeRunsOnWithNoSeam()
    {
        float last = PathVerge.At(new Vector2(-20f, 3.3f), 0.85f, 0.85f).edge;
        for (int k = 1; k < 8000; k++)
        {
            float edge = PathVerge.At(new Vector2(-20f + k * 0.005f, 3.3f), 0.85f, 0.85f).edge;
            Assert.Less(Mathf.Abs(edge - last), 0.02f, $"the edge jumps {-20f + k * 0.005f:0.00} m along");
            last = edge;
        }
    }

    [Test]
    public void StonesLieThePathsWholeLengthAndOnBothItsSides()
    {
        var stones = PathStones.Of(new List<WornPath> { Straight() }, _ => 0f, Vector2.zero).stones;
        for (int from = 0; from < 120; from += 20)
            Assert.IsTrue(stones.Exists(s => s.x >= from && s.x < from + 20), $"no stone from {from} m to {from + 20} m");
        int left = stones.FindAll(s => s.z > 0f).Count, right = stones.Count - left;
        Assert.Greater(Mathf.Min(left, right), Mathf.Max(left, right) * 0.7f, $"{left} to one side, {right} to the other");
    }

    [Test]
    public void MoreStonesLieWhicheverWayTheGroundIsSteep()
    {
        int Count(System.Func<Vector2, float> ground) => PathStones.Of(new List<WornPath> { Straight() }, ground, Vector2.zero).stones.Count;
        int flat = Count(_ => 0f);
        Assert.Greater(Count(p => p.x * 0.6f), flat * 1.3f, "up the path");
        Assert.Greater(Count(p => -p.x * 0.6f), flat * 1.3f, "down the path");
        Assert.Greater(Count(p => p.y * 0.6f), flat * 1.3f, "across it one way");
        Assert.Greater(Count(p => -p.y * 0.6f), flat * 1.3f, "across it the other way");
    }

    [Test]
    public void AStoneIsAClosedLumpWithItsFacesOutward()
    {
        for (int k = 0; k < 12; k++)
        {
            var made = new PathStones();
            made.Bedded(Vector3.zero, 0.1f, 5, k);
            var middle = Vector3.zero;
            foreach (var v in made.verts) middle += v / made.verts.Count;
            var lo = made.verts[0];
            var hi = lo;
            foreach (var v in made.verts)
            {
                lo = Vector3.Min(lo, v);
                hi = Vector3.Max(hi, v);
            }
            for (int t = 0; t < made.verts.Count; t += 3)
            {
                var face = (made.verts[t] + made.verts[t + 1] + made.verts[t + 2]) / 3f;
                Assert.Greater(Vector3.Dot(made.normals[t], face - middle), 0f, $"stone {k}: a face seen from inside");
            }
            Assert.Greater(hi.y, 0.02f, $"stone {k} stands out of the earth");
            Assert.Greater(Mathf.Min(hi.x - lo.x, hi.z - lo.z), 0.1f, $"stone {k} is a blade, not a lump");
        }
    }

    [Test]
    public void APathEndsAtItsEnd()
    {
        var path = Straight();
        Assert.AreEqual(5f, path.From(new Vector2(125f, 0f)), 1e-3f);
        Assert.AreEqual(5f, path.From(new Vector2(-5f, 0f)), 1e-3f);
    }

    static string Shader()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        string Of(DirectoryInfo at) => Path.Combine(at.FullName, "unity", "Assets", "Boat", "Scripts", "Paths", "Shaders", "PathKit.hlsl");
        while (d != null && !File.Exists(Of(d))) d = d.Parent;
        Assert.IsNotNull(d, "PathKit.hlsl not found above the tests");
        return File.ReadAllText(Of(d));
    }

    static string S(float v) => v.ToString("0.0##", CultureInfo.InvariantCulture);

    [Test]
    public void TheShadersVergeIsTheSameSumsAsPathVerge()
    {
        var hlsl = Shader();
        StringAssert.Contains($"PathRange = {S(PathNear.Range)};", hlsl);
        StringAssert.Contains($"PathMostHalfWide = {S(PathNear.MostHalfWide)};", hlsl);
        StringAssert.Contains($"PathKindCount = {S(PathNear.Kinds)};", hlsl);
        StringAssert.Contains($"- 0.5) * {S(PathVerge.Breathes)});", hlsl);
        StringAssert.Contains($"- 0.5) * {S(PathVerge.Ragged)} -", hlsl);
        StringAssert.Contains($"- 0.5) * {S(PathVerge.Fine)};", hlsl);
        StringAssert.Contains($"smoothstep(0.0, {S(PathVerge.CoverOver)}, edge", hlsl);
        StringAssert.Contains($"smoothstep({S(PathVerge.FringeFrom)}, -0.02, edge)", hlsl);
        StringAssert.Contains($"smoothstep({S(PathVerge.StraysFrom)}, -0.08, edge)", hlsl);
        var grown = System.Text.RegularExpressions.Regex.Match(hlsl, @"PathVergeGrown = (-?[0-9.]+), PathVergeBare = (-?[0-9.]+);");
        Assert.IsTrue(grown.Success, "the shader's cut-offs");
        float whole = float.Parse(grown.Groups[1].Value, CultureInfo.InvariantCulture), bare = float.Parse(grown.Groups[2].Value, CultureInfo.InvariantCulture);
        int seenWhole = 0, seenBare = 0;
        for (int k = 0; k < 6000; k++)
        {
            var q = new Vector2(k * 0.613f, k * 0.197f);
            var v = PathVerge.At(q, (k % 60) * 0.07f, 0.85f);
            if (v.edge >= whole)
            {
                seenWhole++;
                Assert.AreEqual(1f, v.cover, 1e-6f, $"the shader's grass whole from {whole}, PathVerge's not at {q}");
                Assert.AreEqual(1f, v.grows, 1e-6f);
            }
            if (v.edge <= bare)
            {
                seenBare++;
                Assert.AreEqual(0f, v.cover, 1e-6f, $"the shader's earth bare to {bare}, PathVerge's not at {q}");
                Assert.AreEqual(0f, v.grows, 1e-6f);
            }
        }
        Assert.Greater(seenWhole, 100);
        Assert.Greater(seenBare, 100);
    }
}
