// Falling water in strands (#1707), any stream of any size: each strand is let go at the stream's lip and followed by plain sums over the rock it is given, sliding and clinging, thrown off where the rock drops away, struck on a ledge and broken there, until it lands in its pool. A strand keeps the seconds a drop takes to come to each place, so whoever draws it moves its pattern with the drops themselves. With them the mist over where they land and strike, the pool's water with its depth and how far it is from the white, and the stream that carries it off. The same for the same fall in every world.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class FallPlace
{
    public Vector3 lip;
    public Vector2 way, pool, lands;
    public float wide = 3f, flow = 1.5f, level, poolReach = 16f, sent = FallingWater.Sent, uneven = 0.5f, tall;
    public uint seed = 1707;
    public Vector2[] line = Array.Empty<Vector2>(), stream = Array.Empty<Vector2>();
    public Func<Vector2, float> toPool;
    public float streamWide = 4f;

    public Vector3 Roars(Vector2 centre) => new(centre.x + lands.x, level + 3f, centre.y + lands.y);
}

public struct FallCorner
{
    public Vector3 at, run;
    public Vector4 along, own;
}

public sealed class FallPiece
{
    public readonly List<FallCorner> corners = new();
    public readonly List<int> tris = new();
    public Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;

    public int Put(FallCorner c)
    {
        corners.Add(c);
        lo = Vector3.Min(lo, c.at);
        hi = Vector3.Max(hi, c.at);
        return corners.Count - 1;
    }

    public void Face(int a, int b, int c)
    {
        tris.Add(a);
        tris.Add(b);
        tris.Add(c);
    }
}

public struct FallStep
{
    public Vector3 at, run;
    public float since, free;
}

public struct FallStruck
{
    public Vector3 at;
    public float hard;
}

public sealed class FallingWater
{
    public const float Gravity = 9.81f, Tick = 0.04f, Longest = 32f, Skin = 0.12f, Leaves = 0.45f, Sent = 2.6f, Rubs = 0.075f;

    public delegate float RockTop(float x, float z, float from);

    public readonly List<List<FallStep>> strands = new();
    public readonly List<FallStruck> struck = new();
    public readonly FallPiece falling = new(), mist = new(), pool = new();
    public const int ShadeWays = 48, ShadeSlopes = 14;
    public const float ShadeReach = 700f, ShadeStep = 7f, Steepest = 1.6f, Unlit = 1000f;

    public readonly float[] shade = new float[ShadeWays * ShadeSlopes];
    public Vector3 lands;
    public float seconds, highest;

    readonly FallPlace place;
    readonly RockTop top;
    uint turn;

    public static int Strands(float flow) => Mathf.Clamp(Mathf.RoundToInt(9f + 13f * Mathf.Sqrt(flow)), 8, 44);

    public static FallingWater Of(FallPlace place, RockTop top)
    {
        var f = new FallingWater(place, top);
        f.Fall();
        f.Lay();
        f.Mist();
        f.Pool();
        f.Stream();
        f.Shade();
        return f;
    }

    FallingWater(FallPlace place, RockTop top)
    {
        this.place = place;
        this.top = top;
        turn = place.seed * 2654435761u + 977u;
    }

    float Next()
    {
        turn ^= turn << 13;
        turn ^= turn >> 17;
        turn ^= turn << 5;
        return (turn >> 8) / 16777216f;
    }

    void Fall()
    {
        int count = Strands(place.flow);
        for (int k = 0; k < count; k++)
            if (Follow(((k * 7 + 3) % count + Next()) / count * 2f - 1f) is var s && s[^1].at.y <= place.level + 0.1f) strands.Add(s);
        if (strands.Count == 0) throw new InvalidOperationException("no water comes down from " + place.lip);
        var sum = Vector3.zero;
        foreach (var s in strands)
        {
            sum += s[^1].at;
            seconds = Mathf.Max(seconds, s[^1].free);
            highest = Mathf.Max(highest, s[^1].since);
        }
        lands = sum / strands.Count;
        lands.y = place.level;
    }

    Vector3 Slope(Vector3 p)
    {
        const float e = 0.6f;
        float from = p.y + 1.6f, a = Under(p.x - e, p.z, from), b = Under(p.x + e, p.z, from), c = Under(p.x, p.z - e, from), d = Under(p.x, p.z + e, from);
        return new Vector3(a - b, 2f * e, c - d).normalized;
    }

    float Under(float x, float z, float from) => Mathf.Max(top(x, z, from), place.level - 3f);

    void Run(Vector3 p, out Vector3 way, out float off)
    {
        var at = new Vector2(p.x, p.z);
        Vector2 from = new(place.lip.x, place.lip.z), runs = place.way;
        float least = float.MaxValue;
        for (int k = 1; k < place.line.Length; k++)
        {
            var a = place.line[k - 1];
            var d = place.line[k] - a;
            float t = Mathf.Clamp01(Vector2.Dot(at - a, d) / Mathf.Max(d.sqrMagnitude, 1e-6f)), far = (at - a - d * t).sqrMagnitude;
            if (far > least) continue;
            least = far;
            from = a;
            runs = d.normalized;
        }
        way = new Vector3(runs.x, 0f, runs.y);
        off = Vector2.Dot(at - from, new Vector2(-runs.y, runs.x));
    }

    List<FallStep> Follow(float side)
    {
        Run(place.lip, out var way, out _);
        var across = new Vector3(-way.z, 0f, way.x);
        var p = place.lip + across * (side * place.wide * 0.5f);
        p.y = Mathf.Max(p.y, Under(p.x, p.z, p.y + 2f) + Skin);
        if (place.tall > 0f) p.y += place.tall * Next();
        var v = way * (place.sent * (1f - place.uneven * 0.5f + place.uneven * Next()));
        float free = 0f, kept = 0f, own = 0.8f + 0.4f * Next(), strays = Next() - 0.5f;
        var steps = new List<FallStep> { new() { at = p, run = v } };
        for (float t = Tick; t < Longest; t += Tick)
        {
            float ground = Under(p.x, p.z, p.y + 0.7f);
            bool held = p.y < ground + Leaves && free < 0.5f;
            if (held)
            {
                Run(p, out way, out float off);
                across = new Vector3(-way.z, 0f, way.x);
                var n = Slope(p);
                var pull = Vector3.down * Gravity;
                pull -= n * Mathf.Min(0f, Vector3.Dot(pull, n));
                float slides = Vector3.Dot(v, across);
                v += (pull - v * (Rubs * own * v.magnitude) + across * ((side * place.wide * 0.65f - off) * 3f - slides * 3f) + way * (v.magnitude < 2f ? 6f : 0.3f)) * Tick;
            }
            else v += Vector3.down * (Gravity * Tick) + across * (strays * 0.35f * Tick);
            var to = p + v * Tick;
            float met = Under(to.x, to.z, to.y + 0.7f + Mathf.Max(0f, -v.y) * Tick);
            free = to.y > met + Leaves ? free + Tick : free;
            bool now = false;
            if (to.y < met + Skin)
            {
                var n = Slope(new Vector3(to.x, met, to.z));
                float hits = -Vector3.Dot(v, n);
                if (hits > 0f) v += n * hits;
                if (hits > 4f && free > 0.35f)
                {
                    struck.Add(new FallStruck { at = new Vector3(to.x, met, to.z), hard = hits });
                    v = v * Mathf.Clamp(3f / hits, 0.12f, 0.6f) + (way * (0.8f + Next()) + across * ((Next() - 0.5f) * 1.6f) + Vector3.up * (0.6f + Next())) * Mathf.Min(2f, 0.12f * hits);
                    now = true;
                }
                to.y = met + Skin;
                free = 0f;
            }
            p = to;
            bool ends = p.y <= place.level + 0.05f;
            if (ends) p.y = place.level;
            if (now || ends || t - kept >= (free > 0.3f ? 0.24f : 0.16f))
            {
                kept = t;
                steps.Add(new FallStep { at = p, run = v, since = t, free = free });
            }
            if (ends) break;
        }
        return steps;
    }

    void Lay()
    {
        for (int k = 0; k < strands.Count; k++)
        {
            var s = strands[k];
            float kind = (k * 0.618034f + 0.21f) % 1f, own = Next(), thin = kind < 0.45f ? 0.42f : kind < 0.75f ? 0.95f : 0.2f, thick = kind < 0.45f ? 0.95f : kind < 0.75f ? 0.55f : 1f, drifts = kind < 0.45f ? 0.75f : kind < 0.75f ? 1.5f : 0.45f;
            float over = Mathf.Sqrt(place.wide / 3.4f);
            float brink = Mathf.Clamp01(Mathf.Abs(Vector2.Dot(new Vector2(s[0].at.x - place.lip.x, s[0].at.z - place.lip.z), new Vector2(-place.way.y, place.way.x))) / (0.5f * place.wide));
            int last = -1;
            for (int j = 0; j < s.Count; j++)
            {
                var step = s[j];
                float half = over * (thin * (1f + 0.55f * step.free) + (step.free < 0.05f ? 0.3f : 0.1f));
                float seen = Mathf.Clamp01(step.since * 3f) * (step.free < 0.05f ? 0.95f - 0.75f * brink * brink : thick * Mathf.Lerp(1f, 0.62f, step.free / 3.6f));
                if (j == s.Count - 1) seen *= 0.15f;
                int first = falling.corners.Count;
                for (int c = 0; c < 2; c++) falling.Put(new FallCorner { at = step.at, run = step.run, along = new Vector4(c * 2f - 1f, step.since, half, step.free), own = new Vector4(own, seen, drifts, kind) });
                if (last >= 0)
                {
                    falling.Face(last, first, last + 1);
                    falling.Face(last + 1, first, first + 1);
                }
                last = first;
            }
        }
    }

    void Puff(Vector3 at, float size, float life, float rises, float seen, float spreads)
    {
        var along = new Vector4(0f, 0f, size, life);
        var own = new Vector4(Next(), seen, rises, 0f);
        float a = Next() * Mathf.PI * 2f;
        var run = new Vector3(Mathf.Cos(a) * spreads + place.way.x * spreads * 0.6f, 0f, Mathf.Sin(a) * spreads + place.way.y * spreads * 0.6f);
        int first = mist.corners.Count;
        for (int c = 0; c < 4; c++)
        {
            along.x = c == 0 || c == 3 ? -1f : 1f;
            along.y = c < 2 ? -1f : 1f;
            mist.Put(new FallCorner { at = at, run = run, along = along, own = own });
        }
        mist.Face(first, first + 1, first + 2);
        mist.Face(first, first + 2, first + 3);
    }

    void Mist()
    {
        float drop = Mathf.Max(place.lip.y - place.level, 1f), big = Mathf.Clamp(Mathf.Sqrt(place.flow * drop) / 11f, 0.15f, 1.6f);
        float round = 1.2f + 2.6f * big;
        int boil = Mathf.RoundToInt(9f + 7f * big), drift = Mathf.RoundToInt(8f + 11f * big);
        for (int k = 0; k < boil; k++)
        {
            float r = round * Mathf.Sqrt(Next()), a = Next() * Mathf.PI * 2f;
            Puff(lands + new Vector3(Mathf.Cos(a) * r, 0.2f, Mathf.Sin(a) * r), 0.9f + 1.5f * big * (0.5f + Next()), 1.3f + 1.2f * Next(), 1.5f + 3f * big * Next(), 0.62f + 0.25f * Next(), 1.9f * big);
        }
        for (int k = 0; k < drift; k++)
        {
            float r = round * 1.5f * Mathf.Sqrt(Next()), a = Next() * Mathf.PI * 2f;
            Puff(lands + new Vector3(Mathf.Cos(a) * r, 0.8f + 2f * Next(), Mathf.Sin(a) * r), 2.4f + 4.4f * big * (0.5f + 0.5f * Next()), 6f + 5f * Next(), 4f + 13f * big * Next(), 0.3f + 0.2f * Next(), 6f * big);
        }
        int each = Mathf.Max(1, struck.Count / 9);
        for (int k = 0; k < struck.Count; k += each)
            Puff(struck[k].at + Vector3.up * 0.3f, 0.5f + 0.09f * struck[k].hard, 1f + Next(), 0.8f, 0.3f, 0.9f);
    }

    void Pool()
    {
        if (place.toPool == null) return;
        const float Cell = 1f;
        int wide = Mathf.CeilToInt(place.poolReach * 2f / Cell);
        var index = new Dictionary<(int, int), int>();
        var from = place.pool - Vector2.one * place.poolReach;
        int At(int i, int j)
        {
            if (index.TryGetValue((i, j), out int k)) return k;
            var p = from + new Vector2(i, j) * Cell;
            float edge = place.toPool(p), deep = place.level - Under(p.x, p.y, place.level + 4f);
            var off = new Vector2(p.x - lands.x, p.y - lands.z);
            return index[(i, j)] = pool.Put(new FallCorner { at = new Vector3(p.x, place.level, p.y), run = new Vector3(off.x, 0f, off.y), along = new Vector4(p.x, p.y, Mathf.Clamp(deep, 0f, 4f), 0f), own = new Vector4(0f, Mathf.Clamp01(1.4f - edge) * Mathf.Clamp01(deep / 0.25f + 0.5f), 0f, 0f) });
        }
        for (int j = 0; j < wide; j++)
            for (int i = 0; i < wide; i++)
            {
                var middle = from + new Vector2(i + 0.5f, j + 0.5f) * Cell;
                if (place.toPool(middle) > 1.4f) continue;
                int a = At(i, j), b = At(i + 1, j), c = At(i, j + 1), d = At(i + 1, j + 1);
                if (pool.corners[a].own.y + pool.corners[b].own.y + pool.corners[c].own.y + pool.corners[d].own.y <= 0f) continue;
                pool.Face(a, c, b);
                pool.Face(b, c, d);
            }
    }

    void Stream()
    {
        if (place.stream.Length < 2) return;
        var line = new List<Vector2>();
        for (int k = 1; k < place.stream.Length; k++)
        {
            float far = (place.stream[k] - place.stream[k - 1]).magnitude;
            for (float t = 0f; t < far; t += 1.5f) line.Add(Vector2.Lerp(place.stream[k - 1], place.stream[k], t / far));
        }
        line.Add(place.stream[^1]);
        float level = place.level, along = 0f;
        int last = -1;
        for (int k = 0; k < line.Count; k++)
        {
            var way = (line[Mathf.Min(k + 1, line.Count - 1)] - line[Mathf.Max(k - 1, 0)]).normalized;
            var side = new Vector2(-way.y, way.x);
            float bed = top(line[k].x, line[k].y, level + 1f), was = level;
            level = Mathf.Min(level, Mathf.Max(bed + 0.2f, 0.02f));
            if (k > 0) along += (line[k] - line[k - 1]).magnitude;
            float steep = Mathf.Clamp01((was - level) / 0.5f);
            int first = pool.corners.Count;
            for (int c = -2; c <= 2; c++)
            {
                var p = line[k] + side * (c * 0.25f * place.streamWide);
                float deep = level - top(p.x, p.y, level + 2f);
                pool.Put(new FallCorner { at = new Vector3(p.x, level, p.y), run = new Vector3(40f, 0f, 0f), along = new Vector4(c * 0.25f * place.streamWide, along, Mathf.Clamp(deep, 0f, 4f), 1f), own = new Vector4(steep, Mathf.Abs(c) == 2 ? 0f : Mathf.Clamp01(deep / 0.12f), 0f, 0f) });
            }
            if (last >= 0)
                for (int c = 0; c < 4; c++)
                {
                    pool.Face(last + c, first + c, last + c + 1);
                    pool.Face(last + c + 1, first + c, first + c + 1);
                }
            last = first;
        }
    }

    static float SlopeAt(float k) => Steepest * (k / (ShadeSlopes - 1)) * (k / (ShadeSlopes - 1));

    void Shade()
    {
        for (int w = 0; w < ShadeWays; w++)
        {
            float a = w * Mathf.PI * 2f / ShadeWays, x = Mathf.Sin(a), z = Mathf.Cos(a);
            for (int s = 0; s < ShadeSlopes; s++) shade[w * ShadeSlopes + s] = place.level - 10f;
            for (float d = ShadeStep; d < ShadeReach; d += ShadeStep)
            {
                float high = top(lands.x + x * d, lands.z + z * d, 9999f);
                for (int s = 0; s < ShadeSlopes; s++) shade[w * ShadeSlopes + s] = Mathf.Max(shade[w * ShadeSlopes + s], high - d * SlopeAt(s));
            }
        }
    }

    public static float ShadedTo(float[] shade, Vector3 sun)
    {
        float flat = Mathf.Sqrt(sun.x * sun.x + sun.z * sun.z), slope = sun.y / Mathf.Max(flat, 1e-3f);
        if (slope <= 0f) return Unlit;
        float w = Mathf.Repeat(Mathf.Atan2(sun.x, sun.z) / (Mathf.PI * 2f), 1f) * ShadeWays, s = Mathf.Min(Mathf.Sqrt(slope / Steepest), 1f) * (ShadeSlopes - 1);
        int w0 = (int)w % ShadeWays, w1 = (w0 + 1) % ShadeWays, s0 = Mathf.Min((int)s, ShadeSlopes - 2);
        float u = w - (int)w, v = s - s0;
        float a = Mathf.Lerp(shade[w0 * ShadeSlopes + s0], shade[w0 * ShadeSlopes + s0 + 1], v), b = Mathf.Lerp(shade[w1 * ShadeSlopes + s0], shade[w1 * ShadeSlopes + s0 + 1], v);
        return Mathf.Lerp(a, b, u);
    }

    public float WetAt(Vector3 p, Vector2 wind)
    {
        float most = 0f;
        var off = new Vector2(p.x - lands.x, p.z - lands.z);
        float below = Mathf.Clamp01(1f - Mathf.Max(0f, p.y - place.level - 6f) / 14f), reach = 7f + 0.9f * wind.magnitude, down = Mathf.Max(0f, Vector2.Dot(off, wind.sqrMagnitude > 0.01f ? wind.normalized : place.way));
        most = 0.35f * below * Mathf.Clamp01(1.4f - Mathf.Max(0f, off.magnitude - 0.45f * down) / reach);
        foreach (var s in strands)
            for (int k = 1; k < s.Count; k++)
            {
                if (p.y > s[k - 1].at.y + 0.2f || p.y < s[k].at.y - 2f) continue;
                float t = Mathf.Clamp01((s[k - 1].at.y - p.y) / Mathf.Max(0.01f, s[k - 1].at.y - s[k].at.y));
                var at = Vector3.Lerp(s[k - 1].at, s[k].at, t);
                if (new Vector2(at.x - p.x, at.z - p.z).magnitude < 0.9f) return 1f;
            }
        return most;
    }
}

public static class FallingHanded
{
    sealed class Held
    {
        public IMadeGround ground;
        public FallPlace place;
    }

    static Held held;

    public static void HandIn(IMadeGround ground, FallPlace place) => System.Threading.Volatile.Write(ref held, place == null ? null : new Held { ground = ground, place = place });

    public static FallPlace Of(IslandPlan plan) => System.Threading.Volatile.Read(ref held) is { } h && plan.made != null && ReferenceEquals(plan.made, h.ground) ? h.place : null;
}
