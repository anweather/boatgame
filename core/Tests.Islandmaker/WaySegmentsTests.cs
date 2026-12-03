// A way cuts and banks the ground only within its half width and its widest bank (T123): Way.Apply, which looks only at the segments listed in the point's cell of the way's own grid, gives the very same height as a look at every segment, on ways found up a hill and on ways laid by hand, at every point of a fine grid round them.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class WaySegmentsTests
{
    static float Cone(Vector2 p) => 60f - p.magnitude * 0.45f;

    static float EverySegment(Way way, Vector2 p, float h)
    {
        if (way.laid || way.kind == WayKind.Bridge || h <= 0f || !way.Near(p)) return h;
        float d = way.Nearest(p, out float target);
        float bank = Mathf.Min(Way.BankBase + Mathf.Abs(h - target) * Way.BankPerMetre, Way.WidestBank);
        float w = 1f - IslandShape.Edge(way.halfWidth, way.halfWidth + bank, d);
        if (w <= 0f) return h;
        float cut = way.kind == WayKind.Track ? WayFinder.TrackCut : WayFinder.MostCut, fill = way.kind == WayKind.Track ? WayFinder.TrackCut : WayFinder.MostFill;
        float level = Mathf.Clamp(Mathf.Max(target, IslandShape.LandFloor), h - cut, h + fill);
        return Mathf.Lerp(h, level, w);
    }

    static Way ByHand(WayKind kind, IEnumerable<Vector3> points)
    {
        var way = new Way { kind = kind, halfWidth = Way.HalfWidthOf(kind), grade = Way.GradeOf(kind) };
        way.points.AddRange(points);
        way.Seal();
        return way;
    }

    static List<Way> Ways()
    {
        var ways = new List<Way>
        {
            WayFinder.Find(Cone, new Vector2(120f, 0f), Vector2.zero, WayKind.Ramp),
            WayFinder.Find(Cone, new Vector2(100f, 30f), new Vector2(-20f, 5f), WayKind.Path),
            WayFinder.Find(Cone, new Vector2(-90f, -60f), new Vector2(10f, 20f), WayKind.MainStreet),
        };
        var zigzag = new List<Vector3>();
        for (int k = 0; k < 40; k++) zigzag.Add(new Vector3(k * 7.3f - 140f, 4f + (k % 5) * 0.7f, (k % 2 == 0 ? 1f : -1f) * 6.1f + k * 1.9f));
        ways.Add(ByHand(WayKind.Street, zigzag));
        ways.Add(ByHand(WayKind.Track, new[] { new Vector3(-30f, 2f, -30f), new Vector3(-30f, 2.5f, -30f), new Vector3(35f, 6f, 40f) }));
        ways.Add(ByHand(WayKind.Street, new[] { new Vector3(5f, 3f, 5f) }));
        var looped = new List<Vector3>();
        for (int k = 0; k <= 64; k++) looped.Add(new Vector3(Mathf.Cos(k * 0.1f) * 50f, 8f + Mathf.Sin(k * 0.3f), Mathf.Sin(k * 0.1f) * 50f));
        ways.Add(ByHand(WayKind.MainStreet, looped));
        return ways;
    }

    [Test]
    public void ApplyGivesTheSameHeightAsALookAtEverySegment()
    {
        int tried = 0, changed = 0;
        foreach (var way in Ways())
        {
            Assert.IsNotNull(way);
            for (int j = 0; j < 160; j++)
                for (int i = 0; i < 160; i++)
                {
                    var p = new Vector2(i * 1.37f - 110f, j * 1.37f - 110f);
                    foreach (float h in new[] { -1f, 0.5f, Cone(p), Cone(p) + 4f })
                    {
                        float expected = EverySegment(way, p, h), got = way.Apply(p, h);
                        Assert.AreEqual(System.BitConverter.SingleToInt32Bits(expected), System.BitConverter.SingleToInt32Bits(got), $"{way.kind} at {p}, ground {h}: {expected} against {got}");
                        tried++;
                        if (got != h) changed++;
                    }
                }
        }
        Assert.Greater(changed, tried / 50, "the ways change a good share of the points tried");
    }

    [Test]
    public void AWayWhosePointsGrowIsIndexedAgain()
    {
        var way = ByHand(WayKind.Street, new[] { new Vector3(0f, 5f, 0f), new Vector3(20f, 5f, 0f) });
        var far = new Vector2(60f, 1f);
        Assert.AreEqual(EverySegment(way, far, 7f), way.Apply(far, 7f));
        way.points.Add(new Vector3(60f, 5f, 0f));
        way.Seal();
        Assert.AreEqual(EverySegment(way, far, 7f), way.Apply(far, 7f));
        Assert.AreNotEqual(7f, way.Apply(far, 7f));
    }
}
