using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A crew standing at one place of the open sea for days on end (#1285): the pressure there every half minute, each front that passes and each storm that comes, the glass's falls and what was behind them, and for each front how many minutes' warning the glass gave against the crew's own eyes and skin.
public sealed class Watch
{
    public const double LookBack = 3600.0, StillFelt = 180.0, Behind = 1800.0, JumpWithin = 900.0;
    public const int Glimpse = Glass.Held, LongLook = 6;

    public sealed class Front
    {
        public Watch at;
        public bool cold;
        public double t, before = double.NegativeInfinity;
        public float depth, along;
        public FrontRead.LowId low;
        public double alone, day, night, felt, real, realNoStorms, realLongLook, jump = double.NaN;
        public readonly Dictionary<Glass.Rule, double> glass = new();
        public double darkMinutes, foggedMinutes, shutMinutes, window;
        public FromDeck.Shown[] seen;
        public int first, start;

        public double Told => glass[Glass.Set];
    }

    public sealed class Fall
    {
        public Watch at;
        public double from, to;
        public Front front;
        public float nearestLow, hpa;
        public Came came;
    }

    public struct Came
    {
        public bool wind, rain, storm;

        public readonly bool Nothing => !wind && !rain && !storm;
    }

    public int seed;
    public string name;
    public Vector2 place;
    public double from;
    public float[] hpa, nearestLow;
    public bool[] storm;
    public readonly List<Front> fronts = new();

    public double At(int k) => from + k * Glass.Step;

    public int Of(double t) => (int)Math.Ceiling((t - from) / Glass.Step);

    public static Watch Keep(string name, Vector2 place, double from, double span, PaceSettings pace)
    {
        int count = (int)Math.Round(span / Glass.Step) + 1;
        var w = new Watch { seed = FrontRead.Seed, name = name, place = place, from = from, hpa = new float[count], nearestLow = new float[count], storm = new bool[count] };
        var s = new WeatherCells.Systems();
        var was = new Dictionary<FrontRead.LowId, (int k, FrontRead.Lines lines)>();
        for (int k = 0; k < count; k++)
        {
            double t = w.At(k);
            WeatherCells.Now(FrontRead.Seed, pace.Weather(t), pace, place, s, 40000f);
            w.hpa[k] = FrontRead.Hpa(place, s);
            w.storm[k] = WeatherCells.StormAt(place, s) >= WeatherAhead.StormOverhead;
            w.nearestLow[k] = float.PositiveInfinity;
            for (int i = 0; i < s.lowCount; i++)
            {
                var low = s.lows[i];
                float away = (low.at - place).magnitude;
                if (away > FrontRead.LowSeen) continue;
                if (low.depth >= FrontRead.LeastDepth) w.nearestLow[k] = Mathf.Min(w.nearestLow[k], away);
                var id = new FrontRead.LowId(low);
                var now = FrontRead.LinesOf(low, place, s);
                if (was.TryGetValue(id, out var last) && last.k == k - 1 && low.depth >= FrontRead.LeastDepth)
                {
                    w.Crosses(last.lines.warm, now.warm, now.warmAlong, false, t, low);
                    w.Crosses(last.lines.cold, now.cold, now.coldAlong, true, t, low);
                }
                was[id] = (k, now);
            }
        }
        w.fronts.Sort((a, b) => a.t.CompareTo(b.t));
        for (int i = 1; i < w.fronts.Count; i++) w.fronts[i].before = w.fronts[i - 1].t;
        return w;
    }

    void Crosses(float before, float now, float along, bool cold, double t, WeatherCells.Low low)
    {
        if (before <= 0f || now > 0f || along <= 0f || along >= FrontRead.FrontSeen) return;
        fronts.Add(new Front { at = this, cold = cold, t = t - Glass.Step * (double)(-now / (before - now)), depth = low.depth, along = along, low = new FrontRead.LowId(low) });
    }

    public void Judge(Front f, PaceSettings pace)
    {
        double Since(int look) => Math.Max(Math.Max(f.t - LookBack, f.before + StillFelt + look * 60.0), from + 780.0);
        int longest = Glass.Tried.Max(r => r.look), first = Math.Max(0, Of(Math.Max(f.t - LookBack, f.before + StillFelt)) - 2 * longest - 2), last = Math.Min(hpa.Length - 1, Of(f.t) - 1 + Glass.Held);
        var deck = new FromDeck();
        var seen = new FromDeck.Shown[last - first + 1];
        var bare = new float[last + 1];
        for (int k = first; k <= last; k++)
        {
            seen[k - first] = deck.Look(place, At(k), pace, f.low, f.cold);
            bare[k] = seen[k - first].hpaWithout;
        }
        int start = Of(Since(Glass.Set.look)), end = Of(f.t) - 1;
        f.seen = seen;
        f.first = first;
        f.start = start;
        double First(int since, Func<int, bool> shows, int held = Glimpse)
        {
            for (int k = since; k <= end; k++)
            {
                bool holds = true;
                for (int h = 0; h <= held && k + h <= last && holds; h++) holds = shows(k + h);
                if (holds) return (f.t - At(k)) / 60.0;
            }
            return 0.0;
        }
        double Sky(Func<FromDeck.Shown, bool> of, int held = Glimpse) => Math.Max(f.felt, First(start, k => of(seen[k - first]), held));
        f.felt = First(start, k => k - first >= Glass.Set.Back && FromDeck.Felt(seen[k - first], seen[k - first - Glass.Set.Back]));
        f.alone = Sky(s => s.alone);
        f.day = Sky(s => s.day);
        f.night = Sky(s => s.dark);
        f.real = Sky(s => s.real);
        f.realNoStorms = Sky(s => s.realNoStorms);
        f.realLongLook = Sky(s => s.real, LongLook);
        foreach (var rule in Glass.Tried)
            f.glass[rule] = First(Math.Max(first + rule.Back + 2, Of(Since(rule.look))), k => Glass.Fallen(hpa, k, rule) && !Glass.Fallen(bare, k, rule));
        if (f.cold)
            for (int k = Of(f.t); k <= Of(f.t + JumpWithin) && double.IsNaN(f.jump); k++)
                if (Glass.Jumped(hpa, k, Glass.Set)) f.jump = (At(k) - f.t) / 60.0;
        double Minutes(Func<FromDeck.Shown, bool> of) => seen.Skip(start - first).Take(end - start + 1).Count(of) * Glass.Step / 60.0;
        f.darkMinutes = Minutes(s => s.night && !s.moonlit);
        f.foggedMinutes = Minutes(s => s.fogged);
        f.shutMinutes = Minutes(s => s.shut);
        f.window = Math.Max(0, end - start + 1) * Glass.Step / 60.0;
    }

    public Front FrontWithin(double t, double seconds) => fronts.FirstOrDefault(f => f.t > t && f.t <= t + seconds);

    public List<Fall> FallsOf(Glass.Rule rule, double since, double until)
    {
        var falls = new List<Fall>();
        foreach (var (a, b) in Glass.Falls(hpa, rule))
        {
            double t = At(a);
            if (t < since || t > until) continue;
            int end = Math.Min(hpa.Length - 1, a + (int)(Behind / Glass.Step));
            var f = new Fall { at = this, from = t, to = At(b), hpa = Glass.Needle(hpa, a - rule.Back) - Glass.Needle(hpa, b), nearestLow = float.PositiveInfinity, front = FrontWithin(t, Behind) };
            for (int k = a; k <= end; k++) f.nearestLow = Mathf.Min(f.nearestLow, nearestLow[k]);
            falls.Add(f);
        }
        return falls;
    }

    public Came CameAfter(double t, PaceSettings pace)
    {
        var s = new WeatherCells.Systems();
        var came = new Came();
        float before = 0f;
        for (double at = t; at <= t + Behind; at += 60.0)
        {
            double weather = pace.Weather(at);
            WeatherCells.Now(FrontRead.Seed, weather, pace, place, s);
            float level = WeatherCells.Strength(WeatherCells.Wind(FrontRead.Seed, place, s).magnitude);
            if (at == t) before = level;
            came.wind |= level - before >= 1f;
            came.rain |= WeatherCells.At(FrontRead.Seed, place, FrontRead.Drift(weather), s).rainSheet >= FromDeck.Raining;
            came.storm |= WeatherCells.StormAt(place, s) >= WeatherAhead.StormOverhead;
        }
        return came;
    }
}
