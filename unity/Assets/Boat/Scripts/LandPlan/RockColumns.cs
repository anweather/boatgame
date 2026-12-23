// Basalt that cooled slowly and stands in columns (#1660): five and six sided, every one with a place of its own on a jittered comb, side by side along lines that stand straight or spread as they rise like a sheaf, or point at a middle like the stones of a vault. A column is cut across into drums of uneven length, and each drum is whole or gone, so the face is broken off in steps. Asks only how far a place is from the old stone.
using System;
using UnityEngine;

public enum ColumnStand { Straight, Sheaf, Rays }

public readonly struct Drum
{
    public readonly int i, j, k;

    public Drum(int i, int j, int k)
    {
        this.i = i;
        this.j = j;
        this.k = k;
    }

    public bool Same(Drum o) => i == o.i && j == o.j && k == o.k;
    public bool OneColumn(Drum o) => i == o.i && j == o.j;
}

public sealed class RockColumns
{
    const int Salt = 16600;
    const float Shortest = 1.6f, Longest = 8f;

    public readonly ColumnStand stand;
    public readonly float wide;
    public float middle, spreads = 118f, risesFrom = 8f, risesTo = 160f, pivot = -8f, bent = 58f;
    readonly int seed;

    public RockColumns(ColumnStand stand, float wide, int seed)
    {
        this.stand = stand;
        this.wide = wide;
        this.seed = seed;
    }

    float U(int i, int j, int what) => Seeded.Unit(seed, Salt + what, i, j);

    float Rise(float y)
    {
        float t = Mathf.Clamp01((y - risesFrom) / (risesTo - risesFrom));
        return spreads * t * t * (1.6f - 0.6f * t);
    }

    public Vector3 Laid(Vector3 p)
    {
        float x = p.x + 0.9f * RockNoise.At(p.y / 47f, p.z / 60f, Salt), z = p.z - middle;
        if (stand == ColumnStand.Rays)
        {
            float up = p.y - pivot, off = Mathf.Sqrt(up * up + z * z);
            float a = Mathf.Atan2(z, Mathf.Max(up, 0.02f * off));
            return new Vector3(x, off, a * (bent + 0.28f * off));
        }
        if (stand == ColumnStand.Straight) return new Vector3(x, p.y, z + 1.6f * RockNoise.At(p.y / 60f, x / 80f, Salt + 1));
        float s = Rise(p.y), side = Mathf.Abs(z), lo = 0f, hi = side;
        for (int k = 0; k < 18; k++)
        {
            float half = 0.5f * (lo + hi);
            if (half + s * half / (half + bent) < side) lo = half;
            else hi = half;
        }
        return new Vector3(x, p.y, Mathf.Sign(z) * 0.5f * (lo + hi));
    }

    public Vector3 Back(Vector3 q)
    {
        float Wavy(float y, float z) => q.x - 0.9f * RockNoise.At(y / 47f, z / 60f, Salt);
        if (stand == ColumnStand.Rays)
        {
            float a = q.z / (bent + 0.28f * q.y), y = pivot + q.y * Mathf.Cos(a), z = middle + q.y * Mathf.Sin(a);
            return new Vector3(Wavy(y, z), y, z);
        }
        float off = Mathf.Abs(q.z), at = stand == ColumnStand.Straight ? q.z - 1.6f * RockNoise.At(q.y / 60f, q.x / 80f, Salt + 1) : Mathf.Sign(q.z) * (off + Rise(q.y) * off / (off + bent));
        return new Vector3(Wavy(q.y, middle + at), q.y, middle + at);
    }

    Vector2 Place(int i, int j) => new((i + 0.5f * (j & 1) + 0.52f * (U(i, j, 1) - 0.5f)) * wide, (j + 0.52f * (U(i, j, 2) - 0.5f)) * wide * 0.866f);

    void Nearest(Vector3 q, out int i, out int j)
    {
        int row = Mathf.RoundToInt(q.z / (wide * 0.866f));
        float best = float.MaxValue;
        i = j = 0;
        for (int b = row - 1; b <= row + 1; b++)
        {
            int at = Mathf.RoundToInt(q.x / wide - 0.5f * (b & 1));
            for (int a = at - 1; a <= at + 1; a++)
            {
                float d = (Place(a, b) - new Vector2(q.x, q.z)).sqrMagnitude;
                if (d >= best) continue;
                best = d;
                i = a;
                j = b;
            }
        }
    }

    float High(int i, int j) => Mathf.Lerp(Shortest, Longest, U(i, j, 3) * U(i, j, 4));

    float Joint(int i, int j, int k) => (k + 0.55f * (Seeded.Unit(seed, Salt + 5, i * 4099 + j, k) - 0.5f) + U(i, j, 6)) * High(i, j);

    public Drum At(Vector3 p)
    {
        var q = Laid(p);
        Nearest(q, out int i, out int j);
        int k = Mathf.FloorToInt(q.y / High(i, j) - U(i, j, 6));
        while (Joint(i, j, k) > q.y) k--;
        while (Joint(i, j, k + 1) <= q.y) k++;
        return new Drum(i, j, k);
    }

    public Vector3 Middle(Drum d)
    {
        var c = Place(d.i, d.j);
        return Back(new Vector3(c.x, 0.5f * (Joint(d.i, d.j, d.k) + Joint(d.i, d.j, d.k + 1)), c.y));
    }

    public Vector3 Rim(Drum d, int side, int level)
    {
        var c = Place(d.i, d.j);
        float a = side * 1.0472f, up = Mathf.Lerp(Joint(d.i, d.j, d.k), Joint(d.i, d.j, d.k + 1), 0.5f * level);
        return Back(new Vector3(c.x + 0.64f * wide * Mathf.Cos(a), up, c.y + 0.64f * wide * Mathf.Sin(a)));
    }

    public Vector3 Foot(Drum d, float level)
    {
        var c = Place(d.i, d.j);
        return Back(new Vector3(c.x, level, c.y));
    }

    public float Own(Drum d, int what) => U(d.i, d.j, 10 + what);

    public float Tone(Drum d) => 0.7f * U(d.i, d.j, 7) + 0.3f * Seeded.Unit(seed, Salt + 8, d.i * 4099 + d.j, d.k);

    public Vector3 Between(Drum a, Drum b, Vector3 at)
    {
        Func<Vector3, float> over;
        if (a.OneColumn(b))
        {
            var lean = new Vector3(U(a.i, a.j, 8) - 0.5f, 0f, U(a.i, a.j, 9) - 0.5f) * 0.16f;
            float way = Mathf.Sign(b.k - a.k);
            over = p => way * (Laid(p).y + lean.x * p.x + lean.z * p.z);
        }
        else
        {
            Vector2 from = Place(a.i, a.j), to = Place(b.i, b.j), n = (to - from).normalized;
            over = p =>
            {
                var q = Laid(p);
                return n.x * q.x + n.y * q.z;
            };
        }
        const float e = 0.25f;
        return new Vector3(over(at + Vector3.right * e) - over(at - Vector3.right * e), over(at + Vector3.up * e) - over(at - Vector3.up * e), over(at + Vector3.forward * e) - over(at - Vector3.forward * e)).normalized;
    }
}
