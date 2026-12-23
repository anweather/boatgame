using System.Collections.Generic;
using UnityEngine;

// A calm as a drifting disc of still air (experiment #1295, off by default; -calm-discs turns it on in place of the calms over fixed sites): discs 2 to 8 km across from the seed, drifting slowly (LeastDrift to MostDrift m/s), their dead air ending at a sharp edge (Edge); some stand on their own lattice (OwnKm apart, one a site in each OwnEvery of calmDays' periods, fewer toward the ice, Calm.Keeps), and a share of the middling and great storms leave one where they die (Storms.Ends), drifting on along the storm's way. In time each eases in and gives way as the calms over sites do (Calm.Shape), its air dead LeastLasts to MostLasts (30 to 90 minutes of play; the experiment also tried 8 to 20, every period). A pure sum of the seed, the clock and the place (D2); the storms ending near a place are kept per thread a half hour at a time.
public static class CalmDiscs
{
    public const string Flag = "-calm-discs";

    public static bool On = CommandLine.Has(Flag);

    public const float LeastAcross = 2000f, MostAcross = 8000f, LeastDrift = 0.2f, MostDrift = 0.9f, Edge = 150f, OwnKm = 40f, DriftVeer = 40f, LongestLasts = 7200f;

    public static float LeastLasts = 1800f, MostLasts = 5400f, Trails = 0.5f, OwnShare = 1f, OwnEvery = 4f;
    public const float Bucket = 1800f, CacheCell = 20000f;
    const int OwnSalt = 30, TrailSalt = 50, MostEnds = 512;

    public struct Disc
    {
        public Vector2 born, drift;
        public double start;
        public float lasts, radius;
        public bool trailing;

        public readonly Vector2 At(double clock) => born + drift * (float)(clock - start);
    }

    public static Disc? Held;

    public static Disc HeldOff(Vector2 eye, float km, float bearing, float acrossKm)
    {
        float radius = 500f * acrossKm, b = bearing * Mathf.Deg2Rad;
        return new Disc { born = eye + new Vector2(Mathf.Sin(b), Mathf.Cos(b)) * (1000f * km + radius), radius = radius, lasts = LongestLasts };
    }

    public static double Ahead(PaceSettings pace) => pace[Calm.CalmSignMinutes] * 60.0;

    public static double Behind => Calm.Returns;

    public static float Regional(int seed, Vector2 xz, double weather, PaceSettings pace)
    {
        double clock = Storms.Clock(weather, pace);
        var near = found ??= new List<Disc>();
        Near(seed, clock, pace, xz, 0f, near);
        float eases = (float)Ahead(pace), f = 1f;
        foreach (var d in near)
        {
            float inside = Inside(d, xz, clock);
            if (inside <= 0f) continue;
            f *= 1f - inside * (1f - Calm.Shape((float)(clock - d.start), d.lasts, eases));
        }
        return f;
    }

    public static float Inside(in Disc d, Vector2 xz, double clock) => Inside(d.radius, World.Distance(d.At(clock), xz));

    public static float Inside(float radius, float away) => S(radius + Edge, radius - Edge, away);

    public static void Near(int seed, double clock, PaceSettings pace, Vector2 xz, float reach, List<Disc> into)
    {
        into.Clear();
        if (pace[Calm.CalmDays] <= 0f || pace.weatherPace <= 0f) return;
        xz = World.Wrap(xz);
        Own(seed, clock, pace, xz, reach, into);
        Trailing(seed, clock, pace, xz, reach, into);
    }

    static bool Live(in Disc d, double clock, PaceSettings pace) => clock >= d.start - Ahead(pace) && clock <= d.start + d.lasts + Behind;

    static bool Reaches(in Disc d, Vector2 xz, double clock, float reach) => World.Distance(d.At(clock), xz) <= d.radius + Edge + reach;

    public static float OwnSpacing => World.Fit(OwnKm * 1000f);

    static void Own(int seed, double clock, PaceSettings pace, Vector2 xz, float reach, List<Disc> into)
    {
        float spacing = OwnSpacing, row = spacing * 0.8660254f;
        double period = Calm.Period(pace) * OwnEvery;
        int ring = 1 + Mathf.CeilToInt(reach / spacing);
        float fj = xz.y / row;
        long cj = (long)System.Math.Round(fj), ci = (long)System.Math.Round(xz.x / spacing - fj * 0.5f);
        var steering = WeatherCells.Steering(seed).normalized;
        for (long j = cj - ring; j <= cj + ring; j++)
            for (long i = ci - ring; i <= ci + ring; i++)
            {
                long c = World.Column(i, j * 0.5, spacing, World.CellsAround(spacing));
                var site = new Vector2((float)((i + j * 0.5) * spacing) + (Seeded.Calm(seed, c, j, 0, OwnSalt) - 0.5f) * 0.4f * spacing, (float)(j * row) + (Seeded.Calm(seed, c, j, 0, OwnSalt + 1) - 0.5f) * 0.4f * spacing);
                double phase = (((c - j) % 3 + 3) % 3) / 3.0;
                long g0 = (long)System.Math.Floor(clock / period - phase);
                for (long g = g0 - 1; g <= g0; g++)
                {
                    if (Seeded.Calm(seed, c, j, g, OwnSalt + 2) > OwnShare * Calm.Keeps(site)) continue;
                    float lasts = Mathf.Lerp(LeastLasts, MostLasts, Seeded.Calm(seed, c, j, g, OwnSalt + 3));
                    double lo = (g + phase) * period + Ahead(pace), room = period - Ahead(pace) - lasts - Behind;
                    if (room <= 0.0) continue;
                    float a = (Seeded.Calm(seed, c, j, g, OwnSalt + 5) - 0.5f) * 2f * DriftVeer * Mathf.Deg2Rad;
                    var way = new Vector2(steering.x * Mathf.Cos(a) - steering.y * Mathf.Sin(a), steering.x * Mathf.Sin(a) + steering.y * Mathf.Cos(a));
                    var d = new Disc
                    {
                        born = World.Near(site, xz),
                        start = lo + Seeded.Calm(seed, c, j, g, OwnSalt + 4) * room,
                        lasts = lasts,
                        radius = 0.5f * Mathf.Lerp(LeastAcross, MostAcross, Seeded.Calm(seed, c, j, g, OwnSalt + 6)),
                        drift = way * Mathf.Lerp(LeastDrift, MostDrift, Seeded.Calm(seed, c, j, g, OwnSalt + 7)),
                    };
                    if (Live(d, clock, pace) && Reaches(d, xz, clock, reach)) into.Add(d);
                }
            }
    }

    readonly struct Key : System.IEquatable<Key>
    {
        readonly int seed;
        readonly long x, y, bucket;
        readonly float least, most, trails;
        readonly PaceSettings pace;

        public Key(int seed, long x, long y, long bucket, PaceSettings pace)
        {
            this.seed = seed;
            this.x = x;
            this.y = y;
            this.bucket = bucket;
            this.pace = pace;
            least = LeastLasts;
            most = MostLasts;
            trails = Trails;
        }

        public bool Equals(Key o) => seed == o.seed && x == o.x && y == o.y && bucket == o.bucket && least == o.least && most == o.most && trails == o.trails && pace.Equals(o.pace);

        public override bool Equals(object o) => o is Key k && Equals(k);

        public override int GetHashCode() => System.HashCode.Combine(seed, x, y, bucket, least, most, trails, pace.GetHashCode());
    }

    [System.ThreadStatic] static Dictionary<Key, Disc[]> known;
    [System.ThreadStatic] static Storms.End[] ends;
    [System.ThreadStatic] static List<Disc> found, made;

    public static float Lives => LongestLasts + Calm.Returns;

    static void Trailing(int seed, double clock, PaceSettings pace, Vector2 xz, float reach, List<Disc> into)
    {
        long x = (long)System.Math.Floor(xz.x / CacheCell), y = (long)System.Math.Floor(xz.y / CacheCell), bucket = (long)System.Math.Floor(clock / Bucket);
        int ring = 1 + Mathf.CeilToInt((reach + MostDrift * Lives + 0.5f * MostAcross + Edge) / CacheCell);
        for (long b = y - ring; b <= y + ring; b++)
            for (long a = x - ring; a <= x + ring; a++)
                foreach (var kept in TrailsIn(seed, a, b, bucket, pace))
                {
                    var d = kept;
                    if (!Live(d, clock, pace)) continue;
                    d.born = World.Near(d.born, xz);
                    if (Reaches(d, xz, clock, reach)) into.Add(d);
                }
    }

    static Disc[] TrailsIn(int seed, long x, long y, long bucket, PaceSettings pace)
    {
        known ??= new Dictionary<Key, Disc[]>();
        var key = new Key(seed, x, y, bucket, pace);
        if (known.TryGetValue(key, out var kept)) return kept;
        if (known.Count > 4096) known.Clear();
        ends ??= new Storms.End[MostEnds];
        var list = made ??= new List<Disc>();
        list.Clear();
        var middle = new Vector2((x + 0.5f) * CacheCell, (y + 0.5f) * CacheCell);
        double eases = Ahead(pace), to = (bucket + 1) * (double)Bucket, from = bucket * (double)Bucket - eases - Lives;
        int n = Storms.Ends(seed, from, to, pace, middle, 0.75f * CacheCell, ends);
        for (int k = 0; k < n; k++)
        {
            var e = ends[k];
            if ((long)System.Math.Floor(e.at.x / CacheCell) != x || (long)System.Math.Floor(e.at.y / CacheCell) != y) continue;
            if (Seeded.Calm(seed, e.i, e.j, e.g, TrailSalt) > Trails * Calm.Keeps(e.at)) continue;
            list.Add(new Disc
            {
                born = e.at,
                start = e.endsAt + eases,
                lasts = Mathf.Lerp(LeastLasts, MostLasts, Seeded.Calm(seed, e.i, e.j, e.g, TrailSalt + 1)),
                radius = 0.5f * Mathf.Lerp(LeastAcross, MostAcross, Mathf.Lerp(0.5f, 1f, e.size) * Seeded.Calm(seed, e.i, e.j, e.g, TrailSalt + 2)),
                drift = e.way.normalized * Mathf.Lerp(LeastDrift, MostDrift, Seeded.Calm(seed, e.i, e.j, e.g, TrailSalt + 3)),
                trailing = true,
            });
        }
        kept = list.ToArray();
        known[key] = kept;
        return kept;
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
