// The wind shadow behind high ground (#1183, WindShadow): the wind falls to about a third from 5 to 10 heights downwind and is back by 26, never to nothing; the edges are gusty and turn, the middle does not; beside a hill it is stronger, and through a gap between two stronger again; a thermal breeze has no shadow; a gust falling down a cliff is seen up the wind before it is felt; oars leave the deepest lee in under four minutes; the start's own wind puts neither the first crossing nor the dock in one; the shader's sums carry the same numbers.
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class WindShadowTests
{
    static readonly Vector2 South = new(0f, -1f);

    static WindShadow.Hill Hill(float high, float half, float stretch = 1f, float x = 0f, int seed = 7) => new()
    {
        top = new Vector2(x, 0f), centre = new Vector2(x, 0f), turned = new Vector2(1f, 0f), high = high, whole = 1f, half = half, stretch = stretch, seed = seed,
    };

    static WindShadow Behind(double now, float level, float own, params WindShadow.Hill[] hills)
    {
        var s = new WindShadow();
        s.Lay(hills);
        s.Blow(South, level, own, now);
        return s;
    }

    [Test]
    public void BehindAHillTheWindFallsToAThirdAndIsBackByTwentySixHeights()
    {
        var s = Behind(100.0, 2f, 1f, Hill(150f, 400f));
        float At(float heights) => s.At(South * heights * 150f).share;
        TestContext.Out?.WriteLine(string.Join(" ", Enumerable.Range(-3, 31).Select(h => $"{h}:{At(h):0.00}")));
        Assert.AreEqual(1f, At(-3f), 1e-4f, "up the wind of it, the wind as it was");
        for (float h = 5f; h <= 10f; h += 0.5f) Assert.That(At(h), Is.InRange(0.27f, 0.37f), $"{h} heights downwind");
        Assert.That(At(20f), Is.InRange(0.6f, 0.95f));
        Assert.AreEqual(1f, At(26.5f), 0f, "back by 26");
    }

    [Test]
    public void ItNeverFallsToNothingAndIsTheSameEachTime()
    {
        for (int t = 0; t < 40; t++)
        {
            var s = Behind(t * 17.0, 5.9f, 1f, Hill(300f, 550f), Hill(120f, 200f, 1.5f, 700f, 8));
            var again = Behind(t * 17.0, 5.9f, 1f, Hill(300f, 550f), Hill(120f, 200f, 1.5f, 700f, 8));
            for (int i = 0; i < 400; i++)
            {
                var at = new Vector2((i % 20) * 110f - 1100f, -(i / 20) * 240f);
                var wind = s.Wind(new Vector3(0f, 0f, -10f), 0.6f, at);
                Assert.GreaterOrEqual(wind.magnitude, 10f * WindShadow.Least - 1e-3f);
                Assert.Less(wind.magnitude, 10f * 1.7f);
                Assert.AreEqual(wind.magnitude, 10f * s.Gust(0.6f, at), 1e-3f, "the sail's wind and the sound's gust are one");
                Assert.AreEqual(s.At(at), again.At(at));
            }
        }
    }

    [Test]
    public void ItsEdgesAreGustyAndTurnAndItsMiddleIsNot()
    {
        (float spread, float turned) Over(Vector2 at)
        {
            float least = 9f, most = 0f, turned = 0f;
            for (int t = 0; t < 120; t++)
            {
                var (share, turn, _) = Behind(t * 5.0, 2f, 1f, Hill(150f, 400f)).At(at);
                least = Mathf.Min(least, share);
                most = Mathf.Max(most, share);
                turned = Mathf.Max(turned, Mathf.Abs(turn));
            }
            return (most - least, turned);
        }
        var middle = Over(new Vector2(0f, -900f));
        var edge = Over(new Vector2(200f, -900f));
        TestContext.Out?.WriteLine($"the middle: {middle.spread:0.00} between lull and gust, turned {middle.turned:0} at most; the edge: {edge.spread:0.00}, {edge.turned:0}");
        Assert.Less(middle.spread, 0.05f);
        Assert.Greater(edge.spread, 0.3f);
        Assert.Greater(edge.turned, 15f);
    }

    [Test]
    public void BesideAHillItIsStrongerAndThroughAGapBetweenTwoStrongerAgain()
    {
        float beside = Behind(0.0, 2f, 1f, Hill(150f, 300f)).At(new Vector2(320f, 0f)).share;
        float gap = Behind(0.0, 2f, 1f, Hill(150f, 300f), Hill(150f, 300f, 1f, 640f, 8)).At(new Vector2(320f, 0f)).share;
        TestContext.Out?.WriteLine($"beside one hill {beside:0.00} of the wind, between two {gap:0.00}");
        Assert.That(beside, Is.InRange(1.1f, 1.35f));
        Assert.Greater(gap, beside + 0.1f);
        Assert.LessOrEqual(gap, 1f + WindShadow.SqueezeMost + 1e-4f);
    }

    [Test]
    public void ABreezeOffTheLandHasNoShadow()
    {
        Assert.AreEqual((1f, 0f, 0f), Behind(0.0, 2f, 0f, Hill(150f, 400f)).At(new Vector2(0f, -900f)));
        var here = new LandAndSeaBreeze.Here { breeze = new Vector2(0f, -6f), share = 1f, land = 1f };
        Assert.Greater(LandAndSeaBreeze.ShareIn(new Vector2(0f, -2f), 0f, here), 0.8f, "the most of a light wind's morning is the breeze");
        Assert.AreEqual(0f, LandAndSeaBreeze.ShareIn(new Vector2(0f, -20f), 0f, here), 0f, "none in a gale");
        Assert.AreEqual(0f, LandAndSeaBreeze.ShareIn(new Vector2(0f, -2f), 0f, here, 1f), 0f, "none in a calm");
    }

    [Test]
    public void AGustFallingDownACliffIsSeenUpTheWindBeforeItIsFelt()
    {
        const float Down = 250f;
        int felt = 0;
        float warned = float.MaxValue;
        double seen = double.NaN;
        for (double t = 0.0; t < 1800.0; t += 0.5)
        {
            var s = Behind(t, 4f, 1f, Hill(150f, 250f));
            var h = s.hills[0];
            Assert.Greater(h.cliff, 0.5f, "a hill this steep has falling gusts");
            if (h.fan <= 0f)
            {
                seen = double.NaN;
                continue;
            }
            Vector2 near = new(-h.fanAcross * South.y, -h.foot - 15f), there = new(-h.fanAcross * South.y, -h.foot - Down);
            if (double.IsNaN(seen) && s.At(near).share > 1.05f) seen = t;
            if (s.At(there).share < 1.05f || double.IsNaN(seen) || double.IsInfinity(seen)) continue;
            felt++;
            warned = Mathf.Min(warned, (float)(t - seen));
            seen = double.PositiveInfinity;
        }
        TestContext.Out?.WriteLine($"{felt} gusts felt {Down:0} m off the foot in half an hour, the soonest {warned:0} s after its fan showed under the cliff");
        Assert.That(felt, Is.InRange(15, 37));
        Assert.Greater(warned, 10f);
        Assert.AreEqual(0f, Behind(300.0, 2f, 1f, Hill(150f, 250f)).hills[0].fan, 0f, "none in a fresh wind");
        Assert.AreEqual(0f, Behind(300.0, 4f, 1f, Hill(100f, 600f)).hills[0].cliff, 0f, "none down a gentle hill");
    }

    [TestCase(150f, 300f)]
    [TestCase(300f, 800f)]
    [TestCase(87f, 1100f)]
    public void OarsLeaveTheDeepestLeeInUnderFourMinutes(float high, float half)
    {
        const float OarsInALightWind = 1.3f;
        for (float heights = 4f; heights <= 10f; heights += 1f)
        {
            float off = 0f, t = 0f;
            while (Behind(t, 2f, 1f, Hill(high, half)).At(new Vector2(off, -heights * high)).share < 0.5f)
            {
                off += OarsInALightWind;
                t += 1f;
            }
            Assert.Less(t, 240f, $"{high} m high, {half} m half across, {heights} heights down");
        }
    }

    [Test]
    public void TheStartsOwnWindPutsNeitherTheFirstCrossingNorTheDockInALee()
    {
        foreach (int seed in new[] { 1, 6 })
        {
            var home = IslandPlan.MakeGrownHome(seed);
            var wreck = IslandPlan.MakeWreck(seed, home);
            Assert.IsTrue(WindShadow.Of(new IslandSeen(home), out var hill));
            Assert.IsFalse(WindShadow.Of(new IslandSeen(wreck), out _), "a cay casts none");
            var s = new WindShadow();
            s.Lay(hill);
            s.Blow(wreck.villageWay, IslandPlan.BreezeStrength, 1f, 31.0);
            for (int i = 0; i <= 40; i++) Assert.GreaterOrEqual(s.At(Vector2.Lerp(wreck.centre, home.DockHead, i / 40f)).share, 0.95f, $"seed {seed}, {i} fortieths across");
            Assert.GreaterOrEqual(s.At(home.village).share, 0.95f, $"seed {seed}, the village");
        }
    }

    [Test]
    public void TheFirstBreezeHasNoShadowUntilItHasFaded()
    {
        var b = new WeatherHere.FirstBreeze { toward = South, strength = 1.6f, until = double.PositiveInfinity, gustStrikes = double.NaN };
        Assert.AreEqual(0f, WeatherHere.PastTheFirstBreeze(500.0, b), 0f);
        b.until = 500.0;
        Assert.AreEqual(0f, WeatherHere.PastTheFirstBreeze(500.0, b), 0f);
        Assert.That(WeatherHere.PastTheFirstBreeze(500.0 + 0.5 * WeatherHere.BreezeFades, b), Is.InRange(0.4f, 0.6f));
        Assert.AreEqual(1f, WeatherHere.PastTheFirstBreeze(500.0 + WeatherHere.BreezeFades, b), 0f);
        Assert.AreEqual(1f, WeatherHere.PastTheFirstBreeze(0.0, default), 0f);
    }

    [Test]
    public void TheShaderCarriesTheSameNumbers()
    {
        string text = File.ReadAllText(Path.Combine(IslandsKeptInTheCore.Root(), "unity", "Assets", "Boat", "Scripts", "Sea", "Shaders", "SeaLee.hlsl"));
        string N(float v) => v.ToString("0.0###", CultureInfo.InvariantCulture);
        foreach (var line in new[]
        {
            $"_SeaWindLeeHills[{WindShadow.MostShown * WindShadow.NumbersPerHill}]", $"LeeS({N(WindShadow.DeepFrom)}, {N(WindShadow.DeepBy)}, heights)", $"LeeS({N(WindShadow.BackBy)}, {N(WindShadow.BackFrom)}, heights)",
            $"along >= {N(WindShadow.NearlyBack)} * high", $"1.0 - {N(WindShadow.Depth)} * behind", $"min(wide, {N(WindShadow.WidestLee)})", $"{N(WindShadow.EdgeAtHill)} * lee + {N(WindShadow.EdgeWidens)} * max", $"LeeS({N(WindShadow.SqueezeIn)} * wide, {N(WindShadow.SqueezeAt)} * wide, off)", $"outside = {N(WindShadow.SqueezeOut)} * max", $"min(beside, {N(WindShadow.SqueezeMost)})",
            $"own * {N(WindShadow.EdgeGusts)} * clamp", $"6.2831853 / {N(WindShadow.PatchLong)}", $"6.2831853 / {N(WindShadow.PatchFine)}", $"across / {N(WindShadow.PatchWide)}", $"along / {N(WindShadow.PatchBends)}",
            $"{N(WindShadow.FanHalf)} + {N(WindShadow.FanWidens)} * max(past", $"{N(WindShadow.FanLong)} + {N(WindShadow.FanLengthens)} * C.y", $"max(blown, {N(WindShadow.FallsStrength)})", $"lee.x, {N(WindShadow.Least)})", $"lerp(1.0, {N(WindShadow.WavesLeft)}, lee.y / {N(WindShadow.Depth)})",
        })
            StringAssert.Contains(line, text);
    }
}
