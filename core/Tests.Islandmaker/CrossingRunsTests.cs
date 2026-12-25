// Where two lines cross, looked for by runs that surely miss left out (CrossingRuns), against every pair of their segments: the same crossings in the same order, on winding lines, on lines side by side and on lines along one another; and a line's box is beyond a point only where the line is (LineBox).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CrossingRunsTests
{
    static List<Vector2> Winding(int seed, int points, float bend, float every)
    {
        var line = new List<Vector2>();
        var at = new Vector2(Seeded.Unit(seed, 1) - 0.5f, Seeded.Unit(seed, 2) - 0.5f) * 200f;
        float a = Seeded.Unit(seed, 3) * 6.283f;
        for (int i = 0; i < points; i++)
        {
            line.Add(at);
            a += (Seeded.Unit(seed, 10 + i) - 0.5f) * bend;
            at += new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * every;
        }
        return line;
    }

    static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

    static List<Vector2> ByEveryPair(List<Vector2> a, List<Vector2> b)
    {
        var found = new List<Vector2>();
        for (int i = 1; i < a.Count; i++)
            for (int j = 1; j < b.Count; j++)
            {
                Vector2 p = a[i - 1], r = a[i] - p, q = b[j - 1], s = b[j] - q;
                float den = Cross(r, s);
                if (Mathf.Abs(den) < 1e-6f) continue;
                float t = Cross(q - p, s) / den, u = Cross(q - p, r) / den;
                bool endA = (i == 1 && t < 0.02f) || (i == a.Count - 1 && t > 0.98f), endB = (j == 1 && u < 0.02f) || (j == b.Count - 1 && u > 0.98f);
                if (t < 0f || t > 1f || u < 0f || u > 1f || endA || endB) continue;
                var at = p + r * t;
                if (!found.Any(o => (o - at).magnitude < 4f)) found.Add(at);
            }
        return found;
    }

    static int Same(List<Vector2> a, List<Vector2> b)
    {
        var want = ByEveryPair(a, b);
        Assert.AreEqual(want, CityStreetCrossings.Crossings(a, b).Select(c => c.at).ToList());
        return want.Count;
    }

    [Test]
    public void TheCrossingsAreThoseOfEveryPairOfSegments()
    {
        int crossings = 0;
        for (int seed = 0; seed < 400; seed++) crossings += Same(Winding(seed, 90, 0.5f, 2f), Winding(seed + 5000, 70, 0.3f, seed % 3 == 0 ? 11f : 2f));
        Assert.Greater(crossings, 50);
    }

    [Test]
    public void LinesSideBySideAndAlongOneAnotherGiveTheSameToo()
    {
        for (int seed = 0; seed < 200; seed++)
        {
            var a = Winding(seed, 80, 0f, 2f);
            foreach (float off in new[] { 0f, 1e-4f, 0.03f, 6f }) Same(a, a.Select(p => p + new Vector2(off, off * 0.3f)).ToList());
            Same(a, Enumerable.Reverse(a).Select(p => p + (a[1] - a[0]) * 300f).ToList());
        }
    }

    [Test]
    public void APointBeyondALinesBoxIsFurtherThanTheReach()
    {
        for (int seed = 0; seed < 300; seed++)
        {
            var line = Winding(seed, 40, 0.4f, 3f);
            var box = new LineBox(line);
            var p = new Vector2(Seeded.Unit(seed, 4) - 0.5f, Seeded.Unit(seed, 5) - 0.5f) * 500f;
            if (box.Beyond(p, 13f)) Assert.Greater(CityStreetCrossings.Nearest(line, p, out _, out _), 13f);
        }
    }
}
