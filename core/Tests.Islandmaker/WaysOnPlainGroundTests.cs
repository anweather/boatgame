// Streets, tracks and bridges laid on plain made-up ground (D30), quick enough for every run: a way goes from the one place to the other nearly straight on the flat, round a lake and not through it, and winds up a steep hill at its own grade; its bed is level across a slope with the ground beside it left alone, cut and filled no deeper than its rule; the sea and the ground under a bridge are untouched, and a rope bridge hangs from bank to bank.
using System;
using NUnit.Framework;
using UnityEngine;

public class WaysOnPlainGroundTests
{
    static readonly Vector2 From = new(-150f, 0f), To = new(150f, 20f);

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static void Ends(Way way, Vector2 from, Vector2 to)
    {
        Assert.Less((Flat(way.points[0]) - from).magnitude, 0.01f, "begins where it is asked");
        Assert.Less((Flat(way.points[way.points.Count - 1]) - to).magnitude, 2f, "ends where it is asked");
        for (int k = 1; k < way.points.Count; k++) Assert.Less((Flat(way.points[k]) - Flat(way.points[k - 1])).magnitude, 9f, "a gap in the way");
    }

    static float Steepest(Way way)
    {
        float most = 0f;
        for (int k = 1; k < way.points.Count; k++)
            most = Mathf.Max(most, Mathf.Abs(way.points[k].y - way.points[k - 1].y) / (Flat(way.points[k]) - Flat(way.points[k - 1])).magnitude);
        return most;
    }

    [Test]
    public void OnTheFlatAWayRunsNearlyStraight()
    {
        foreach (var to in new[] { To, -To, new Vector2(30f, 260f), new Vector2(-200f, -180f) })
        {
            var way = WayFinder.Find(_ => 5f, From, to, WayKind.Street);
            Ends(way, From, to);
            Assert.Less(way.Length, (to - From).magnitude * 1.2f);
            foreach (var p in way.points) Assert.AreEqual(5f, p.y, 1e-3f);
        }
    }

    [Test]
    public void AWayGoesRoundALakeAndNotThroughIt()
    {
        float Lake(Vector2 p) => p.magnitude < 60f ? -2f : 5f;
        var way = WayFinder.Find(Lake, From, To, WayKind.Path);
        Ends(way, From, To);
        foreach (var p in way.points) Assert.Greater(Flat(p).magnitude, 52f, "through the lake");
        Assert.Less(way.Length, 420f, "and not the long way round");
    }

    [Test]
    public void NoWayIsFoundAcrossTheSea()
    {
        Assert.IsNull(WayFinder.Find(p => Mathf.Abs(p.x) < 60f ? -2f : 5f, From, To, WayKind.Path));
    }

    [Test]
    public void AWayUpASteepHillWindsToKeepItsGrade()
    {
        float Hill(Vector2 p) => 10f + p.y * 0.3f;
        Vector2 foot = new(0f, 0f), top = new(0f, 150f);
        foreach (var kind in new[] { WayKind.Path, WayKind.Street })
        {
            var way = WayFinder.Find(Hill, foot, top, kind);
            Ends(way, foot, top);
            Assert.Greater(way.Length, 150f * 0.3f / Way.GradeOf(kind) * 0.75f, $"a {kind} straight up a hill steeper than it may climb");
            Assert.Less(way.Length, 150f * 0.3f / Way.GradeOf(kind) * 1.7f, $"a {kind} winding for nothing");
            int steep = 0;
            for (int k = 1; k < way.points.Count; k++)
                if (Mathf.Abs(way.points[k].y - way.points[k - 1].y) > Way.GradeOf(kind) * 1.25f * (Flat(way.points[k]) - Flat(way.points[k - 1])).magnitude) steep++;
            Assert.Less(steep, way.points.Count / 10, $"a {kind} much steeper than its grade");
        }
    }

    [Test]
    public void ALineLaidOverABumpIsEasedToItsGrade()
    {
        float Bump(Vector2 p) => 5f + 2f * Mathf.Exp(-p.x * p.x / 50f);
        var way = WayFinder.Along(Bump, new System.Collections.Generic.List<Vector2> { new(-60f, 0f), new(0f, 0f), new(60f, 0f) }, WayKind.MainStreet);
        Ends(way, new Vector2(-60f, 0f), new Vector2(60f, 0f));
        Assert.LessOrEqual(Steepest(way), Way.GradeOf(WayKind.MainStreet) * 1.01f);
        foreach (var p in way.points) Assert.Less(Mathf.Abs(p.y - Bump(Flat(p))), WayFinder.MostCut + 0.01f);
    }

    static Way Level(WayKind kind, float high)
    {
        var way = new Way { kind = kind, halfWidth = Way.HalfWidthOf(kind), grade = Way.GradeOf(kind) };
        for (float x = -50f; x <= 50f; x += 5f) way.points.Add(new Vector3(x, high, 0f));
        way.Seal();
        return way;
    }

    [Test]
    public void AStreetsBedIsLevelAcrossASlopeAndTheGroundBesideItLeftAlone()
    {
        float Slope(Vector2 p) => 10f + p.y * 0.3f;
        var street = Level(WayKind.Street, 10f);
        foreach (float x in new[] { -30f, 0f, 17f })
        {
            for (float y = -2.9f; y <= 2.9f; y += 0.5f)
            {
                var p = new Vector2(x, y);
                Assert.AreEqual(10f, street.Apply(p, Slope(p)), 1e-3f, $"its bed at {p}");
                Assert.IsTrue(street.On(p));
            }
            foreach (float y in new[] { -12f, 12f, 40f, 300f })
            {
                var p = new Vector2(x, y);
                Assert.AreEqual(Slope(p), street.Apply(p, Slope(p)), 1e-6f, $"the ground beside it at {p}");
                Assert.IsFalse(street.On(p));
            }
            float last = 10f;
            for (float y = 3f; y <= 12f; y += 0.25f)
            {
                var p = new Vector2(x, y);
                float bank = street.Apply(p, Slope(p));
                Assert.That(bank, Is.InRange(last - 1e-3f, last + 0.4f), $"its bank is no even rise at {p}");
                last = bank;
            }
        }
    }

    [Test]
    public void AWayIsCutAndFilledNoDeeperThanItsRule()
    {
        var on = Vector2.zero;
        Assert.AreEqual(20f - WayFinder.MostCut, Level(WayKind.Street, 10f).Apply(on, 20f), 1e-4f);
        Assert.AreEqual(5f + WayFinder.MostFill, Level(WayKind.Street, 10f).Apply(on, 5f), 1e-4f);
        Assert.AreEqual(20f - WayFinder.TrackCut, Level(WayKind.Track, 10f).Apply(on, 20f), 1e-4f, "a track is only worn in");
        Assert.AreEqual(5f + WayFinder.TrackCut, Level(WayKind.Track, 10f).Apply(on, 5f), 1e-4f);
    }

    [Test]
    public void TheSeaAndTheGroundUnderABridgeAreLeftAsTheyAre()
    {
        Assert.AreEqual(-2f, Level(WayKind.Street, 1f).Apply(Vector2.zero, -2f));
        Assert.AreEqual(4f, Level(WayKind.Bridge, 10f).Apply(Vector2.zero, 4f));
        var laid = Level(WayKind.Street, 10f);
        laid.laid = true;
        Assert.AreEqual(9f, laid.Apply(Vector2.zero, 9f), "a way already in the ground is not cut again");
    }

    [Test]
    public void ARopeBridgeHangsFromBankToBank()
    {
        Vector2 a = new(0f, 0f), b = new(40f, 30f);
        var bridge = WayFinder.Span(a, 20f, b, 16f, 3f);
        Ends(bridge, a, b);
        Assert.AreEqual(20f, bridge.points[0].y, 1e-4f);
        Assert.AreEqual(16f, bridge.points[bridge.points.Count - 1].y, 1e-4f);
        bridge.Nearest(new Vector2(20f, 15f), out float middle);
        Assert.AreEqual(15f, middle, 0.05f, "3 m under the line between its ends");
        Assert.AreEqual(50f, bridge.Length, 0.05f);
    }
}
