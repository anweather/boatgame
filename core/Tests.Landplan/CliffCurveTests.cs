// A cliff's frame round an island's shore (C184, CliffFrame.Curve): a point every half metre along the cliff's foot, the way out from each pointing away from the island to sea, a place s along and n out (negative into the rock), and a place read back into the frame where it was laid.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class CliffCurveTests
{
    static readonly Vector2 Centre = new(120f, -35f);
    const float Radius = 40f;

    static List<Vector2> Shore(float fromDeg, float toDeg)
    {
        var line = new List<Vector2>();
        for (float a = fromDeg; a <= toDeg + 1e-3f; a += 0.5f)
            line.Add(Centre + new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)) * Radius);
        return line;
    }

    [Test]
    public void APointEveryHalfMetreAlongTheFoot()
    {
        var f = CliffFrame.Curve(Shore(0f, 120f), Centre);
        Assert.Greater(f.at.Length, 100);
        for (int i = 1; i < f.at.Length; i++)
            Assert.AreEqual(CliffFrame.Step, (f.at[i] - f.at[i - 1]).magnitude, 0.01f, $"point {i}");
        Assert.AreEqual((f.at.Length - 1) * CliffFrame.Step, f.length, 1e-4f);
        foreach (var p in f.at) Assert.AreEqual(Radius, (p - Centre).magnitude, 0.05f, "on the shore it follows");
    }

    [Test]
    public void TheWayOutPointsToSeaWhicheverWayTheLineRuns()
    {
        foreach (var line in new[] { Shore(0f, 120f), Reversed(Shore(200f, 330f)) })
        {
            var f = CliffFrame.Curve(line, Centre);
            for (int i = 0; i < f.at.Length; i += 7)
            {
                var away = (f.at[i] - Centre).normalized;
                Assert.AreEqual(1f, f.outward[i].magnitude, 1e-4f);
                Assert.Greater(Vector2.Dot(f.outward[i], away), 0.98f, $"point {i}: out to sea");
            }
        }
    }

    static List<Vector2> Reversed(List<Vector2> l)
    {
        l.Reverse();
        return l;
    }

    [Test]
    public void APlaceReadsBackWhereItWasLaid()
    {
        var f = CliffFrame.Curve(Shore(10f, 150f), Centre);
        foreach (float s in new[] { CliffFrame.Smooth + 1f, 20.25f, 47f, f.length - CliffFrame.Smooth - 1f })
            foreach (float n in new[] { -3f, -0.5f, 0f, 1.5f, 6f })
            {
                var xz = f.World(s, n);
                f.Frame(xz, out float s2, out float n2);
                Assert.AreEqual(s, s2, 0.05f, $"s {s}, n {n}: along");
                Assert.AreEqual(n, n2, 0.05f, $"s {s}, n {n}: out");
            }
    }

    [Test]
    public void APlaceNearTheEndsReadsBackWhereItWasLaid()
    {
        var f = CliffFrame.Curve(Shore(10f, 150f), Centre);
        foreach (float s in new[] { 1f, 3f, 5f, f.length - 5f, f.length - 3f, f.length - 1f })
            foreach (float n in new[] { -3f, 0f, 3f })
            {
                var xz = f.World(s, n);
                f.Frame(xz, out float s2, out float n2);
                Assert.AreEqual(s, s2, 0.05f, $"s {s}, n {n}: along");
                Assert.AreEqual(n, n2, 0.05f, $"s {s}, n {n}: out");
            }
    }

    [Test]
    public void IntoTheRockIsNegativeAndOutToSeaPositive()
    {
        var f = CliffFrame.Curve(Shore(10f, 150f), Centre);
        float s = f.length * 0.5f;
        var foot = f.Point(s);
        var away = (foot - Centre).normalized;
        f.Frame(foot - away * 2f, out _, out float inward);
        f.Frame(foot + away * 2f, out _, out float outward);
        Assert.Less(inward, -1.9f);
        Assert.Greater(outward, 1.9f);
    }
}
