using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A storm's swell comes before it (B115): at the village, on the first crossing and out at sea, three storms each,
// when their swell arrives against when their clouds come in sight and when they come nearest, from which way, at
// what period and height; less from one that passes far off; none with the swell dial at nought. All at the storms' pace
// they were measured at, before K17 (a storm every 1.5 days, 6 minutes of signs, no home lane), so the storms are the same ones.
public class StormSwellTests
{
    const int Seed = 1;
    static readonly bool OnTheMac = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.OSX);
    const string MacLimit = "the Mac's own limit is twice the PC's (T147): its Editor reads 1.28 ms warm and 8.25 ms cold alone against the PC core's 0.29 and 2.70, and 3.30 ms warm inside the whole Editor set";

    static PaceSettings MeasuredAt
    {
        get
        {
            var p = PaceSettings.Default;
            p[Storms.StormDays] = 1.5f;
            p[Storms.SignMinutes] = 6f;
            p[Storms.LaneShare] = 1f;
            return p;
        }
    }
    static readonly string[] Places = { "village", "crossing", "across20" };

    static Vector2 At(string name) => WeatherTables.Place(Seed, MeasuredAt, name);

    struct Seen
    {
        public int key;
        public double sight;
        public Storms.Raised raised;
    }

    static List<Seen> FirstInSight(Vector2 place, int how, PaceSettings pace)
    {
        var s = new WeatherCells.Systems();
        var seen = new List<Seen>();
        var found = new List<Storms.Raised>();
        double from = Storms.QuietSeconds(pace) + StormSwell.RaisedBefore;
        for (double t = from; t < from + 12 * 3600.0 && seen.Count < how; t += 30.0)
        {
            Storms.Gather(Seed, pace.Weather(t), pace, place, 30000f, s);
            for (int k = 0; k < Storms.Count(s); k++)
            {
                var site = s.sites[k];
                if (site.towers < WeatherAhead.TowersAt || (site.at - place).magnitude > 30000f || seen.Exists(x => x.key == site.key)) continue;
                Storms.Raising(Seed, pace.Weather(t), pace, place, StormSwell.SearchRadius, 1800.0, 1800.0, found);
                var r = found.Find(x => x.key == site.key);
                Assert.AreEqual(site.key, r.key, "the storm in sight is among those raising swell");
                seen.Add(new Seen { key = site.key, sight = t, raised = r });
                if (seen.Count == how) break;
            }
        }
        return seen;
    }

    static float Bearing(Vector2 from, Vector2 to) => Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg;

    static float Off(Vector2 toward, Vector2 place, Vector2 storm) => Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2(-toward.y, -toward.x) * Mathf.Rad2Deg, Bearing(place, storm)));

    struct Line
    {
        public double arrives, longest, nearest;
        public float nearestKm, offAtArrival, offAtSight, periodAtArrival, heightAtArrival, heightAtSight, heightAtNearest, most, periodAtNearest;
    }

    static (float h, float period, Vector2 toward) Total(in Storms.Raised r, Vector2 place, double clock, float strength = 1f)
    {
        float h0 = StormSwell.Band(r, place, clock, 0, out var t0, out _), h1 = StormSwell.Band(r, place, clock, 1, out var t1, out _);
        float e = h0 * h0 + h1 * h1;
        if (e <= 0f) return (0f, 0f, t0);
        var mean = (t0 * (h0 * h0) + t1 * (h1 * h1)).normalized;
        return (Mathf.Sqrt(e) * strength, (StormSwell.BandPeriod[0] * h0 * h0 + StormSwell.BandPeriod[1] * h1 * h1) / e, mean);
    }

    static Line Follow(in Seen s, Vector2 place)
    {
        var r = s.raised;
        var line = new Line { arrives = double.NaN, longest = double.NaN };
        float nearest = float.MaxValue;
        for (double c = s.sight; c <= r.overheadAt + r.over + Shows; c += 15.0)
        {
            var at = Storms.Along(r, c, out float fade);
            float d = (at - place).magnitude;
            if (fade > 0.05f && d < nearest)
            {
                nearest = d;
                line.nearest = c;
            }
        }
        line.nearestKm = nearest / 1000f;
        for (double c = r.overheadAt - StormSwell.RaisedBefore; c <= r.overheadAt + r.over + StormSwell.DiesAfter; c += 15.0)
        {
            var (h, period, toward) = Total(r, place, c);
            line.most = Mathf.Max(line.most, h);
            if (double.IsNaN(line.longest) && h > 0.01f) line.longest = c;
            if (double.IsNaN(line.arrives) && h >= StormSwell.Felt)
            {
                line.arrives = c;
                line.offAtArrival = Off(toward, place, Storms.Along(r, c, out _));
                line.periodAtArrival = period;
                line.heightAtArrival = h;
            }
        }
        var sight = Total(r, place, s.sight);
        line.heightAtSight = sight.h;
        line.offAtSight = Off(sight.toward, place, Storms.Along(r, s.sight, out _));
        var near = Total(r, place, line.nearest);
        line.heightAtNearest = near.h;
        line.periodAtNearest = near.period;
        return line;
    }

    const double Shows = 240.0;

    static string Min(double seconds) => double.IsNaN(seconds) ? "  never" : $"{seconds / 60.0,7:0.0}";

    [Test]
    public void AStormsSwellArrivesBeforeItsClouds()
    {
        var pace = MeasuredAt;
        float gameHour = (float)pace.DaySeconds / 24f;
        TestContext.Out?.WriteLine($"seed {Seed}; times in minutes of the game clock from when the storm, its clouds up, is nearest (an hour of the game's day is {gameHour:0} s); the swell felt from {StormSwell.Felt:0.00} m crest to trough");
        TestContext.Out?.WriteLine("place | storm (kind, size) | nearest km | first long waves | swell felt (game hours) | clouds in sight | felt: from (deg off the storm), period s, height m | in sight: off, m | nearest: period s, m | most m");
        var lines = new List<(string name, Seen s, Line l)>();
        foreach (var name in Places)
        {
            var place = At(name);
            var storms = FirstInSight(place, 3, pace);
            Assert.AreEqual(3, storms.Count, $"three storms in sight from {name}");
            foreach (var s in storms)
            {
                var l = Follow(s, place);
                TestContext.Out?.WriteLine($"{name,-8} | {Storms.Kind(s.raised.size),-8} {s.raised.size:0.00} | {l.nearestKm,5:0.0} | {Min(l.longest - l.nearest)} | {Min(l.arrives - l.nearest)} ({(l.arrives - l.nearest) / gameHour,4:0}) | {Min(s.sight - l.nearest)} | {l.offAtArrival,4:0}, {l.periodAtArrival,4:0.0}, {l.heightAtArrival:0.00} | {l.offAtSight,4:0}, {l.heightAtSight:0.00} | {l.periodAtNearest,4:0.0}, {l.heightAtNearest:0.00} | {l.most:0.00}");
                lines.Add((name, s, l));
            }
        }
        foreach (var (name, s, l) in lines)
        {
            Assert.IsFalse(double.IsNaN(l.arrives), $"{name}: the swell of storm {s.key:x} is felt");
            Assert.GreaterOrEqual(l.nearest - l.longest, 1800.0, $"{name}: storm {s.key:x}'s first long waves half an hour of the game clock before it is nearest");
            Assert.GreaterOrEqual(l.nearest - l.arrives, 12.0 * gameHour, $"{name}: storm {s.key:x}'s swell felt 12 hours of the game's day before it is nearest");
            Assert.GreaterOrEqual(s.sight - l.arrives, 120.0, $"{name}: storm {s.key:x}'s swell felt before its clouds are in sight");
            Assert.Less(l.offAtArrival, 25f, $"{name}: storm {s.key:x}'s swell comes from its way");
            if (l.heightAtSight >= 0.05f && l.nearestKm > 2f * Storms.CloudRadius / 1000f) Assert.Less(l.offAtSight, 40f, $"{name}: and from its way as it comes in sight");
            Assert.Greater(l.periodAtArrival, 14f, $"{name}: storm {s.key:x}'s longest waves first");
            Assert.Greater(l.most, l.heightAtArrival + 0.01f, $"{name}: storm {s.key:x}'s swell grows as it nears");
        }
    }

    [Test]
    public void TheSeaHoldsAFewStormSwellsAtOnce()
    {
        var pace = MeasuredAt;
        var ss = new StormSwell();
        TestContext.Out?.WriteLine("place | swells kept (mean, most) | storms raising within reach (mean) | height of the kept storm swells together m (mean, most) | the far swell m");
        foreach (var name in Places)
        {
            var place = At(name);
            int samples = 0, most = 0, sum = 0, raised = 0;
            float heights = 0f, highest = 0f;
            double from = Storms.QuietSeconds(pace) + StormSwell.RaisedBefore;
            for (double t = from; t < from + 6 * 3600.0; t += 300.0)
            {
                ss.Find(Seed, pace.Weather(t), pace, place, false);
                samples++;
                sum += ss.count;
                most = Mathf.Max(most, ss.count);
                raised += ss.raised;
                heights += ss.Height();
                highest = Mathf.Max(highest, ss.Height());
                for (int i = 1; i < ss.count; i++) Assert.LessOrEqual(ss.swells[i].height, ss.swells[i - 1].height, "biggest first");
            }
            TestContext.Out?.WriteLine($"{name,-8} | {(float)sum / samples:0.0}, {most} | {(float)raised / samples:0} | {heights / samples:0.00}, {highest:0.00} | {SeaWaves.FarSwell(Seed, 0.0).height:0.00}");
            Assert.LessOrEqual(most, StormSwell.MostSwells);
            Assert.Less(highest, 2.5f, $"{name}: the storm swells stay a swell");
        }
    }

    [Test]
    public void OneThatPassesFarOffSendsLess()
    {
        var pace = MeasuredAt;
        var place = At("across20");
        var s = FirstInSight(place, 1, pace)[0];
        var r = s.raised;
        var way = r.way;
        var across = new Vector2(-way.y, way.x);
        var track = Storms.Along(r, r.overheadAt, out _);
        TestContext.Out?.WriteLine($"storm {s.key:x} ({Storms.Kind(r.size)} {r.size:0.00}): off its track (km) | most swell m | felt (min before it is overhead)");
        float last = float.MaxValue;
        foreach (float km in new[] { 0f, 10f, 20f, 40f })
        {
            var at = track + across * (km * 1000f);
            float most = 0f;
            double felt = double.NaN;
            for (double c = r.overheadAt - StormSwell.RaisedBefore; c <= r.overheadAt + r.over + StormSwell.DiesAfter; c += 30.0)
            {
                float h = Total(r, at, c).h;
                most = Mathf.Max(most, h);
                if (double.IsNaN(felt) && h >= StormSwell.Felt) felt = c;
            }
            TestContext.Out?.WriteLine($"{km,5:0} | {most:0.00} | {Min(r.overheadAt - felt)}");
            Assert.Less(most, last + 1e-4f, $"less {km} km off its track");
            last = most;
        }
        float ahead = Total(r, track + way * 10000f, r.overheadAt + 600.0).h, behind = Total(r, track - way * 10000f, r.overheadAt + 600.0).h;
        TestContext.Out?.WriteLine($"10 km ahead of its drift {ahead:0.00} m, 10 km behind {behind:0.00} m, as it dies");
        Assert.Greater(ahead, behind);
    }

    [Test]
    public void TheSwellDialAtNoughtGivesNone()
    {
        var pace = MeasuredAt;
        var ss = new StormSwell();
        double t = Storms.QuietSeconds(pace) + 3 * 3600.0;
        foreach (var name in Places)
        {
            ss.Find(Seed, pace.Weather(t), pace, At(name));
            float one = ss.Height();
            var half = pace;
            half[Storms.SwellStrength] = 0.5f;
            ss.Find(Seed, pace.Weather(t), half, At(name));
            float halved = ss.Height();
            var none = pace;
            none[Storms.SwellStrength] = 0f;
            ss.Find(Seed, pace.Weather(t), none, At(name));
            TestContext.Out?.WriteLine($"{name}: storm swells {one:0.00} m at the dial 1, {halved:0.00} at 0.5, {ss.count} at 0");
            Assert.AreEqual(0, ss.count, "none at nought");
            Assert.AreEqual(0f, ss.Height());
            Assert.AreEqual(0.5f * one, halved, 0.02f + 0.05f * one, "half at a half");
        }
    }

    const float EndOn = 0.5f;

    [Test]
    public void TheWavesArePackedForTheSea()
    {
        var pace = MeasuredAt;
        var ss = new StormSwell();
        var place = At("across20");
        double t = Storms.QuietSeconds(pace) + 3 * 3600.0;
        ss.Find(Seed, pace.Weather(t), pace, place);
        Assert.Greater(ss.count, 0, "a storm swell out at sea");
        for (int i = 0; i < ss.count; i++)
            for (int b = 0; b < StormSwell.Bands; b++)
            {
                var (toward, length, a, phase) = ss.Wave(i, b);
                float tag = StormSwell.Tag(i, b);
                TestContext.Out?.WriteLine($"swell {i} band {b}: tag {tag}, toward ({toward.x:0.00}, {toward.y:0.00}), {length:0} m long ({SeaWaves.Period(length):0.0} s), a {a:0.000} m, phase {phase:0.00}; its share here {ss.Share(tag, place):0.00}");
                Assert.IsTrue(StormSwell.IsStormWave(tag));
                Assert.IsFalse(StormSwell.IsStormWave(SwellBend.BentWave(SwellBend.MostIslands - 1, -1f)), "after the bent swell's tags");
                Assert.AreEqual(StormSwell.BandPeriod[b], SeaWaves.Period(length), 0.01f);
                Assert.AreEqual(1f, toward.magnitude, 1e-4f);
            }
        Assert.AreEqual(0f, ss.Share(StormSwell.Tag(StormSwell.MostSwells, 0), place), "no share past the kept");
        var into = new float[StormSwell.MostSwells * StormSwell.NumbersPerSwell];
        ss.Pack(into);
        var again = new StormSwell();
        again.Find(Seed, pace.Weather(t), pace, place);
        var second = new float[into.Length];
        again.Pack(second);
        Assert.AreEqual(into, second, "the same seed the same numbers");
        var home = IslandPlan.Home(Seed);
        var lee = new StormSwell();
        double clock = 0.0;
        bool found = false;
        for (double c = t; c < t + 6 * 3600.0 && !found; c += 600.0)
        {
            lee.Find(Seed, pace.Weather(c), pace, home.centre);
            for (int i = 0; i < lee.count && !found; i++)
            {
                var behind = home.centre + lee.swells[i].toward * 1000f;
                lee.Find(Seed, pace.Weather(c), pace, behind);
                for (int k = 0; k < lee.count; k++)
                {
                    if (Vector2.Dot(lee.swells[k].toward, (behind - home.centre).normalized) < 0.95f || Mathf.Abs(Vector2.Dot(lee.swells[k].toward, new Vector2(Mathf.Cos(home.turn), Mathf.Sin(home.turn)))) > EndOn) continue;
                    float share = lee.Share(StormSwell.Tag(k, 0), behind);
                    TestContext.Out?.WriteLine($"a kilometre behind the home island from storm swell {k} ({lee.swells[k].drawn:0.00} m): its share {share:0.00}");
                    Assert.Less(share, 0.5f, "the home island's lee takes the storm swell too");
                    found = true;
                    clock = c;
                    break;
                }
            }
        }
        Assert.IsTrue(found, $"a storm swell met behind the home island by {clock}");
    }

    [Test]
    public void NoSwellComesOrGoesAtAStep()
    {
        var pace = MeasuredAt;
        var ss = new StormSwell();
        var place = At("across20");
        var last = new Dictionary<int, float>();
        float most = 0f;
        double from = Storms.QuietSeconds(pace) + StormSwell.RaisedBefore, worstAt = 0.0;
        int swaps = 0;
        for (double t = from; t < from + 2 * 3600.0; t += 2.0)
        {
            ss.Find(Seed, pace.Weather(t), pace, place + new Vector2((float)(t - from) * 2f, 0f), false);
            var now = new Dictionary<int, float>();
            for (int i = 0; i < ss.count; i++) now[ss.swells[i].key] = ss.swells[i].drawn;
            bool first = t == from;
            foreach (var k in now.Keys) if (!first && !last.ContainsKey(k)) swaps++;
            foreach (var k in new HashSet<int>(System.Linq.Enumerable.Concat(now.Keys, last.Keys)))
            {
                if (first) break;
                now.TryGetValue(k, out float a);
                last.TryGetValue(k, out float b);
                if (Mathf.Abs(a - b) > most)
                {
                    most = Mathf.Abs(a - b);
                    worstAt = t;
                }
            }
            last = now;
        }
        TestContext.Out?.WriteLine($"over two hours at 2 s steps, sailing at 2 m/s: {swaps} storm swells came into the kept three; the most a kept one's height changed in a step {most * 100f:0.0} cm (at {(worstAt - from) / 60.0:0.0} min)");
        Assert.Less(most, 0.05f, "no storm swell comes or goes at a step");
    }

    [Test]
    public void TheCrestsNeverJump()
    {
        var pace = MeasuredAt;
        var ss = new StormSwell();
        var place = At("across20");
        double from = Storms.QuietSeconds(pace) + StormSwell.RaisedBefore, frame = 0.1, pick = 2.0;
        var last = new Dictionary<(int, int), (Vector2 toward, float length, float phase)>();
        float worst = 0f, turned = 0f, doppler = 0f;
        int compared = 0;
        double nextPick = from;
        for (double t = from; t < from + 3600.0; t += frame)
        {
            var view = place + new Vector2((float)(t - from) * 3f, (float)(t - from) * 1f);
            if (t >= nextPick)
            {
                ss.Find(Seed, pace.Weather(t), pace, view, false);
                nextPick += pick;
            }
            else ss.Follow(pace.Weather(t), pace, view);
            var now = new Dictionary<(int, int), (Vector2, float, float)>();
            for (int i = 0; i < ss.count; i++)
                for (int b = 0; b < StormSwell.Bands; b++)
                {
                    var (toward, length, a, phase) = ss.Wave(i, b);
                    var key = (ss.swells[i].key, b);
                    if (a < 0.005f) continue;
                    now[key] = (toward, length, phase);
                    if (!last.TryGetValue(key, out var was)) continue;
                    float k = 2f * Mathf.PI / length, omega = Mathf.Sqrt(StormSwell.Gravity * k);
                    foreach (var off in new[] { Vector2.zero, new Vector2(300f, 0f), new Vector2(0f, -300f) })
                    {
                        var x = view + off;
                        double before = k * ((double)was.toward.x * x.x + (double)was.toward.y * x.y) - omega * (t - frame) - was.phase;
                        double after = k * ((double)toward.x * x.x + (double)toward.y * x.y) - omega * t - phase;
                        double d = after - before + omega * frame;
                        d -= System.Math.Round(d / (2.0 * System.Math.PI)) * 2.0 * System.Math.PI;
                        worst = Mathf.Max(worst, Mathf.Abs((float)d));
                        if (off == Vector2.zero) doppler = Mathf.Max(doppler, Mathf.Abs((float)d) / (float)(omega * frame));
                    }
                    turned = Mathf.Max(turned, Vector2.Angle(was.toward, toward));
                    compared++;
                }
            last = now;
        }
        TestContext.Out?.WriteLine($"an hour sailing at 3.2 m/s, the storm swells picked every {pick:0} s and followed every {frame:0.0} s: {compared} steps of a band, its way turned at most {turned:0.000} degrees a step; the most a crest slipped in a step at the view and 300 m off it {worst:0.0000} rad (the most the crests at the view ran fast or slow against the wave's own period {doppler * 100f:0.0}%)");
        Assert.Greater(compared, 30000);
        Assert.Less(worst, 0.02f, "a storm swell's crests never jump as its way turns");
        Assert.Less(doppler, 0.35f, "nor run far off their own speed");
    }

    [Test, NonParallelizable, NUnit.Framework.Property("Alone", "times its own sums against a limit, which a fixture beside it on the same core makes it miss")]
    public void ItCostsLittle()
    {
        var pace = MeasuredAt;
        var ss = new StormSwell();
        var place = At("across20");
        double t = Storms.QuietSeconds(pace) + 3 * 3600.0;
        ss.Find(Seed, pace.Weather(t), pace, place);
        const int runs = 20;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < runs; i++) new StormSwell().Find(Seed, pace.Weather(t + i * 400.0), pace, place);
        double cold = watch.Elapsed.TotalMilliseconds / runs;
        watch.Restart();
        for (int i = 0; i < runs; i++) ss.Find(Seed, pace.Weather(t + i * 2.0), pace, place + new Vector2(i * 20f, 0f));
        double warm = watch.Elapsed.TotalMilliseconds / runs;
        TestContext.Out?.WriteLine($"Find: {warm:0.00} ms each 2 s (from the {ss.raised} storms kept from the last gathering), {cold:0.00} ms when it gathers them again (every {StormSwell.Refresh:0} s or {StormSwell.Moves / 1000f:0} km); {ss.weighed} storms' swell worked out to find the biggest");
        Assert.Less(warm, OnTheMac ? 6.0 : 3.0, MacLimit);
        Assert.Less(cold, OnTheMac ? 40.0 : 20.0, MacLimit);
    }
}
