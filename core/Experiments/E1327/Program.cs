using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1327 (and #1329's part 2): a storm disc crossing a place on the open sea, as the core's crossing reads it (CrossingSea: the wind felt there and the sea its last minutes' wind raised), measured every SeaEvery seconds through its life: the wind, the sea's height trough to crest, its length and steepness along the wind, the share of the surface breaking (Breakers) and past a breaking slope; and rafts laid adrift beam-on every RaftEvery seconds through it, each for RaftFor, with their greatest heel and whether and when they go over, the crest under them and their heel a second before. Run with today's sea and with the sea that ages (SeaAges, -sea-ages); `find` lists the storms round home to choose from.
public static class Program
{
    const int Seed = QuickRun.Seed;
    const float Dt = CoreBody.PhysicsStep;
    const float SeaEvery = 15f, Transect = 600f, TransectStep = 2f, BreakingSlope = 0.45f, WindEvery = 10f;
    const float RaftFor = 300f, Before = 900f, After = 900f, Over = 90f, Settle = 20f, Relay = 10f;
    const int Tries = 4;
    static float RaftEvery = 120f, RaftsBefore = Before, RaftsAfter = After;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => false;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High { get; set; } = BoatWeight.CrewHigh;
    }

    public sealed class Crew
    {
        public string name;
        public float beam;
        public float[] across = new float[0];
    }

    public struct StormPick
    {
        public Vector2 place;
        public double arrives, leaves;
        public float most, size;
    }

    public struct SeaNow
    {
        public double t;
        public float wind, seaLevel, hs, height, length, steepness, steepest, breaking, folding;
    }

    public sealed class Fate
    {
        public double start, overAt = double.NaN;
        public int relaid;
        public float mostHeel, heelBefore, crestUnder, crestHeight, crestBreaking, steepnessAt, windAt;
        public bool Over => !double.IsNaN(overAt);
    }

    static Vector2[] Places()
    {
        var list = new List<Vector2>();
        foreach (float km in new[] { 25f, 50f })
            for (int k = 0; k < 8; k++)
            {
                float a = (k * 45f + (km > 30f ? 22.5f : 0f)) * Mathf.Deg2Rad;
                list.Add(World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * km * 1000f);
            }
        return list.ToArray();
    }

    public static List<StormPick> Find(double from, double hours)
    {
        var places = Places();
        var all = new List<StormPick>[places.Length];
        Parallel.For(0, places.Length, new ParallelOptions { MaxDegreeOfParallelism = Threads }, p =>
        {
            all[p] = new List<StormPick>();
            foreach (var s in WeatherAhead.Storms(Seed, places[p], from, hours * 3600.0, PaceSettings.Default, 10.0))
                if (!double.IsNaN(s.leaves)) all[p].Add(new StormPick { place = places[p], arrives = s.arrives, leaves = s.leaves, most = s.most, size = s.size });
        });
        return all.SelectMany(x => x).OrderBy(x => x.arrives).ToList();
    }

    public static int Threads = 4;

    static float Tipped(CoreBody b)
    {
        var down = b.InverseTransformDirection(Vector3.down);
        return down.y > 0f ? 180f - Mathf.Asin(Mathf.Clamp01(new Vector2(down.x, down.z).magnitude)) * Mathf.Rad2Deg : Mathf.Asin(Mathf.Clamp01(new Vector2(down.x, down.z).magnitude)) * Mathf.Rad2Deg;
    }

    static Vector3 Along(SeaWeather w)
    {
        var a = new Vector3(w.windToward.x, 0f, w.windToward.y);
        return a.sqrMagnitude < 1e-4f ? Vector3.forward : a.normalized;
    }

    public static SeaNow Measure(OpenSea sea, SeaWeather w, Vector3 at, double t)
    {
        var along = Along(w);
        var side = new Vector3(-along.z, 0f, along.x);
        int n = (int)(Transect / TransectStep) + 1;
        var h = new float[n];
        float height = 0f, length = 0f, steepest = 0f;
        int breaking = 0, folding = 0, points = 0;
        foreach (float off in new[] { -150f, 0f, 150f })
        {
            float mean = 0f;
            for (int i = 0; i < n; i++)
            {
                var p = at + side * off + along * (i * TransectStep - Transect * 0.5f);
                h[i] = sea.HeightAt(p);
                mean += h[i];
                if (sea.BreakingAt(p) > 0f) folding++;
                points++;
            }
            mean /= n;
            float lo = float.MaxValue, hi = float.MinValue;
            int crossings = 0;
            for (int i = 0; i < n; i++)
            {
                lo = Mathf.Min(lo, h[i]);
                hi = Mathf.Max(hi, h[i]);
                if (i == 0) continue;
                float slope = Mathf.Abs(h[i] - h[i - 1]) / TransectStep;
                steepest = Mathf.Max(steepest, slope);
                if (slope > BreakingSlope) breaking++;
                if ((h[i] - mean) * (h[i - 1] - mean) < 0f) crossings++;
            }
            height += Mathf.Max(hi - lo, 0.01f) / 3f;
            length += (crossings > 0 ? 2f * Transect / crossings : 2f * Transect) / 3f;
        }
        return new SeaNow
        {
            t = t, wind = w.windStrength, seaLevel = w.SeaStrength, hs = sea.waves.SignificantHeight, height = height, length = length,
            steepness = length / height, steepest = steepest, breaking = breaking * 100f / (3 * (n - 1)), folding = folding * 100f / points,
        };
    }

    public static List<SeaNow> SeaThrough(StormPick s)
    {
        var crossing = new CrossingSea(Seed, PaceSettings.Default);
        var at = new Vector3(s.place.x, 0f, s.place.y);
        var list = new List<SeaNow>();
        for (double t = s.arrives - Before; t <= s.leaves + After; t += SeaEvery)
        {
            var w = crossing.At(at, t);
            crossing.sea.strength = w.windStrength;
            list.Add(Measure(crossing.sea, w, at, t));
        }
        return list;
    }

    static BoatDesign Wide(float beam)
    {
        var d = BoatDesign.Raft;
        if (beam <= 0f || beam == d.beam) return d;
        d.mass *= beam / d.beam;
        d.beam = beam;
        return d;
    }

    public static Fate Adrift(StormPick s, double start, Crew crew)
    {
        Fate f = null;
        for (int tries = 0; tries < Tries; tries++)
        {
            f = Once(s, start + tries * Relay, crew);
            f.relaid = tries;
            if (!f.Over || f.overAt - f.start >= Settle) return f;
        }
        return f;
    }

    static Fate Once(StormPick s, double start, Crew crew)
    {
        var crossing = new CrossingSea(Seed, PaceSettings.Default);
        var at = new Vector3(s.place.x, 0f, s.place.y);
        var w = crossing.At(at, start);
        crossing.Ahead(at, start);
        var wind = Along(w);
        float yaw = Mathf.Atan2(wind.x, wind.z) * Mathf.Rad2Deg + 90f;
        var d = Wide(crew.beam);
        var boat = new CoreBoat(d, crossing.sea, at, yaw);
        foreach (float x in crew.across) boat.crew.Add(new Hand { Place = new Vector3(x, 0f, 0f) });
        boat.time = start;
        crossing.sea.strength = w.windStrength;
        boat.LayOnSea();
        var f = new Fate { start = start };
        var heels = new Queue<float>();
        float time = 0f, next = 0f;
        int perSecond = Mathf.RoundToInt(1f / Dt);
        while (time < RaftFor)
        {
            if (time >= next)
            {
                next += WindEvery;
                crossing.Ahead(boat.body.position, boat.time + WindEvery);
                crossing.sea.strength = crossing.weather.windStrength;
            }
            boat.wind = crossing.Blend(boat.time);
            boat.Tick(Dt);
            time += Dt;
            float heel = Tipped(boat.body);
            heels.Enqueue(heel);
            if (heels.Count > perSecond) heels.Dequeue();
            f.mostHeel = Mathf.Max(f.mostHeel, heel);
            if (heel > Over)
            {
                f.overAt = boat.time;
                f.heelBefore = heels.Peek();
                var p = boat.body.position;
                var along = Along(crossing.weather);
                float lo = float.MaxValue, hi = float.MinValue;
                for (float x = -60f; x <= 60f; x += 2f)
                {
                    float y = crossing.sea.HeightAt(p + along * x);
                    lo = Mathf.Min(lo, y);
                    hi = Mathf.Max(hi, y);
                }
                f.crestUnder = crossing.sea.HeightAt(p);
                f.crestHeight = hi - lo;
                f.crestBreaking = crossing.sea.BreakingAt(p);
                var m = Measure(crossing.sea, crossing.weather, p, boat.time);
                f.steepnessAt = m.steepness;
                f.windAt = crossing.weather.windStrength;
                break;
            }
        }
        return f;
    }

    public static List<Fate> Rafts(StormPick s, Crew crew)
    {
        var starts = new List<double>();
        for (double t = s.arrives - RaftsBefore + RaftEvery; t <= s.leaves + RaftsAfter - RaftFor; t += RaftEvery) starts.Add(t);
        var fates = new Fate[starts.Count];
        Parallel.For(0, starts.Count, new ParallelOptions { MaxDegreeOfParallelism = Threads }, i => fates[i] = Adrift(s, starts[i], crew));
        return fates.ToList();
    }

    static string Min(double t, StormPick s) => string.Format(Inv, "{0:+0.0;-0.0;0.0}", (t - s.arrives) / 60.0);

    public static string SeaTable(StormPick s, List<SeaNow> today, List<SeaNow> aged)
    {
        var r = new StringBuilder();
        r.AppendLine("| min from its arrival | wind level | sea level | Hs today | trough to crest today | length today | steepness today (1 in) | breaking today (%) | folding today (%) | trough to crest aged | length aged | steepness aged (1 in) | breaking aged (%) | folding aged (%) |");
        r.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        for (int i = 0; i < today.Count; i++)
        {
            var a = today[i];
            var b = aged[i];
            if (i % 4 != 0) continue;
            r.AppendLine(string.Format(Inv, "| {0} | {1:0.0} | {2:0.0} | {3:0.0} | {4:0.0} | {5:0} | {6:0} | {7:0.0} | {8:0.0} | {9:0.0} | {10:0} | {11:0} | {12:0.0} | {13:0.0} |",
                Min(a.t, s), a.wind, a.seaLevel, a.hs, a.height, a.length, a.steepness, a.breaking, a.folding, b.height, b.length, b.steepness, b.breaking, b.folding));
        }
        return r.ToString();
    }

    public static string RaftTable(StormPick s, List<Fate> today, List<Fate> aged)
    {
        var r = new StringBuilder();
        r.AppendLine("| laid at (min from its arrival) | today: most heel | today: over at (min) | aged: most heel | aged: over at (min) |");
        r.AppendLine("|---|---|---|---|---|");
        for (int i = 0; i < today.Count; i++)
            r.AppendLine(string.Format(Inv, "| {0} | {1:0} | {2} | {3:0} | {4} |", Min(today[i].start, s), today[i].mostHeel, today[i].Over ? Min(today[i].overAt, s) : "-", aged[i].mostHeel, aged[i].Over ? Min(aged[i].overAt, s) : "-"));
        return r.ToString();
    }

    public static string Moments(StormPick s, string name, List<Fate> fates)
    {
        var r = new StringBuilder();
        var over = fates.Where(f => f.Over).ToList();
        r.AppendLine(string.Format(Inv, "{0}: {1} of {2} over, {3} past 60 deg, the most heel {4:0} deg on the median, {5} laid again for going over as she was laid", name, over.Count, fates.Count, fates.Count(f => f.mostHeel > 60f), fates.Select(f => f.mostHeel).OrderBy(x => x).ElementAt(fates.Count / 2), fates.Count(f => f.relaid > 0)));
        foreach (var f in over)
            r.AppendLine(string.Format(Inv, "- laid at {0} min, over at {1} min: the wind level {2:0.0}, the wave under her {3:0.0} m trough to crest, she {4:+0.0;-0.0} m from the mean, breaking {5:0.00} under her, the sea 1 in {6:0}; her heel a second before {7:0} deg",
                Min(f.start, s), Min(f.overAt, s), f.windAt, f.crestHeight, f.crestUnder, f.crestBreaking, f.steepnessAt, f.heelBefore));
        return r.ToString();
    }

    static StormPick Pick(List<StormPick> storms, Func<StormPick, bool> which) =>
        storms.Where(which).OrderByDescending(x => x.leaves - x.arrives).ThenByDescending(x => x.size).First();

    public static void Picture(string path, StormPick s, double[] minutes)
    {
        const int Side = 300, Head = 22;
        const float Metres = 2f;
        var png = new Png(Side * 2, (Side + Head) * minutes.Length);
        var at = new Vector3(s.place.x, 0f, s.place.y);
        for (int row = 0; row < minutes.Length; row++)
            for (int k = 0; k < 2; k++)
            {
                SeaAges.On = k == 1;
                var crossing = new CrossingSea(Seed, PaceSettings.Default);
                double t = s.arrives + minutes[row] * 60.0;
                var w = crossing.At(at, t);
                crossing.sea.strength = w.windStrength;
                var m = Measure(crossing.sea, w, at, t);
                var along = Along(w);
                var side = new Vector3(-along.z, 0f, along.x);
                int ox = k * Side, oy = row * (Side + Head);
                var h = new float[Side + 1, Side + 1];
                Parallel.For(0, Side + 1, new ParallelOptions { MaxDegreeOfParallelism = Threads }, py =>
                {
                    for (int px = 0; px <= Side; px++) h[px, py] = crossing.sea.HeightAt(at + along * ((px - Side / 2) * Metres) + side * ((py - Side / 2) * Metres));
                });
                Parallel.For(0, Side, new ParallelOptions { MaxDegreeOfParallelism = Threads }, py =>
                {
                    for (int px = 0; px < Side; px++)
                    {
                        var p = at + along * ((px - Side / 2) * Metres) + side * ((py - Side / 2) * Metres);
                        float slope = (h[px + 1, py] - h[px, py]) / Metres;
                        float lit = Mathf.Clamp01(0.55f - slope * 1.6f + h[px, py] * 0.02f);
                        float foam = crossing.sea.BreakingAt(p);
                        float r = Mathf.Lerp(20f, 120f, lit), g = Mathf.Lerp(45f, 160f, lit), b = Mathf.Lerp(70f, 190f, lit);
                        r = Mathf.Lerp(r, 240f, foam);
                        g = Mathf.Lerp(g, 240f, foam);
                        b = Mathf.Lerp(b, 240f, foam);
                        png.Set(ox + px, oy + Head + py, (byte)r, (byte)g, (byte)b);
                    }
                });
                Font.Write(png, ox + 4, oy + 4, string.Format(Inv, "{0} {1:+0;-0} min: {2:0.0} m, {3:0} m long, 1 in {4:0}", k == 1 ? "aged" : "today", minutes[row], m.height, m.length, m.steepness), 1, 230, 230, 230);
            }
        SeaAges.On = false;
        png.Save(path);
    }

    public static int Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "all";
        double from = args.Length > 1 ? double.Parse(args[1], Inv) : 24 * 3600.0;
        double hours = args.Length > 2 ? double.Parse(args[2], Inv) : 48.0;
        var storms = Find(from, hours);
        if (what == "picture")
        {
            Picture(args.Length > 3 ? args[3] : "sea.png", Pick(storms, x => x.size >= 0.8f), new[] { 3.0, 25.0 });
            return 0;
        }
        if (what == "find")
        {
            foreach (var s in storms)
                Console.WriteLine(string.Format(Inv, "({0:0}, {1:0}) arrives {2:0} s, overhead {3:0.0} min, size {5:0.00}", s.place.x, s.place.y, s.arrives, (s.leaves - s.arrives) / 60.0, s.most, s.size));
            return 0;
        }
        var picks = new List<(string name, StormPick s)>
        {
            ("the greatest storm", Pick(storms, x => x.size >= 0.8f)),
            ("a middling storm", Pick(storms, x => x.size >= 0.4f && x.size < 0.8f)),
        };
        if (what == "1329")
        {
            picks.RemoveAt(1);
            RaftEvery = 60f;
            RaftsBefore = 2f * RaftEvery;
            RaftsAfter = RaftFor;
        }
        var crews = new List<Crew>();
        if (what == "all" || what == "1327") crews.Add(new Crew { name = "no crew" });
        if (what == "all" || what == "1329")
        {
            float half = BoatDesign.Raft.beam * 0.5f - 0.2f;
            crews.Add(new Crew { name = "no crew" });
            crews.Add(new Crew { name = "one on her middle", across = new[] { 0f } });
            crews.Add(new Crew { name = "two on her middle", across = new[] { 0f, 0f } });
            crews.Add(new Crew { name = "two on the weather side", across = new[] { -half, -half } });
            crews.Add(new Crew { name = "two on the lee side", across = new[] { half, half } });
            crews.Add(new Crew { name = "3 m beam, two on her middle", beam = 3f, across = new[] { 0f, 0f } });
            crews.Add(new Crew { name = "3.5 m beam, two on her middle", beam = 3.5f, across = new[] { 0f, 0f } });
            crews = crews.GroupBy(c => c.name).Select(g => g.First()).ToList();
        }
        var o = new StringBuilder();
        foreach (var (name, s) in picks)
        {
            o.AppendLine(string.Format(Inv, "## {0}: over ({1:0}, {2:0}) from {3:0} s of the world, overhead {4:0.0} min, size {5:0.00}", name, s.place.x, s.place.y, s.arrives, (s.leaves - s.arrives) / 60.0, s.size));
            o.AppendLine();
            SeaAges.On = false;
            if (what != "1329")
            {
                var seaToday = SeaThrough(s);
                SeaAges.On = true;
                var seaAged = SeaThrough(s);
                o.AppendLine("### The sea through its life, every minute");
                o.AppendLine();
                o.Append(SeaTable(s, seaToday, seaAged));
                o.AppendLine();
            }
            foreach (var crew in crews)
            {
                SeaAges.On = false;
                var today = Rafts(s, crew);
                SeaAges.On = true;
                var aged = Rafts(s, crew);
                SeaAges.On = false;
                o.AppendLine($"### The raft adrift beam-on, {crew.name}, {RaftFor / 60f:0} min each, one laid every {RaftEvery / 60f:0} min");
                o.AppendLine();
                o.Append(RaftTable(s, today, aged));
                o.AppendLine();
                o.Append(Moments(s, "today", today));
                o.Append(Moments(s, "aged", aged));
                o.AppendLine();
                Console.Error.WriteLine($"{name}, {crew.name}: done");
            }
        }
        Console.Write(o.ToString());
        return 0;
    }
}
