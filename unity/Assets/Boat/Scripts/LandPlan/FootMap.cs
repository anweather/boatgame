// What the ground near the eye knows of whatever stands in it (676): of every loose rock (StoneFeet) and every trunk within a square round the eye, laid once as the eye walks and read by the land's near ground and by the grass's own map in one look. Red the soil the slope has banked against its upper side, green the bare hollow under its lower side and below whatever leans out, blue the leaves and twigs caught against it, alpha how close its foot is: whole at the foot, nought Close metres off. The outermost dots are nought, so a place outside reads nothing.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class FootMap
{
    public const float Texel = 0.1875f, Close = 0.55f, MovedBy = 6f, SteepWhole = 0.35f, TrunkWide = 0.3f, TrunkHigh = 0.9f, Bucket = 8f, SkirtLeast = 0.28f, SkirtMost = 1.5f, SkirtShare = 0.38f;
    public const int Wide = 512;
    public const float Half = Wide * Texel * 0.5f;

    public sealed class Laid
    {
        public Vector2 corner;
        public readonly byte[] rgba = new byte[Wide * Wide * 4];

        public Vector4 Rect => new(corner.x, corner.y, 1f / (Wide * Texel), 1f / (Wide * Texel));

        public Vector4 At(Vector2 p)
        {
            int i = Mathf.FloorToInt((p.x - corner.x) / Texel), j = Mathf.FloorToInt((p.y - corner.y) / Texel), k = (j * Wide + i) * 4;
            return i < 0 || j < 0 || i >= Wide || j >= Wide ? Vector4.zero : new Vector4(rgba[k], rgba[k + 1], rgba[k + 2], rgba[k + 3]) / 255f;
        }
    }

    readonly StoneFeet stones;
    readonly List<Vector2> trunks;
    readonly Func<Vector2, float> ground;
    readonly Vector2 weather;
    readonly Dictionary<(int, int), List<int>> buckets = new();
    readonly float widest = TrunkWide;
    static readonly List<int> none = new();

    public FootMap(StoneFeet stones, List<Vector2> trunks, Func<Vector2, float> ground, Vector2 weather)
    {
        (this.stones, this.trunks, this.ground, this.weather) = (stones, trunks, ground, weather);
        for (int k = 0; k < stones.feet.Count; k++)
        {
            widest = Mathf.Max(widest, stones.feet[k].reach);
            Into(stones.feet[k].at, k);
        }
        for (int k = 0; k < trunks.Count; k++) Into(trunks[k], -1 - k);
    }

    void Into(Vector2 at, int which)
    {
        var key = (Mathf.FloorToInt(at.x / Bucket), Mathf.FloorToInt(at.y / Bucket));
        if (!buckets.TryGetValue(key, out var held)) buckets[key] = held = new List<int>();
        held.Add(which);
    }

    public static float Skirt(float high) => Mathf.Clamp(SkirtLeast + SkirtShare * high, SkirtLeast, SkirtMost);

    IEnumerable<int> Within(Vector2 lo, Vector2 hi)
    {
        float more = widest + SkirtMost;
        int i1 = Mathf.FloorToInt((hi.x + more) / Bucket), j1 = Mathf.FloorToInt((hi.y + more) / Bucket);
        for (int j = Mathf.FloorToInt((lo.y - more) / Bucket); j <= j1; j++)
            for (int i = Mathf.FloorToInt((lo.x - more) / Bucket); i <= i1; i++)
                foreach (int k in buckets.TryGetValue((i, j), out var held) ? held : none) yield return k;
    }

    static float StonesReach(StoneFeet.Foot f) => f.reach + Mathf.Max(Skirt(f.high), Close);

    public static Func<Vector2, Vector2, bool> Beside(StoneFeet stones)
    {
        var only = new FootMap(stones, new List<Vector2>(), null, Vector2.zero);
        return (lo, hi) =>
        {
            foreach (int k in only.Within(lo, hi))
            {
                var f = stones.feet[k];
                float x = Mathf.Max(0f, Mathf.Max(lo.x - f.at.x, f.at.x - hi.x)), z = Mathf.Max(0f, Mathf.Max(lo.y - f.at.y, f.at.y - hi.y)), r = StonesReach(f);
                if (x * x + z * z < r * r) return true;
            }
            return false;
        };
    }

    struct Told
    {
        public Vector2 at, uphill;
        public float steep, high, skirt, reach, own;
        public int first, count;
    }

    Told Of(int which)
    {
        bool stone = which >= 0;
        var f = stone ? stones.feet[which] : default;
        var at = stone ? f.at : trunks[-1 - which];
        float d = stone ? Mathf.Clamp(f.reach, 0.5f, 2f) : 0.6f, high = stone ? f.high : TrunkHigh;
        var rise = new Vector2(ground(at + new Vector2(d, 0f)) - ground(at - new Vector2(d, 0f)), ground(at + new Vector2(0f, d)) - ground(at - new Vector2(0f, d))) / (2f * d);
        float skirt = Skirt(high);
        return new Told { at = at, uphill = rise.sqrMagnitude > 1e-8f ? rise.normalized : Vector2.zero, steep = Mathf.Clamp01(rise.magnitude / SteepWhole), high = high, skirt = skirt, reach = (stone ? f.reach : TrunkWide) + Mathf.Max(skirt, Close), own = Seeded.Unit(Mathf.RoundToInt(at.x * 64f) * 31 + Mathf.RoundToInt(at.y * 64f), 676), first = f.first, count = f.count };
    }

    float Away(Told of, Vector2 p, out Vector2 way, out float over)
    {
        way = Vector2.up;
        over = 0f;
        if (of.count == 0)
        {
            float from = p.magnitude;
            if (from > 1e-4f) way = p / from;
            return from - TrunkWide;
        }
        float least = float.MaxValue;
        bool within = true;
        for (int k = of.first; k < of.first + of.count; k++)
        {
            var s = stones.stretches[k];
            const float m = 1f / StoneFeet.Fine;
            float ax = s.ax * m, az = s.az * m, lx = s.bx * m - ax, lz = s.bz * m - az, px = p.x - ax, pz = p.y - az;
            float t = Mathf.Clamp01((px * lx + pz * lz) / Mathf.Max(lx * lx + lz * lz, 1e-6f)), ox = px - t * lx, oz = pz - t * lz, far = ox * ox + oz * oz;
            if (far >= least) continue;
            least = far;
            within = px * lz - pz * lx > 0f;
            over = s.over * m;
            way = new Vector2(ox, oz);
        }
        float away = Mathf.Sqrt(least);
        way = away > 1e-4f ? way / (within ? -away : away) : p.normalized;
        return within ? -away : away;
    }

    Vector4 Knows(Told of, Vector2 p)
    {
        float away = Away(of, p - of.at, out var way, out float over);
        if (away >= Mathf.Max(of.skirt, Close)) return Vector4.zero;
        float outside = Mathf.Max(away, 0f), up = Vector2.Dot(way, of.uphill) * of.steep, near = 1f - outside / of.skirt, along = Mathf.Atan2(way.y, way.x);
        float uneven = 0.5f + 0.3f * Mathf.Sin(along * 2f + of.own * 40f) + 0.2f * Mathf.Sin(along * 5f + of.own * 90f);
        float bank = Mathf.Max(near, 0f) * Mathf.Clamp01(0.3f + 0.25f * uneven + 0.75f * up) * (of.count == 0 ? 0.6f : 1f);
        float hollow = Mathf.Clamp01(1f - outside / (0.7f * of.skirt)) * Mathf.Clamp01(0.2f + 0.35f * uneven - up);
        if (of.count == 0) hollow *= 0.35f;
        if (over > 0.03f) hollow = Mathf.Max(hollow, Mathf.Clamp01(1.4f - outside / over));
        float windward = Mathf.Max(0f, Vector2.Dot(way, weather));
        float caught = Mathf.Max(near, 0f) * Mathf.Clamp01(0.15f + 0.8f * Mathf.Max(up, 0.6f * windward) + 0.7f * (uneven - 0.35f)) * (1f - 0.7f * hollow);
        return new Vector4(bank, hollow, caught, Mathf.Clamp01(1f - outside / Close));
    }

    static Vector4 Most(Vector4 a, Vector4 b) => new(Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y), Mathf.Max(a.z, b.z), Mathf.Max(a.w, b.w));

    public float CaughtAt(Vector2 p)
    {
        var most = Vector4.zero;
        foreach (int k in Within(p, p))
        {
            var of = Of(k);
            if ((p - of.at).sqrMagnitude < of.reach * of.reach) most = Most(most, Knows(of, p));
        }
        return most.w >= 1f ? 0f : most.z;
    }

    public static Vector2 CornerFor(Vector2 eye) => new((Mathf.Floor(eye.x / Texel) - Wide / 2) * Texel, (Mathf.Floor(eye.y / Texel) - Wide / 2) * Texel);

    public Laid Round(Vector2 eye)
    {
        var laid = new Laid { corner = CornerFor(eye) };
        foreach (int which in Within(laid.corner, laid.corner + Vector2.one * (Wide * Texel))) Into(laid, Of(which));
        Smoothed(laid.rgba);
        return laid;
    }

    static int Dot(float metres, float up) => Mathf.Clamp(Mathf.FloorToInt(metres / Texel + up), 1, Wide - 2);

    void Into(Laid laid, Told of)
    {
        var at = of.at - laid.corner;
        if (at.x < -of.reach || at.y < -of.reach || at.x > Wide * Texel + of.reach || at.y > Wide * Texel + of.reach) return;
        int i0 = Dot(at.x - of.reach, 0f), i1 = Dot(at.x + of.reach, 1f), j1 = Dot(at.y + of.reach, 1f);
        for (int j = Dot(at.y - of.reach, 0f); j <= j1; j++)
            for (int i = i0; i <= i1; i++) Most(laid.rgba, (j * Wide + i) * 4, Knows(of, laid.corner + new Vector2(i + 0.5f, j + 0.5f) * Texel));
    }

    static void Most(byte[] rgba, int k, Vector4 told)
    {
        for (int c = 0; c < 4; c++) rgba[k + c] = (byte)Mathf.Max(rgba[k + c], Mathf.RoundToInt(255f * told[c]));
    }

    static void Smoothed(byte[] rgba)
    {
        var was = (byte[])rgba.Clone();
        for (int j = 1; j < Wide - 1; j++)
            for (int i = 1; i < Wide - 1; i++)
                if (was[(j * Wide + i) * 4 + 3] > 0) Smoothed(was, rgba, (j * Wide + i) * 4);
    }

    static void Smoothed(byte[] was, byte[] rgba, int k)
    {
        const int row = Wide * 4;
        for (int c = k; c < k + 4; c++) rgba[c] = (byte)((4 * was[c] + 2 * (was[c - 4] + was[c + 4] + was[c - row] + was[c + row]) + was[c - 4 - row] + was[c + 4 - row] + was[c - 4 + row] + was[c + 4 + row] + 8) / 16);
    }
}
