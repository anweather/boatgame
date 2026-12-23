using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

// The game's pressure and fronts read at a place as #1284's program reads them (core/Experiments/E1284/Program.cs): the private sums by reflection, so they are the game's own, at its scale of 10,000 to a hPa; that weather again without one low, which is what says a front adds something; and #1284's own three lows picked the same way, so its kept traces can be checked against these.
public static class FrontRead
{
    public static int Seed = 1;

    public const float HpaPerUnit = 1e-4f, Mean = 1013f, LeastDepth = 0.3f, FrontSeen = WeatherCells.FrontLength - 10000f, LowSeen = 95000f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    delegate void GeometryOf(WeatherCells.Low low, Vector2 rel, Vector2 ahead, Vector2 right, out float sw, out float dw, out float sc, out float dc);

    static MethodInfo Private(string name) => typeof(WeatherCells).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static);

    static readonly Func<Vector2, WeatherCells.Systems, float> RawPressure =
        (Func<Vector2, WeatherCells.Systems, float>)Private("Pressure").CreateDelegate(typeof(Func<Vector2, WeatherCells.Systems, float>));

    static readonly GeometryOf Geometry = (GeometryOf)Private("Geometry").CreateDelegate(typeof(GeometryOf));

    public readonly struct LowId : IEquatable<LowId>
    {
        readonly float a, b, c, d;

        public LowId(WeatherCells.Low low)
        {
            a = low.bendWarm;
            b = low.bendCold;
            c = low.wobbleWarm;
            d = low.wobbleCold;
        }

        public bool Equals(LowId o) => a == o.a && b == o.b && c == o.c && d == o.d;

        public override bool Equals(object o) => o is LowId l && Equals(l);

        public override int GetHashCode() => HashCode.Combine(a, b, c, d);
    }

    public struct Lines
    {
        public float warmAlong, warm, coldAlong, cold;
    }

    public static float Hpa(Vector2 xz, WeatherCells.Systems s) => Mean + RawPressure(xz, s) * HpaPerUnit;

    public static Lines LinesOf(WeatherCells.Low low, Vector2 place, WeatherCells.Systems s)
    {
        var l = new Lines();
        Geometry(low, place - low.at, s.ahead, s.right, out l.warmAlong, out l.warm, out l.coldAlong, out l.cold);
        return l;
    }

    public static Vector2 TowardWarm(WeatherCells.Systems s) => Toward(s, 55f);

    public static Vector2 TowardCold(WeatherCells.Systems s) => Toward(s, 125f);

    static Vector2 Toward(WeatherCells.Systems s, float angle) => -(s.ahead * Mathf.Sin(angle * Mathf.Deg2Rad) - s.right * Mathf.Cos(angle * Mathf.Deg2Rad));

    public static int Find(WeatherCells.Systems s, LowId id, Vector2 place)
    {
        for (int i = 0; i < s.lowCount; i++)
            if ((s.lows[i].at - place).magnitude < 120000f && new LowId(s.lows[i]).Equals(id)) return i;
        return -1;
    }

    public static void Without(WeatherCells.Systems s, int low, WeatherCells.Systems into)
    {
        into.CopyFrom(s);
        if (low < 0) return;
        for (int i = low; i + 1 < into.lowCount; i++) into.lows[i] = into.lows[i + 1];
        into.lowCount--;
        int first = 3 * low, gone = Math.Min(3, into.cellCount - first);
        for (int i = first; i + gone < into.cellCount; i++) into.cells[i] = into.cells[i + gone];
        into.cellCount -= gone;
    }

    public static Vector2 Drift(double weather)
    {
        var way = WeatherCells.Steering(Seed) * 8f;
        return new Vector2((float)(way.x * weather), (float)(way.y * weather));
    }

    public sealed class Picked
    {
        public int low;
        public float km, depth;
        public double peak;
        public Vector2 place;
        public LowId id;
    }

    sealed class Track
    {
        public Vector2 at0;
        public double first = double.NaN, last;
        public float depth;
        public int others;
        public LowId id;
    }

    public const double TraceBefore = 4200.0, TraceAfter = 3600.0, TraceStep = 30.0;

    public static List<Picked> PickedBefore(PaceSettings pace)
    {
        var s = new WeatherCells.Systems();
        var seen = new List<Track>();
        var ahead = WeatherCells.Steering(Seed);
        for (double t = 6000.0; t < 150000.0; t += 150.0)
        {
            WeatherCells.Now(Seed, pace.Weather(t), pace, World.HomeCentre, s, 150000f);
            for (int i = 0; i < s.lowCount; i++)
            {
                var low = s.lows[i];
                var at0 = low.at - ahead * (float)(t * WeatherCells.SystemSpeed);
                var same = seen.FirstOrDefault(f => (World.Near(f.at0, at0) - at0).magnitude < 3000f);
                if (same == null) seen.Add(same = new Track { at0 = at0, id = new LowId(low) });
                if (low.depth > same.depth + 1e-4f)
                {
                    same.depth = low.depth;
                    same.first = t;
                }
                if (low.depth >= same.depth - 1e-4f) same.last = t;
            }
        }
        double Peak(Track f) => Math.Round((f.first + f.last) / 2.0 / TraceStep) * TraceStep;
        Vector2 At(Track f) => f.at0 + ahead * (float)(Peak(f) * WeatherCells.SystemSpeed);
        foreach (var f in seen)
        {
            WeatherCells.Now(Seed, pace.Weather(Peak(f)), pace, At(f), s, 100000f);
            for (int i = 0; i < s.lowCount; i++)
                if (s.lows[i].depth >= 0.3f && (s.lows[i].at - At(f)).magnitude > 3000f && (s.lows[i].at - At(f)).magnitude < 100000f) f.others++;
        }
        var lows = seen.Where(f => f.depth > 0.8f && f.first > TraceBefore && f.last - f.first > 3000.0).OrderBy(f => f.others).ThenBy(Peak).Take(3).OrderBy(Peak).ToList();
        var right = new Vector2(ahead.y, -ahead.x);
        return lows.SelectMany((f, i) => new[] { 15f, 30f, 45f }.Select(km => new Picked
        {
            low = i + 1, km = km, depth = f.depth, peak = Peak(f), id = f.id, place = World.Near(At(f) + right * (km * 1000f), World.HomeCentre),
        })).ToList();
    }

    public static string CheckTraces(List<Picked> picked, PaceSettings pace, string folder)
    {
        int rows = 0, numbers = 0, apart = 0, own = 0;
        float most = 0f, mostOwn = 0f;
        var without = new WeatherCells.Systems();
        foreach (var p in picked)
        {
            var lines = File.ReadAllLines(Path.Combine(folder, $"trace-low{p.low}-{p.km:0}km.csv"));
            var head = lines[0].Split(',').ToList();
            var s = new WeatherCells.Systems();
            for (int r = 1; r < lines.Length; r++)
            {
                var kept = lines[r].Split(',');
                double weather = pace.Weather(p.peak - TraceBefore + (r - 1) * TraceStep);
                WeatherCells.Now(Seed, weather, pace, p.place, s);
                var l = WeatherCells.At(Seed, p.place, Drift(weather), s);
                var seen = l.Seen;
                int at = Find(s, p.id, p.place);
                var front = at >= 0 ? LinesOf(s.lows[at], p.place, s) : default;
                void Same(string name, float v, string form)
                {
                    string was = kept[head.IndexOf(name)];
                    if (was == "") return;
                    numbers++;
                    float off = Mathf.Abs(float.Parse(was, Inv) - float.Parse(v.ToString(form, Inv), Inv));
                    if (off <= 0f) return;
                    apart++;
                    if (name == "hPa") most = Mathf.Max(most, off);
                }
                Same("hPa", Hpa(p.place, s), "0.00");
                if (at >= 0) Same("warm_km", front.warm * 0.001f, "0.0");
                if (at >= 0) Same("cold_km", front.cold * 0.001f, "0.0");
                Same("speed", WeatherCells.Wind(Seed, p.place, s).magnitude, "0.0");
                Same("cirrus", l.cirrus, "0.00");
                Same("high", seen.high, "0.00");
                Same("mid", seen.mid, "0.00");
                Same("rain_sheet", seen.rainSheet, "0.00");
                Same("stratus", seen.stratus, "0.00");
                Same("humidity", seen.humidity, "0.00");
                Same("overcast", seen.overcast, "0.00");
                Same("sees_m", Fog.SeeFar(Seed, p.place, weather, pace), "0");
                rows++;
                if (at < 0) continue;
                Without(s, at, without);
                own++;
                mostOwn = Mathf.Max(mostOwn, Mathf.Abs(Mean + Hpa(p.place, s) - Hpa(p.place, without) - float.Parse(kept[head.IndexOf("own_hPa")], Inv)));
            }
        }
        return $"#1284's nine kept traces read again here: {rows} rows, {numbers} numbers, {apart} of them different in the last printed digit or more (the pressure at most {most.ToString("0.00", Inv)} hPa). A low's own pressure, as what goes when it is taken out here, is within {mostOwn.ToString("0.000", Inv)} hPa of #1284's in all {own} rows that have one.";
    }
}
