// The wind at a place (experiments #1183 and #1295, PlaceWind): off unless -wind-shadow or -calm-discs, and with nothing near it is the weather's wind times its gust bit for bit; a lee is the wind's shadow's own; a calm disc takes the wind away inside its edge and, from inside one, the wind beyond it is the open wind; what a disc takes at a place is the calm the weather gives a crew there; the drawn water, worked out here from the packed numbers by the shader's own steps (Drawn, Shaders/PlaceWind.hlsl), blows as hard as the sails feel; the shader names every number the sea hands it. Not run beside others: they turn the discs on.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class PlaceWindTests
{
    const int Seed = 1;
    const float DeadAir = 1f;
    static readonly float[] Gusts = { 0.6f, 0.8f, 1f, 1.17f, 1.4f };

    [TearDown]
    public void Off()
    {
        CalmDiscs.On = false;
        CalmDiscs.Held = null;
    }

    static SeaWeather Blowing(float strength, float toward = 0f)
    {
        var w = SeaWeather.OfWind(strength);
        w.windToward = new Vector2(Mathf.Sin(toward * Mathf.Deg2Rad), Mathf.Cos(toward * Mathf.Deg2Rad));
        return w;
    }

    static WindShadow.Island[] TwoIslands => new[]
    {
        new WindShadow.Island { centre = new Vector2(0f, 0f), along = new Vector2(0.8f, 0.6f), length = 900f, width = 500f, height = 300f },
        new WindShadow.Island { centre = new Vector2(1500f, 900f), along = new Vector2(1f, 0f), length = 200f, width = 120f, height = 60f },
    };

    static IEnumerable<Vector2> Places(float reach, int n)
    {
        for (int i = 0; i < n; i++) yield return new Vector2(Mathf.Repeat(i * 0.6180340f, 1f) * 2f - 1f, Mathf.Repeat(i * 0.7548777f, 1f) * 2f - 1f) * reach;
    }

    [Test]
    public void OffUnlessAsked()
    {
        Assert.IsFalse(PlaceWind.On);
        CalmDiscs.On = true;
        Assert.IsTrue(PlaceWind.On);
    }

    [Test]
    public void WithNothingNearItIsTheWeathersWindBitForBit()
    {
        var place = new PlaceWind();
        foreach (float strength in new[] { 0f, 0.4f, 1f, 2.3f, 4f })
            foreach (float gust in Gusts)
                foreach (var xz in Places(9000f, 40))
                {
                    var w = Blowing(strength, 37f);
                    Assert.AreEqual(w.Wind * gust, place.WindAt(w, gust, new Vector3(xz.x, 1f, xz.y)));
                }
        var way = place.Facing(Blowing(2f));
        Assert.AreEqual(0f, way.z + way.w, "the shader leaves it out while nothing is near");
    }

    [Test]
    public void ALeeIsTheWindsShadowsOwn()
    {
        var place = new PlaceWind();
        place.shadow.Set(TwoIslands);
        int inTheLee = 0;
        foreach (float toward in new[] { 0f, 65f, 200f })
        {
            var w = Blowing(3f, toward);
            foreach (var xz in Places(8000f, 400))
            {
                var at = new Vector3(xz.x, 0f, xz.y);
                var felt = place.WindAt(w, 1.1f, at);
                Assert.Less((felt - place.shadow.WindAt(w.Wind, 1.1f, at)).magnitude, 1e-3f);
                if (felt.magnitude < 0.5f * w.WindSpeed) inTheLee++;
            }
        }
        Assert.Greater(inTheLee, 20);
    }

    [Test]
    public void AHeldDiscStandsItsNearEdgeOffTheEyeAndIsDeadInside()
    {
        var eye = new Vector2(700f, -300f);
        var held = CalmDiscs.HeldOff(eye, 1f, 90f, 5f);
        Assert.AreEqual(1000f, (held.born - eye).magnitude - held.radius, 1e-2f);
        Assert.AreEqual(eye.y, held.born.y, 1e-2f);
        var place = new PlaceWind();
        var w = Blowing(2f, 20f);
        place.Hold(held, w);
        Vector3 At(float out_) => new Vector3(eye.x + out_, 0f, eye.y);
        Assert.AreEqual(w.Wind * 1.2f, place.WindAt(w, 1.2f, At(0f)), "at the eye, outside it, the wind is the weather's bit for bit");
        Assert.AreEqual(0f, place.WindAt(w, 1.2f, At(1000f + held.radius)).magnitude, "in its middle there is none");
        Assert.AreEqual(0.5f * w.WindSpeed, place.WindAt(w, 1f, At(1000f)).magnitude, 1e-2f, "at its edge, half");
        Assert.AreEqual(0f, place.WindAt(w, 1f, At(1000f + CalmDiscs.Edge)).magnitude, 1e-2f);
        Assert.AreEqual(w.WindSpeed, place.WindAt(w, 1f, At(1000f - CalmDiscs.Edge)).magnitude, 1e-2f);
        place.Hold(null, w);
        Assert.AreEqual(0, place.discCount, "let go");
        Assert.AreEqual(w.Wind, place.WindAt(w, 1f, At(1000f + held.radius)));
    }

    struct Water
    {
        public float wind, calm, white;
    }

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static Water Drawn(PlaceWind place, SeaWeather weather, float gust, Vector2 xz)
    {
        Vector4 way = place.Facing(weather), shape = PlaceWind.LeeShape, edges = PlaceWind.LeeEdge, calm = place.CalmShape;
        float share = 1f, edge = 0f, kept = 1f, here = weather.WindSpeed;
        for (int i = 0; i < (int)way.z; i++)
        {
            var lee = place.lees[i];
            var d = new Vector2(xz.x - lee.x, xz.y - lee.y);
            float heights = (d.x * way.x + d.y * way.y) / lee.z;
            float along = Smooth(0f, shape.x, heights) * (1f - Smooth(shape.y, shape.z, heights));
            float aside = Mathf.Abs(d.y * way.x - d.x * way.y);
            float soft = Mathf.Max(edges.x * lee.w, 1f);
            float inside = 1f - Smooth(lee.w - soft, lee.w + soft, aside);
            share = Mathf.Min(share, 1f - shape.w * along * inside);
            edge = Mathf.Max(edge, 4f * inside * (1f - inside) * along);
        }
        for (int i = 0; i < (int)way.w; i++)
        {
            var disc = place.discs[i];
            float inside = 1f - Smooth(disc.z - calm.w, disc.z + calm.w, new Vector2(xz.x - disc.x, xz.y - disc.y).magnitude);
            kept *= 1f - inside * disc.w;
        }
        float swung = Mathf.Clamp(1f + (gust - 1f) * (1f + edges.y * edge), edges.z, edges.w);
        float ratio = Mathf.Max(here + calm.x * (kept - calm.y), calm.z) / here;
        return new Water { wind = here * share * swung * ratio, calm = Mathf.Clamp01(1f - kept), white = Mathf.Pow(share, 3.41f) };
    }

    static void DrawnAsFelt(PlaceWind place, SeaWeather w, IEnumerable<Vector2> places, out int leeward, out int still)
    {
        leeward = still = 0;
        foreach (var xz in places)
            foreach (float gust in Gusts)
            {
                float felt = place.WindAt(w, gust, new Vector3(xz.x, 0f, xz.y)).magnitude;
                var water = Drawn(place, w, gust, xz);
                if (place.Speed(w.FeltSpeed, place.Kept(xz), 0f) >= DeadAir) Assert.AreEqual(felt, water.wind, 2e-3f * w.WindSpeed, $"at {xz}, gust {gust}");
                else
                {
                    Assert.LessOrEqual(water.wind, DeadAir * WindGusts.MostOfTheWind + 1e-3f, "where the air is dead the water takes level 0's wind");
                    Assert.Greater(water.calm, 0.5f);
                    still++;
                }
                if (water.white < 0.1f) leeward++;
            }
    }

    [Test]
    public void TheWaterDrawnBlowsAsHardAsTheSailsFeel()
    {
        foreach (float strength in new[] { 1f, 2f, 3f, 4f })
            foreach (float toward in new[] { 0f, 118f, 250f })
            {
                var w = Blowing(strength, toward);
                var place = new PlaceWind();
                place.shadow.Set(TwoIslands);
                place.Hold(CalmDiscs.HeldOff(new Vector2(-2500f, 1500f), 0.2f, 40f, 3f), w);
                DrawnAsFelt(place, w, Places(7000f, 700), out int leeward, out int still);
                Assert.Greater(leeward, 0, "some of them in a lee");
                Assert.Greater(still, 0, "some of them in the dead air");
            }
    }

    static WeatherHereNow HereNow(Vector2 at, double world, WeatherHere.FirstBreeze breeze, bool calms = true)
    {
        var pace = PaceSettings.Default;
        if (!calms) pace[Calm.CalmDays] = 0f;
        return WeatherHereNow.Of(new WeatherHereNow.Asked
        {
            seed = Seed, at = at, world = world, weather = pace.Weather(world), hour = pace.HourAt(world, 0f, at), latitude = Sky.DefaultLatitude, drift = 1f, pace = pace,
            drivesSea = true, seaBefore = SeaWeather.Default, firstBreeze = breeze, sunThroughCloud = 1f,
        });
    }

    static readonly WeatherHere.FirstBreeze Landed = new() { until = double.NegativeInfinity, gustStrikes = double.NaN };

    static List<(CalmDiscs.Disc disc, double world, Vector2 middle)> InPlay(int most)
    {
        CalmDiscs.On = true;
        var pace = PaceSettings.Default;
        var near = new List<CalmDiscs.Disc>();
        var seen = new HashSet<double>();
        var all = new List<(CalmDiscs.Disc, double, Vector2)>();
        double from = Storms.QuietSeconds(pace);
        for (double t = from; t < from + 20 * pace.DaySeconds && all.Count < most; t += 600.0)
        {
            CalmDiscs.Near(Seed, Storms.Clock(pace.Weather(t), pace), pace, World.HomeCentre, 40000f, near);
            foreach (var d in near)
            {
                if (!seen.Add(d.start)) continue;
                double world = (d.start + 0.4 * d.lasts) * pace.weatherPace;
                while (pace.Weather(world) > (d.start + 0.4 * d.lasts) * pace.weatherPace) world -= 60.0;
                var middle = d.At(Storms.Clock(pace.Weather(world), pace));
                var s = new WeatherCells.Systems();
                WeatherCells.Now(Seed, pace.Weather(world), pace, middle, s);
                WeatherCells.Wind(Seed, middle, s, out _, out float calm);
                if (calm > 0.99f) all.Add((d, world, middle));
            }
        }
        return all;
    }

    [Test]
    public void WhatADiscTakesAtAPlaceIsTheCalmTheWeatherGivesACrewThere()
    {
        var discs = InPlay(6);
        Assert.Greater(discs.Count, 2, "discs whose air is dead");
        int judged = 0;
        foreach (var (d, world, middle) in discs)
        {
            var eye = middle + new Vector2(0.6f, 0.8f) * (d.radius + 2000f);
            var now = HereNow(eye, world, Landed);
            var place = new PlaceWind();
            place.FindDiscs(now, PaceSettings.Default);
            Assert.Greater(place.discCount, 0, "seen from 2 km off its edge");
            Assert.AreEqual(1f - now.calm, place.mine, 0.1f, "what the eye's own place keeps");
            for (float off = -1.2f; off <= 1.2f; off += 0.05f)
            {
                var at = middle + new Vector2(0.6f, 0.8f) * (d.radius + off * 1000f);
                WeatherCells.Wind(Seed, at, now.systems, out _, out float calm);
                Assert.AreEqual(calm, 1f - place.Kept(World.InScene(at)), 0.1f, $"{off:0.00} km past the edge of a disc {d.radius:0} m in radius at {world:0} s");
                judged++;
            }
        }
        TestContext.Out?.WriteLine($"{judged} places across the edges of {discs.Count} discs");
    }

    [Test]
    public void LookingForDiscsPlansNoFog()
    {
        CalmDiscs.On = true;
        var pace = PaceSettings.Default;
        var near = new List<CalmDiscs.Disc>();
        var seen = new HashSet<double>();
        var neverLookedAt = World.HomeCentre + new Vector2(90000f, 0f);
        double from = Storms.QuietSeconds(pace);
        int judged = 0;
        for (double t = from; t < from + 20 * pace.DaySeconds && judged < 3; t += 600.0)
        {
            double clock = Storms.Clock(pace.Weather(t), pace);
            CalmDiscs.Near(Seed, clock, pace, neverLookedAt, 40000f, near);
            foreach (var d in near)
            {
                if (clock < d.start || clock > d.start + d.lasts || !seen.Add(d.start)) continue;
                var now = HereNow(d.At(clock) + new Vector2(0.6f, 0.8f) * (d.radius + 8000f), t, Landed);
                var place = new PlaceWind();
                int before = Fog.PlansFoundOnThisThread;
                place.FindDiscs(now, pace);
                if (place.discCount == 0) continue;
                Assert.AreEqual(before, Fog.PlansFoundOnThisThread, "a disc 8 km off, over sea nobody has looked at: a fog bank's plan there takes tens of ms");
                judged++;
            }
        }
        Assert.Greater(judged, 2);
    }

    [Test]
    public void FromInsideADiscTheWindBeyondItIsTheOpenWind()
    {
        int judged = 0;
        foreach (var (d, world, middle) in InPlay(6))
        {
            var now = HereNow(middle, world, Landed);
            Assert.Less(now.sea.Wind.magnitude, 0.2f, "the sail feels none in the middle");
            var place = new PlaceWind();
            place.FindDiscs(now, PaceSettings.Default);
            Assert.AreEqual(now.sea.Wind, place.WindAt(now.sea, 1f, new Vector3(middle.x, 0f, middle.y)), "at the eye the wind is the weather's bit for bit");
            float open = HereNow(middle, world, Landed, calms: false).sea.WindSpeed;
            Assert.AreEqual(open, place.open, 1e-3f, "the wind the weather would blow here with no calm");
            var beyond = middle + new Vector2(-0.8f, 0.6f) * (d.radius + 3f * CalmDiscs.Edge);
            if (place.Kept(beyond) < 1f) continue;
            Assert.AreEqual(open, place.WindAt(now.sea, 1f, new Vector3(beyond.x, 0f, beyond.y)).magnitude, 0.2f, "and it blows past the edge");
            judged++;
        }
        Assert.Greater(judged, 3);
    }

    [Test]
    public void NoneInAHeldSkyNorWhileTheStartingWindBlows()
    {
        var (d, world, middle) = InPlay(1)[0];
        var place = new PlaceWind();
        var now = HereNow(middle, world, Landed);
        place.FindDiscs(now, PaceSettings.Default);
        Assert.Greater(place.discCount, 0);
        var starting = new WeatherHere.FirstBreeze { toward = Vector2.up, strength = 1.6f, until = double.PositiveInfinity, gustStrikes = double.NaN };
        place.FindDiscs(HereNow(middle, world, starting), PaceSettings.Default);
        Assert.AreEqual(0, place.discCount, "the starting wind wins");
        place.FindDiscs(now, PaceSettings.Default);
        now.drivesSea = false;
        place.FindDiscs(now, PaceSettings.Default);
        Assert.AreEqual(0, place.discCount, "the wind set by hand");
        Assert.AreEqual(0f, PlaceWind.Shown(starting, world));
        Assert.AreEqual(1f, PlaceWind.Shown(Landed, world));
        starting.until = world - 0.5 * WeatherHere.BreezeFades;
        Assert.AreEqual(0.5f, PlaceWind.Shown(starting, world), 1e-4f);
    }

    static string Read(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat"))) d = d.Parent;
        Assert.That(d, Is.Not.Null, "the repo's root");
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", "Sea", file));
    }

    [Test]
    public void TheShaderNamesEveryNumberTheSeaHandsIt()
    {
        string handed = Read("PlaceWindDrawn.cs"), shader = Read("Shaders/PlaceWind.hlsl"), sea = Read("Shaders/Sea.shader");
        var given = Regex.Matches(handed, "PropertyToID\\(\"(\\w+)\"\\)").Select(m => m.Groups[1].Value).OrderBy(n => n).ToArray();
        var read = Regex.Matches(shader, "^float4 (_\\w+)", RegexOptions.Multiline).Select(m => m.Groups[1].Value).OrderBy(n => n).ToArray();
        Assert.That(given, Has.Length.EqualTo(6));
        Assert.That(read, Is.EqualTo(given));
        int most = int.Parse(Regex.Match(shader, "#define PLACES_MOST (\\d+)").Groups[1].Value);
        Assert.AreEqual(most, WindShadow.MostIslands);
        Assert.AreEqual(most, PlaceWind.MostDiscs);
        StringAssert.Contains("#include \"PlaceWind.hlsl\"", sea);
        Assert.AreEqual(1, Regex.Matches(sea, "\\bPlaceWind\\(").Count, "asked in one place");
        StringAssert.Contains("[branch] if (_SeaPlaceWay.z + _SeaPlaceWay.w > 0.0) whiteLeft = PlaceWind(", sea, "and only while a lee or a disc is near");
    }
}
