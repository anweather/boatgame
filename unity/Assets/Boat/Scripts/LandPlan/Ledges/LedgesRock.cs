// Broken ledges as rock (699): one set of tilted beds, thick and thin, runs through the whole place, and in each bed two sets of leaning joints part it into blocks. A block stands or is gone as a whole; each stands a little out or back, turned and rounded by its own years, so that a lip hangs, the bed below stands back in the dark, and no edge is a knife's. Blocks that fell and a pillar left standing are blocks of their own. In is how far a point is inside the rock, below nought where it is; plain sums, fixed by the seed.
using System;
using System.Collections.Generic;
using UnityEngine;

public struct LedgeBlock
{
    public Vector3 at, half, x, y, z;
    public float round, tone, reach, rough;
    public int bed;
}

public struct LedgeSeen
{
    public float inside, tone, bed;
}

public sealed class LedgesRock
{
    public const float Joins = 0.07f;
    const float Cell = 2f;

    public readonly List<LedgeBlock> blocks = new();
    public readonly List<float> beds = new();
    public readonly Vector3 bedUp, first, second;
    readonly Dictionary<long, List<int>> near = new();
    readonly int seed;

    public LedgesRock(int seed, float dips, float towards)
    {
        this.seed = seed;
        float c = Mathf.Cos(towards), s = Mathf.Sin(towards);
        bedUp = new Vector3(dips * c, 1f, dips * s).normalized;
        float turned = 0.5f + 0.35f * U(1, 1);
        first = Flat(new Vector3(Mathf.Cos(towards + turned), 0.16f, Mathf.Sin(towards + turned)));
        second = Flat(new Vector3(Mathf.Cos(towards + turned + 1.45f), -0.12f, Mathf.Sin(towards + turned + 1.45f)));
    }

    float U(int i, int k) => Seeded.Unit(seed, i, k);

    Vector3 Flat(Vector3 way) => (way - bedUp * Vector3.Dot(way, bedUp)).normalized;

    public void Bedded(float low, float high)
    {
        float at = low;
        int k = 0;
        while (at < high)
        {
            beds.Add(at);
            float u = U(k, 3), thin = U(k / 3, 4);
            at += thin < 0.5f ? Mathf.Lerp(0.2f, 0.48f, u) : Mathf.Lerp(0.55f, 1.4f, u * u * 0.6f + 0.4f * u);
            k++;
        }
        beds.Add(at);
    }

    public void Parted(Vector3 low, Vector3 high, Func<LedgeBlock, bool> stands)
    {
        var corners = new List<Vector3>();
        for (int n = 0; n < 8; n++) corners.Add(new Vector3((n & 1) == 0 ? low.x : high.x, (n & 2) == 0 ? low.y : high.y, (n & 4) == 0 ? low.z : high.z));
        for (int k = 0; k + 1 < beds.Count; k++)
        {
            float thick = beds[k + 1] - beds[k], longs = Mathf.Clamp(thick * Mathf.Lerp(1.8f, 4.4f, U(k, 5)), 1.6f, 5.4f), wides = Mathf.Clamp(thick * Mathf.Lerp(1.2f, 2.6f, U(k, 6)), 1.2f, 3.4f), a0 = 1e9f, a1 = -1e9f, b0 = 1e9f, b1 = -1e9f;
            foreach (var p in corners)
            {
                a0 = Mathf.Min(a0, Vector3.Dot(p, first));
                a1 = Mathf.Max(a1, Vector3.Dot(p, first));
                b0 = Mathf.Min(b0, Vector3.Dot(p, second));
                b1 = Mathf.Max(b1, Vector3.Dot(p, second));
            }
            for (int i = Mathf.FloorToInt(a0 / longs) - 1; i <= Mathf.CeilToInt(a1 / longs); i++)
                for (int j = Mathf.FloorToInt(b0 / wides) - 1; j <= Mathf.CeilToInt(b1 / wides); j++) Part(k, i, j, longs, wides, low, high, stands);
        }
    }

    void Part(int k, int i, int j, float longs, float wides, Vector3 low, Vector3 high, Func<LedgeBlock, bool> stands)
    {
        float left = Joint(k, i, longs, 11), right = Joint(k, i + 1, longs, 11), down = Joint(k, j, wides, 12), up = Joint(k, j + 1, wides, 12), thick = beds[k + 1] - beds[k];
        var at = Solved(0.5f * (left + right), 0.5f * (down + up), beds[k] + 0.5f * thick);
        if (at.x < low.x || at.x > high.x || at.y < low.y || at.y > high.y || at.z < low.z || at.z > high.z) return;
        var b = Block(at, new Vector3(0.5f * (right - left), 0.5f * thick, 0.5f * (up - down)), first, bedUp, k, (k * 73 + i) * 151 + j);
        if (stands(b)) Stands(b);
    }

    float Joint(int bed, int i, float every, int salt) => (i + 0.52f * (Seeded.Unit(seed + salt, bed, i, 3) - 0.5f) + Seeded.Unit(seed + salt, bed, 9)) * every;

    Vector3 Solved(float a, float b, float v)
    {
        float c = Vector3.Dot(first, second), d = 1f - c * c, x = (a - c * b) / d, y = (b - c * a) / d;
        return first * x + second * y + bedUp * v;
    }

    public LedgeBlock Block(Vector3 at, Vector3 half, Vector3 along, Vector3 up, int bed, int own)
    {
        float u(int n) => Seeded.Unit(seed + 21, own, n) - 0.5f;
        var turn = Quaternion.AngleAxis(u(1) * 9f, up) * Quaternion.AngleAxis(u(2) * 5f, along) * Quaternion.AngleAxis(u(3) * 5f, Vector3.Cross(along, up));
        var b = new LedgeBlock { bed = bed, tone = u(4) + 0.5f, rough = Mathf.Clamp01(1.7f * Mathf.Min(half.x, Mathf.Min(half.y, half.z)) + 0.15f) };
        b.x = turn * along;
        b.y = turn * up;
        b.z = Vector3.Cross(b.x, b.y);
        b.at = at + b.x * (u(5) * 0.42f) + b.z * (u(6) * 0.42f);
        b.half = new Vector3(half.x + 0.05f, half.y + 0.02f, half.z + 0.05f);
        b.round = Mathf.Min(Mathf.Lerp(0.05f, 0.22f, u(7) + 0.5f), 0.62f * Mathf.Min(b.half.x, Mathf.Min(b.half.y, b.half.z)));
        b.reach = b.half.magnitude + 0.3f;
        return b;
    }

    static long Key(int i, int j, int k) => ((long)(i + 4096) << 40) | ((long)(j + 4096) << 20) | (long)(k + 4096);

    public void Stands(LedgeBlock b)
    {
        int me = blocks.Count;
        blocks.Add(b);
        float r = b.reach + 1.2f;
        int x0 = Mathf.FloorToInt((b.at.x - r) / Cell), y0 = Mathf.FloorToInt((b.at.y - r) / Cell), z0 = Mathf.FloorToInt((b.at.z - r) / Cell);
        int across = Mathf.FloorToInt((b.at.x + r) / Cell) - x0 + 1, high = Mathf.FloorToInt((b.at.y + r) / Cell) - y0 + 1, deep = Mathf.FloorToInt((b.at.z + r) / Cell) - z0 + 1;
        for (int n = 0; n < across * high * deep; n++)
        {
            int i = x0 + n % across, j = y0 + n / across % high, k = z0 + n / (across * high);
            if (Off(b, new Vector3(i + 0.5f, j + 0.5f, k + 0.5f) * Cell) > Cell * 0.87f + 1f) continue;
            long key = Key(i, j, k);
            if (!near.TryGetValue(key, out var here)) near[key] = here = new List<int>();
            here.Add(me);
        }
    }

    public static float Off(LedgeBlock b, Vector3 p)
    {
        var d = p - b.at;
        float x = Mathf.Abs(Vector3.Dot(d, b.x)) - b.half.x + b.round, y = Mathf.Abs(Vector3.Dot(d, b.y)) - b.half.y + b.round, z = Mathf.Abs(Vector3.Dot(d, b.z)) - b.half.z + b.round;
        float most = Mathf.Max(x, Mathf.Max(y, z));
        if (most <= 0f) return most - b.round;
        float ox = Mathf.Max(x, 0f), oy = Mathf.Max(y, 0f), oz = Mathf.Max(z, 0f);
        return Mathf.Sqrt(ox * ox + oy * oy + oz * oz) - b.round;
    }

    static float Noise(float x, float y, float z)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y), k = Mathf.FloorToInt(z);
        float u = x - i, v = y - j, w = z - k;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        w = w * w * (3f - 2f * w);
        float Low(int m) => Mathf.Lerp(Mathf.Lerp(Seeded.Unit(i, j, m), Seeded.Unit(i + 1, j, m), u), Mathf.Lerp(Seeded.Unit(i, j + 1, m), Seeded.Unit(i + 1, j + 1, m), u), v);
        return Mathf.Lerp(Low(k), Low(k + 1), w) * 2f - 1f;
    }

    public float Rough(Vector3 at)
    {
        float up = Vector3.Dot(at, bedUp), a = Vector3.Dot(at, first), b = Vector3.Dot(at, second);
        float layer = up / 0.31f + 0.7f * Noise(a / 2.7f, up / 1.3f, b / 2.7f), within = layer - Mathf.Floor(layer), cut = Mathf.Abs(within - 0.5f) * 2f;
        float parted = Mathf.Clamp01(0.55f + 0.9f * Noise(a / 1.6f + 3f, up / 0.8f, b / 1.6f));
        float ridge = 1f - Mathf.Abs(Noise(a / 0.95f + 21f, up / 0.5f, b / 0.95f)), chipped = Mathf.Abs(Noise(a / 0.55f + 33f, up / 0.45f + 4f, b / 0.55f));
        return 0.13f * ridge * ridge * ridge * ridge - 0.05f + 0.07f * chipped + 0.1f * Noise(a / 1.7f, up / 0.8f, b / 1.7f) + 0.1f * Noise(a / 0.75f + 5f, up / 0.34f, b / 0.75f) + 0.045f * Noise(a / 0.42f, up / 0.16f + 9f, b / 0.42f) + 0.1f * parted * cut * cut * cut;
    }

    public float Plain(Vector3 at) => Said(at, out _, out _);

    float Said(Vector3 at, out int of, out float second_)
    {
        of = -1;
        second_ = 9f;
        float best = 1f;
        if (!near.TryGetValue(Key(Mathf.FloorToInt(at.x / Cell), Mathf.FloorToInt(at.y / Cell), Mathf.FloorToInt(at.z / Cell)), out var here)) return best;
        for (int n = 0; n < here.Count; n++)
        {
            float d = Off(blocks[here[n]], at);
            if (d < best)
            {
                second_ = best;
                best = d;
                of = here[n];
            }
            else if (d < second_) second_ = d;
        }
        float h = Mathf.Max(Joins - (second_ - best), 0f) / Joins;
        return best - h * h * Joins * 0.25f;
    }

    public float In(Vector3 at)
    {
        float d = Said(at, out int of, out _);
        return d > 0.6f || d < -0.6f ? d : d + Rough(at) * blocks[of].rough;
    }

    public LedgeSeen Seen(Vector3 at)
    {
        float d = Said(at, out int of, out _);
        return new LedgeSeen { inside = d, tone = of < 0 ? 0.5f : blocks[of].tone, bed = Vector3.Dot(at, bedUp) };
    }
}
