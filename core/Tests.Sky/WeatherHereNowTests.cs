// The weather here and now (R09) against what the sky pushes today: five of the bench's views made in the core as FrameMeter sets them (BenchViews' weather, kept here as it has them) give the weather lines the bench drew on the PC on 2026-11-22 (unity/Builds/lines-1.weather.txt, the three runs behind tools/measure/bench-lines.txt alike), and the wind, sea and gust it carries are Sky.Feel's and Sky.Gust's own sums bit for bit.
using NUnit.Framework;
using UnityEngine;

public class WeatherHereNowTests
{
    const int Seed = 1;
    static readonly WeatherCells.Local Fair = new() { humidity = 0.4f };
    static readonly WeatherCells.Local Deck = new() { humidity = 0.9f, overcast = 0.6f, stratus = 0.7f };
    static readonly WeatherCells.Local GreyVeil = new() { humidity = 0.94f, overcast = 0.53f, high = 1f, mid = 1f, cirrus = 0.8f, rainSheet = 0.23f };
    static readonly WeatherCells.Local HighVeil = new() { humidity = 0.72f, overcast = 0.26f, high = 1f, mid = 0.14f, cirrus = 1f };
    static readonly WeatherCells.Local StormSky = new() { humidity = 1f, storm = 1f, overcast = 1f, tops = 1f, high = 0.6f, mid = 0.8f, rainSheet = 1f, stratus = 0.6f, cirrus = 0.5f, size = 1f };
    static readonly Vector2 StormAt = new(2600f, -2600f);

    struct View
    {
        public string name;
        public double clock;
        public Vector2 at;
        public WeatherCells.Local sky;
        public bool overhead;
        public float stormKm, stormBearing, stormSize;
        public float wind, swell, fog;
        public Vector2 toward;
        public string drew;
    }

    static readonly View[] Views =
    {
        new() { name = "fair-sea", clock = 2400, sky = Fair, wind = 2f, swell = 0.6f, toward = new Vector2(0.8f, 0.6f),
            drew = "wind 2.00 gusts 0.15 swell 0.6 m; cloud 0.40 deck 0.00 tops 0.00 veils 0.00/0.00 stratus 0.00 cirrus 0.00 rain 0.00 storm overhead 0.00; no storm within 60 km" },
        new() { name = "deck", clock = 1100, sky = Deck, wind = 2f, swell = 0.6f, toward = new Vector2(0.8f, 0.6f),
            drew = "wind 2.00 gusts 0.15 swell 0.6 m; cloud 0.90 deck 0.60 tops 0.00 veils 0.00/0.00 stratus 0.70 cirrus 0.00 rain 0.00 storm overhead 0.00; no storm within 60 km" },
        new() { name = "storm-far", clock = 660, sky = GreyVeil, stormKm = 28f, stormBearing = 321f, stormSize = 0.75f, wind = 2f, swell = 0.6f, toward = new Vector2(0.8f, 0.6f),
            drew = "wind 2.00 gusts 0.21 swell 0.6 m; cloud 0.94 deck 0.53 tops 0.00 veils 1.00/1.00 stratus 0.00 cirrus 0.80 rain 0.23 storm overhead 0.00; nearest storm 28.9 km at 318 deg, built 1.00, size 0.75" },
        new() { name = "storm-near", clock = 660, at = new Vector2(-8000f, 12000f), sky = HighVeil, stormKm = 14f, stormBearing = 315f, stormSize = 0.75f, wind = 2f, swell = 0.6f, toward = new Vector2(0.8f, 0.6f),
            drew = "wind 2.00 gusts 0.15 swell 0.6 m; cloud 0.72 deck 0.26 tops 0.00 veils 1.00/0.14 stratus 0.00 cirrus 1.00 rain 0.00 storm overhead 0.00; nearest storm 14.8 km at 311 deg, built 1.00, size 0.75" },
        new() { name = "the-storm", clock = 660, at = StormAt, sky = StormSky, overhead = true, wind = 5.4f, swell = 6f, toward = new Vector2(-0.6f, -0.8f),
            drew = "wind 5.40 gusts 0.95 swell 6.0 m; cloud 1.00 deck 1.00 tops 1.00 veils 0.60/0.80 stratus 0.60 cirrus 0.50 rain 1.00 storm overhead 1.00; no storm within 60 km" },
        new() { name = "fog-sea", clock = 2400, sky = Fair, fog = 1f, wind = 2f, swell = 0.6f, toward = new Vector2(0.8f, 0.6f),
            drew = "wind 2.00 gusts 0.15 swell 0.6 m; cloud 0.40 deck 0.00 tops 0.00 veils 0.00/0.00 stratus 0.00 cirrus 0.00 rain 0.00 storm overhead 0.00; no storm within 60 km; fog 1.00, seen 40 m" },
    };

    static WeatherHereNow.Asked AsTheBenchSetsIt(View v)
    {
        var pace = PaceSettings.Default;
        var sky = v.sky;
        var eye = v.at;
        return new WeatherHereNow.Asked
        {
            seed = Seed,
            at = eye,
            world = v.clock + 10.0,
            weather = pace.Weather(v.clock + 10.0),
            hour = 15.5f,
            latitude = Sky.DefaultLatitude,
            drift = 1f,
            pace = pace,
            force = v.overhead ? sky : null,
            held = (at, into) =>
            {
                WeatherCells.Hold(Seed, at, v.overhead ? default : sky, into);
                if (v.stormKm > 0f)
                {
                    float b = v.stormBearing * Mathf.Deg2Rad;
                    Storms.Hold(Seed, eye + new Vector2(Mathf.Sin(b), Mathf.Cos(b)) * (v.stormKm * 1000f), v.stormSize, into);
                }
            },
            heldFog = v.fog > 0f ? new Fog.Amounts { fog = v.fog } : null,
            drivesSea = false,
            seaBefore = new SeaWeather
            {
                windStrength = v.wind,
                gusts = Mathf.Clamp01(0.15f + 0.55f * sky.storm + 0.25f * sky.rainSheet),
                windToward = v.toward,
                swellHeight = v.swell,
                swellLength = 90f,
                swellToward = new Vector2(1f, -0.2f),
            },
            firstBreeze = new WeatherHere.FirstBreeze { until = double.NegativeInfinity, gustStrikes = double.NaN },
            skyLight = new WeatherHereNow.SkyLight { horizon = new Vector3(0.6f, 0.7f, 0.8f), adapt = 1f },
            sunThroughCloud = 1f,
        };
    }

    [Test]
    public void TheBenchsViewsDrawTheirKeptLines()
    {
        foreach (var v in Views)
        {
            var now = WeatherHereNow.Of(AsTheBenchSetsIt(v));
            TestContext.Out?.WriteLine($"{v.name}: {now.Line()}");
            Assert.That(now.Line(), Is.EqualTo(v.drew), v.name);
        }
    }

    [Test]
    public void TheBenchHoldsTheSeaAsItIsGiven()
    {
        foreach (var v in Views)
        {
            var asked = AsTheBenchSetsIt(v);
            var now = WeatherHereNow.Of(asked);
            Assert.That(now.sea.windStrength, Is.EqualTo(asked.seaBefore.windStrength), v.name);
            Assert.That(now.sea.windToward, Is.EqualTo(asked.seaBefore.windToward), v.name);
            Assert.That(now.sea.seaBelow, Is.EqualTo(0f), v.name);
        }
    }

    static WeatherHereNow.Asked InPlay(Vector2 at, double world, WeatherHere.FirstBreeze breeze)
    {
        var pace = PaceSettings.Default;
        return new WeatherHereNow.Asked
        {
            seed = Seed,
            at = at,
            world = world,
            weather = pace.Weather(world),
            hour = 15.5f,
            latitude = Sky.DefaultLatitude,
            drift = 1f,
            pace = pace,
            drivesSea = true,
            seaBefore = new SeaWeather { windStrength = 1f, windToward = Vector2.up, swellHeight = 0.5f, swellLength = 80f, swellToward = Vector2.right },
            firstBreeze = breeze,
            skyLight = new WeatherHereNow.SkyLight { horizon = new Vector3(0.6f, 0.7f, 0.8f), adapt = 1f },
            sunThroughCloud = 1f,
        };
    }

    static readonly Vector2[] Places = { new(159f, 325f), new(532f, 857f), new(23959f, 55403f), new(52122f, -20178f), new(-30000f, 8000f) };
    static readonly double[] Times = { 30.0, 2400.0, 9000.0, 31000.0 };

    [Test]
    public void TheSeaIsSkyFeelsOwnSum()
    {
        var pace = PaceSettings.Default;
        var none = new WeatherHere.FirstBreeze { until = double.NegativeInfinity, gustStrikes = double.NaN };
        foreach (var at in Places)
            foreach (double t in Times)
            {
                var asked = InPlay(at, t, none);
                var now = WeatherHereNow.Of(asked);
                double weather = pace.Weather(t);
                var s = new WeatherCells.Systems();
                WeatherCells.Now(Seed, weather, at, s);
                var steer = WeatherCells.Steering(Seed) * 8f;
                var here = WeatherCells.At(Seed, at, new Vector2((float)(steer.x * weather), (float)(steer.y * weather)), s);
                var own = WeatherCells.Wind(Seed, at, s, out float still, out _);
                var wind = LandAndSeaBreeze.Blow(own, here.storm, LandAndSeaBreeze.At(Seed, at, 15.5f, pace, here.overcast), still);
                var felt = WeatherHere.Breeze(WeatherHere.Felt(asked.seaBefore, wind, here, still, Seed, weather, pace), t, none);
                Assert.That(now.sea, Is.EqualTo(felt), $"{at} at {t}");
                Assert.That(now.sky, Is.EqualTo(here), $"{at} at {t}");
                Assert.That(now.wind, Is.EqualTo(wind), $"{at} at {t}");
                Assert.That(now.fog.bank, Is.EqualTo(Fog.At(Seed, at, weather, pace)), $"{at} at {t}");
                Assert.That(now.WeatherAt(at + new Vector2(3000f, -2000f)), Is.EqualTo(WeatherCells.At(Seed, at + new Vector2(3000f, -2000f), now.drift, s)), $"{at} at {t}");
            }
    }

    [Test]
    public void TheFirstBreezeAndItsGustAreSkyGustsOwn()
    {
        var breeze = new WeatherHere.FirstBreeze { toward = new Vector2(0.6f, 0.8f), strength = 1.6f, until = 400.0, gustStrikes = 200.0, gustStrength = 5f, gustLeaves = 1f };
        var place = new Vector2(346f, 591f);
        foreach (double t in new[] { 100.0, 199.0, 201.0, 205.0, 230.0, 400.0, 450.0, 600.0 })
        {
            var asked = InPlay(place, t, breeze);
            var now = WeatherHereNow.Of(asked);
            Assert.That(now.sea, Is.EqualTo(WeatherHere.Breeze(now.own, t, breeze)), $"at {t}");
            double since = t - breeze.gustStrikes;
            float coming = since < -StartingWind.Warns ? 0f : since < 0.0 ? (float)((since + StartingWind.Warns) / StartingWind.Warns)
                : since < StartingWind.Holds ? 1f : Mathf.Clamp01(1f - (float)(since - StartingWind.Holds) / StartingWind.Rises);
            Assert.That(now.gustComing, Is.EqualTo(coming), $"at {t}");
            Assert.That(now.gustWarning, Is.EqualTo(t >= breeze.gustStrikes - StartingWind.Warns && t < breeze.gustStrikes), $"at {t}");
        }
        var calm = WeatherHereNow.Of(InPlay(place, 100.0, new WeatherHere.FirstBreeze { until = double.NegativeInfinity, gustStrikes = double.NaN }));
        Assert.That(calm.gustComing, Is.EqualTo(0f));
        Assert.That(calm.squall.at, Is.EqualTo(Vector4.zero));
        Assert.That(calm.squall.way, Is.EqualTo(new Vector4(0f, 1f, WeatherHereNow.GustWide, WeatherHereNow.GustRuns * StartingWind.Holds)));
    }

    [Test]
    public void TheLightAndTheAirFollowTheWeather()
    {
        var fair = WeatherHereNow.Of(AsTheBenchSetsIt(Views[0]));
        var storm = WeatherHereNow.Of(AsTheBenchSetsIt(Views[4]));
        var fog = WeatherHereNow.Of(AsTheBenchSetsIt(Views[5]));
        Assert.That(fair.light.underCloud, Is.EqualTo(1f));
        Assert.That(storm.light.underCloud, Is.LessThan(0.05f));
        Assert.That(fair.light.night, Is.EqualTo(0f));
        Assert.That(fair.fog.look, Is.EqualTo(0f));
        Assert.That(fair.light.throughFog, Is.EqualTo(1f));
        Assert.That(fog.fog.look, Is.EqualTo(1f));
        Assert.That(fog.light.throughFog, Is.LessThan(fair.light.throughFog));
        Assert.That(storm.cloudLook.murk, Is.GreaterThan(0.9f));
        Assert.That(storm.air.weather, Is.GreaterThan(fair.air.weather));
        var night = AsTheBenchSetsIt(Views[0]);
        night.hour = 22f;
        Assert.That(WeatherHereNow.Of(night).light.night, Is.EqualTo(1f));
    }
}
