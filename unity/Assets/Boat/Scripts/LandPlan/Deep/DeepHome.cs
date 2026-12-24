// One building of the city under the sea (brief 316) in its own metres (x along its front, y up, z out to the open): eggs of coral grown together and hollowed, plates on a stalk, pipes of sponge or a vault over whalebone, with the round holes one goes in by, their rims worn pale, a floor with bowls in it, and beside it what is laid and not grown: ribs, ropes, curtains, nets, lamps, beds and goods.
using System.Collections.Generic;
using UnityEngine;
using static DeepSums;

public enum DeepKind { Nest, Heap, Shelves, RibHall, Pipes, Wreck, Stall, Skull, Bell }

public enum DeepStuff { Rock, Sand, Coral, Bone, Oak, Silk, Kelp, Net, Cord, Glow, Shell, Ember, Stave, Iron }

public sealed class DeepHome
{
    public struct Rod_
    {
        public Vector3[] at;
        public float thick, tip;
        public DeepStuff stuff;
        public Color colour;
        public float gives;
    }

    public struct Cloth
    {
        public Vector3 a, b, fall;
        public DeepStuff stuff;
        public Color colour;
        public float gives;
    }

    public struct Lamp
    {
        public Vector3 at;
        public bool ember;
        public float strong;
    }

    public struct Good
    {
        public Vector3 at;
        public string shape;
        public float size;
        public Color colour;
        public float turn, gives;
    }

    public struct Hole
    {
        public Vector3 at, way;
        public float wide;
        public bool rim;
    }

    public DeepKind kind;
    public string who;
    public Vector3 at;
    public float yaw, thick = 0.26f, floor = -1.35f;
    public int seed;
    public Color colour, second;
    public readonly List<(Vector3 c, Vector3 r)> eggs = new();
    public readonly List<(Vector3 a, Vector3 b, float ra, float rb)> stalks = new(), pipes = new();
    public readonly List<(Vector3 c, float wide)> plates = new();
    public readonly List<Hole> holes = new();
    public readonly List<(Vector3 c, Vector3 r)> open = new();
    public readonly List<(Vector3 c, float r)> bowls = new();
    public readonly List<(Vector3 c, float wide)> steps = new();
    public readonly List<(Vector3 at, Vector3 way, float wide, bool lit)> panes = new();
    public readonly List<Rod_> rods = new();
    public readonly List<Cloth> cloths = new();
    public readonly List<Lamp> lamps = new();
    public readonly List<Good> goods = new();
    public readonly List<Vector3> rooms = new();
    public Vector3 lo, hi;
    public Vector3? kitchen;
    public float dome;
    public bool away;
    public (float half, float high, float deep)? vault;
    public DeepHull hull;

    float cos, sin;

    public void Settled()
    {
        cos = Mathf.Cos(yaw * Mathf.Deg2Rad);
        sin = Mathf.Sin(yaw * Mathf.Deg2Rad);
        lo = Vector3.one * 1e6f;
        hi = -lo;
        void Takes(Vector3 c, Vector3 r)
        {
            lo = Vector3.Min(lo, c - r);
            hi = Vector3.Max(hi, c + r);
        }
        foreach (var (c, r) in eggs) Takes(c, r + Vector3.one * 0.5f);
        foreach (var (a, b, ra, rb) in stalks) { Takes(a, Vector3.one * (ra + 0.5f)); Takes(b, Vector3.one * (rb + 0.5f)); }
        foreach (var (a, b, ra, rb) in pipes) { Takes(a, Vector3.one * (ra + 0.5f)); Takes(b, Vector3.one * (rb + 0.5f)); }
        foreach (var (c, w) in plates) Takes(c, new Vector3(w + 0.5f, 0.7f, w + 0.5f));
        foreach (var (c, w) in steps) Takes(c, new Vector3(w + 0.4f, 0.6f, w + 0.4f));
        if (dome > 0f) Takes(Vector3.zero, Vector3.one * (dome + 0.5f));
        if (vault is { } v) Takes(new Vector3(0f, v.high * 0.5f, 0f), new Vector3(v.half + 0.6f, v.high * 0.5f + 0.8f, v.deep + 0.8f));
        if (hull != null) Takes(new Vector3(0f, hull.high * 0.5f, 0f), new Vector3(hull.half + 0.8f, hull.high * 0.5f + 1f, hull.beam + 0.8f));
    }

    public Vector3 World(Vector3 p) => at + Turned(p);

    public Vector3 Turned(Vector3 p) => new(p.x * cos + p.z * sin, p.y, p.z * cos - p.x * sin);

    public Vector3 Local(Vector3 w)
    {
        var p = w - at;
        return new Vector3(p.x * cos - p.z * sin, p.y, p.x * sin + p.z * cos);
    }

    public float U(int i) => Seeded.Unit(seed, 31700 + i);

    public static float Bowed(float x, float half, int seed) => 1f - 0.3f * (x / half) * (x / half) + 0.09f * GorgeNoise.Along(x / 2.6f, seed + 21);

    float Knobs(Vector3 p) => 0.09f * Mottle(p, 0.95f, seed + 1) + 0.045f * Mottle(p, 0.38f, seed + 2) - 0.07f;

    public float Off(Vector3 p)
    {
        if (hull != null) return hull.Off(p);
        float d = float.MaxValue;
        if (eggs.Count > 0)
        {
            float outer = float.MaxValue, inner = float.MaxValue;
            foreach (var (c, r) in eggs)
            {
                outer = Join(outer, Egg(p, c, r), 0.7f);
                inner = Join(inner, Egg(p, c, r - Vector3.one * thick), 0.45f);
            }
            foreach (var (a, b, ra, rb) in stalks) outer = Join(outer, Rod(p, a, b, ra, rb), 0.6f);
            float ground = floor;
            inner = Both(inner, ground + 0.05f * Mottle(p, 0.5f, seed + 3) - p.y, 0.25f);
            foreach (var (c, r) in bowls) inner = Join(inner, Egg(p, c, new Vector3(r, r * 0.6f, r)), 0.12f);
            d = Without(outer + Knobs(p) * Mathf.Clamp01(inner / thick), inner, 0.1f);
        }
        foreach (var (c, w) in plates)
        {
            float x = p.x - c.x, z = p.z - c.z, out_ = Mathf.Sqrt(x * x + z * z), ruff = 0.16f * out_ / w * Mottle(new Vector3(x, 0f, z), 1.1f, seed + 4);
            float rise = 0.35f * (out_ / w) * (out_ / w);
            d = Join(d, Plate(p - Vector3.up * (rise + ruff), c, w * (1f + 0.12f * Mottle(new Vector3(x, c.y, z), 1.6f, seed + 5)), 0.17f) + 0.05f * Mottle(p, 0.3f, seed + 6), 0.35f);
        }
        if (plates.Count > 0) foreach (var (a, b, ra, rb) in stalks) d = Join(d, Rod(p, a, b, ra, rb) + Knobs(p), 0.8f);
        if (pipes.Count > 0)
        {
            float outer = float.MaxValue, inner = float.MaxValue;
            foreach (var (a, b, ra, rb) in pipes)
            {
                var way = (b - a).normalized;
                float rings = 0.06f * GorgeNoise.Along(Vector3.Dot(p - a, way) / 0.32f, seed + 7);
                outer = Join(outer, Both(Rod(p, a, b + way * 1f, ra, rb) + rings, Vector3.Dot(p - b, way) - 0.1f * Mottle(p, 0.6f, seed), 0.22f), 0.5f);
                inner = Mathf.Min(inner, Both(Rod(p, a + way * 0.6f, b + way * 3f, ra - thick, rb - thick), 0.45f - Vector3.Dot(p - a, way), 0.3f));
            }
            d = Without(outer + 0.5f * Knobs(p), inner, 0.1f);
        }
        if (vault is { } v)
        {
            float bow = Bowed(p.x, v.half, seed), wide = 1f - 0.16f * (p.x / v.half) * (p.x / v.half), ends = 0.7f * Mottle(new Vector3(0f, p.y, p.z), 1.7f, seed + 22) - 0.35f;
            var q = new Vector3(0f, p.y / bow, p.z / wide);
            float shell = Mathf.Abs(Egg(q, Vector3.zero, new Vector3(1f, v.high, v.deep))) - 0.17f + Knobs(p) * 0.8f;
            float torn = p.z - 0.5f - 1.5f * Mottle(new Vector3(p.x, p.y, 0f), 2.1f, seed + 8);
            shell = Both(shell, torn, 0.3f);
            shell = Both(shell, Mathf.Abs(p.x) - v.half - ends, 0.25f);
            float end = Both(Mathf.Abs(p.x + v.half - 0.1f) - 0.2f + Knobs(p), Egg(q, Vector3.zero, new Vector3(1f, v.high, v.deep)), 0.2f);
            end = Both(end, p.z - 1.6f - 0.6f * Mottle(p, 1.3f, seed + 9), 0.3f);
            d = Join(d, Both(Join(shell, end, 0.3f), -0.6f - p.y, 0.2f), 0.3f);
        }
        foreach (var (c, w) in steps) d = Join(d, Plate(p, c, w * (1f + 0.1f * Mottle(new Vector3(p.x, c.y, p.z), 0.9f, seed + 13)), 0.14f) + 0.03f * Mottle(p, 0.4f, seed + 14), 0.4f);
        if (dome > 0f) d = Both(Mathf.Abs(Egg(p, Vector3.zero, new Vector3(1f, 0.95f, 1f) * dome)) - 0.09f - 0.03f * Mathf.Cos(Mathf.Atan2(p.z, p.x) * 11f) * Mathf.Clamp01(1f - p.y / dome), -p.y, 0.08f);
        foreach (var o in open) d = Without(d, Egg(p, o.c, o.r) + 0.5f * Knobs(p), 0.16f);
        foreach (var h in holes)
        {
            d = Without(d, Rod(p, h.at - h.way * 0.75f, h.at + h.way * 0.75f, h.wide, h.wide), 0.08f);
            if (h.rim) d = Join(d, Ring(p, h.at, h.way, h.wide + 0.1f, 0.13f), 0.1f);
        }
        return d;
    }

    public DeepStuff Stuff(Vector3 p, out Color c)
    {
        if (hull != null) return hull.Stuff(p, out c);
        foreach (var h in holes)
            if (h.rim && Ring(p, h.at, h.way, h.wide + 0.1f, 0.16f) < 0.05f)
            {
                c = new Color(0.9f, 0.86f, 0.74f);
                return DeepStuff.Bone;
            }
        float inner = float.MaxValue;
        foreach (var (e, r) in eggs) inner = Mathf.Min(inner, Egg(p, e, r - Vector3.one * thick));
        foreach (var (a, b, ra, rb) in pipes) inner = Mathf.Min(inner, Rod(p, a, b, ra - thick, rb - thick));
        if (vault is { } v) inner = Egg(new Vector3(0f, p.y / Bowed(p.x, v.half, seed), p.z), Vector3.zero, new Vector3(1f, v.high - 0.05f, v.deep - 0.05f));
        float n = Mottle(p, 1.5f, seed + 11), m = Mottle(p, 0.45f, seed + 12);
        if (kind == DeepKind.Skull)
        {
            c = Color.Lerp(new Color(0.82f, 0.78f, 0.67f), new Color(0.5f, 0.5f, 0.36f), Eased(0.15f, 0.5f, n + 0.3f * m)) * (0.94f + 0.12f * m);
            c.a = 1f;
            return DeepStuff.Bone;
        }
        if (kind == DeepKind.Bell)
        {
            c = Color.Lerp(new Color(0.9f, 0.82f, 0.72f), new Color(0.78f, 0.56f, 0.58f), Eased(-0.3f, 0.5f, Mathf.Cos(Mathf.Atan2(p.z, p.x) * 11f) * 0.4f + m * 0.5f));
            c.a = 1f;
            return DeepStuff.Bone;
        }
        if (inner < 0.1f)
        {
            c = Color.Lerp(new Color(0.86f, 0.79f, 0.66f), colour, 0.16f + 0.12f * n);
            float round = Mathf.Atan2(p.z, p.x), row = p.y - floor - 0.95f, fishes = Mathf.Abs(Mathf.Repeat(round * 5f + 0.5f * Mathf.Floor(row / 0.3f), 1f) - 0.5f);
            if (vault == null && row > 0f && row < 0.62f && fishes < 0.32f * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Abs(Mathf.Repeat(row, 0.31f) / 0.155f - 1f)))) c = Color.Lerp(c, second, 0.62f);
            return DeepStuff.Bone;
        }
        c = n + 0.35f * m > 0.18f ? Color.Lerp(colour, second, Eased(0.18f, 0.4f, n + 0.35f * m)) : colour;
        if (n < -0.5f) c = Color.Lerp(c, new Color(0.46f, 0.46f, 0.42f), Eased(-0.5f, -0.72f, n) * 0.8f);
        foreach (var h in holes)
        {
            if (!h.rim || h.wide < 0.5f) continue;
            float far = (p - h.at).magnitude - h.wide + 0.05f * m;
            if (far is > 0.45f and < 1.35f && Mathf.Repeat(far * 3.4f, 1f) < 0.42f) c = Color.Lerp(c, Color.Lerp(second, new Color(0.95f, 0.92f, 0.84f), 0.55f), 0.8f);
        }
        c *= 0.92f + 0.16f * m;
        foreach (var h in holes)
            if (h.rim) c = Color.Lerp(new Color(0.9f, 0.86f, 0.74f), c, Eased(0.02f, 0.3f, Ring(p, h.at, h.way, h.wide + 0.1f, 0.16f)));
        c.a = 1f;
        return DeepStuff.Coral;
    }
}
