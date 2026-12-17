using System.Collections.Generic;
using UnityEngine;

// A fog bank as a long oval drifting with the wind (experiment #1297, off by default; -fog-banks turns it on in place of the round banks over fixed sites): one bank a site of its own lattice (BankKm apart) in each Every of fogDays' periods, where the wind at the site is light (under Fog.WindFrom) and no storm is near as it forms; LeastWide to MostWide across and LongBy times that along the wind it formed in, drifting with that wind at Drifts of its speed (LeastDrift to MostDrift m/s); it forms over Forms, lies LeastLasts to MostLasts, and lifts over Lifts. Its edge is a grey wall Fog.Rim deep; outside it the haze and the easing wind of today's signs (Fog.HazeOut, Fog.EaseOut); its top LeastTop to MostTop above the sea, so a mast or an island's top stands over it. A pure sum of the seed, the clock and the place (D2); each bank's plan is kept per thread.
public static class FogBanks
{
    public const string Flag = "-fog-banks";

    public static bool On = CommandLine.Has(Flag);

    public const float LeastWide = 2000f, MostWide = 5000f, LeastLong = 3f, MostLong = 5f, Drifts = 0.5f, LeastDrift = 1f, MostDrift = 3f, Forms = 120f, Lifts = 120f, LeastTop = 8f, MostTop = 20f, BankKm = 20f;

    public static float LeastLasts = 1200f, MostLasts = 3600f, Every = 3f;

    const int Salt = 40;

    public struct Bank
    {
        public Vector2 born, along, drift;
        public double start;
        public float lasts, halfWide, halfLong, top;
        public bool none;

        public readonly Vector2 At(double clock) => born + drift * (float)(clock - start);

        public readonly float Life(double clock)
        {
            float u = (float)(clock - start);
            return S(0f, Forms, u) * (1f - S(lasts, lasts + Lifts, u));
        }

        public readonly float EdgeFrom(Vector2 xz, double clock)
        {
            var rel = World.Offset(At(clock), xz);
            var across = new Vector2(-along.y, along.x);
            float a = Vector2.Dot(rel, along) / halfLong, c = Vector2.Dot(rel, across) / halfWide, q = Mathf.Sqrt(a * a + c * c);
            if (q < 1e-6f) return -halfWide;
            float ga = a / (halfLong * q), gc = c / (halfWide * q);
            return (q - 1f) / Mathf.Sqrt(ga * ga + gc * gc);
        }
    }

    public static float Spacing => World.Fit(BankKm * 1000f);

    public static double Period(PaceSettings pace) => Fog.Period(pace) * Every;

    public static float Reach => 0.5f * MostLong * MostWide + MostDrift * (MostLasts + Lifts) + Fog.EaseOut;

    public static Fog.Amounts At(int seed, Vector2 xz, double weather, PaceSettings pace)
    {
        var found = default(Fog.Amounts);
        double clock = Storms.Clock(weather, pace);
        var near = listed ??= new List<Bank>();
        Near(seed, clock, pace, xz, 0f, near);
        float lead = pace[Fog.FogSignMinutes] * 60f;
        foreach (var b in near)
        {
            float e = b.EdgeFrom(xz, clock), u = (float)(clock - b.start), life = b.Life(clock);
            found.fog = Mathf.Max(found.fog, life * S(0f, -Fog.Rim, e));
            found.haze = Mathf.Max(found.haze, S(Fog.HazeOut, Fog.HazeOut - Fog.SignRim, e) * S(-2f * lead / 3f, 0f, u) * (1f - S(b.lasts, b.lasts + Lifts, u)));
            found.ease = Mathf.Max(found.ease, S(Fog.EaseOut, Fog.EaseOut - Fog.SignRim, e) * S(-lead, -lead + Fog.Eases, u) * (1f - S(b.lasts, b.lasts + Lifts, u)));
        }
        if (found.fog > 0f || found.haze > 0f) found.deep = 1f;
        return found;
    }

    public static bool Coming(int seed, Vector2 xz, double weather, PaceSettings pace, float within)
    {
        double clock = Storms.Clock(weather, pace);
        var near = listed ??= new List<Bank>();
        Near(seed, clock, pace, xz, within, near);
        foreach (var b in near)
            if (b.EdgeFrom(xz, clock) < within) return true;
        return false;
    }

    public static void Near(int seed, double clock, PaceSettings pace, Vector2 xz, float reach, List<Bank> into)
    {
        into.Clear();
        if (pace[Fog.FogDays] <= 0f || pace.weatherPace <= 0f) return;
        xz = World.Wrap(xz);
        float spacing = Spacing, row = spacing * 0.8660254f, lead = pace[Fog.FogSignMinutes] * 60f;
        double period = Period(pace);
        int ring = 1 + Mathf.CeilToInt((Reach + reach) / spacing);
        float fj = xz.y / row;
        long cj = (long)System.Math.Round(fj), ci = (long)System.Math.Round(xz.x / spacing - fj * 0.5f);
        for (long j = cj - ring; j <= cj + ring; j++)
            for (long i = ci - ring; i <= ci + ring; i++)
            {
                long c = World.Column(i, j * 0.5, spacing, World.CellsAround(spacing));
                var site = new Vector2((float)((i + j * 0.5) * spacing) + (Seeded.Fog(seed, c, j, 0, 0, Salt) - 0.5f) * 0.4f * spacing, (float)(j * row) + (Seeded.Fog(seed, c, j, 0, 0, Salt + 1) - 0.5f) * 0.4f * spacing);
                if (World.Distance(site, xz) > Reach + reach + spacing) continue;
                double phase = (((c - j) % 3 + 3) % 3) / 3.0;
                long g0 = (long)System.Math.Floor(clock / period - phase);
                for (long g = g0 - 1; g <= g0; g++)
                {
                    var b = Plan(seed, c, j, g, site, phase, pace);
                    if (b.none || clock < b.start - lead || clock > b.start + b.lasts + Lifts) continue;
                    b.born = World.Near(b.born, xz);
                    if (b.EdgeFrom(xz, clock) <= reach + Fog.EaseOut) into.Add(b);
                }
            }
    }

    readonly struct Key : System.IEquatable<Key>
    {
        readonly int seed;
        readonly long i, j, g;
        readonly float least, most, every;
        readonly PaceSettings pace;

        public Key(int seed, long i, long j, long g, PaceSettings pace)
        {
            this.seed = seed;
            this.i = i;
            this.j = j;
            this.g = g;
            this.pace = pace;
            least = LeastLasts;
            most = MostLasts;
            every = Every;
        }

        public bool Equals(Key o) => seed == o.seed && i == o.i && j == o.j && g == o.g && least == o.least && most == o.most && every == o.every && pace.Equals(o.pace);

        public override bool Equals(object o) => o is Key k && Equals(k);

        public override int GetHashCode() => System.HashCode.Combine(seed, i, j, g, least, most, every, pace.GetHashCode());
    }

    [System.ThreadStatic] static Dictionary<Key, Bank> known;
    [System.ThreadStatic] static List<Bank> listed;
    [System.ThreadStatic] static WeatherCells.Systems air;

    static Bank Plan(int seed, long i, long j, long g, Vector2 site, double phase, PaceSettings pace)
    {
        known ??= new Dictionary<Key, Bank>();
        var key = new Key(seed, i, j, g, pace);
        if (known.TryGetValue(key, out var found)) return found;
        if (known.Count > 8192) known.Clear();
        found = Make(seed, i, j, g, site, phase, pace);
        known[key] = found;
        return found;
    }

    static Bank Make(int seed, long i, long j, long g, Vector2 site, double phase, PaceSettings pace)
    {
        var none = new Bank { none = true };
        double period = Period(pace), lead = pace[Fog.FogSignMinutes] * 60.0;
        float lasts = Mathf.Lerp(LeastLasts, MostLasts, Seeded.Fog(seed, i, j, g, 0, Salt + 2));
        double lo = (g + phase) * period + lead, room = period - lead - lasts - Lifts;
        if (room <= 0.0) return none;
        double start = lo + Seeded.Fog(seed, i, j, g, 0, Salt + 3) * room;
        if (start - lead < Storms.QuietSeconds(pace)) return none;
        double weather = start * pace.weatherPace;
        if (Calm.StormNear(seed, site, weather, pace, null) > Fog.StormFrom) return none;
        var s = air ??= new WeatherCells.Systems();
        WeatherCells.Now(seed, weather, pace, site, s, WeatherAhead.Near);
        s.weatherTime = double.NaN;
        var wind = WeatherCells.Unbelted(seed, site, s);
        if (wind.magnitude >= Fog.WindFrom) return none;
        var along = wind.sqrMagnitude > 0.01f ? wind.normalized : WeatherCells.Steering(seed).normalized;
        float wide = Mathf.Lerp(LeastWide, MostWide, Seeded.Fog(seed, i, j, g, 0, Salt + 4));
        return new Bank
        {
            born = site,
            along = along,
            drift = along * Mathf.Clamp(Drifts * wind.magnitude, LeastDrift, MostDrift),
            start = start,
            lasts = lasts,
            halfWide = 0.5f * wide,
            halfLong = 0.5f * wide * Mathf.Lerp(LeastLong, MostLong, Seeded.Fog(seed, i, j, g, 0, Salt + 5)),
            top = Mathf.Lerp(LeastTop, MostTop, Seeded.Fog(seed, i, j, g, 0, Salt + 6)),
        };
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
