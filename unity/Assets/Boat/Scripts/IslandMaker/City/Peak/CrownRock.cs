using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The crown of the peak as rock by sums (docs/design/studies/city-from-ground/quarters/peak-crown/): eight pinnacles and a saddle, each a worn stack told by its middle, its round, its terraces and its crags; HeightAt is the top one stands on, SideAt how far its wall stands from its middle at any height (joints, beds, a waist and overhangs), cut back where a house, a gallery or a stair is let in. Nought is 2,480 m over the sea.
public sealed class CrownStack
{
    public readonly string name;
    public readonly Vector2 at;
    public readonly float round, stretch, turn;
    public readonly int seed;
    public readonly List<(Vector2 at, float round, float level)> terraces = new();
    public readonly List<(Vector2 at, float round, float high)> crags = new();
    public float waist = 0.14f;

    public CrownStack(string name, float x, float z, float round, int seed, float stretch = 1f, float turn = 0f)
    {
        this.name = name;
        at = new Vector2(x, z);
        this.round = round;
        this.seed = seed;
        this.stretch = stretch;
        this.turn = turn;
    }

    public CrownStack Terrace(float dx, float dz, float round, float level)
    {
        terraces.Add((at + new Vector2(dx, dz), round, level));
        return this;
    }

    public CrownStack Crag(float dx, float dz, float round, float high)
    {
        crags.Add((at + new Vector2(dx, dz), round, high));
        return this;
    }

    public Vector2 Way(float degrees) => new(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));

    public float Rim(Vector2 way)
    {
        float a = Mathf.Atan2(way.x, way.y) - turn * Mathf.Deg2Rad, c = Mathf.Cos(a) / stretch, s = Mathf.Sin(a), oval = 1f / Mathf.Sqrt(c * c + s * s);
        float lobes = 0.055f * Mathf.Sin(3f * a + seed) + 0.04f * Mathf.Sin(5f * a + seed * 1.7f) + 0.022f * Mathf.Sin(11f * a + seed * 0.6f);
        return round * oval * (1f + lobes);
    }

    public Vector2 On(float degrees, float past = 0f) => at + Way(degrees) * (Rim(Way(degrees)) + past);
}

public readonly struct CrownCut
{
    public readonly Vector2 at;
    public readonly float round, low, high;

    public CrownCut(Vector2 at, float round, float low, float high)
    {
        this.at = at;
        this.round = round;
        this.low = low;
        this.high = high;
    }
}

public static class CrownRock
{
    public const float Foot = -58f, Datum = 2480f;

    static float Smooth(float a, float b, float v)
    {
        v = Mathf.Clamp01((v - a) / (b - a));
        return v * v * (3f - 2f * v);
    }

    static float N(float x, float y, int salt) => TestGround.Noise(x, y, salt);

    public static float HeightOn(CrownStack s, Vector2 p, IReadOnlyList<(Vector2 at, float round, float level)> floors, IReadOnlyList<(Vector2 a, Vector2 b, float ya, float yb, float half)> ways)
    {
        var off = p - s.at;
        float far = off.magnitude, rim = s.Rim(far > 1e-3f ? off / far : Vector2.up);
        float sum = 0f, weight = 0f;
        foreach (var (at, round, level) in s.terraces)
        {
            float d = Mathf.Max(0f, Vector2.Distance(p, at) - round * 0.8f), w = 1f / (0.05f + Mathf.Pow(d, 5f) * 0.02f);
            sum += w * level;
            weight += w;
        }
        float h = sum / weight;
        float bare = 0.32f * N(p.x / 3.1f, p.y / 3.1f, s.seed) + 0.12f * N(p.x / 1.1f, p.y / 1.1f, s.seed + 1);
        foreach (var (at, round, high) in s.crags)
        {
            float d = Vector2.Distance(p, at) / round + 0.16f * N(p.x / 2.3f, p.y / 2.3f, s.seed + 2);
            if (d < 1f) h += high * Mathf.Pow(Smooth(1f, 0.25f, d), 0.8f) * (0.82f + 0.3f * N(p.x / 1.7f, p.y / 1.7f, s.seed + 3));
        }
        h += bare * Mathf.Clamp01(0.35f + 0.8f * N(p.x / 9f, p.y / 9f, s.seed + 4));
        float edge = Smooth(rim - 1.6f, rim + 0.1f, far);
        h -= edge * (0.55f + 0.35f * N(p.x / 2.6f, p.y / 2.6f, s.seed + 5));
        foreach (var (at, round, level) in floors)
        {
            float d = Vector2.Distance(p, at) - round;
            if (d < 0.9f) h = Mathf.Lerp(level, h, Smooth(0f, 0.9f, d));
        }
        float best = float.MaxValue, on = 0f;
        foreach (var (a, b, ya, yb, half) in ways)
        {
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude)), d = Vector2.Distance(p, a + ab * t) - half;
            if (d < best) (best, on) = (d, Mathf.Lerp(ya, yb, t));
        }
        if (best < 0.8f) h = Mathf.Lerp(on, h, Smooth(0.05f, 0.8f, best));
        return h;
    }

    public static float SideAt(CrownStack s, Vector2 way, float down, float level)
    {
        float rim = s.Rim(way), a = Mathf.Atan2(way.x, way.y), u = a * s.round;
        float lip = 0.5f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(down / 3.4f)), waist = -s.waist * s.round * Smooth(2f, 24f, down) * (1f - Smooth(34f, 80f, down)), flare = 0.0011f * down * down * Smooth(26f, 70f, down);
        float lean = 0.04f * u + 0.9f * N(level / 14f, s.seed * 0.37f, 9101), joint = Joint(u + 1.4f * N(level / 9f, u / 11f, s.seed + 11), 5.2f, s.seed) * 1.5f + Joint(u + lean + 1.1f * N(level / 6f, u / 7f, s.seed + 12), 2.3f, s.seed + 5) * 0.5f;
        float bed = Bed(level + 0.7f * N(u / 8f, 0.3f, s.seed + 13)), broad = 1.5f * N(u / 9f, level / 19f, s.seed + 14) + 0.6f * N(u / 3.3f, level / 5f, s.seed + 15) + 0.16f * N(u / 1.1f, level / 1.4f, s.seed + 16);
        float grown = Smooth(0f, 5f, down);
        return rim + lip + waist + flare + (broad - joint - bed) * Mathf.Lerp(0.25f, 1f, grown);
    }

    public static float Stands(CrownPlan p, Vector2 at)
    {
        float high = PeakCrown.TopAt(p, at);
        foreach (var s in p.stacks)
        {
            var off = at - s.at;
            float far = off.magnitude;
            if (far > s.round * s.stretch * 3f) continue;
            var way = far > 1e-3f ? off / far : Vector2.up;
            float edge = PeakCrown.TopAt(p, s.at + way * (s.Rim(way) - 0.05f));
            for (float level = edge; level > Mathf.Max(high, Foot); level -= 1f)
                if (SideAt(s, way, edge - level, level) >= far) high = level;
        }
        return Mathf.Max(high, Foot);
    }

    static float Joint(float u, float apart, int seed)
    {
        float cell = Mathf.Floor(u / apart), near = float.MaxValue;
        for (int k = -1; k <= 1; k++)
        {
            float at = (cell + k + 0.5f + 0.34f * TestGround.Hash((int)(cell + k), seed, 9111)) * apart;
            near = Mathf.Min(near, Mathf.Abs(u - at));
        }
        return Mathf.Pow(1f - Mathf.Clamp01(near / (apart * 0.26f)), 2f);
    }

    static float Bed(float level)
    {
        float cell = Mathf.Floor(level / 4.6f), f = level / 4.6f - cell, deep = 0.35f + 0.65f * (0.5f + 0.5f * TestGround.Hash((int)cell, 7, 9112));
        return deep * Mathf.Pow(1f - Mathf.Clamp01(Mathf.Abs(f - 0.5f) / 0.12f), 1.5f) * 0.8f;
    }

    public static float Cut(CrownStack s, Vector2 way, float level, float r, IReadOnlyList<CrownCut> cuts)
    {
        foreach (var c in cuts)
        {
            if (level < c.low - 0.6f || level > c.high + 0.6f) continue;
            var o = s.at - c.at;
            float b = Vector2.Dot(o, way), q = b * b - o.sqrMagnitude + c.round * c.round;
            if (q <= 0f) continue;
            float enter = -b - Mathf.Sqrt(q), leave = -b + Mathf.Sqrt(q);
            if (leave < 0f || r < enter) continue;
            float much = Mathf.Min(Smooth(c.low - 0.6f, c.low, level), Smooth(c.high + 0.6f, c.high, level));
            r = Mathf.Lerp(r, Mathf.Max(0.5f, enter), much);
        }
        return r;
    }

    public static IEnumerable<(KitRecipe recipe, Vector3 corner)> Made(CrownStack s, Func<Vector2, float> top, IReadOnlyList<CrownCut> cuts)
    {
        const float across = 0.95f, tall = 0.95f;
        int columns = Mathf.RoundToInt(2f * Mathf.PI * s.round * Mathf.Sqrt(s.stretch) / across);
        var ways = Enumerable.Range(0, columns).Select(i => s.Way(360f * i / columns)).ToArray();
        var corner = new Vector3(s.at.x, 0f, s.at.y);
        var edge = ways.Select(w => s.at + w * (s.Rim(w) - 0.05f)).Select(p => top(p)).ToArray();
        var nominal = Enumerable.Range(0, columns).Select(i => Enumerable.Range(-9, 19).Max(k => edge[(i + k + columns) % columns])).ToArray();
        float deepest = edge.Max() - Foot;
        int rows = Mathf.RoundToInt(deepest / tall);
        var r = new KitRecipe("plain", "worn rock", BuildingRole.Street, true, 1f, 1f, s.seed);
        var g = new Grown(r);
        var p = new Vector3[columns, rows + 1];
        for (int i = 0; i < columns; i++)
            for (int j = 0; j <= rows; j++)
            {
                var w = ways[i];
                float level = Mathf.Lerp(nominal[i], Foot, j / (float)rows), rim = s.Rim(w) - 0.05f, out_ = level >= edge[i] ? rim : Cut(s, w, level, SideAt(s, w, nominal[i] - level, level), cuts);
                p[i, j] = new Vector3(w.x * out_, Mathf.Min(level, edge[i]), w.y * out_);
            }
        g.Sheet(columns, rows, (i, j) => p[i % columns, j], (_, _) => CityLooks.CliffBare, true);
        yield return (r, corner);
        int rings = Mathf.CeilToInt(s.round * s.stretch / 0.36f);
        const int finer = 2;
        var cap = new KitRecipe("plain", "worn rock", BuildingRole.Street, true, 1f, 1f, s.seed + 999);
        var gc = new Grown(cap);
        int round = columns * finer;
        var q = new Vector3[round, rings + 1];
        LowWork.For(0, round, i =>
        {
            var way = s.Way(360f * i / round);
            for (int j = 0; j <= rings; j++)
            {
                var w = s.at + way * ((s.Rim(way) - 0.05f) * (1f - Mathf.Max(0, j - 1) / (float)(rings - 1)));
                q[i, j] = new Vector3(w.x - corner.x, top(w), w.y - corner.z);
                if (j == 0) q[i, j] -= new Vector3(way.x * 0.12f, 0.7f, way.y * 0.12f);
            }
        });
        gc.Sheet(round, rings, (i, j) => q[i % round, j], (_, _) => CityLooks.CliffBare, true);
        yield return (cap, corner);
    }
}
