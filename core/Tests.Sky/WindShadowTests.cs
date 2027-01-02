// The wind shadow behind high ground (#1183, WindShadow): the wind falls to about a third from 5 to 10 heights downwind and is back by 26, never to nothing; the edges are gusty and turn, the middle does not; beside a hill it is stronger, and through a gap between two stronger again; a thermal breeze has no shadow; a gust falling down a cliff is seen up the wind before it is felt; oars leave the deepest lee in under four minutes; the start's own wind puts neither the first crossing nor the dock in one; the shader's sums carry the same numbers.
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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
            var home = IslandPlan.MakeHome(seed);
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

    static WeatherHereNow Here(PaceSettings pace, Vector2 at, double world, WeatherCells.Local? force, float hour = 15f) => WeatherHereNow.Of(new WeatherHereNow.Asked
    {
        seed = 1, at = at, world = world, weather = pace.Weather(world), hour = hour, latitude = Sky.DefaultLatitude, drift = 1f, pace = pace, force = force, heldFog = default(Fog.Amounts), drivesSea = true, seaBefore = SeaWeather.Default,
    });

    static (float open, float lee, WeatherHereNow now) InTheLee(WeatherHereNow n)
    {
        var s = new WindShadow();
        s.Lay(Hill(150f, 400f));
        s.Blow(n.sea.windToward, n.sea.windStrength, n.Shadowed, 100.0);
        return (n.sea.Wind.magnitude, s.Wind(n.sea.Wind, 1f, n.sea.windToward.normalized * 1050f).magnitude, n);
    }

    static void OnceThroughTheLee(string wind, (float open, float lee, WeatherHereNow now) felt, float leastOpen)
    {
        TestContext.Out?.WriteLine($"{wind}: {felt.open:0.0} m/s in the open, {felt.lee:0.0} seven heights behind a hill, {felt.now.Shadowed:0.00} of it the weather's own");
        Assert.GreaterOrEqual(felt.open, leastOpen, wind);
        Assert.That(felt.lee / felt.open, Is.InRange(0.27f, 0.37f), $"{wind}: once through the lee is 0.3 of it; twice would be the least there is, never the whole");
    }

    static readonly WeatherCells.Local Fair = new() { humidity = 0.4f };

    static Vector2 OffTheDock => IslandPlan.Home(1).DockHead + IslandPlan.Home(1).villageWay * 60f;

    [Test]
    public void TheEverydayWindPassesThroughTheLeeOnce()
    {
        var far = IslandPlan.Home(1).village + new Vector2(90000f, 30000f);
        OnceThroughTheLee("the everyday wind", InTheLee(Here(PaceSettings.Default, far, 20000.0, Fair, 11f)), 1f);
        var breezy = Here(PaceSettings.Default, OffTheDock, 20000.0, Fair);
        Assert.Greater(LandAndSeaBreeze.ShareIn(breezy.ownWind, 0f, breezy.breeze, breezy.still), 0.1f, "an afternoon off the dock has a sea breeze in it");
        Assert.AreEqual(1f - LandAndSeaBreeze.ShareIn(breezy.ownWind, 0f, breezy.breeze, breezy.still), breezy.Shadowed, 1e-5f, "and that part of it has no shadow");
    }

    [Test]
    public void AFrontsWindPassesThroughTheLeeOnceThoughASeaBreezeBlewBefore()
    {
        var front = Fair;
        front.blow = 1f;
        front.blowSize = 0.75f;
        front.blowToward = new Vector2(0.6f, -0.8f);
        var n = Here(PaceSettings.Default, OffTheDock, 20000.0, front);
        Assert.Greater(LandAndSeaBreeze.ShareIn(n.ownWind, 0f, n.breeze, n.still), 0.1f);
        OnceThroughTheLee("a front's squall over a sea breeze", InTheLee(n), 12f);
        Assert.Greater(Vector2.Dot(n.sea.windToward.normalized, front.blowToward), 0.99f, "the lee lies down the front's own wind");
        float was = 0f;
        for (float blow = 0f; blow <= 1f; blow += 0.05f)
        {
            front.blow = blow;
            float now = Here(PaceSettings.Default, OffTheDock, 20000.0, front).Shadowed;
            Assert.GreaterOrEqual(now, was - 1e-4f, "it comes in with the front and never jumps");
            if (blow > 0f) Assert.Less(now - was, 0.2f);
            was = now;
        }
    }

    [Test]
    public void AStormsWindPassesThroughTheLeeOnce()
    {
        var storm = new WeatherCells.Local { humidity = 1f, storm = 1f, overcast = 1f, tops = 1f, rainSheet = 1f, size = 0.8f };
        OnceThroughTheLee("a storm off the dock", InTheLee(Here(PaceSettings.Default, OffTheDock, 20000.0, storm)), 14f);
    }

    [Test]
    public void TheGreatStormsWindsPassThroughTheLeeOnceAndNoSeaBreezeBlowsInItsEye()
    {
        var pace = RuiningStorm.Begin(PaceSettings.Default, 5000.0);
        var village = RuiningStorm.Village(1);
        double overhead = RuiningStorm.OverheadAt(pace);
        var shape = StormShape.Default;
        OnceThroughTheLee("the great storm's first wind", InTheLee(Here(pace, village, overhead + 0.5 * shape.EyeFrom, null)), 14f);
        OnceThroughTheLee("the great storm's second wind", InTheLee(Here(pace, village, overhead + 0.5 * (shape.Middle + shape.Over) + 60.0, null)), 10f);
        for (double t = 60.0; t < shape.Over - 60f; t += 10.0)
        {
            var n = Here(pace, village, overhead + t, null);
            if (RuiningStorm.HoldsAt(village, n.systems.ruin) < 0.5f) continue;
            Assert.AreEqual(1f, n.Shadowed, 0f, $"{t:0} s in");
            Assert.AreEqual(n.ownWind, n.wind, $"no breeze of the land's in it, {t:0} s in");
        }
    }

    [Test]
    public void NothingInTheGameAsksForTheLeeTwice()
    {
        string scripts = Path.Combine(IslandsKeptInTheCore.Root(), "unity", "Assets", "Boat", "Scripts");
        foreach (string file in Directory.GetFiles(scripts, "*.cs", SearchOption.AllDirectories))
        {
            string before = "";
            foreach (string line in File.ReadAllLines(file))
            {
                var kept = Regex.Match(before, @"(\w+) = .*\.WindAt\(");
                bool twice = line.Contains(".WindAt(") && line.Contains(".Gust(") || kept.Success && Regex.IsMatch(line, $@"\.Gust\(.*\b{kept.Groups[1].Value}\b");
                if (!line.Contains("class ") && twice) Assert.Fail($"{Path.GetFileName(file)}: {line.Trim()}: WindAt has the gust and the lee in it already");
                before = line;
            }
        }
        string sky = File.ReadAllText(Path.Combine(scripts, "Sky", "Sky.cs"));
        StringAssert.Contains("LandAndSeaBreeze.Blow(OwnWindHere, RuiningStorm.Hushes(Here.storm, at, systems.ruin), BreezeHere, still)", sky, "the sky in play blows as WeatherHereNow and WeatherAhead do");
        StringAssert.Contains("shadowedShare = now.Shadowed;", File.ReadAllText(Path.Combine(scripts, "Sea", "SeaWeatherFelt.cs")));
    }

    [Test]
    public void EverybodyHasItSoTheSeaIsCompiledOneWay()
    {
        string shaders = Path.Combine(IslandsKeptInTheCore.Root(), "unity", "Assets", "Boat", "Scripts", "Sea", "Shaders");
        foreach (string file in new[] { "Sea.shader", "SeaFoam.compute", "WetSand.compute" })
        {
            string text = File.ReadAllText(Path.Combine(shaders, file));
            StringAssert.DoesNotContain("SEA_LEE", text, file);
            StringAssert.Contains("#include \"SeaWaves.hlsl\"", text, file);
        }
        string lee = File.ReadAllText(Path.Combine(shaders, "SeaLee.hlsl"));
        StringAssert.Contains("if (_SeaWindLee.x < 0.5) return float3(1.0, 0.0, 0.0);", lee, "with no hill it answers at once");
        StringAssert.DoesNotContain("defined(", lee);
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
