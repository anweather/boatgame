using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The world wraps east to west (W02): islands, weather, wind, storms, calm, fog and the swell the same at x and x + 240 km for three seeds, at many places and times; nothing jumps at the seam; the shortest way across it; the home island far from it.
[NonParallelizable, NUnit.Framework.Property("Alone", "asks for the home islands of several seeds, and IslandPlan keeps one seed's home: beside a fixture on another seed each ask makes the island again under its lock, and the run never ends")]
public class WorldWrapTests
{
    static readonly int[] Seeds = { 1, 7, 2026 };
    static readonly double[] Times = { 0.0, 60.0, 1500.0, 20000.0, 90000.0, 200000.0 };
    static readonly Vector2 Round = new Vector2(World.Around, 0f);

    static Vector2[] Places(int seed)
    {
        var home = World.HomeCentre;
        return new[]
        {
            home, new Vector2(1000.25f, -2200.5f), new Vector2(50000.5f, 31000.25f), new Vector2(-90000.75f, -40000.5f),
            new Vector2(World.East - 300.25f, 4000.5f), new Vector2(World.West + 200.5f, -15000.25f), new Vector2(World.East - 0.5f, 20000.25f),
        };
    }

    [Test]
    public void TheWorldsMeasures()
    {
        Assert.AreEqual(240000f, World.Around);
        Assert.AreEqual(120000f, World.NorthSouth);
        Assert.AreEqual(World.Around, World.East - World.West);
        Assert.AreEqual(World.NorthSouth, World.North - World.South);
        Assert.AreEqual(40, World.SquaresAround);
        foreach (int seed in Seeds)
        {
            var home = World.HomeCentre;
            float seam = Mathf.Min(World.East - home.x, home.x - World.West);
            TestContext.Out?.WriteLine($"seed {seed}: the home island at ({home.x:0}, {home.y:0}), {seam / 1000f:0.#} km from the seam, {(World.North - home.y) / 1000f:0.#} km from the north and {(home.y - World.South) / 1000f:0.#} km from the south");
            Assert.Greater(seam, 100000f, "the home island far from the seam");
            Assert.Greater(World.North - home.y, 50000f);
            Assert.Greater(home.y - World.South, 50000f);
        }
        Assert.AreEqual(-10f, World.Wrap(239990f), 1e-3f, "239.99 km is 10 m west of the middle");
        Assert.AreEqual(10f, World.Distance(new Vector2(239990f, 0f), Vector2.zero), 1e-3f);
        Assert.AreEqual(200f, World.Distance(new Vector2(World.East - 100f, 50f), new Vector2(World.West + 100f, 50f)), 1e-3f, "across the seam the short way");
        Assert.AreEqual(200f, World.Toward(World.East - 100f, World.West + 100f), 1e-3f, "eastward across the seam");
        Assert.AreEqual(-200f, World.Toward(World.West + 100f, World.East - 100f), 1e-3f, "westward across it");
        Assert.AreEqual(5f, World.Distance(new Vector2(3f, 4f), Vector2.zero), "away from the seam as before");
        Assert.AreEqual(1234.5f, World.Wrap(1234.5f), "the middle is not moved");
        Assert.AreEqual(World.East + 100f, World.Near(World.West + 100f, World.East - 50f), 1e-3f, "a place over the seam, seen from this side");
        Assert.AreEqual(World.West, World.Wrap(World.East), "the seam itself is the west edge");
        for (long i = -40; i <= 40; i++)
            for (long j = -3; j <= 3; j++)
            {
                long c = Storms.Column(i, j);
                Assert.AreEqual(c, Storms.Column(i + Storms.SitesAround, j));
                float x = (float)((c + j * 0.5) * Storms.Spacing);
                Assert.That(x, Is.GreaterThanOrEqualTo(World.West).And.LessThan(World.East));
                if ((i + j * 0.5) * Storms.Spacing >= World.West && (i + j * 0.5) * Storms.Spacing < World.East) Assert.AreEqual(i, c, "a site inside keeps its own numbers");
            }
        Assert.AreEqual(8000f, World.Fit(8000f));
        Assert.AreEqual(6000f, World.Fit(6000f));
        Assert.AreEqual(240000f / 27f, World.Fit(9000f), 1e-3f);
    }

    [Test]
    public void TheIslandsRepeat()
    {
        foreach (int seed in Seeds)
        {
            int islands = 0, copies = 0;
            for (int i = -22; i <= 22; i++)
                for (int j = -4; j <= 4; j++)
                {
                    var p = IslandPlan.For(seed, i, j);
                    var q = IslandPlan.For(seed, i + World.SquaresAround, j);
                    var r = IslandPlan.For(seed, i - World.SquaresAround, j);
                    Assert.AreEqual(p == null, q == null, $"seed {seed} square ({i}, {j})");
                    Assert.AreEqual(p == null, r == null);
                    if (p == null) continue;
                    islands++;
                    if (p.MovedBy != 0f) copies++;
                    Assert.AreEqual(p.seed, q.seed);
                    Assert.AreEqual(p.kind, q.kind);
                    Assert.AreEqual(p.radius, q.radius);
                    Assert.AreEqual(p.centre.x + World.Around, q.centre.x, 0.02f);
                    Assert.AreEqual(p.centre.y, q.centre.y);
                    Assert.AreEqual(p.centre.x - World.Around, r.centre.x, 0.02f);
                    var at = new Vector2(Mathf.Round(p.centre.x * 4f) / 4f, Mathf.Round(p.centre.y * 4f) / 4f);
                    for (int k = 0; k < 24; k++)
                    {
                        var d = new Vector2(Mathf.Round(Mathf.Sin(k * 0.7f) * p.half * 3f) / 4f, Mathf.Round(Mathf.Cos(k * 1.3f) * p.half * 3f) / 4f);
                        Assert.AreEqual(p.Height(at + d), q.Height(at + d + Round), $"seed {seed} square ({i}, {j}): the ground at x and x + 240 km");
                        Assert.AreEqual(p.Height(at + d), r.Height(at + d - Round));
                    }
                }
            TestContext.Out?.WriteLine($"seed {seed}: {islands} islands in 45 columns of 9 rows, {copies} of them the other side's (squares past the seam)");
            Assert.Greater(copies, 0);
        }
        var near = new List<IslandPlan>();
        var there = new List<IslandPlan>();
        foreach (int seed in Seeds)
            foreach (var place in Places(seed))
            {
                IslandPlan.Near(seed, place, 9000f, near);
                IslandPlan.Near(seed, place + Round, 9000f, there);
                Assert.AreEqual(near.Count, there.Count, $"seed {seed} at ({place.x}, {place.y}): the islands near");
                for (int k = 0; k < near.Count; k++)
                {
                    Assert.AreEqual(near[k].seed, there[k].seed);
                    Assert.AreEqual(near[k].centre.x + World.Around, there[k].centre.x, 0.02f);
                    Assert.AreEqual(near[k].Height(place), there[k].Height(place + Round));
                }
            }
    }

    static float Ground(int seed, Vector2 xz, List<IslandPlan> near)
    {
        IslandPlan.Near(seed, xz, 10f, near);
        float h = -40f;
        foreach (var p in near) h = Mathf.Max(h, p.Height(xz));
        return h;
    }

    [Test]
    public void TheIslandsAcrossTheSeam()
    {
        var near = new List<IslandPlan>();
        var list = new List<IslandPlan>();
        foreach (int seed in Seeds)
        {
            int found = 0;
            for (int j = -10; j < 10; j++)
            {
                var west = IslandPlan.For(seed, -20, j);
                var east = IslandPlan.For(seed, 19, j);
                var from = new Vector2(World.East - 200f, j * IslandPlan.Square);
                IslandPlan.Near(seed, from, 6000f, list);
                if (west != null)
                {
                    Assert.IsTrue(list.Exists(p => p.MovedBy == World.Around && p.seed == west.seed && Mathf.Abs(p.centre.x - west.centre.x - World.Around) < 0.02f), $"seed {seed} row {j}: the island past the seam seen from this side");
                    found++;
                }
                if (east != null) Assert.IsTrue(list.Exists(p => p.MovedBy == 0f && p.seed == east.seed), "and the one on this side");
                if (west == null) continue;
                var c = new Vector2(Mathf.Round(west.centre.x * 4f) / 4f, Mathf.Round(west.centre.y * 4f) / 4f);
                for (float d = -west.half; d <= west.half; d += 37.25f)
                {
                    var p = c + new Vector2(d, d * 0.5f);
                    Assert.AreEqual(Ground(seed, p, near), Ground(seed, p + Round, near), $"seed {seed}: its ground either side");
                }
            }
            float most = 0f;
            for (float z = -60000f; z < 60000f; z += 2500.25f)
                for (float x = World.East - 1500f; x <= World.East + 1500f; x += 0.5f * 61f)
                {
                    float a = Ground(seed, new Vector2(x, z), near), b = Ground(seed, new Vector2(World.Wrap(x), z), near);
                    Assert.AreEqual(a, b, $"seed {seed} at ({x}, {z}): the ground the same, wrapped or not");
                    most = Mathf.Max(most, a);
                }
            TestContext.Out?.WriteLine($"seed {seed}: {found} islands in the column west of the seam; along the seam the ground is at most {most:0.0} m (the islands keep to their squares' middles)");
        }
    }

    static void SameWeather(WeatherCells.Local a, WeatherCells.Local b, string where)
    {
        Assert.AreEqual(a.humidity, b.humidity, 1e-3f, where + ": humidity");
        Assert.AreEqual(a.storm, b.storm, 1e-3f, where + ": storm");
        Assert.AreEqual(a.overcast, b.overcast, 1e-3f, where + ": overcast");
        Assert.AreEqual(a.tops, b.tops, 1e-3f, where + ": tops");
        Assert.AreEqual(a.high, b.high, 1e-3f, where + ": the high veil");
        Assert.AreEqual(a.mid, b.mid, 1e-3f, where + ": the grey veil");
        Assert.AreEqual(a.rainSheet, b.rainSheet, 1e-3f, where + ": the rain sheet");
        Assert.AreEqual(a.stratus, b.stratus, 1e-3f, where + ": stratus");
        Assert.AreEqual(a.cirrus, b.cirrus, 1e-3f, where + ": cirrus");
        Assert.AreEqual(a.size, b.size, 1e-3f, where + ": size");
    }

    static float Differs(WeatherCells.Local a, WeatherCells.Local b) =>
        Mathf.Max(Mathf.Max(Mathf.Max(Mathf.Abs(a.humidity - b.humidity), Mathf.Abs(a.storm - b.storm)), Mathf.Max(Mathf.Abs(a.overcast - b.overcast), Mathf.Abs(a.tops - b.tops))),
            Mathf.Max(Mathf.Max(Mathf.Abs(a.high - b.high), Mathf.Abs(a.mid - b.mid)), Mathf.Max(Mathf.Abs(a.rainSheet - b.rainSheet), Mathf.Max(Mathf.Abs(a.stratus - b.stratus), Mathf.Abs(a.cirrus - b.cirrus)))));

    [Test, Category("Long")]
    public void TheWeatherRepeats()
    {
        var pace = PaceSettings.Default;
        var here = new WeatherCells.Systems();
        var there = new WeatherCells.Systems();
        int compared = 0;
        float stormiest = 0f, windiest = 0f;
        foreach (int seed in Seeds)
            foreach (var place in Places(seed))
                foreach (double t in Times)
                {
                    WeatherCells.Now(seed, t, pace, place, here);
                    WeatherCells.Now(seed, t, pace, place + Round, there);
                    string where = $"seed {seed} at ({place.x}, {place.y}), {t} s";
                    Assert.AreEqual(here.lowCount, there.lowCount, where + ": the lows");
                    Assert.AreEqual(here.highCount, there.highCount, where + ": the highs");
                    Assert.AreEqual(here.cellCount, there.cellCount, where + ": the cells");
                    for (int k = 0; k < here.lowCount; k++)
                    {
                        Assert.AreEqual(here.lows[k].at.x + World.Around, there.lows[k].at.x, 0.2f, where + ": a low's place");
                        Assert.AreEqual(here.lows[k].depth, there.lows[k].depth, 1e-5f);
                    }
                    for (int k = 0; k < here.cellCount; k++) Assert.AreEqual(here.cells[k].at.x + World.Around, there.cells[k].at.x, 0.2f, where + ": a cell's place");
                    var drift = WeatherCells.Steering(seed) * (float)(8.0 * t);
                    for (int k = 0; k < 5; k++)
                    {
                        var d = new Vector2(k * 2500.25f - 5000f, k * 1700.5f - 3400f);
                        var a = WeatherCells.At(seed, place + d, drift, here);
                        var b = WeatherCells.At(seed, place + d + Round, drift, there);
                        SameWeather(a, b, where);
                        var wa = WeatherCells.Wind(seed, place + d, here);
                        var wb = WeatherCells.Wind(seed, place + d + Round, there);
                        Assert.AreEqual(wa.x, wb.x, 0.02f, where + ": the wind");
                        Assert.AreEqual(wa.y, wb.y, 0.02f, where + ": the wind");
                        WeatherCells.Fronts(place + d, here, out float warm, out float cold);
                        WeatherCells.Fronts(place + d + Round, there, out float warm2, out float cold2);
                        Assert.AreEqual(float.IsNaN(warm), float.IsNaN(warm2));
                        if (!float.IsNaN(warm)) Assert.AreEqual(warm, warm2, 1f, where + ": the warm front");
                        if (!float.IsNaN(cold)) Assert.AreEqual(cold, cold2, 1f, where + ": the cold front");
                        stormiest = Mathf.Max(stormiest, a.storm);
                        windiest = Mathf.Max(windiest, wa.magnitude);
                        compared++;
                    }
                }
        TestContext.Out?.WriteLine($"{compared} places and times compared at x and x + 240 km; the stormiest {stormiest:0.00}, the windiest {windiest:0.0} m/s among them");
    }

    [Test, Category("Long")]
    public void TheWeatherAcrossTheSeam()
    {
        var pace = PaceSettings.Default;
        var east = new WeatherCells.Systems();
        var west = new WeatherCells.Systems();
        float most = 0f, mostWind = 0f, mostElsewhere = 0f;
        foreach (int seed in Seeds)
            for (double t = 0.0; t < 3.0 * 86400.0; t += 7200.0 + 311.0)
                for (float z = -50000f; z <= 50000f; z += 12500.25f)
                {
                    WeatherCells.Now(seed, t, pace, new Vector2(World.East - 1000f, z), east);
                    WeatherCells.Now(seed, t, pace, new Vector2(World.West + 1000f, z), west);
                    var drift = WeatherCells.Steering(seed) * (float)(8.0 * t);
                    var before = WeatherCells.At(seed, new Vector2(World.East - 0.5f, z), drift, east);
                    var after = WeatherCells.At(seed, new Vector2(World.East + 0.5f, z), drift, east);
                    var wrapped = WeatherCells.At(seed, new Vector2(World.West + 0.5f, z), drift, west);
                    string where = $"seed {seed} at {t} s, z {z}";
                    SameWeather(after, wrapped, where + ": over the seam, from either side");
                    var wa = WeatherCells.Wind(seed, new Vector2(World.East + 0.5f, z), east);
                    var wb = WeatherCells.Wind(seed, new Vector2(World.West + 0.5f, z), west);
                    float step = Differs(before, wrapped);
                    most = Mathf.Max(most, step);
                    mostWind = Mathf.Max(mostWind, (wa - wb).magnitude);
                    Assert.Less(step, 0.01f, where + ": no jump in the weather a metre across the seam");
                    Assert.Less((wa - wb).magnitude, 0.05f, where + ": nor in the wind, the same place from either side");
                    WeatherCells.Now(seed, t, pace, new Vector2(0f, z), west);
                    mostElsewhere = Mathf.Max(mostElsewhere, Differs(WeatherCells.At(seed, new Vector2(-0.5f, z), drift, west), WeatherCells.At(seed, new Vector2(0.5f, z), drift, west)));
                }
        TestContext.Out?.WriteLine($"a metre across the seam the weather changes at most {most:0.0000} and the wind {mostWind:0.000} m/s (a metre across the middle: {mostElsewhere:0.0000})");
    }

    [Test]
    public void TheStormsRepeat()
    {
        var pace = PaceSettings.Default;
        var here = new WeatherCells.Systems();
        var there = new WeatherCells.Systems();
        var raised = new List<Storms.Raised>();
        var raisedThere = new List<Storms.Raised>();
        int storms = 0;
        foreach (int seed in Seeds)
            foreach (var place in Places(seed))
                for (double t = Storms.QuietSeconds(pace); t < Storms.QuietSeconds(pace) + 2.0 * Storms.Period(pace); t += 157.0)
                {
                    Storms.Gather(seed, pace.Weather(t), pace, place, 20000f, here);
                    Storms.Gather(seed, pace.Weather(t), pace, place + Round, 20000f, there);
                    string where = $"seed {seed} at ({place.x}, {place.y}), {t} s";
                    Assert.AreEqual(Storms.Count(here), Storms.Count(there), where);
                    for (int k = 0; k < Storms.Count(here); k++)
                    {
                        var a = here.sites[k];
                        var b = there.sites[k];
                        Assert.AreEqual(a.key, b.key, where + ": the storm's id");
                        Assert.AreEqual(a.size, b.size, where + ": its size");
                        Assert.AreEqual(a.storm, b.storm, 1e-5f, where + ": how much it is overhead");
                        Assert.AreEqual(a.towers, b.towers, 1e-5f);
                        Assert.AreEqual(a.cirrus, b.cirrus, 1e-5f);
                        Assert.AreEqual(a.overheadAt, b.overheadAt, where + ": when");
                        Assert.AreEqual(a.at.x + World.Around, b.at.x, 0.1f, where + ": where it has drifted");
                        Assert.AreEqual(a.at.y, b.at.y, 0.1f);
                        Assert.AreEqual(a.ground.x + World.Around, b.ground.x, 0.1f, where + ": its site");
                        if (a.storm > 0.5f) storms++;
                    }
                }
        foreach (int seed in Seeds)
            foreach (var place in Places(seed))
            {
                double w = pace.Weather(Storms.QuietSeconds(pace) + 5000.0);
                Storms.Raising(seed, w, pace, place, 40000f, 7200.0, 3600.0, raised);
                Storms.Raising(seed, w, pace, place + Round, 40000f, 7200.0, 3600.0, raisedThere);
                Assert.AreEqual(raised.Count, raisedThere.Count, "the storms raising swell");
                for (int k = 0; k < raised.Count; k++)
                {
                    Assert.AreEqual(raised[k].key, raisedThere[k].key);
                    var a = Storms.Along(raised[k], raised[k].overheadAt + 600.0, out float fa);
                    var b = Storms.Along(raisedThere[k], raisedThere[k].overheadAt + 600.0, out float fb);
                    Assert.AreEqual(a.x + World.Around, b.x, 0.1f, "its track");
                    Assert.AreEqual(a.y, b.y, 0.1f);
                    Assert.AreEqual(fa, fb, 1e-5f);
                }
            }
        TestContext.Out?.WriteLine($"{storms} times a storm was overhead a site among those compared");
        Assert.Greater(storms, 0);
    }

    [Test]
    public void TheStormsAcrossTheSeam()
    {
        var pace = PaceSettings.Default;
        var east = new WeatherCells.Systems();
        var west = new WeatherCells.Systems();
        int over = 0;
        float most = 0f;
        foreach (int seed in Seeds)
        {
            var keys = new HashSet<int>();
            for (long i = -15; i < 15; i++) keys.Add(KeyOf(seed, i));
            Assert.AreEqual(Storms.SitesAround, keys.Count, $"seed {seed}: every site of a row around the world its own storms");
            for (double t = Storms.QuietSeconds(pace); t < Storms.QuietSeconds(pace) + 3.0 * Storms.Period(pace); t += 61.0)
                for (float z = -40000f; z <= 40000f; z += 6928.25f)
                {
                    Storms.Gather(seed, pace.Weather(t), pace, new Vector2(World.East - 2000f, z), 4000f, east);
                    Storms.Gather(seed, pace.Weather(t), pace, new Vector2(World.West + 2000f, z), 4000f, west);
                    var a = default(WeatherCells.Local);
                    var b = default(WeatherCells.Local);
                    var c = default(WeatherCells.Local);
                    float s1 = 0f, s2 = 0f, s3 = 0f, s4 = 0f, s5 = 0f, s6 = 0f;
                    Storms.Add(new Vector2(World.East + 0.5f, z), east, ref a, ref s1, ref s2);
                    Storms.Add(new Vector2(World.West + 0.5f, z), west, ref b, ref s3, ref s4);
                    Storms.Add(new Vector2(World.East - 0.5f, z), east, ref c, ref s5, ref s6);
                    SameWeather(a, b, $"seed {seed} at {t} s, z {z}: a storm over the seam, from either side");
                    most = Mathf.Max(most, Differs(b, c));
                    Assert.Less(Differs(b, c), 0.01f, "no jump a metre across");
                    if (a.storm > 0.5f) over++;
                }
        }
        TestContext.Out?.WriteLine($"{over} times a storm was over the seam; a metre across it the storm changes at most {most:0.0000}");
        Assert.Greater(over, 0, "a storm crosses the seam now and then");
    }

    static int KeyOf(int seed, long i)
    {
        var s = new WeatherCells.Systems();
        Storms.Hold(seed, new Vector2((float)(i * Storms.Spacing), 0f), 0.5f, s);
        return s.sites[Storms.HeldMiddle].key;
    }

    [Test, Category("Long")]
    public void TheCalmsAndFogsRepeat()
    {
        var pace = PaceSettings.Default;
        foreach (int seed in Seeds)
            foreach (var place in Places(seed))
            {
                for (double t = 0.0; t < 2.0 * Calm.Period(pace); t += 600.0)
                {
                    double w = pace.Weather(Storms.QuietSeconds(pace) + t);
                    Assert.AreEqual(Calm.Regional(seed, place, w, pace), Calm.Regional(seed, place + Round, w, pace), $"seed {seed} at ({place.x}, {place.y}), {t} s: the calm");
                    var f1 = Fog.At(seed, place, w, pace);
                    var f2 = Fog.At(seed, place + Round, w, pace);
                    Assert.AreEqual(f1.fog, f2.fog, "the fog");
                    Assert.AreEqual(f1.haze, f2.haze, "the haze");
                    Assert.AreEqual(f1.ease, f2.ease, "the wind easing before it");
                }
                Assert.AreEqual(Calm.SiteOf(seed, place, pace).x + World.Around, Calm.SiteOf(seed, place + Round, pace).x, 0.05f, "a calm's site");
                Assert.AreEqual(Fog.SiteOf(seed, place, pace).x + World.Around, Fog.SiteOf(seed, place + Round, pace).x, 0.05f, "a fog bank's site");
            }
    }

    [Test]
    public void ACalmAndAFogOnTheSeam()
    {
        var pace = PaceSettings.Default;
        foreach (int seed in Seeds)
        {
            var fogAt = Fog.SiteOf(seed, new Vector2(World.East, 3000f), pace);
            var calmAt = fogAt;
            double calm = double.NaN, fog = double.NaN;
            for (float z = 3000f; z < 60000f && double.IsNaN(calm); z += 4500f)
            {
                calmAt = Calm.SiteOf(seed, new Vector2(World.East, z), pace);
                if (Mathf.Abs(calmAt.x - World.East) > 2500f) continue;
                for (double t = Storms.QuietSeconds(pace); t < Storms.QuietSeconds(pace) + 6.0 * pace.DaySeconds && double.IsNaN(calm); t += 20.0)
                    if (Calm.Regional(seed, calmAt, pace.Weather(t), pace) < 0.05f) calm = t;
            }
            for (double t = Storms.QuietSeconds(pace); t < Storms.QuietSeconds(pace) + 6.0 * pace.DaySeconds && double.IsNaN(fog); t += 20.0)
                if (Fog.At(seed, fogAt, pace.Weather(t), pace).fog > 0.9f) fog = t;
            TestContext.Out?.WriteLine($"seed {seed}: the calm whose site is on the seam ({calmAt.x:0}, {calmAt.y:0}) first at {calm:0} s, the fog bank's ({fogAt.x:0}, {fogAt.y:0}) at {fog:0} s");
            Assert.IsFalse(double.IsNaN(calm), "a calm comes over the seam");
            Assert.IsFalse(double.IsNaN(fog), "a fog lies over the seam");
            float calmStep = 0f, fogStep = 0f;
            for (float z = calmAt.y - 4000f; z <= calmAt.y + 4000f; z += 250.25f)
            {
                double w = pace.Weather(calm);
                float a = Calm.Regional(seed, new Vector2(World.East - 0.5f, z), w, pace), b = Calm.Regional(seed, new Vector2(World.East + 0.5f, z), w, pace);
                Assert.AreEqual(b, Calm.Regional(seed, new Vector2(World.West + 0.5f, z), w, pace));
                calmStep = Mathf.Max(calmStep, Mathf.Abs(a - b));
            }
            for (float z = fogAt.y - 4000f; z <= fogAt.y + 4000f; z += 250.25f)
            {
                double w = pace.Weather(fog);
                var a = Fog.At(seed, new Vector2(World.East - 0.5f, z), w, pace);
                var b = Fog.At(seed, new Vector2(World.East + 0.5f, z), w, pace);
                fogStep = Mathf.Max(fogStep, Mathf.Max(Mathf.Abs(a.fog - b.fog), Mathf.Abs(a.haze - b.haze)));
            }
            TestContext.Out?.WriteLine($"  a metre across the seam the calm changes at most {calmStep:0.0000}, the fog {fogStep:0.0000}");
            Assert.Less(calmStep, 0.01f, "no edge to the calm at the seam");
            Assert.Less(fogStep, 0.05f, "nor to the fog");
        }
    }

    [Test]
    public void TheSwellRepeats()
    {
        var pace = PaceSettings.Default;
        var here = new SwellBend();
        var there = new SwellBend();
        foreach (int seed in Seeds)
        {
            var toward = SeaWaves.FarSwell(seed, 0.0).toward;
            for (int i = -20; i < 20; i += 3)
                for (int j = -3; j <= 3; j++)
                {
                    var p = IslandPlan.For(seed, i, j);
                    if (p == null) continue;
                    var view = p.centre + toward * 1500f;
                    here.Find(seed, view, toward);
                    there.Find(seed, view + Round, toward);
                    Assert.AreEqual(here.count, there.count, $"seed {seed} square ({i}, {j}): the islands bending the swell");
                    for (int k = 0; k < here.count; k++)
                    {
                        Assert.AreEqual(here.islands[k].seed, there.islands[k].seed);
                        Assert.AreEqual(here.islands[k].centre.x + World.Around, there.islands[k].centre.x, 0.02f);
                    }
                    for (int k = 0; k < 8; k++)
                    {
                        var at = view + new Vector2(k * 300f - 1200f, k * 170f - 600f);
                        Assert.AreEqual(here.Lee(at), there.Lee(at + Round), 1e-4f, "the lee");
                        Assert.AreEqual(here.Crossing(at), there.Crossing(at + Round), 1e-4f, "the bent swell crossing");
                    }
                }
            var near = new StormSwell();
            var far = new StormSwell();
            int felt = 0;
            foreach (var place in Places(seed))
                for (double t = Storms.QuietSeconds(pace); t < Storms.QuietSeconds(pace) + Storms.Period(pace); t += 1800.0)
                {
                    near.Find(seed, pace.Weather(t), pace, place, false);
                    far.Find(seed, pace.Weather(t), pace, place + Round, false);
                    Assert.AreEqual(near.count, far.count, $"seed {seed} at ({place.x}, {place.y}), {t} s: the storms' swells");
                    for (int k = 0; k < near.count; k++)
                    {
                        Assert.AreEqual(near.swells[k].key, far.swells[k].key);
                        Assert.AreEqual(near.swells[k].height, far.swells[k].height, 1e-4f, "a storm swell's height");
                        Assert.AreEqual(near.swells[k].toward.x, far.swells[k].toward.x, 1e-4f, "and its way");
                        Assert.AreEqual(near.swells[k].toward.y, far.swells[k].toward.y, 1e-4f);
                    }
                    Assert.AreEqual(near.Height(), far.Height(), 1e-4f);
                    if (near.count > 0) felt++;
                }
            TestContext.Out?.WriteLine($"seed {seed}: a storm's swell felt at {felt} of the places and times compared");
        }
    }

    [Test]
    public void TheSeasWavesGoWholeTimesRound()
    {
        var sea = new SeaWaves();
        foreach (int seed in Seeds)
        {
            sea.Bank(seed);
            double worst = 0.0;
            for (int i = 0; i < SeaWaves.BankSize; i++)
            {
                var w = sea.BankWave(i);
                double turns = (double)w.k * w.dir.x * World.Around / (2.0 * System.Math.PI);
                worst = System.Math.Max(worst, System.Math.Abs(turns - System.Math.Round(turns)));
                Assert.AreEqual(1f, w.dir.magnitude, 1e-5f);
            }
            TestContext.Out?.WriteLine($"seed {seed}: every wave of the bank a whole number of crests around the world, within {worst:0.0000} of a crest");
            Assert.Less(worst, 0.02, "the bank's waves meet themselves at the seam");
        }
        foreach (int seed in Seeds)
        {
            var gusts = new WindGusts();
            gusts.Set(seed, 1234.5);
            float worst = 0f;
            for (int k = 0; k < 40; k++)
            {
                var at = new Vector3(World.East - 2000f + k * 97.25f, 0f, k * 311.5f - 6000f);
                worst = Mathf.Max(worst, Mathf.Abs(gusts.At(at, 0.4f) - gusts.At(at - new Vector3(World.Around, 0f, 0f), 0.4f)));
            }
            TestContext.Out?.WriteLine($"seed {seed}: the gusts at x and x - 240 km differ at most {worst:0.0000}");
            Assert.Less(worst, 0.01f, "the gusts go whole times round too");
        }
        var (dir, wavenumber) = SeaWaves.AroundTheWorld(100f, 30f);
        Assert.AreEqual(2f * Mathf.PI / 100f, wavenumber, 1e-4f, "a wave's length kept");
        Assert.AreEqual(30f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg, 0.01f, "and its way");
    }
}
