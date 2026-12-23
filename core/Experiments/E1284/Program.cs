using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1284: what a crew at a fixed place feels as one of seed 1's lows carries its warm front, warm sector and cold front over it, every 30 s of the weather's time, laid beside the sailor's textbook sequence.
public static class Program
{
    const int Seed = 1;
    const double Step = 30.0, Before = 4200.0, After = 3600.0;
    const float HpaPerUnit = 1e-4f, Mean = 1013f, Wet = 0.35f;
    static readonly float[] Offsets = { 15000f, 30000f, 45000f };
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static readonly Func<Vector2, WeatherCells.Systems, float> RawPressure =
        (Func<Vector2, WeatherCells.Systems, float>)typeof(WeatherCells).GetMethod("Pressure", BindingFlags.NonPublic | BindingFlags.Static)
            .CreateDelegate(typeof(Func<Vector2, WeatherCells.Systems, float>));

    static readonly MethodInfo GeometryOf = typeof(WeatherCells).GetMethod("Geometry", BindingFlags.NonPublic | BindingFlags.Static);

    static void Geometry(WeatherCells.Low low, Vector2 rel, Vector2 ahead, Vector2 right, out float sw, out float dw, out float sc, out float dc)
    {
        var a = new object[] { low, rel, ahead, right, 0f, 0f, 0f, 0f };
        GeometryOf.Invoke(null, a);
        sw = (float)a[4];
        dw = (float)a[5];
        sc = (float)a[6];
        dc = (float)a[7];
    }

    sealed class Row
    {
        public double t;
        public float hpa, from, speed, broadFrom, broadSpeed, gustSpread;
        public float ownHpa, ownFrom, ownSpeed, dw, dc, depth;
        public bool warmOn, coldOn, found;
        public int others;
        public float cirrus, high, mid, rainSheet, stratus, tops, storm, humidity, overcast, rain;
        public float seeFar, airSee;
        public float ownCirrus, ownHigh, ownMid, ownRainSheet, ownStratus, ownTops, ownHumidity, ownAirSee;
    }

    sealed class Found
    {
        public Vector2 at0, at;
        public double peak, first, last;
        public float depth;
        public int others;
    }

    sealed class Passage
    {
        public int low;
        public float km;
        public Found found;
        public Vector2 place;
        public List<Row> rows = new();
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1284-front-sequence";
        Directory.CreateDirectory(folder);
        var pace = PaceSettings.Default;
        var lows = PickLows(pace, 3);
        var passages = new List<Passage>();
        for (int i = 0; i < lows.Count; i++)
            foreach (float km in Offsets)
                passages.Add(new Passage { low = i + 1, km = km * 0.001f, found = lows[i], place = World.Near(lows[i].at + Right() * km, World.HomeCentre) });
        Parallel.ForEach(passages, p => Trace(p, pace));
        foreach (var p in passages) WriteTrace(folder, p);
        var md = new StringBuilder();
        md.AppendLine("# #1284: the numbers");
        md.AppendLine();
        md.AppendLine($"Made by `dotnet run -c Release --project core/Experiments/E1284 -- {folder}`. Seed {Seed}, the default pace, a row every {Step:0} s of the weather's time from {Before / 60:0} minutes before the low's deepest to {After / 60:0} after. Minutes are of the weather's time, which at the default pace is play's.");
        md.AppendLine();
        md.AppendLine($"- **Pressure** is `WeatherCells.Pressure` times {HpaPerUnit.ToString(Inv)} plus {Mean:0}, so a full-depth low's well is 28 hPa deep. \"Felt\" is the whole map's (every low and high in reach); \"own\" is the passing low's alone (the same sum with only that low in it).");
        md.AppendLine("- **Wind:** \"felt\" is `WeatherCells.Wind` (the wind belts, the calms, the fog's stillness, the storms); \"broad\" is `WeatherCells.Unbelted`; \"own\" is the passing low's own pressure turned into wind as `Wind` turns it (across the gradient, 0.35 of it inward), without the steady 3 m/s and the squall. Its way is where it blows from, in compass degrees; a veer is a turn clockwise (+), a back anticlockwise (-). \"Spread\" is the most the felt wind differs 1.5 km away, the nearest thing to a gust the weather's sums hold.");
        md.AppendLine("- **Cloud and rain** are `WeatherCells.At` (seen, as the sky draws it); \"storm\" is a storm cell's or disc's strength, \"rain rows\" the rows with `Local.Rain` over 0.");
        md.AppendLine("- **Seeing:** \"sees\" is `Fog.SeeFar` (fog and its haze only); \"air sees\" is the distance at which the drawn air (`Air.Of` from the weather here, as `WeatherHereNow` makes it, with no fog) leaves 5% of a shape.");
        md.AppendLine("- **Stages** go by the passing low's own fronts (`Geometry`), each counted only along its length as `WeatherCells.Fronts` counts it: far ahead is more than 30 km before the warm front or beyond its end; ahead 30 to 2 km; at the warm front 2 km either side; the warm sector between; at the cold front 3 km either side; behind it 3 to 30 km; well behind past that.");
        md.AppendLine();
        var steer = WeatherCells.Steering(Seed);
        md.AppendLine($"Seed {Seed}'s lows move toward {Mathf.Repeat(Mathf.Atan2(steer.x, steer.y) * Mathf.Rad2Deg, 360f):0} degrees at {WeatherCells.SystemSpeed:0} m/s; the places lie to the right of their tracks, on the warm sector's side.");
        md.AppendLine();
        foreach (var f in lows)
            md.AppendLine($"- Low {lows.IndexOf(f) + 1}: depth {f.depth:0.00}, at its full depth from {f.first:0} to {f.last:0} s of the weather (the traces' minute 0 is the middle, {f.peak:0} s), then at ({f.at.x / 1000f:0} km, {f.at.y / 1000f:0} km), {(World.Near(f.at, World.HomeCentre) - World.HomeCentre).magnitude / 1000f:0} km from home; {f.others} other lows of depth 0.3 or more within 100 km of it then.");
        md.AppendLine();
        Overall(md, passages);
        foreach (var p in passages) Summarise(md, p);
        File.WriteAllText(Path.Combine(folder, "numbers.md"), md.ToString());
        Console.Write(md.ToString());
    }

    static Vector2 Right()
    {
        var a = WeatherCells.Steering(Seed);
        return new Vector2(a.y, -a.x);
    }

    static Vector2 LowAt(Found f, double t) => f.at0 + WeatherCells.Steering(Seed) * (float)(t * WeatherCells.SystemSpeed);

    static List<Found> PickLows(PaceSettings pace, int count)
    {
        var s = new WeatherCells.Systems();
        var seen = new List<Found>();
        var ahead = WeatherCells.Steering(Seed);
        for (double t = 6000.0; t < 150000.0; t += 150.0)
        {
            WeatherCells.Now(Seed, pace.Weather(t), pace, World.HomeCentre, s, 150000f);
            for (int i = 0; i < s.lowCount; i++)
            {
                var low = s.lows[i];
                var at0 = low.at - ahead * (float)(t * WeatherCells.SystemSpeed);
                var same = seen.FirstOrDefault(f => (World.Near(f.at0, at0) - at0).magnitude < 3000f);
                if (same == null)
                {
                    same = new Found { at0 = at0, first = double.NaN };
                    seen.Add(same);
                }
                if (low.depth > same.depth + 1e-4f)
                {
                    same.depth = low.depth;
                    same.first = t;
                }
                if (low.depth >= same.depth - 1e-4f) same.last = t;
            }
        }
        foreach (var f in seen)
        {
            f.peak = Math.Round((f.first + f.last) / 2.0 / Step) * Step;
            f.at = LowAt(f, f.peak);
            WeatherCells.Now(Seed, pace.Weather(f.peak), pace, f.at, s, 100000f);
            f.others = 0;
            for (int i = 0; i < s.lowCount; i++)
                if (s.lows[i].depth >= 0.3f && (s.lows[i].at - f.at).magnitude > 3000f && (s.lows[i].at - f.at).magnitude < 100000f) f.others++;
        }
        return seen.Where(f => f.depth > 0.8f && f.first > Before && f.last - f.first > 3000.0)
            .OrderBy(f => f.others).ThenBy(f => f.peak).Take(count).OrderBy(f => f.peak).ToList();
    }

    static float From(Vector2 w) => Mathf.Repeat(Mathf.Atan2(-w.x, -w.y) * Mathf.Rad2Deg, 360f);

    static float AirSee(WeatherCells.Local seen)
    {
        var air = Air.Of(Air.Clear, seen.Dark, seen.rainSheet, seen.humidity, 0f, 0f, 0f, 0f, Color.white);
        float lo = 0f, hi = 200000f;
        if (air.Seen(hi) > 0.05f) return hi;
        for (int k = 0; k < 40; k++)
        {
            float mid = 0.5f * (lo + hi);
            if (air.Seen(mid) > 0.05f) lo = mid;
            else hi = mid;
        }
        return lo;
    }

    static Vector2 OwnWind(Vector2 xz, WeatherCells.Systems alone)
    {
        const float e = 400f;
        float px = RawPressure(xz + new Vector2(e, 0f), alone) - RawPressure(xz - new Vector2(e, 0f), alone);
        float pz = RawPressure(xz + new Vector2(0f, e), alone) - RawPressure(xz - new Vector2(0f, e), alone);
        var g = new Vector2(px, pz) / (2f * e);
        return new Vector2(-g.y, g.x) - 0.35f * g;
    }

    static void Trace(Passage p, PaceSettings pace)
    {
        var s = new WeatherCells.Systems();
        var alone = new WeatherCells.Systems();
        var ahead = WeatherCells.Steering(Seed);
        alone.ahead = ahead;
        alone.right = Right();
        const float length = WeatherCells.FrontLength - 10000f;
        for (double t = p.found.peak - Before; t <= p.found.peak + After + 1e-6; t += Step)
        {
            double weather = pace.Weather(t);
            WeatherCells.Now(Seed, weather, pace, p.place, s);
            var row = new Row { t = t - p.found.peak, dw = float.NaN, dc = float.NaN };
            var expected = World.Near(LowAt(p.found, t), p.place);
            for (int i = 0; i < s.lowCount; i++)
            {
                var low = s.lows[i];
                if ((low.at - expected).magnitude < 3000f)
                {
                    row.found = true;
                    row.depth = low.depth;
                    alone.lows[0] = low;
                    alone.lowCount = 1;
                    Geometry(low, p.place - low.at, s.ahead, s.right, out float sw, out float dw, out float sc, out float dc);
                    row.dw = dw * 0.001f;
                    row.dc = dc * 0.001f;
                    row.warmOn = low.depth >= 0.3f && sw > 0f && sw < length;
                    row.coldOn = low.depth >= 0.3f && sc > 0f && sc < length;
                }
                else if (low.depth >= 0.3f && (low.at - p.place).magnitude < 100000f) row.others++;
            }
            if (row.found)
            {
                row.ownHpa = Mean + RawPressure(p.place, alone) * HpaPerUnit;
                var own = OwnWind(p.place, alone);
                row.ownFrom = From(own);
                row.ownSpeed = own.magnitude;
            }
            var drift = ahead * 8f * (float)weather;
            if (row.found)
            {
                var lo = WeatherCells.At(Seed, p.place, drift, alone).Seen;
                row.ownCirrus = lo.cirrus;
                row.ownHigh = lo.high;
                row.ownMid = lo.mid;
                row.ownRainSheet = lo.rainSheet;
                row.ownStratus = lo.stratus;
                row.ownTops = lo.tops;
                row.ownHumidity = lo.humidity;
                row.ownAirSee = AirSee(lo);
            }
            var l = WeatherCells.At(Seed, p.place, drift, s);
            var seen = l.Seen;
            var wind = WeatherCells.Wind(Seed, p.place, s);
            var broad = WeatherCells.Unbelted(Seed, p.place, s);
            for (int k = 0; k < 8; k++)
            {
                float a = k * Mathf.PI / 4f;
                var near = p.place + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 1500f;
                row.gustSpread = Mathf.Max(row.gustSpread, (WeatherCells.Wind(Seed, near, s) - wind).magnitude);
            }
            row.hpa = Mean + RawPressure(p.place, s) * HpaPerUnit;
            row.from = From(wind);
            row.speed = wind.magnitude;
            row.broadFrom = From(broad);
            row.broadSpeed = broad.magnitude;
            row.cirrus = l.cirrus;
            row.high = seen.high;
            row.mid = seen.mid;
            row.rainSheet = seen.rainSheet;
            row.stratus = seen.stratus;
            row.tops = seen.tops;
            row.storm = l.storm;
            row.humidity = seen.humidity;
            row.overcast = seen.overcast;
            row.rain = l.Rain;
            row.seeFar = Fog.SeeFar(Seed, p.place, weather, pace);
            row.airSee = AirSee(seen);
            p.rows.Add(row);
        }
    }

    static string F(float v, string f = "0.00") => float.IsNaN(v) ? "" : v.ToString(f, Inv);

    static void WriteTrace(string folder, Passage p)
    {
        var sb = new StringBuilder();
        sb.AppendLine("minute,stage,warm_km,cold_km,depth,other_lows,hPa,own_hPa,from,speed,broad_from,broad_speed,own_from,own_speed,spread_1500m,cirrus,high,mid,rain_sheet,stratus,tops,storm,rain,humidity,overcast,sees_m,air_m,own_cirrus,own_high,own_mid,own_rain_sheet,own_stratus,own_tops,own_humidity,own_air_m");
        foreach (var r in p.rows)
            sb.AppendLine(string.Join(",", (r.t / 60.0).ToString("0.0", Inv), StageKeys[(int)StageOf(r)], F(r.dw, "0.0"), F(r.dc, "0.0"), F(r.depth), r.others.ToString(Inv),
                F(r.hpa), F(r.found ? r.ownHpa : float.NaN), F(r.from, "0"), F(r.speed, "0.0"), F(r.broadFrom, "0"), F(r.broadSpeed, "0.0"), F(r.found ? r.ownFrom : float.NaN, "0"), F(r.found ? r.ownSpeed : float.NaN, "0.0"), F(r.gustSpread, "0.0"),
                F(r.cirrus), F(r.high), F(r.mid), F(r.rainSheet), F(r.stratus), F(r.tops), F(r.storm), F(r.rain), F(r.humidity), F(r.overcast), F(r.seeFar, "0"), F(r.airSee, "0"),
                F(r.ownCirrus), F(r.ownHigh), F(r.ownMid), F(r.ownRainSheet), F(r.ownStratus), F(r.ownTops), F(r.ownHumidity), F(r.ownAirSee, "0")));
        File.WriteAllText(Path.Combine(folder, $"trace-low{p.low}-{p.km:0}km.csv"), sb.ToString());
    }

    enum Stage { Far, Ahead, WarmFront, Sector, ColdFront, Behind, After }

    static readonly string[] StageKeys = { "far", "ahead", "warm", "sector", "cold", "behind", "after" };

    static readonly string[] StageNames = { "far ahead (30 km+ before the warm front)", "ahead of the warm front (30 to 2 km)", "at the warm front (2 km either side)", "warm sector", "at the cold front (3 km either side)", "behind the cold front (3 to 30 km)", "well behind (30 km+)" };

    static Stage StageOf(Row r)
    {
        if (!r.found) return Stage.Far;
        if (r.coldOn && r.dc < -30f) return Stage.After;
        if (r.coldOn && r.dc < -3f) return Stage.Behind;
        if (r.coldOn && r.dc <= 3f) return Stage.ColdFront;
        if (r.warmOn && r.dw > 30f) return Stage.Far;
        if (r.warmOn && r.dw > 2f) return Stage.Ahead;
        if (r.warmOn && r.dw >= -2f) return Stage.WarmFront;
        if (r.dw < -2f && r.dc > 3f) return Stage.Sector;
        if (r.dc < -3f) return r.dc < -30f ? Stage.After : Stage.Behind;
        return Stage.Far;
    }

    static float Turned(IEnumerable<float> froms)
    {
        float turned = 0f;
        float? was = null;
        foreach (float f in froms)
        {
            if (was is float w) turned += Mathf.DeltaAngle(w, f);
            was = f;
        }
        return turned;
    }

    static float Rate(List<Row> g, Func<Row, float> of) => g.Count > 1 ? (of(g[^1]) - of(g[0])) / ((float)(g[^1].t - g[0].t) / 600f) : float.NaN;

    static void Overall(StringBuilder md, List<Passage> passages)
    {
        md.AppendLine("## Every passage, stage by stage");
        md.AppendLine();
        md.AppendLine("The mean over the passages that had the stage (of 9). Pressure change per 10 minutes, first row to last; the veer over the whole stage.");
        md.AppendLine();
        md.AppendLine("| stage | passages | minutes | own hPa per 10 min | felt hPa per 10 min | own veer | felt veer | own speed | felt speed | felt spread | cirrus | high | mid | rain sheet | stratus | storm 0.35+ (rows) | sees, median | air sees, median |");
        md.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (Stage st in Enum.GetValues(typeof(Stage)))
        {
            var groups = passages.Select(p => p.rows.Where(r => StageOf(r) == st).ToList()).Where(g => g.Count > 1).ToList();
            if (groups.Count == 0) continue;
            var all = groups.SelectMany(g => g).ToList();
            float MeanOf(Func<List<Row>, float> f) => groups.Select(f).Where(v => !float.IsNaN(v)).DefaultIfEmpty(float.NaN).Average();
            float Median(Func<Row, float> f)
            {
                var v = all.Select(f).OrderBy(x => x).ToList();
                return v[v.Count / 2];
            }
            md.AppendLine($"| {StageNames[(int)st]} | {groups.Count} | {all.Count * Step / 60.0 / groups.Count:0} | {MeanOf(g => Rate(g, r => r.ownHpa)):+0.00;-0.00} | {MeanOf(g => Rate(g, r => r.hpa)):+0.00;-0.00} | {MeanOf(g => Turned(g.Select(r => r.ownFrom))):+0;-0} | {MeanOf(g => Turned(g.Select(r => r.from))):+0;-0} | {all.Average(r => r.ownSpeed):0.0} | {all.Average(r => r.speed):0.0} | {all.Average(r => r.gustSpread):0.0} | {all.Average(r => r.cirrus):0.00} | {all.Average(r => r.high):0.00} | {all.Average(r => r.mid):0.00} | {all.Average(r => r.rainSheet):0.00} | {all.Average(r => r.stratus):0.00} | {all.Count(r => r.storm >= Wet)} of {all.Count} | {Median(r => r.seeFar) / 1000f:0.0} km | {Median(r => r.airSee) / 1000f:0.0} km |");
        }
        md.AppendLine();
        md.AppendLine("The passing low alone (its own bands, the background's damp air, no other low, high or storm), with the felt wind's way against the broad wind's (the belts' share):");
        md.AppendLine();
        md.AppendLine("| stage | own cirrus | own high | own mid | own rain sheet | own stratus | own tops | own humidity | own air sees, median | broad wind veer | felt wind from, median | broad wind from, median | felt within 30 degrees of broad | fog or haze rows (sees under 10 km) |");
        md.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (Stage st in Enum.GetValues(typeof(Stage)))
        {
            var groups = passages.Select(p => p.rows.Where(r => StageOf(r) == st).ToList()).Where(g => g.Count > 1).ToList();
            if (groups.Count == 0) continue;
            var all = groups.SelectMany(g => g).ToList();
            float Median(Func<Row, float> f)
            {
                var v = all.Select(f).OrderBy(x => x).ToList();
                return v[v.Count / 2];
            }
            float veer = groups.Select(g => Turned(g.Select(r => r.broadFrom))).Average();
            int near = all.Count(r => Mathf.Abs(Mathf.DeltaAngle(r.from, r.broadFrom)) <= 30f);
            md.AppendLine($"| {StageNames[(int)st]} | {all.Average(r => r.ownCirrus):0.00} | {all.Average(r => r.ownHigh):0.00} | {all.Average(r => r.ownMid):0.00} | {all.Average(r => r.ownRainSheet):0.00} | {all.Average(r => r.ownStratus):0.00} | {all.Average(r => r.ownTops):0.00} | {all.Average(r => r.ownHumidity):0.00} | {Median(r => r.ownAirSee) / 1000f:0.0} km | {veer:+0;-0} | {Median(r => r.from):0} | {Median(r => r.broadFrom):0} | {100f * near / all.Count:0}% | {all.Count(r => r.seeFar < 10000f)} of {all.Count} |");
        }
        md.AppendLine();
        md.AppendLine("Round each front, from the passing low's own pressure and wind (10 minutes before the front, at it, and 10 after; the lowest own pressure within those 20 minutes and how many minutes from the front it fell):");
        md.AppendLine();
        md.AppendLine("| passage | warm front | own hPa before, at, after | own wind from before, after | lowest, minutes off | cold front | own hPa before, at, after | own wind from before, after | lowest, minutes off | warm sector, minutes |");
        md.AppendLine("|---|---|---|---|---|---|---|---|---|---|");
        foreach (var p in passages)
        {
            int w = Crossing(p.rows, r => r.warmOn ? r.dw : float.NaN), c = Crossing(p.rows, r => r.coldOn ? r.dc : float.NaN);
            string sector = c >= 0 && w >= 0 ? ((p.rows[c].t - p.rows[w].t) / 60.0).ToString("0", Inv) : "-";
            md.AppendLine($"| low {p.low}, {p.km:0} km | {One(p.rows, w)} | {One(p.rows, c)} | {sector} |");
        }
        md.AppendLine();
    }

    static int Crossing(List<Row> rows, Func<Row, float> d)
    {
        for (int i = 1; i < rows.Count; i++)
        {
            float a = d(rows[i - 1]), b = d(rows[i]);
            if (!float.IsNaN(a) && !float.IsNaN(b) && a > 0f && b <= 0f) return i;
        }
        return -1;
    }

    static string One(List<Row> rows, int at)
    {
        const int n = 20;
        if (at < 0) return "none | - | - | -";
        var before = rows[Math.Max(0, at - n)];
        var after = rows[Math.Min(rows.Count - 1, at + n)];
        var near = rows.Skip(Math.Max(0, at - n)).Take(2 * n + 1).OrderBy(r => r.ownHpa).First();
        return $"minute {rows[at].t / 60.0:0} | {before.ownHpa:0.0}, {rows[at].ownHpa:0.0}, {after.ownHpa:0.0} | {before.ownFrom:0}, {after.ownFrom:0} | {near.ownHpa:0.0}, {(near.t - rows[at].t) / 60.0:+0.0;-0.0;0}";
    }

    static void Summarise(StringBuilder md, Passage p)
    {
        var rows = p.rows;
        md.AppendLine($"## Low {p.low}, a place {p.km:0} km to the right of its track (`trace-low{p.low}-{p.km:0}km.csv`)");
        md.AppendLine();
        md.AppendLine("| stage | minutes | other lows near | own hPa first to last | felt hPa first to last (low, high) | own wind from, veer, speed | felt wind from, veer, speed (max) | spread | cirrus | high | mid | rain sheet | stratus | tops | storm max | rain rows | humidity | sees min | air sees min |");
        md.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (Stage st in Enum.GetValues(typeof(Stage)))
        {
            var g = rows.Where(r => StageOf(r) == st).ToList();
            if (g.Count == 0) continue;
            md.AppendLine($"| {StageNames[(int)st]} | {g.Count * Step / 60.0:0} | {g.Max(r => r.others)} | {g[0].ownHpa:0.0} to {g[^1].ownHpa:0.0} | {g[0].hpa:0.0} to {g[^1].hpa:0.0} ({g.Min(r => r.hpa):0.0}, {g.Max(r => r.hpa):0.0}) | {g[0].ownFrom:0} to {g[^1].ownFrom:0}, {Turned(g.Select(r => r.ownFrom)):+0;-0}, {g.Average(r => r.ownSpeed):0.0} | {g[0].from:0} to {g[^1].from:0}, {Turned(g.Select(r => r.from)):+0;-0}, {g.Average(r => r.speed):0.0} ({g.Max(r => r.speed):0.0}) | {g.Average(r => r.gustSpread):0.0} | {g.Average(r => r.cirrus):0.00} | {g.Average(r => r.high):0.00} | {g.Average(r => r.mid):0.00} | {g.Average(r => r.rainSheet):0.00} | {g.Average(r => r.stratus):0.00} | {g.Average(r => r.tops):0.00} | {g.Max(r => r.storm):0.00} | {g.Count(r => r.rain > 0f)} | {g.Average(r => r.humidity):0.00} | {g.Min(r => r.seeFar) / 1000f:0.0} km | {g.Min(r => r.airSee) / 1000f:0.0} km |");
        }
        md.AppendLine();
    }
}
