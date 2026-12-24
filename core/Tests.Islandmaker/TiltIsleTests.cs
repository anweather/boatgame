// The tilted island (brief 441): of every seed one lands on a beach and the meadow climbs to an edge some two hundred metres over the sea, straight down into deep water with room for a raft; the layers run with the slope; the edge is no ruler and one stack has parted from it; the stream runs away from the edge; where the turf is eaten in a crack runs behind the lip, over water one can fall into; what the height map holds never shows out of the rock; two seeds are two islands; and all of it costs less than a million triangles.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TiltIsleTests
{
    static readonly Dictionary<int, System.Lazy<TiltIsle>> kept = new[] { 441, 78, 5, 90210 }.ToDictionary(s => s, s => new System.Lazy<TiltIsle>(() => new TiltIsle(s)));

    static readonly int[] Seeds = { 441, 78, 5, 90210 };

    static TiltIsle Of(int seed) => kept[seed].Value;

    [Test]
    public void TheMeadowClimbsFromTheBeachToAnEdgeTwoHundredMetresUp([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        TestContext.Out?.WriteLine($"{seed}: the way {isle.way.Length:0} m, the lip {isle.lipHigh:0} m, the highest {isle.peak:0} m");
        Assert.That(isle.lipHigh, Is.InRange(165f, 245f));
        Assert.That(isle.way.Length, Is.InRange(1300f, 2300f));
        float steepest = 0f, was = isle.TopAt(isle.way.Along(20f));
        for (float s = 40f; s < isle.way.Length; s += 20f)
        {
            float now = isle.TopAt(isle.way.Along(s));
            steepest = Mathf.Max(steepest, (now - was) / 20f);
            was = now;
        }
        Assert.Less(steepest, 0.45f, "no easy walk");
        for (float s = isle.way.Length - 200f; s < isle.way.Length - 10f; s += 10f) Assert.Less(isle.TopAt(isle.way.Along(s)), isle.lipHigh + 0.5f, "something stands before the sky");
    }

    [Test]
    public void FromTheSpotOneLooksStraightDownOnDeepWater([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        for (float out_ = 8f; out_ < 70f; out_ += 4f)
        {
            var p = isle.lip + isle.lipOut * (out_ + 0.1f * isle.lipHigh);
            Assert.Less(isle.Ground(p), -2f, $"no water {out_} m before the foot");
            for (float y = 1f; y < isle.lipHigh - 2f; y += 8f) Assert.Less(isle.Rock(new Vector3(p.x, y, p.y)), 0f, $"rock at {y} m, {out_} m out");
        }
        Assert.Greater(isle.Rock(new Vector3(isle.lip.x, isle.lipHigh - 1f, isle.lip.y)), -0.5f, "no lip to lie on");
    }

    [Test]
    public void TheEdgeSwingsAndOneStackHasPartedFromIt([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        var edge = Enumerable.Range(-30, 61).Select(k => isle.West(k * 0.02f * isle.wide)).ToList();
        Assert.Greater(edge.Max() - edge.Min(), 90f, "a ruler");
        Assert.That(isle.headlands.Length, Is.InRange(2, 3));
        var o = isle.stacks[0];
        Assert.Greater(isle.Rock(new Vector3(o.at.x, 0.5f * o.top, o.at.y)), 0f, "no stack");
        float open = Enumerable.Range(0, 60).Count(k => isle.Rock(new Vector3(o.at.x + o.round + k, 0.3f * o.top, o.at.y)) < 0f);
        Assert.That(open, Is.InRange(8, 59), "it has not parted");
    }

    [Test]
    public void TheLayersRunWithTheSlope([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        Vector2 low = isle.way.Along(0.3f * isle.way.Length), high = isle.way.Along(0.9f * isle.way.Length);
        float climbs = isle.TopAt(high) - isle.TopAt(low), dips = TiltIsle.Dip * (low.x - high.x);
        Assert.That(dips / climbs, Is.InRange(0.4f, 1.1f));
    }

    [Test]
    public void TheStreamRunsAwayFromTheEdge([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        float before = isle.TopAt(isle.stream.Along(60f));
        for (float s = 90f; s < isle.stream.Length; s += 30f)
        {
            float now = isle.TopAt(isle.stream.Along(s));
            Assert.Less(now, before + 1f, $"uphill {s} m down the stream");
            before = Mathf.Min(before, now);
        }
        Assert.Less(before, 2f, "it does not reach the sea");
    }

    [Test]
    public void WhereTheTurfIsEatenInACrackRunsBehindTheLipAndWaterLiesBelow([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        Assert.GreaterOrEqual(isle.undercuts.Length, 2);
        foreach (var o in isle.undercuts)
        {
            var lip = isle.LipAt(o.at);
            var loose = Enumerable.Range(0, 60).Select(k => lip + new Vector2(0.1f * k, 0f)).Where(isle.BeforeTheCrack).ToList();
            float top = isle.TopAt(lip + new Vector2(1f, 0f));
            Assert.That(loose.Count, Is.InRange(6, 45), $"at {o.at}");
            Assert.Less(isle.Rock(new Vector3(lip.x + 1f, top - 6f, lip.y)), 0f, $"nothing is eaten in at {o.at}");
            Assert.Greater(Enumerable.Range(0, 60).Max(k => isle.CrackAt(lip + new Vector2(0.1f * k, 0f))), 0.8f, "no crack");
            var below = lip + new Vector2(-0.07f * top - 6f, 0f);
            Assert.Less(isle.Ground(below), -2f, "a fall onto stone");
            Assert.Less(isle.Rock(new Vector3(below.x, -1f, below.y)), 0f, "a fall onto stone");
        }
        Assert.IsFalse(isle.BeforeTheCrack(isle.lip), "the spot itself is loose");
    }

    [Test]
    public void OneCanLandFromTheSea([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        Assert.That(isle.Ground(isle.landing), Is.InRange(-0.3f, 4f));
        for (float d = 30f; d < 200f; d += 10f)
        {
            var p = isle.landing + new Vector2(d, 0f);
            Assert.Less(isle.Ground(p), -0.6f, $"no water {d} m off");
            Assert.Less(isle.Rock(new Vector3(p.x, 1f, p.y)), 0f, $"rock {d} m off");
        }
    }

    [Test]
    public void NoSteepFaceOfTheHeightMapStandsOutOfTheRock([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        float step = TiltLand.Step(isle);
        int n = Mathf.FloorToInt(2f * isle.half / step), faces = 0, bare = 0;
        var high = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) high[j * n + i] = isle.Ground(new Vector2(i * step - isle.half, j * step - isle.half));
        });
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                float a = high[j * n + i], b = high[j * n + i + 1];
                if (Mathf.Abs(a - b) < 20f) continue;
                for (float t = 0.2f; t < 0.9f; t += 0.3f)
                {
                    faces++;
                    float y = Mathf.Lerp(a, b, t);
                    if (y > 0f && isle.Rock(new Vector3((i + t) * step - isle.half, y, j * step - isle.half)) < -0.5f) bare++;
                }
            }
        TestContext.Out?.WriteLine($"{seed}: {bare} of {faces} looks at steep ground stand out of the rock");
        Assert.Greater(faces, 300);
        Assert.Less(bare, faces / 200 + 1);
    }

    [Test]
    public void TwoSeedsAreTwoIslandsAndOneSeedIsOne()
    {
        TiltIsle a = Of(441), again = new(441), b = Of(78);
        int differ = 0, asked = 0;
        for (float x = -900f; x <= 700f; x += 80f)
            for (float z = -600f; z <= 600f; z += 80f)
            {
                var p = new Vector2(x, z);
                Assert.AreEqual(a.Ground(p), again.Ground(p));
                if (Mathf.Max(a.Ground(p), b.Ground(p)) < 0f) continue;
                asked++;
                if (Mathf.Abs(a.Ground(p) - b.Ground(p)) > 12f) differ++;
            }
        TestContext.Out?.WriteLine($"{differ} of {asked} places differ");
        Assert.Greater(differ, asked / 2);
    }
}
