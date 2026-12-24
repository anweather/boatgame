// The ring of rock with one gap (brief 440): of every seed its rim is shut but for the one gap, high toward the storms and low on the far side; two ships' beams fit through the gap with water under them, and nobody sees the lagoon through it from the sea; a rock lies under the water of its mouth; the lagoon is some nine hundred metres across and deep enough for a ship and shallow enough for an anchor by the landing; one can land, and stand dry under the overhang; what the height map holds never shows out of the rock; two seeds are two islands.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RingIsleTests
{
    static readonly Dictionary<int, RingIsle> kept = new();

    static readonly int[] Seeds = { 440, 77, 5, 90210 };

    public static RingIsle Of(int seed)
    {
        lock (kept) return kept.TryGetValue(seed, out var isle) ? isle : kept[seed] = new RingIsle(seed, seed == 440 ? 280f : seed * 37f % 360f);
    }

    static bool Dry(RingIsle isle, Vector2 p) => isle.Ground(p) > 0.5f || isle.Rock(new Vector3(p.x, 0.5f, p.y)) > 0f;

    [Test]
    public void TheRimIsShutButForTheOneGapHighTowardTheStormsAndLowOnTheFarSide([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        for (float b = 0f; b < 360f; b += 0.5f)
        {
            var way = IslandShape.Compass(b);
            float r = isle.CrestAt(b);
            if (isle.gap.Near(way * r).off < 45f) continue;
            Assert.IsTrue(Dry(isle, way * r), $"open toward {b}");
            Assert.Greater(isle.Rock(new Vector3(way.x * r, 25f, way.y * r)), 0f, $"no wall toward {b}");
        }
        float Mean(float to) => Enumerable.Range(-40, 81).Average(k => isle.RimAt(to + k));
        float high = Mean(isle.stormFrom), low = Mean(isle.stormFrom + 180f);
        TestContext.Out?.WriteLine($"{seed}: {high:0} m toward the storms, {low:0} m on the far side, highest {isle.peak:0}");
        Assert.Greater(high, 1.7f * low);
        Assert.That(isle.peak, Is.InRange(230f, 420f));
    }

    [Test]
    public void TwoBeamsOfAShipFitThroughTheGapWithWaterUnderHer([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        float narrowest = float.MaxValue;
        for (float s = RingIsle.MouthAt + 40f; s <= isle.gap.Length; s += 3f)
        {
            Vector2 at = isle.gap.Along(s), way = (isle.gap.Along(s + 2f) - isle.gap.Along(s - 2f)).normalized, right = new(way.y, -way.x);
            float open = 0f;
            foreach (float hand in new[] { -1f, 1f })
                for (float u = 0f; u < 50f; u += 0.5f)
                {
                    var p = at + right * (hand * u);
                    if (isle.Rock(new Vector3(p.x, 0.5f, p.y)) > 0f || isle.Rock(new Vector3(p.x, -4f, p.y)) > 0f || isle.Ground(p) > -4f) break;
                    open += 0.5f;
                }
            narrowest = Mathf.Min(narrowest, open);
        }
        TestContext.Out?.WriteLine($"{seed}: narrowest {narrowest:0.0} m");
        Assert.GreaterOrEqual(narrowest, 2f * ShipPlan.Breadth);
        Assert.Less(narrowest, 4f * ShipPlan.Breadth);
    }

    [Test]
    public void FromTheSeaNobodySeesTheLagoonThroughTheGap([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        for (float off = 60f; off <= 1500f; off += 160f)
            for (float turned = -25f; turned <= 25f; turned += 1f)
            {
                var eye = IslandShape.Compass(isle.gapBearing + turned) * (isle.ShoreAt(isle.gapBearing + turned) + off);
                for (int k = -6; k <= 6; k++)
                {
                    var to = isle.gap.Last + new Vector2(-isle.gap.Last.y, isle.gap.Last.x).normalized * (k * 12f);
                    bool clear = true;
                    for (float t = 0f; t < 1f && clear; t += 3f / (to - eye).magnitude) clear = isle.Rock(new Vector3(Mathf.Lerp(eye.x, to.x, t), 2.6f, Mathf.Lerp(eye.y, to.y, t))) <= 0f;
                    Assert.IsFalse(clear, $"seen from {turned} degrees off, {off} m out");
                }
            }
    }

    [Test]
    public void ARockLiesUnderTheMouthsWaterWithRoomToPassIt([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        var top = new Vector2(isle.reef.x, isle.reef.z);
        Assert.Greater(isle.Rock(new Vector3(top.x, -2.6f, top.y)), 0f);
        for (float x = -12f; x <= 12f; x += 1f)
            for (float z = -12f; z <= 12f; z += 1f) Assert.Less(isle.Rock(new Vector3(top.x + x, -0.5f, top.y + z)), 0f, "it stands out of the water");
        var (off, s) = isle.gap.Near(top);
        Assert.Less(off, 2f);
        Vector2 way = (isle.gap.Along(s + 2f) - isle.gap.Along(s - 2f)).normalized, right = new(way.y, -way.x);
        foreach (float hand in new[] { -1f, 1f })
            Assert.Greater(Enumerable.Range(0, 80).Select(k => top + right * (hand * 0.5f * k)).TakeWhile(p => isle.Rock(new Vector3(p.x, 0.5f, p.y)) < 0f).Count(p => isle.Rock(new Vector3(p.x, -2f, p.y)) < 0f), 16, "no way past it");
    }

    [Test]
    public void TheLagoonIsRoundStillAndOfADepthAnAnchorReaches([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        Assert.That(2f * isle.lagoon, Is.InRange(820f, 980f));
        Assert.That(isle.Ground(isle.berth), Is.InRange(-11f, -4f));
        Assert.Less(isle.Ground(isle.wrongBerth), -20f, "an anchor holds under the high wall");
        Assert.That(isle.Ground(isle.hill + Vector2.right * 30f), Is.InRange(8f, 45f), "no hill in the middle");
        Assert.Less(isle.Ground(isle.hill + Vector2.right * 220f), -10f);
    }

    [Test]
    public void OneLandsOnABeachAndStandsDryUnderTheOverhang([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        Assert.That(isle.Ground(isle.landing), Is.InRange(0.3f, 2f));
        var inward = -isle.landing.normalized;
        for (float d = 30f; d < 200f; d += 10f) Assert.Less(isle.Ground(isle.landing + inward * d), -0.6f, $"no water {d} m off");
        var h = isle.shelter;
        foreach (float u in new[] { -8f, 0f, 8f })
        {
            var on = h.OnTheWall(u, 0f) - new Vector3(h.in_.x, 0f, h.in_.y) * 2.5f;
            Assert.AreEqual(h.floor, isle.Ground(new Vector2(on.x, on.z)), 0.3f);
            Assert.Less(isle.Rock(on + Vector3.up * 1.9f), 0f, "no room to stand");
            Assert.IsTrue(Enumerable.Range(4, 20).Any(k => isle.Rock(on + Vector3.up * (0.5f * k)) > 0f), "no roof");
            var wall = h.OnTheWall(u, 1.4f);
            Assert.Greater(isle.Rock(wall + new Vector3(h.in_.x, 0f, h.in_.y) * 0.6f), 0f, "no wall");
            Assert.Less(isle.Rock(wall - new Vector3(h.in_.x, 0f, h.in_.y) * 0.6f), 0f, "the wall is not where it is said");
        }
    }

    [Test]
    public void NoSteepFaceOfTheHeightMapStandsOutOfTheRock([ValueSource(nameof(Seeds))] int seed)
    {
        var isle = Of(seed);
        float step = RingLand.Step(isle);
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
                if (Mathf.Abs(a - b) < 14f) continue;
                for (float t = 0.2f; t < 0.9f; t += 0.3f)
                {
                    faces++;
                    float y = Mathf.Lerp(a, b, t);
                    if (y > 0f && isle.Rock(new Vector3((i + t) * step - isle.half, y, j * step - isle.half)) < -0.5f && ++bare < 6) TestContext.Out?.WriteLine($"  bare at {(i + t) * step - isle.half:0} {y:0} {j * step - isle.half:0}, {isle.way.Near(new Vector2((i + t) * step - isle.half, j * step - isle.half)).off:0} m from the way, {isle.gap.Near(new Vector2((i + t) * step - isle.half, j * step - isle.half)).off:0} from the gap");
                }
            }
        TestContext.Out?.WriteLine($"{seed}: {bare} of {faces} looks at steep ground stand out of the rock");
        Assert.Greater(faces, 1000);
        Assert.Less(bare, faces / 200);
    }

    [Test]
    public void TwoSeedsAreTwoIslandsAndOneSeedIsOne()
    {
        RingIsle a = new(440, 280f), again = new(440, 280f), b = new(77, 280f);
        float differ = 0f;
        for (int k = 0; k < 360; k++)
        {
            Assert.AreEqual(a.RimAt(k), again.RimAt(k));
            differ += Mathf.Abs(a.RimAt(k) - b.RimAt(k)) / 360f;
        }
        Assert.Greater(differ, 25f);
        Assert.Greater(Mathf.Abs(Mathf.DeltaAngle(a.gapBearing, b.gapBearing)), 3f);
    }
}
