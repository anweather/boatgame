// WeatherHere against Sky's own code before B172, kept here word for word (Old): the felt and sea strengths, the sea's weather for a wind, the first breeze and its gust, the weather a while ago, the readout's words, the weather set by hand, the breeze's log line, bit for bit at places and times round the world of seed 1, storms among them; and the first breeze as QuickRun blows its own wind on the first trip.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class WeatherHereTests
{
    const int Seed = 1;
    const double TourClock = 31.0;

    static class Old
    {
        public static float FeltStrength(Vector2 wind, WeatherCells.Local h, float calm = 0f) => Strength(wind, h, calm, StormWind(h.size));

        public static float SeaStrength(Vector2 wind, WeatherCells.Local h, float calm = 0f) => Strength(wind, h, calm, StormSeaWind(h.size));

        static float Strength(Vector2 wind, WeatherCells.Local h, float calm, float storm)
        {
            float own = WeatherCells.Strength(wind.magnitude);
            return Mathf.Clamp(Mathf.Lerp(own, Mathf.Max(own, storm), Mathf.SmoothStep(0f, 1f, h.storm / 0.75f)), 0.5f * (1f - calm), SeaWeather.MaxStrength);
        }

        static readonly float[] StormSizes = { 0f, 1f / 3f, 0.55f, 0.75f, 0.8f, 1f }, StormWinds = { 2.6f, 3f, 3.8f, 5.05f, 5.5f, 5.9f },
            StormSeaWinds = { 2.6f, 3f, 3.8f, 5.05f, 5.05f, 5.83f };

        public static float StormWind(float size) => BySize(StormWinds, size);

        public static float StormSeaWind(float size) => BySize(StormSeaWinds, size);

        static float BySize(float[] winds, float size)
        {
            size = Mathf.Clamp01(size);
            for (int i = 1; i < StormSizes.Length; i++)
                if (size <= StormSizes[i]) return Mathf.Lerp(winds[i - 1], winds[i], (size - StormSizes[i - 1]) / (StormSizes[i] - StormSizes[i - 1]));
            return winds[winds.Length - 1];
        }

        public static SeaWeather Felt(SeaWeather w, Vector2 wind, WeatherCells.Local h, float calm, int seed, double weather)
        {
            w = SeaWaves.WithFarSwell(w, seed, weather, Pace.Settings[Storms.SwellStrength]);
            w.windStrength = FeltStrength(wind, h, calm);
            w.seaBelow = w.windStrength - SeaStrength(wind, h, calm);
            w.still = calm;
            w.gusts = Mathf.Clamp01(0.15f + 0.55f * h.storm + 0.25f * h.rainSheet);
            if (wind.sqrMagnitude > 0.01f) w.windToward = wind.normalized;
            return w;
        }

        public sealed class Sky
        {
            public const float BreezeFades = 90f;
            public int seed = Seed;
            public float drift = 1.0f;
            public WeatherCells.Local? force;
            public Action<Vector2, WeatherCells.Systems> held;
            public Vector2 breezeToward;
            public float breezeStrength;
            public double breezeUntil = double.NegativeInfinity;
            public double gustStrikes = double.NaN;
            public float gustStrength, gustLeaves = 1f;
            public Vector2 placeHere;
            public SeaWeather seaWeather;
            public readonly WeatherCells.Systems pastSystems = new WeatherCells.Systems();

            float BreezeNow(double time, bool felt)
            {
                return StartingWind.Strength(time, gustStrikes, breezeStrength, gustStrength, gustLeaves, felt);
            }

            public SeaWeather Breeze(SeaWeather w, double time, bool felt = true)
            {
                if (breezeStrength <= 0f || breezeToward.sqrMagnitude < 0.01f) return w;
                double since = time - breezeUntil;
                if (since >= BreezeFades) return w;
                float k = since <= 0.0 ? 0f : Mathf.SmoothStep(0f, 1f, (float)(since / BreezeFades));
                var steady = breezeToward.normalized;
                float turn = Vector2.SignedAngle(steady, w.windToward) * k * Mathf.Deg2Rad;
                w.windToward = new Vector2(steady.x * Mathf.Cos(turn) - steady.y * Mathf.Sin(turn), steady.x * Mathf.Sin(turn) + steady.y * Mathf.Cos(turn));
                w.windStrength = Mathf.Lerp(BreezeNow(time, felt), w.windStrength, k);
                w.gusts = Mathf.Lerp(0.15f, w.gusts, k);
                w.still *= k;
                w.seaBelow *= k;
                return w;
            }

            public SeaWeather Past(double time)
            {
                var drifted = WeatherCells.Steering(seed) * 8f * drift;
                double weather = Pace.Weather(time);
                if (held != null) held(placeHere, pastSystems);
                else WeatherCells.Now(seed, weather, placeHere, pastSystems);
                if (force != null) pastSystems.weatherTime = double.NaN;
                var h = force ?? WeatherCells.At(seed, placeHere, new Vector2((float)(drifted.x * weather), (float)(drifted.y * weather)), pastSystems);
                var wind = WeatherCells.Wind(seed, placeHere, pastSystems, out float calm);
                return Breeze(Felt(seaWeather, wind, h, calm, seed, weather), time, false);
            }

            public WeatherHere.FirstBreeze FirstBreezeNow => new WeatherHere.FirstBreeze
            {
                toward = breezeToward,
                strength = breezeStrength,
                until = breezeUntil,
                gustStrikes = gustStrikes,
                gustStrength = gustStrength,
                gustLeaves = gustLeaves,
            };
        }

        public static string Summary(WeatherCells.Local h, Vector2? cam, WeatherCells.Systems systems, bool forced)
        {
            string near = NearestStorm(cam, systems, out float km);
            float warm = float.NaN, cold = float.NaN;
            if (!forced && cam != null) WeatherCells.Fronts(new Vector2(cam.Value.x, cam.Value.y), systems, out warm, out cold);
            if (h.storm > 0.5f) return "<color=#ff6655><b>storm</b></color>: rain, a gale";
            if (h.storm > 0.15f) return "<color=#ffcc55>a storm close by</color>";
            if (cold > -1500f && cold < 4000f) return "<color=#ffcc55>a cold front: a squall, the wind turning</color>";
            if (cold > 0f && cold < 15000f) return "a line of towers: a cold front coming";
            if (h.rainSheet > 0.4f) return "steady rain, the wind rising: a warm front";
            if (h.stratus > 0.8f) return "fog";
            if (h.stratus > 0.4f) return "low grey cloud, damp: behind a warm front";
            if (h.mid > 0.4f) return "a grey veil, the sun dim: rain soon";
            if (h.high > 0.4f) return "a milky veil, a halo round the sun: a front coming";
            if (h.cirrus > 0.4f) return "cirrus thickening: a front coming";
            if (cold < 0f && cold > -25000f && h.humidity < 0.6f) return "clear air behind a cold front";
            if (h.overcast > 0.4f) return "overcast";
            string sky = h.humidity < 0.25f ? "clear" : h.humidity >= 0.8f ? "a deck of cloud" : h.tops > 0.45f ? "towers building" : "fair-weather cumulus";
            return near != null ? $"{sky}; {near} {km:0} km off" : sky;
        }

        static string NearestStorm(Vector2? cam, WeatherCells.Systems systems, out float km)
        {
            km = 0f;
            if (cam == null) return null;
            var at = new Vector2(cam.Value.x, cam.Value.y);
            float best = float.MaxValue;
            Vector2 way = Vector2.zero;
            for (int i = 0; i < systems.cellCount; i++)
            {
                var c = systems.cells[i];
                if (!c.fate || c.intensity < 0.3f) continue;
                var d = c.at - at;
                if (d.magnitude < best)
                {
                    best = d.magnitude;
                    way = d;
                }
            }
            for (int i = 0; i < Storms.Count(systems); i++)
            {
                var site = systems.sites[i];
                if (site.towers < 0.3f) continue;
                var d = site.at - at;
                if (d.magnitude < best)
                {
                    best = d.magnitude;
                    way = d;
                }
            }
            if (best > 60000f) return null;
            km = best / 1000f;
            string[] names = { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };
            float bearing = Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);
            return $"storm clouds {names[Mathf.RoundToInt(bearing / 45f) % 8]}";
        }

        public const float ForcedHearts = 9000f;

        public static float ForcedHeart(Vector2 xz, int seed)
        {
            int ci = Mathf.FloorToInt(xz.x / ForcedHearts), cj = Mathf.FloorToInt(xz.y / ForcedHearts);
            float most = 0f;
            for (int b = cj - 1; b <= cj + 1; b++)
                for (int a = ci - 1; a <= ci + 1; a++)
                {
                    int cell = a * 7919 + b * 104729;
                    var heart = new Vector2((a + 0.2f + 0.6f * Seeded.Cell(seed, cell, 0, 951)) * ForcedHearts, (b + 0.2f + 0.6f * Seeded.Cell(seed, cell, 0, 952)) * ForcedHearts);
                    float wide = Mathf.Lerp(2600f, 4200f, Seeded.Cell(seed, cell, 0, 953));
                    float r = Mathf.Clamp01((xz - heart).magnitude / wide);
                    most = Mathf.Max(most, (1f - r * r) * (1f - r * r));
                }
            return most;
        }

        public static WeatherCells.Local ForcedAt(WeatherCells.Local f, Vector2 xz, int seed, Func<float, float, float> perlinNoise, out float rentX, out float rentY)
        {
            rentX = xz.x / 5200f + seed * 0.37f;
            rentY = xz.y / 5200f + 11.3f;
            float heart = ForcedHeart(xz, seed);
            float rent = perlinNoise(xz.x / 5200f + seed * 0.37f, xz.y / 5200f + 11.3f);
            f.tops *= heart;
            f.rainSheet *= Mathf.Lerp(0.25f, 1f, Mathf.Max(heart, Mathf.SmoothStep(0.35f, 0.75f, rent)));
            float thick = Mathf.Max(heart, Mathf.SmoothStep(0.3f, 0.7f, rent));
            f.overcast *= Mathf.Lerp(0.1f, 1f, thick);
            f.humidity *= Mathf.Lerp(0.55f, 1f, thick);
            f.stratus *= Mathf.Lerp(0.2f, 1f, rent);
            return f;
        }

        public static string BreezeLine(string what, double now, SeaWeather own, SeaWeather felt)
        {
            static float Bearing(Vector2 v) => Mathf.Repeat(Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg, 360f);
            return string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "BREEZE {0} at {1:0} s of the world's clock: the wind toward {2:0.0} deg at {3:0.000}; the weather's own toward {4:0.0} deg at {5:0.000}: {6:0.0} deg and {7:0.000} apart",
                what, now, Bearing(felt.windToward), felt.windStrength, Bearing(own.windToward), own.windStrength,
                Vector2.Angle(felt.windToward, own.windToward), Mathf.Abs(felt.windStrength - own.windStrength));
        }
    }

    struct Moment
    {
        public string name;
        public Vector2 at;
        public double world;
        public WeatherCells.Local here;
        public Vector2 wind;
        public float still, calm;
        public WeatherCells.Systems systems;
    }

    static readonly Vector2 Village = IslandPlan.Home(Seed).DockHead, StormySeas = new Vector2(37230f, -14327f);

    static List<Moment> Moments()
    {
        var places = new List<(string, Vector2)> { ("village", Village), ("seas", StormySeas), ("across60", new Vector2(23959f, 55403f)), ("wreck", new Vector2(532f, 857f)) };
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            places.Add(($"ring{i}", Village + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (6000f + 7000f * i)));
        }
        var r = new List<Moment>();
        var drift = WeatherCells.Steering(Seed) * 8f;
        foreach (var (name, at) in places)
            for (double world = 0.0; world < 36000.0; world += 1500.0)
            {
                double weather = Pace.Weather(world);
                var s = new WeatherCells.Systems();
                WeatherCells.Now(Seed, weather, at, s);
                var here = WeatherCells.At(Seed, at, new Vector2((float)(drift.x * weather), (float)(drift.y * weather)), s);
                var wind = WeatherCells.Wind(Seed, at, s, out float still, out float calm);
                r.Add(new Moment { name = name, at = at, world = world, here = here, wind = wind, still = still, calm = calm, systems = s });
            }
        return r;
    }

    static List<Moment> moments;
    static List<Moment> All => moments ??= Moments();

    static int Bits(float f) => BitConverter.SingleToInt32Bits(f);

    static void Same(SeaWeather a, SeaWeather b, string what)
    {
        Assert.AreEqual(Bits(a.windStrength), Bits(b.windStrength), what + ": the wind's strength");
        Assert.AreEqual(Bits(a.windToward.x), Bits(b.windToward.x), what + ": the wind's way x");
        Assert.AreEqual(Bits(a.windToward.y), Bits(b.windToward.y), what + ": the wind's way z");
        Assert.AreEqual(Bits(a.gusts), Bits(b.gusts), what + ": the gusts");
        Assert.AreEqual(Bits(a.still), Bits(b.still), what + ": the still");
        Assert.AreEqual(Bits(a.seaBelow), Bits(b.seaBelow), what + ": the sea below the wind");
        Assert.AreEqual(Bits(a.swellHeight), Bits(b.swellHeight), what + ": the swell's height");
        Assert.AreEqual(Bits(a.swellLength), Bits(b.swellLength), what + ": the swell's length");
        Assert.AreEqual(Bits(a.swellToward.x), Bits(b.swellToward.x), what + ": the swell's way x");
        Assert.AreEqual(Bits(a.swellToward.y), Bits(b.swellToward.y), what + ": the swell's way z");
    }

    static readonly SeaWeather Before = new SeaWeather { windStrength = 2.5f, gusts = 0.3f, windToward = new Vector2(0.6f, 0.8f), swellHeight = 0.4f, swellLength = 60f, swellToward = new Vector2(1f, 0f), still = 0.2f, seaBelow = 0.1f };

    [Test]
    public void TheStrengthsAreSkysOld()
    {
        int n = 0, stormy = 0;
        foreach (var m in All)
            foreach (float calm in new[] { 0f, m.still, m.calm, 1f })
            {
                Assert.AreEqual(Bits(Old.FeltStrength(m.wind, m.here, calm)), Bits(WeatherHere.FeltStrength(m.wind, m.here, calm)), $"felt at {m.name} {m.world}");
                Assert.AreEqual(Bits(Old.SeaStrength(m.wind, m.here, calm)), Bits(WeatherHere.SeaStrength(m.wind, m.here, calm)), $"sea at {m.name} {m.world}");
                Assert.AreEqual(Bits(Sky.FeltStrength(m.wind, m.here, calm)), Bits(WeatherHere.FeltStrength(m.wind, m.here, calm)), "Sky's still the same");
                n++;
                if (m.here.storm > 0.15f) stormy++;
            }
        for (float size = -0.1f; size <= 1.1f; size += 0.01f)
        {
            Assert.AreEqual(Bits(Old.StormWind(size)), Bits(WeatherHere.StormWind(size)), $"a storm's wind at size {size}");
            Assert.AreEqual(Bits(Old.StormSeaWind(size)), Bits(WeatherHere.StormSeaWind(size)), $"a storm's sea wind at size {size}");
        }
        var v = All.Find(x => x.name == "village");
        TestContext.Out?.WriteLine($"B172 the strengths: {n} alike, {stormy} of them in or by a storm; the village at 0 s felt {WeatherHere.FeltStrength(v.wind, v.here, v.still):0.000}, its sea {WeatherHere.SeaStrength(v.wind, v.here, v.still):0.000}; a great storm of size 1 blows {WeatherHere.StormWind(1f):0.00} over a sea of {WeatherHere.StormSeaWind(1f):0.00}");
        Assert.Greater(stormy, 0, "some of the places are in or by a storm");
    }

    [Test]
    public void TheSeasWeatherForAWindIsSkysOld()
    {
        int n = 0;
        var strongest = default(Moment);
        float most = -1f;
        foreach (var m in All)
            foreach (var before in new[] { default, Before })
            {
                double weather = Pace.Weather(m.world);
                var ours = WeatherHere.Felt(before, m.wind, m.here, m.still, Seed, weather, Pace.Settings);
                Same(Old.Felt(before, m.wind, m.here, m.still, Seed, weather), ours, $"felt at {m.name} {m.world}");
                n++;
                if (ours.windStrength > most) { most = ours.windStrength; strongest = m; }
            }
        TestContext.Out?.WriteLine($"B172 the sea's weather for a wind: {n} alike; the strongest at {strongest.name} at {strongest.world:0} s: {most:0.000}");
    }

    static IEnumerable<Old.Sky> Breezes()
    {
        var way = IslandPlan.Wreck(Seed).villageWay;
        yield return new Old.Sky();
        yield return new Old.Sky { breezeToward = way, breezeStrength = IslandPlan.BreezeStrength, breezeUntil = double.PositiveInfinity };
        foreach (double until in new[] { 3000.0, 3050.0, 9000.0 })
            yield return new Old.Sky { breezeToward = way, breezeStrength = IslandPlan.BreezeStrength, breezeUntil = until, gustStrikes = 3010.0, gustStrength = StartingWind.GustStrength, gustLeaves = StartingWind.GustLeaves };
        yield return new Old.Sky { breezeToward = new Vector2(0.05f, 0.05f), breezeStrength = 2f, breezeUntil = double.PositiveInfinity };
    }

    static IEnumerable<double> BreezeTimes()
    {
        for (double t = 2990.0; t < 3200.0; t += 0.37) yield return t;
        for (double t = 0.0; t < 36000.0; t += 1500.0) yield return t;
    }

    [Test]
    public void TheFirstBreezeIsSkysOld()
    {
        int n = 0;
        var m = All.Find(x => x.name == "wreck");
        var own = WeatherHere.Felt(Before, m.wind, m.here, m.still, Seed, Pace.Weather(m.world), Pace.Settings);
        foreach (var sky in Breezes())
            foreach (double t in BreezeTimes())
                foreach (bool felt in new[] { true, false })
                {
                    Same(sky.Breeze(own, t, felt), WeatherHere.Breeze(own, t, sky.FirstBreezeNow, felt), $"the breeze at {t}");
                    n++;
                }
        var held = new Old.Sky { breezeToward = IslandPlan.Wreck(Seed).villageWay, breezeStrength = IslandPlan.BreezeStrength, breezeUntil = 3000.0, gustStrikes = 3010.0, gustStrength = StartingWind.GustStrength, gustLeaves = StartingWind.GustLeaves };
        var gust = WeatherHere.Breeze(own, 3012.0, held.FirstBreezeNow);
        var gone = WeatherHere.Breeze(own, 3045.0, held.FirstBreezeNow);
        TestContext.Out?.WriteLine($"B172 the first breeze: {n} alike; let go at 3000 s, the gust at 3012 s blows {gust.windStrength:0.000}, at 3045 s half way {gone.windStrength:0.000} (the weather's own {own.windStrength:0.000})");
        TestContext.Out?.WriteLine("B172 " + WeatherHere.BreezeLine("+30 s after let go", 3030.0, own, WeatherHere.Breeze(own, 3030.0, held.FirstBreezeNow)));
        Assert.AreEqual(Old.BreezeLine("+30 s after let go", 3030.0, own, gone), WeatherHere.BreezeLine("+30 s after let go", 3030.0, own, gone));
    }

    [Test]
    public void ThePastIsSkysOld()
    {
        int n = 0;
        var forced = new WeatherCells.Local { humidity = 0.7f, storm = 0.6f, overcast = 0.5f, tops = 0.8f, rainSheet = 0.5f, size = 0.4f };
        foreach (var place in new[] { Village, StormySeas, new Vector2(-20000f, 30000f) })
            foreach (var sky in Breezes())
                foreach (int how in new[] { 0, 1, 2 })
                {
                    sky.placeHere = place;
                    sky.seaWeather = Before;
                    sky.force = how == 1 ? forced : (WeatherCells.Local?)null;
                    sky.held = how == 2 ? (at, s) => WeatherCells.Now(Seed, 1234.0, at, s) : (Action<Vector2, WeatherCells.Systems>)null;
                    var ours = new WeatherCells.Systems();
                    for (double t = 0.0; t < 36000.0; t += 2900.0)
                    {
                        var old = sky.Past(t);
                        var now = WeatherHere.Past(Before, t, Seed, place, sky.drift, sky.force, sky.held, ours, Pace.Settings, sky.FirstBreezeNow);
                        Same(old, now, $"the past at {place} {t}");
                        n++;
                    }
                }
        TestContext.Out?.WriteLine($"B172 the weather a while ago: {n} alike (as the weather has it, set by hand, and held)");
    }

    [Test]
    public void TheWordsAreSkysOld()
    {
        var said = new SortedDictionary<string, int>();
        foreach (var m in All)
            foreach (bool forced in new[] { false, true })
                foreach (var cam in new Vector2?[] { m.at, null, m.at + new Vector2(30000f, 0f) })
                {
                    string ours = WeatherHere.Summary(m.here, cam, m.systems, forced);
                    Assert.AreEqual(Old.Summary(m.here, cam, m.systems, forced), ours, $"the words at {m.name} {m.world}");
                    if (!forced && cam == m.at)
                    {
                        string kind = ours.Split(';')[0] + (ours.Contains(";") ? "; storm clouds some way off" : "");
                        said[kind] = said.TryGetValue(kind, out int k) ? k + 1 : 1;
                    }
                }
        foreach (var kv in said) TestContext.Out?.WriteLine($"B172 the words: {kv.Value} x {kv.Key}");
        Assert.Greater(said.Count, 3, "the places and times say several kinds of weather");
    }

    static float Rent(float x, float y) => Mathf.Repeat(x * 0.731f + y * 0.413f, 1f);

    [Test]
    public void TheWeatherSetByHandIsSkysOld()
    {
        var f = new WeatherCells.Local { humidity = 0.9f, storm = 0.2f, overcast = 0.8f, tops = 0.7f, high = 0.3f, mid = 0.4f, rainSheet = 0.6f, stratus = 0.5f, cirrus = 0.2f, size = 0.5f };
        int n = 0;
        float most = 0f;
        for (float x = -30000f; x <= 30000f; x += 731f)
            for (float z = -30000f; z <= 30000f; z += 977f)
            {
                var xz = new Vector2(x, z);
                var old = Old.ForcedAt(f, xz, Seed, Rent, out float rx, out float ry);
                Assert.AreEqual(Bits(rx), Bits(WeatherHere.ForcedRentX(xz, Seed)), "where the noise is read, x");
                Assert.AreEqual(Bits(ry), Bits(WeatherHere.ForcedRentY(xz)), "where the noise is read, y");
                var ours = WeatherHere.ForcedAt(f, xz, Seed, Rent(rx, ry));
                foreach (var (a, b) in new[] { (old.humidity, ours.humidity), (old.storm, ours.storm), (old.overcast, ours.overcast), (old.tops, ours.tops), (old.high, ours.high), (old.mid, ours.mid), (old.rainSheet, ours.rainSheet), (old.stratus, ours.stratus), (old.cirrus, ours.cirrus), (old.size, ours.size) })
                    Assert.AreEqual(Bits(a), Bits(b), $"set by hand at {xz}");
                Assert.AreEqual(Bits(Old.ForcedHeart(xz, Seed)), Bits(WeatherHere.ForcedHeart(xz, Seed)));
                most = Mathf.Max(most, ours.tops);
                n++;
            }
        TestContext.Out?.WriteLine($"B172 the weather set by hand: {n} places alike, the tallest towers {most:0.000} of the {f.tops:0.0} asked");
    }

    [Test]
    [Category("Long")]
    public void TheFirstBreezeIsQuickRunsWind()
    {
        var wreck = IslandPlan.Wreck(Seed);
        var pace = PaceSettings.Default;
        var m = All.Find(x => x.name == "wreck");
        int n = 0;
        foreach (double strikes in new[] { double.NaN, 400.0, 1234.5 })
            for (double world = TourClock; world < TourClock + 2400.0; world += 0.5)
            {
                var quick = SeaWaves.WithFarSwell(default, Seed, pace.Weather(world), pace[Storms.SwellStrength]);
                quick.windStrength = IslandPlan.BreezeStrength;
                quick.windToward = wreck.villageWay.normalized;
                quick.gusts = 0.15f;
                quick.still = 0f;
                quick.seaBelow = 0f;
                quick.windStrength = StartingWind.Strength(world, strikes, IslandPlan.BreezeStrength, StartingWind.GustStrength, StartingWind.GustLeaves, true);

                var own = WeatherHere.Felt(default, m.wind, m.here, m.still, Seed, pace.Weather(world), pace);
                var first = new WeatherHere.FirstBreeze { toward = wreck.villageWay, strength = IslandPlan.BreezeStrength, until = double.PositiveInfinity, gustStrikes = strikes, gustStrength = StartingWind.GustStrength, gustLeaves = StartingWind.GustLeaves };
                Same(quick, WeatherHere.Breeze(own, world, first), $"the first trip's wind at {world}");
                n++;
            }
        TestContext.Out?.WriteLine($"B172 QuickRun's wind is WeatherHere's first breeze: {n} moments alike, the wind's strength, way, gusts and swell bit for bit");
    }
}
