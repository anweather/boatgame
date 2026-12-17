// A sail's rope work (C180, SailTrim): a bolt rope round all four edges, carried along a straight edge without a twist; robands round the yard every 0.4 m from one end of the head to the other, one a head point at most; on a canvas square sail with its reefs, two rows of reef points hanging on both faces; a whole mesh.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SailTrimTests
{
    const int Across = 24, Up = 18;
    const float High = 3f, YardOver = 0.6f, YardRound = 0.12f;

    static Vector3[] FlatCloth(float wide)
    {
        var points = new Vector3[(Across + 1) * (Up + 1)];
        for (int j = 0; j <= Up; j++)
            for (int i = 0; i <= Across; i++)
                points[j * (Across + 1) + i] = new Vector3(0f, j / (float)Up * High, (i / (float)Across - 0.5f) * wide);
        return points;
    }

    static SailTrim.Shape Trim(float wide, bool square, bool reefs)
    {
        var s = new SailTrim.Shape();
        SailTrim.Build(s, FlatCloth(wide), Across, Up, wide, square, reefs, new Vector3(0f, High + YardOver, 0f), YardRound);
        return s;
    }

    static List<float> Robands(SailTrim.Shape s)
    {
        var zs = s.verts.Where(v => v.y > High + YardOver * 0.5f).Select(v => v.z).OrderBy(z => z).ToList();
        var middles = new List<float>();
        var run = new List<float>();
        foreach (var z in zs)
        {
            if (run.Count > 0 && z - run[^1] > 0.05f)
            {
                middles.Add(run.Average());
                run.Clear();
            }
            run.Add(z);
        }
        if (run.Count > 0) middles.Add(run.Average());
        return middles;
    }

    static List<Vector3> OffTheCloth(SailTrim.Shape s, float wide, int face)
    {
        float r = SailTrim.RopeRound(wide);
        return s.verts.Where(v => v.y < High - 0.2f && v.y > 0.2f && Mathf.Abs(v.z) < wide * 0.5f - 0.1f && v.x * face > r * 1.5f).ToList();
    }

    [Test]
    public void TheBoltRopeRunsRoundAllFourCorners()
    {
        const float wide = 4f;
        var s = Trim(wide, false, false);
        float r = SailTrim.RopeRound(wide);
        var cloth = FlatCloth(wide);
        foreach (int corner in new[] { 0, Across, Up * (Across + 1), Up * (Across + 1) + Across })
            Assert.True(s.verts.Any(v => Mathf.Abs(Vector3.Distance(v, cloth[corner]) - r) < 1e-4f), $"the rope round corner {cloth[corner]}");
    }

    [Test]
    public void TheRopeAlongAStraightEdgeDoesNotTwist()
    {
        const float wide = 4f;
        var s = Trim(wide, false, false);
        int ring = SailTrim.RopeSides + 1;
        for (int p = 1; p + 2 < Across; p++)
            for (int k = 0; k < ring; k++)
            {
                var step = s.verts[(p + 1) * ring + k] - s.verts[p * ring + k];
                Assert.AreEqual(0f, step.x, 1e-4f, $"ring {p}, side {k}");
                Assert.AreEqual(0f, step.y, 1e-4f, $"ring {p}, side {k}");
            }
    }

    [Test]
    public void RobandsLashTheHeadEveryFortyCentimetresFromEndToEnd()
    {
        const float wide = 4f;
        var bands = Robands(Trim(wide, false, false));
        Assert.AreEqual(Mathf.RoundToInt(wide / SailTrim.RobandEvery) + 1, bands.Count);
        Assert.AreEqual(-wide * 0.5f, bands[0], 0.02f);
        Assert.AreEqual(wide * 0.5f, bands[^1], 0.02f);
        for (int b = 1; b < bands.Count; b++)
            Assert.AreEqual(SailTrim.RobandEvery, bands[b] - bands[b - 1], wide / Across * 0.6f, $"between roband {b - 1} and {b}");
    }

    [Test]
    public void AWideSailHasOneRobandAHeadPointAtMost()
    {
        const float wide = 14f;
        var bands = Robands(Trim(wide, false, false));
        Assert.AreEqual(Across + 1, bands.Count);
        Assert.AreEqual(bands.Count, bands.Distinct().Count());
    }

    [Test]
    public void ASquareSailWithReefsHasTwoRowsOfReefPointsOnBothFaces()
    {
        const float wide = 4f;
        var s = Trim(wide, true, true);
        var port = OffTheCloth(s, wide, -1);
        var starboard = OffTheCloth(s, wide, 1);
        Assert.IsNotEmpty(port);
        Assert.IsNotEmpty(starboard);
        float r = SailTrim.RopeRound(wide);
        var rows = SailTrim.ReefRows.Select(row => Mathf.Clamp(Mathf.RoundToInt(row * Up), 1, Up - 1) / (float)Up * High).ToArray();
        foreach (var v in port.Concat(starboard))
            Assert.True(rows.Any(y => v.y <= y + r * 2f && v.y >= y - SailTrim.ReefPointLong - r * 2f), $"a reef point's {v} hangs from a reef row");
        foreach (var y in rows)
            Assert.True(port.Any(v => Mathf.Abs(v.y - y) < r * 2f) && starboard.Any(v => Mathf.Abs(v.y - y) < r * 2f), $"the row at {y:0.00} m has points both sides");
        Assert.Less(port.Min(v => v.y), rows.Min() - SailTrim.ReefPointLong * 0.8f, "the points hang down");
    }

    [TestCase(false, true)]
    [TestCase(true, false)]
    public void OnlyASquareSailWithReefsHasReefPoints(bool square, bool reefs)
    {
        const float wide = 4f;
        var s = Trim(wide, square, reefs);
        Assert.IsEmpty(OffTheCloth(s, wide, -1));
        Assert.IsEmpty(OffTheCloth(s, wide, 1));
        Assert.AreEqual(Trim(wide, false, false).verts.Count, s.verts.Count);
    }

    [TestCase(1.5f)]
    [TestCase(4f)]
    [TestCase(12f)]
    public void TheTrimIsAWholeMesh(float wide)
    {
        var s = Trim(wide, true, true);
        Assert.AreEqual(s.verts.Count, s.normals.Count);
        Assert.AreEqual(s.verts.Count, s.uvs.Count);
        Assert.AreEqual(0, s.tris.Count % 3);
        Assert.True(s.tris.All(t => t >= 0 && t < s.verts.Count));
        Assert.True(s.normals.All(n => Mathf.Abs(n.magnitude - 1f) < 1e-3f));
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            var area = Vector3.Cross(s.verts[s.tris[t + 1]] - s.verts[s.tris[t]], s.verts[s.tris[t + 2]] - s.verts[s.tris[t]]).magnitude;
            Assert.Greater(area, 0f, $"triangle {t / 3}");
        }
    }

    [Test]
    public void BuildingAgainStartsFromNothing()
    {
        const float wide = 4f;
        var s = new SailTrim.Shape();
        var cloth = FlatCloth(wide);
        var yard = new Vector3(0f, High + YardOver, 0f);
        SailTrim.Build(s, cloth, Across, Up, wide, true, true, yard, YardRound);
        int once = s.verts.Count, tris = s.tris.Count;
        SailTrim.Build(s, cloth, Across, Up, wide, true, true, yard, YardRound);
        Assert.AreEqual(once, s.verts.Count);
        Assert.AreEqual(tris, s.tris.Count);
    }
}
