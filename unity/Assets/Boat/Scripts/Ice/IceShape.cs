using System.Collections.Generic;
using UnityEngine;

// A piece of drifting ice as mesh data about its middle (W05, W06), the same on every machine: a plan lobed, drawn out and broken by the seed (PlanAt), rings of it rounded by melt a level at a time (fewer sides from CoarseFrom off), a waterline notch and a skirt wider below the water; and the same shape stood up as a wall a hull meets (Walled).
public static class IceShape
{
    const int ShapeSalt = 7420;

    public static int Sides(IceDrift.Kind kind) => kind switch
    {
        IceDrift.Kind.Berg => 18,
        IceDrift.Kind.BergyBit => 13,
        IceDrift.Kind.Floe => 14,
        IceDrift.Kind.Brash => 6,
        _ => 9,
    };

    public static int Sides(IceDrift.Kind kind, bool coarse) => coarse ? Mathf.Max(4, Mathf.RoundToInt(Sides(kind) * 0.6f)) : Sides(kind);

    public static float CoarseFrom(IceDrift.Kind kind) => kind switch
    {
        IceDrift.Kind.Berg => 2500f,
        IceDrift.Kind.BergyBit => 1200f,
        IceDrift.Kind.Floe => 700f,
        IceDrift.Kind.Brash => 250f,
        _ => 400f,
    };

    public const int MostLevels = 11;

    static int Levels(in IceDrift.Piece p, float[] y, float[] scale)
    {
        float t = p.top, s = p.size, k = p.sunk;
        int n = 0;
        void L(float height, float wide) { y[n] = height; scale[n] = wide; n++; }
        switch (p.kind)
        {
            case IceDrift.Kind.Floe:
                L(-k, 0.84f);
                L(-0.55f * k, 1.07f);
                L(-0.07f, 1f);
                L(0.5f * t, 0.99f);
                L(0.88f * t, 0.97f);
                L(t, 0.92f);
                L(t + 0.05f, 0.7f);
                return n;
            case IceDrift.Kind.Brash:
                L(-k, 0.7f);
                L(0f, 1f);
                L(0.65f * t, 0.78f);
                return n;
            case IceDrift.Kind.Growler:
                L(-k, 0.6f);
                L(-0.5f * k, 1.02f);
                L(-0.05f, 1f);
                L(0.4f * t, 0.93f);
                L(0.72f * t, 0.72f);
                L(0.93f * t, 0.4f);
                return n;
        }
        float notchIn = 1f - 2f * Mathf.Clamp(0.06f * s, 0.45f, 2.2f) / s, lip = 0.9f + 0.035f * s;
        L(-k, 0.72f);
        L(-0.45f * k, 1.1f);
        L(-0.4f, 1f);
        L(0.25f, notchIn);
        L(lip, 1.02f);
        if (p.kind == IceDrift.Kind.BergyBit)
        {
            L(Mathf.Max(0.42f * t, lip + 0.3f), 0.97f);
            L(0.68f * t, 0.82f);
            L(0.88f * t, 0.56f);
            L(0.98f * t, 0.26f);
            return n;
        }
        switch (p.look)
        {
            case 0:
                L(0.55f * t, 0.97f);
                L(0.84f * t, 0.93f);
                L(0.95f * t, 0.87f);
                L(t, 0.76f);
                L(t * 1.02f, 0.45f);
                return n;
            case 1:
                L(0.42f * t, 0.95f);
                L(0.65f * t, 0.82f);
                L(0.82f * t, 0.62f);
                L(0.93f * t, 0.4f);
                L(0.99f * t, 0.18f);
                return n;
            default:
                L(0.35f * t, 0.88f);
                L(0.55f * t, 0.66f);
                L(0.72f * t, 0.5f);
                L(0.86f * t, 0.34f);
                L(0.96f * t, 0.16f);
                return n;
        }
    }

    public static float PlanAt(int seed, in IceDrift.Piece p, float angle)
    {
        int c = p.column, r = p.row, salt = ShapeSalt + 200 * (int)p.layer;
        float axis = Seeded.Unit(seed, c, r, salt + 4) * Mathf.PI;
        float drawn = p.kind == IceDrift.Kind.Berg && p.look == 0 ? 0.55f + 0.35f * Seeded.Unit(seed, c, r, salt + 5) : 0.62f + 0.38f * Seeded.Unit(seed, c, r, salt + 5);
        float ca = Mathf.Cos(angle - axis), sa = Mathf.Sin(angle - axis);
        float plan = 1f / Mathf.Sqrt(ca * ca + sa * sa / (drawn * drawn));
        float lobes = 0f;
        for (int h = 2; h <= 5; h++)
        {
            float amp = (0.09f + 0.1f * Seeded.Unit(seed, c, r, salt + 10 + h)) / (h - 0.8f);
            lobes += amp * Mathf.Cos(h * angle + Seeded.Unit(seed, c, r, salt + 20 + h) * Mathf.PI * 2f);
        }
        plan *= 1f + lobes;
        if (p.kind == IceDrift.Kind.Floe || p.kind == IceDrift.Kind.BergyBit || p.kind == IceDrift.Kind.Brash || (p.kind == IceDrift.Kind.Berg && p.look == 0))
        {
            int cuts = 1 + (int)(2.99f * Seeded.Unit(seed, c, r, salt + 6));
            for (int i = 0; i < cuts; i++)
            {
                float toward = Seeded.Unit(seed, c, r, salt + 30 + i) * Mathf.PI * 2f;
                float at = 0.62f + 0.3f * Seeded.Unit(seed, c, r, salt + 40 + i);
                float facing = Mathf.Cos(angle - toward);
                if (facing > 0.05f) plan = Mathf.Min(plan, Mathf.Lerp(plan, at / facing, 0.85f));
            }
        }
        return Mathf.Clamp(plan, 0.35f, 1.25f);
    }

    struct Bearing
    {
        public float tipX, tipZ, peakX, peakZ, slump, slumpAt;
    }

    static bool FlatTopped(in IceDrift.Piece p) => p.kind == IceDrift.Kind.Berg && p.look == 0;

    static Bearing BearingOf(int seed, in IceDrift.Piece p)
    {
        int c = p.column, r = p.row, salt = ShapeSalt + 200 * (int)p.layer;
        float half = p.size * 0.5f;
        var b = new Bearing();
        if (p.kind != IceDrift.Kind.Floe && !FlatTopped(p))
        {
            b.tipX = (Seeded.Unit(seed, c, r, salt) - 0.5f) * 0.22f;
            b.tipZ = (Seeded.Unit(seed, c, r, salt + 1) - 0.5f) * 0.22f;
        }
        if (p.kind == IceDrift.Kind.Berg && p.look != 0 || p.kind == IceDrift.Kind.BergyBit || p.kind == IceDrift.Kind.Growler)
        {
            b.peakX = (Seeded.Unit(seed, c, r, salt + 2) - 0.5f) * half * (p.look == 2 ? 1f : 0.5f);
            b.peakZ = (Seeded.Unit(seed, c, r, salt + 3) - 0.5f) * half * (p.look == 2 ? 1f : 0.5f);
        }
        b.slump = p.kind == IceDrift.Kind.Berg || p.kind == IceDrift.Kind.BergyBit ? 0.15f + 0.35f * Seeded.Unit(seed, c, r, salt + 8) : 0f;
        b.slumpAt = Seeded.Unit(seed, c, r, salt + 9) * Mathf.PI * 2f;
        return b;
    }

    static float Outline(int seed, in IceDrift.Piece p, float[] angle, float[] plan)
    {
        int sides = angle.Length, salt = ShapeSalt + 200 * (int)p.layer;
        float widest = 0f;
        for (int k = 0; k < sides; k++)
        {
            angle[k] = p.turn + (k + 0.3f * (Seeded.Unit(seed, p.column, p.row, salt + 60 + k) - 0.5f)) * Mathf.PI * 2f / sides;
            plan[k] = PlanAt(seed, p, angle[k]);
            widest = Mathf.Max(widest, plan[k]);
        }
        return 1f / Mathf.Max(widest, 0.8f);
    }

    static float Lump(in IceDrift.Piece p, int level, float own)
    {
        if (p.kind == IceDrift.Kind.Floe && level < 2) return 0.9f + 0.2f * own;
        return p.kind switch
        {
            IceDrift.Kind.Growler or IceDrift.Kind.Brash => 0.72f + 0.42f * own,
            IceDrift.Kind.Berg or IceDrift.Kind.BergyBit => 0.86f + 0.2f * own,
            _ => 0.93f + 0.12f * own,
        };
    }

    public static void Shape(int seed, in IceDrift.Piece p, List<Vector3> points, List<int> triangles, bool coarse = false)
    {
        int start = points.Count, sides = Sides(p.kind, coarse);
        var y = new float[MostLevels];
        var scale = new float[MostLevels];
        int levels = Levels(p, y, scale);
        float half = p.size * 0.5f;
        int c = p.column, r = p.row, salt = ShapeSalt + 200 * (int)p.layer;
        var bears = BearingOf(seed, p);
        var plan = new float[sides];
        var angle = new float[sides];
        float fit = Outline(seed, p, angle, plan);
        for (int lv = 0; lv < levels; lv++)
        {
            float share = levels > 1 ? (float)lv / (levels - 1) : 0f;
            float above = Mathf.Clamp01(y[lv] / Mathf.Max(p.top, 0.1f)), lean = above * above;
            for (int k = 0; k < sides; k++)
            {
                float reach = half * scale[lv] * plan[k] * fit * Lump(p, lv, Seeded.Unit(seed, c, r, salt + 90 + k + sides * lv));
                var at = new Vector3(Mathf.Cos(angle[k]) * reach + bears.peakX * lean, y[lv], Mathf.Sin(angle[k]) * reach + bears.peakZ * lean);
                if (bears.slump > 0f && y[lv] > 1.5f)
                {
                    float toward = 0.5f + 0.5f * Mathf.Cos(angle[k] - bears.slumpAt);
                    at.y -= bears.slump * (y[lv] - 1.5f) * toward * toward * toward;
                }
                if (y[lv] > 0.5f && p.kind != IceDrift.Kind.Floe && p.kind != IceDrift.Kind.Brash)
                    at.y += (FlatTopped(p) ? 0.05f : 0.12f) * p.top * (Seeded.Unit(seed, c, r, salt + 140 + k + sides * lv) - 0.5f) * share;
                if (p.kind == IceDrift.Kind.Floe && lv >= levels - 2)
                    at.y += 0.12f * (Seeded.Unit(seed, c, r, salt + 140 + k + sides * lv) - 0.5f);
                if (y[lv] > 0f) at.y += at.x * bears.tipX + at.z * bears.tipZ;
                points.Add(at);
            }
        }
        float capY = p.kind == IceDrift.Kind.Floe ? p.top + 0.08f + 0.1f * Seeded.Unit(seed, c, r, salt + 7) : FlatTopped(p) ? p.top * 1.015f : p.top;
        points.Add(new Vector3(bears.peakX, capY + bears.peakX * bears.tipX + bears.peakZ * bears.tipZ, bears.peakZ));
        Stitched(triangles, start, sides, levels);
    }

    public static void Stitched(List<int> triangles, int start, int sides, int levels)
    {
        for (int lv = 0; lv + 1 < levels; lv++)
            for (int k = 0; k < sides; k++)
            {
                int a0 = start + lv * sides + k, a1 = start + lv * sides + (k + 1) % sides, b0 = a0 + sides, b1 = a1 + sides;
                triangles.Add(a0); triangles.Add(b0); triangles.Add(a1);
                triangles.Add(a1); triangles.Add(b0); triangles.Add(b1);
            }
        int cap = start + levels * sides, ring = cap - sides;
        for (int k = 0; k < sides; k++)
        {
            triangles.Add(ring + k); triangles.Add(cap); triangles.Add(ring + (k + 1) % sides);
        }
    }

    public static int VerticesOf(in IceDrift.Piece p, bool coarse = false)
    {
        var y = new float[MostLevels];
        var scale = new float[MostLevels];
        return Sides(p.kind, coarse) * Levels(p, y, scale) + 1;
    }

    public const int WallBins = 32;
    public const float WallsTo = 1f, WallUnderTop = 0.08f;

    public static void Walled(List<Vector3> points)
    {
        float top = float.MinValue;
        foreach (var q in points) top = Mathf.Max(top, q.y);
        float upTo = Mathf.Min(WallsTo, top - WallUnderTop);
        var reach = new float[WallBins];
        foreach (var q in points)
        {
            if (q.y < -0.15f) continue;
            int bin = BinOf(q);
            reach[bin] = Mathf.Max(reach[bin], Mathf.Sqrt(q.x * q.x + q.z * q.z));
        }
        var wall = new float[WallBins];
        for (int b = 0; b < WallBins; b++)
            wall[b] = Mathf.Max(reach[b], Mathf.Max(reach[(b + 1) % WallBins], reach[(b + WallBins - 1) % WallBins]));
        for (int i = 0; i < points.Count; i++)
        {
            var q = points[i];
            if (q.y > upTo) continue;
            float r = Mathf.Sqrt(q.x * q.x + q.z * q.z);
            if (r < 1e-4f) continue;
            float to = wall[BinOf(q)];
            if (to <= 0f) continue;
            points[i] = new Vector3(q.x * to / r, q.y, q.z * to / r);
        }
    }

    static int BinOf(Vector3 q)
    {
        float a = Mathf.Atan2(q.z, q.x) / (2f * Mathf.PI) + 0.5f;
        return Mathf.Clamp((int)(a * WallBins), 0, WallBins - 1);
    }
}
