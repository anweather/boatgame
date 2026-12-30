// The island cut in two (brief 421): of every seed the cut is wide enough for a ship all the way and deep, nobody at its middle sees either end over the water, and from one bearing alone there is day through it high up; its layers match on both walls; one can land; the beach in the cut holds three rafts; what the height map holds never shows out of the rock; two seeds are two islands; and it costs no more than the great island of spires.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CutIsleTests
{
    static readonly Dictionary<int, CutIsle> kept = new();

    static readonly int[] Seeds = { 421, 77, 5, 90210 };

    static CutIsle Of(int seed)
    {
        lock (kept) return kept.TryGetValue(seed, out var isle) ? isle : kept[seed] = new CutIsle(seed, seed * 37f % 180f);
    }

    static CutIsle Cut(int seed) => Of(seed);

    static bool Clear(CutIsle isle, Vector2 a, Vector2 b)
    {
        int n = Mathf.CeilToInt((b - a).magnitude / 2f);
        for (int k = 0; k <= n; k++)
        {
            var p = Vector2.Lerp(a, b, k / (float)n);
            if (isle.Rock(new Vector3(p.x, 2f, p.y)) > 0f) return false;
        }
        return true;
    }

    [Test]
    public void AShipFitsThroughTheWholeCutWithWaterUnderHer([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Cut(seed);
        float narrowest = float.MaxValue;
        for (float v = -isle.longHalf * 1.2f; v <= isle.longHalf * 1.2f; v += 4f)
        {
            float open = 0f;
            foreach (float way in new[] { -1f, 1f })
                for (float u = 0f; u < 60f; u += 0.5f)
                {
                    var p = isle.At(isle.Mid(v) + way * u, v);
                    if (isle.Rock(new Vector3(p.x, 0.5f, p.y)) > 0f || isle.Rock(new Vector3(p.x, -3f, p.y)) > 0f || isle.Ground(p) > -3f) break;
                    open += 0.5f;
                }
            narrowest = Mathf.Min(narrowest, open);
        }
        TestContext.Out?.WriteLine($"{seed}: narrowest {narrowest:0.0} m");
        Assert.GreaterOrEqual(narrowest, 2f * ShipPlan.Breadth);
        Assert.LessOrEqual(Of(seed).half, CutIsle.WidestHalf);
        Assert.Less(narrowest, 4f * ShipPlan.Breadth, "a harbour and not a cut");
    }

    [Test]
    public void AtItsMiddleOneSeesNeitherEnd([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Cut(seed);
        foreach (float end in new[] { -1f, 1f })
            {
                var eye = isle.At(isle.Mid(0f), 0f);
                for (float u = -60f; u <= 60f; u += 3f)
                    Assert.IsFalse(Clear(isle, eye, isle.At(isle.Mid(end * isle.longHalf) + u, end * isle.longHalf * 1.1f)), $"the end at {end} is seen");
            }
    }

    [Test]
    public void DayIsSeenThroughItHighUpFromOneBearingAndNowhereAtTheWater([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Cut(seed);
        var from = Enumerable.Range(0, 1800).Select(k => k * 0.1f).ToList();
        Assert.AreEqual(0, from.Count(a => isle.SeenThrough(a, 4f)));
        int opens = Enumerable.Range(2, 5).Max(k => from.Count(a => isle.SeenThrough(a, isle.high * k * 0.15f)));
        TestContext.Out?.WriteLine($"{seed}: open over {opens * 0.1f:0.0} degrees");
        Assert.That(opens, Is.InRange(10, 160));
    }

    [Test]
    public void TheLayersOnTheTwoWallsAreTheSame([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Cut(seed);
        int same = 0, asked = 0;
        for (float v = -300f; v <= 300f; v += 40f)
            for (float y = 20f; y < 120f; y += 7f)
            {
                Vector2 a = isle.At(isle.Mid(v) - 30f, v), b = isle.At(isle.Mid(v) + 30f, v);
                asked++;
                if (isle.layers.At(a.x, y - CutIsle.Dip * a.x, a.y).layer == isle.layers.At(b.x, y - CutIsle.Dip * b.x, b.y).layer) same++;
            }
        Assert.AreEqual(asked, same);
    }

    [Test]
    public void OneCanLandFromTheSea([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Cut(seed);
        var inland = (isle.valleys[0].Along(isle.valleys[0].Length * 0.5f) - isle.landing).normalized;
        Assert.That(isle.Ground(isle.landing), Is.InRange(0.3f, 4f));
        for (float d = 30f; d < 200f; d += 10f)
        {
            var p = isle.landing - inland * d;
            Assert.Less(isle.Ground(p), -0.6f, $"no water {d} m off");
            Assert.Less(isle.Rock(new Vector3(p.x, 1f, p.y)), 0f, $"rock {d} m off");
        }
    }

    [Test]
    public void TheBeachInTheCutHoldsThreeRafts([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Cut(seed);
        int longest = 0, run = 0;
        for (float v = isle.beachAt - 40f; v <= isle.beachAt + 40f; v += 1f)
        {
            bool dry = false;
            for (float o = 6f; o < CutIsle.BeachIn; o += 1f)
            {
                var p = isle.At(isle.Mid(v) + isle.side * o, v);
                dry |= isle.Ground(p) is > 0.3f and < 3f && isle.Rock(new Vector3(p.x, isle.Ground(p) + 1.7f, p.y)) < 0f;
            }
            run = dry ? run + 1 : 0;
            longest = Mathf.Max(longest, run);
        }
        Assert.GreaterOrEqual(longest, 27);
    }

    [Test]
    public void NoSteepFaceOfTheHeightMapStandsOutOfTheRock([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Cut(seed);
        float step = CutLand.Step(isle);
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
                if (Mathf.Abs(a - b) < 30f) continue;
                for (float t = 0.2f; t < 0.9f; t += 0.3f)
                {
                    faces++;
                    float y = Mathf.Lerp(a, b, t);
                    if (y > 0f && isle.Rock(new Vector3((i + t) * step - isle.half, y, j * step - isle.half)) < -0.5f) bare++;
                }
            }
        TestContext.Out?.WriteLine($"{seed}: {bare} of {faces} looks at steep ground stand out of the rock");
        Assert.Greater(faces, 1000);
        Assert.Less(bare, faces / 400);
    }

    [Test]
    public void TwoSeedsAreTwoIslandsAndOneSeedIsOne()
    {
        CutIsle a = new(421, 66f), again = new(421, 66f), b = new(77, 137f);
        int differ = 0, asked = 0;
        for (float x = -700f; x <= 700f; x += 70f)
            for (float z = -700f; z <= 700f; z += 70f)
            {
                var p = new Vector2(x, z);
                Assert.AreEqual(a.Ground(p), again.Ground(p));
                asked++;
                if (Mathf.Abs(a.Ground(p) - b.Ground(p)) > 25f) differ++;
            }
        Assert.Greater(differ, asked / 2);
    }
}
