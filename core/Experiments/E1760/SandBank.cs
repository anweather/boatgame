// A sand bank from the seed (#1760): the bed of 4 km by 4 km of sea, its height over middle water a sum of its place alone. A long shoal of white sand, long ridges across it that wander, split and join (a wave laid over bent ground, with a fork wherever a crest ends), winding tide channels cut through it with their spoil beside them, bars heaped on some crests that stand dry at low water, seagrass in the troughs, coral heads each with bare sand round it, a steep edge on the deep side and a long slope on the other. North is up, metres.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public struct BedHere
{
    public float high, grass, coral;
}

public sealed class SandBank
{
    public const float Half = 2048f, Step = 4f, FineStep = 2f, Tide = 0.5f, Along = 1400f, Across = 760f, Apart = 190f, Deep = -46f, Turn = 24f;
    const int Salt = 17600, Forks = 16;

    public sealed class Channel
    {
        public Vector2[] line;
        public float wide, deep;
        public bool through;
        public Vector2 lo, hi;

        public Channel Boxed()
        {
            lo = line.Aggregate(Vector2.Min) - Vector2.one * 230f;
            hi = line.Aggregate(Vector2.Max) + Vector2.one * 230f;
            return this;
        }
    }

    public readonly int seed;
    public readonly List<Channel> channels = new();
    public readonly List<(Vector2 at, float round, float high)> heads = new();
    readonly (Vector2 at, float way)[] forks;
    readonly Dictionary<(int, int), List<int>> headsNear = new();
    readonly Vector2 along, across, ridges;
    readonly float bent;

    public Func<Vector2, float> under;
    public Vector2 SpiresAt => along * 1240f - across * 470f;

    public SandBank(int seed)
    {
        this.seed = seed;
        bent = 40f * (U(1, 1) - 0.5f);
        along = Way(Turn);
        across = new Vector2(-along.y, along.x);
        ridges = Way(Turn + 28f + bent);
        forks = Enumerable.Range(0, Forks).Select(k => (Of(Mathf.Lerp(-1200f, 1100f, (k + U(2, k)) / Forks), Mathf.Lerp(-520f, 520f, U(3, k))), k % 2 == 0 ? 1f : -1f)).ToArray();
        Cut(-430f, 40f, 8.2f, true, 4);
        Cut(560f, 26f, 7.2f, false, 5);
        Cut(-1010f, 22f, 6.8f, false, 6);
        Heads();
    }

    static Vector2 Way(float a) => new(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad));

    float U(int what, int k) => Seeded.Unit(seed, Salt + what, k);

    float N(Vector2 p, float wide, int what) => Shaping.Noise(p.x / wide, p.y / wide, seed * 31 + what);

    Vector2 Of(float u, float v) => along * u + across * v;

    void Cut(float from, float wide, float deep, bool through, int what)
    {
        var knots = new List<Vector2>();
        var bends = new float[3];
        for (int k = 0; k < 3; k++) bends[k] = U(what, 60 + k);
        float side = U(what, 90) < 0.5f ? -1f : 1f, end = through ? 1150f : 260f, drift = (U(what, 91) - 0.5f) * 500f;
        int many = through ? 14 : 8;
        for (int k = 0; k <= many; k++)
        {
            float t = k / (float)many;
            knots.Add(Of(from + drift * t + side * (115f * Mathf.Sin(2f * Mathf.PI * (t * Mathf.Lerp(1.3f, 2f, bends[0]) + bends[1])) + 55f * Mathf.Sin(2f * Mathf.PI * (t * Mathf.Lerp(3.1f, 4.2f, bends[2]) + bends[0]))) + 40f * (U(what, k) - 0.5f), Mathf.Lerp(-1050f, end, t) + 40f * (U(what, 30 + k) - 0.5f)));
        }
        channels.Add(new Channel { line = Shaping.Curve(knots, false, 30f).ToArray(), wide = wide, deep = deep, through = through }.Boxed());
        if (!through) return;
        var off = channels[^1].line;
        int join = (int)(off.Length * 0.52f);
        var arm = new List<Vector2> { off[join] };
        for (int k = 1; k <= 5; k++) arm.Add(off[join] + along * (-130f * k) + across * (70f * k + 24f * k * (U(what, 70 + k) - 0.5f) * k));
        channels.Add(new Channel { line = Shaping.Curve(arm, false, 30f).ToArray(), wide = 24f, deep = 6.9f }.Boxed());
    }

    float Shore(Vector2 p, out float v)
    {
        float u = Vector2.Dot(p, along);
        v = Vector2.Dot(p, across);
        float s = Mathf.Sqrt(u * u / (Along * Along) + v * v / (Across * Across));
        return (1f - s) * Across + 150f * N(p, 760f, 11) + 80f * N(p, 310f, 12) + 26f * N(p, 120f, 13);
    }

    float Phase(Vector2 p, out float swell)
    {
        var bentAt = p + new Vector2(N(p, 520f, 21), N(p, 520f, 22)) * 120f + new Vector2(N(p, 170f, 23), N(p, 170f, 24)) * 22f;
        float f = Vector2.Dot(bentAt, ridges) * 2f * Mathf.PI / Apart;
        foreach (var (at, way) in forks) f += way * Mathf.Atan2(p.y - at.y, p.x - at.x);
        swell = 0.5f + 0.5f * Mathf.Cos(f + 0.6f * Mathf.Sin(f));
        return f;
    }

    static float Nearest(Vector2[] line, Vector2 p, out float t)
    {
        float best = 1e12f;
        t = 0f;
        for (int k = 0; k + 1 < line.Length; k++)
        {
            Vector2 a = line[k], ab = line[k + 1] - a, ap = p - a;
            float s = Mathf.Clamp01((ap.x * ab.x + ap.y * ab.y) / ab.sqrMagnitude), dx = ap.x - ab.x * s, dy = ap.y - ab.y * s, d = dx * dx + dy * dy;
            if (d >= best) continue;
            best = d;
            t = (k + s) / (line.Length - 1);
        }
        return Mathf.Sqrt(best);
    }

    public BedHere Smooth(Vector2 p)
    {
        float d = Shore(p, out float v), open = Mathf.Lerp(130f, 620f, Shaping.Between(-150f, 500f, v)), out_ = Mathf.Clamp01(-d / open), inside = Shaping.Between(-20f, 240f, d);
        if (d < -3.2f * open && (p - SpiresAt).sqrMagnitude > 620f * 620f) return new BedHere { high = Deep + 5f * N(p, 900f, 45) };
        float bed = -5.3f + 2.8f * inside + 2.1f * N(p, 640f, 31) + 0.6f * N(p, 260f, 32);
        float rim = Mathf.Exp(-(d - 80f) * (d - 80f) / 6400f) * Mathf.Clamp01(0.2f + 1.4f * N(p, 420f, 33)) * Shaping.Between(400f, -200f, v);
        bed += 1.7f * rim;
        Phase(p, out float ridge);
        float strong = Shaping.Between(-60f, 200f, d) * Mathf.Clamp01(0.62f + 0.75f * N(p, 480f, 34)), crest = Mathf.Pow(ridge, 1.25f);
        bed += strong * (3.2f * crest - 1.35f);
        float small = Vector2.Dot(p + new Vector2(N(p, 90f, 41), N(p, 90f, 42)) * 26f, Way(Turn + 74f + bent)) * 2f * Mathf.PI / 37f;
        bed += 0.2f * Shaping.Between(0f, 150f, d) * Mathf.Cos(small + 0.5f * Mathf.Sin(small)) * (0.4f + 0.6f * crest);
        float heaped = Shaping.Between(0.12f, 0.5f, N(p, 330f, 35) + 0.25f * N(p, 90f, 36)) * Shaping.Between(0.62f, 0.95f, ridge) * inside;
        bed = Mathf.Min(bed, -0.75f + 0.55f * (1f - Mathf.Exp(-Mathf.Max(0f, bed + 0.75f) / 0.55f)));
        bed = Mathf.Lerp(bed, 0.12f + 0.3f * N(p, 70f, 37), heaped);
        float cut = 0f;
        foreach (var c in channels)
        {
            if (p.x < c.lo.x || p.y < c.lo.y || p.x > c.hi.x || p.y > c.hi.y) continue;
            float off = Nearest(c.line, p, out float t) + 12f * N(p, 60f, 38) + 5f * N(p, 23f, 48), narrow = c.through ? 1f : Mathf.Lerp(1.35f, 0.55f, t), wide = c.wide * narrow * Mathf.Max(0.6f, 1f + 0.75f * N(p, 260f, 39)), end = c.through ? 1f : Shaping.Between(1f, 0.6f, t);
            float floor_ = -(c.deep + 0.8f * N(p, 150f, 40)), hold = (1f - Shaping.Between(wide * 0.5f, wide * 2.2f, off)) * end;
            float spoil = Mathf.Exp(-Mathf.Pow((off - wide * 2.4f) / (wide * 0.7f), 2f)) * end * inside * Mathf.Clamp01(0.5f + N(p, 180f, 43));
            bed = Mathf.Lerp(bed, Mathf.Min(bed + 0.9f * spoil, Mathf.Max(bed, -0.7f)), spoil);
            bed = Mathf.Min(bed, Mathf.Lerp(bed, floor_, hold));
            cut = Mathf.Max(cut, hold);
        }
        float fall = out_ * out_ * (3f - 2f * out_);
        bed = Mathf.Lerp(bed, -38f + 4f * N(p, 300f, 44), Mathf.Pow(fall, 1.15f));
        bed = Mathf.Lerp(bed, Deep + 5f * N(p, 900f, 45), Shaping.Between(open, open * 3.2f, -d));
        float shelf = Shaping.Between(520f, 300f, (p - SpiresAt).magnitude + 60f * N(p, 200f, 46));
        bed = Mathf.Lerp(bed, -8.5f + 2.2f * N(p, 170f, 47), shelf);
        float patchy = N(p, 75f, 51) + 0.55f * N(p, 24f, 52) + 0.35f * N(p, 9f, 54), grown = (1f - Shaping.Between(-0.02f, 0.3f, ridge + 0.55f * patchy + 0.5f * N(p, 430f, 53) + 0.06f)) * Mathf.Clamp01(0.72f + 0.6f * patchy) * Shaping.Between(-0.9f, -2.2f, bed) * Shaping.Between(-13f, -8f, bed) * (1f - 0.92f * Shaping.Between(0.1f, 0.6f, cut));
        return new BedHere { high = bed, grass = Mathf.Clamp01(grown * 1.25f) };
    }

    void Heads()
    {
        const float Cell = 34f;
        int n = Mathf.CeilToInt(2f * Half / Cell);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                var p = new Vector2((i + U(61, k)) * Cell - Half, (j + U(62, k)) * Cell - Half);
                float d = Shore(p, out _);
                if (d < -140f) continue;
                float beside = channels.Min(c => Mathf.Abs(Nearest(c.line, p, out _) - c.wide * 1.7f)), near = Mathf.Max(Mathf.Exp(-beside / 45f), Mathf.Exp(-Mathf.Abs(d - 10f) / 55f)), crowd = Shaping.Between(0.05f, 0.5f, N(p, 260f, 63));
                if (U(64, k) > 0.035f + 0.75f * near * crowd) continue;
                float bed = Smooth(p).high;
                if (bed > -1.9f || bed < -17f) continue;
                float round = Mathf.Lerp(1.6f, 8f, U(65, k) * U(66, k)), high = Mathf.Min(Mathf.Lerp(0.5f, 2.6f, U(67, k)), -bed - 1.1f);
                var key = (Mathf.FloorToInt(p.x / 32f), Mathf.FloorToInt(p.y / 32f));
                if (!headsNear.TryGetValue(key, out var list)) headsNear[key] = list = new List<int>();
                list.Add(heads.Count);
                heads.Add((p, round, high));
            }
    }

    public BedHere At(Vector2 p)
    {
        var b = Smooth(p);
        int i = Mathf.FloorToInt(p.x / 32f), j = Mathf.FloorToInt(p.y / 32f);
        for (int y = j - 1; y <= j + 1; y++)
            for (int x = i - 1; x <= i + 1; x++)
                if (headsNear.TryGetValue((x, y), out var list))
                    foreach (int k in list)
                    {
                        var (at, round, high) = heads[k];
                        float r = (p - at).magnitude * (1f + 0.3f * N(p, 5f, 71)), body = Shaping.Between(round, round * 0.55f, r);
                        b.high += high * body * (0.8f + 0.3f * N(p, 3f, 72));
                        b.coral = Mathf.Max(b.coral, Shaping.Between(round * 1.05f, round * 0.8f, r));
                        b.grass *= Shaping.Between(round + 1.5f, round + 7f, r);
                    }
        if (under != null) b.high = Mathf.Max(b.high, under(p));
        return b;
    }

    public (float[] high, byte[] looks, int n, int fine) Map()
    {
        int n = Mathf.RoundToInt(2f * Half / Step) + 1, fine = Mathf.RoundToInt(2f * Half / FineStep);
        var high = new float[n * n];
        var looks = new byte[fine * fine * 2];
        Parallel.For(0, fine + 1, j =>
        {
            for (int i = 0; i <= fine; i++)
            {
                var b = At(new Vector2(i * FineStep - Half, j * FineStep - Half));
                if (i % 2 == 0 && j % 2 == 0) high[j / 2 * n + i / 2] = b.high;
                if (i == fine || j == fine) continue;
                looks[(j * fine + i) * 2] = (byte)Mathf.RoundToInt(b.grass * 255f);
                looks[(j * fine + i) * 2 + 1] = (byte)Mathf.RoundToInt(b.coral * 255f);
            }
        });
        return (high, looks, n, fine);
    }

    public bool OnBank(Vector2 p) => Shore(p, out _) > 0f;
}
