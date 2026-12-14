using System.Collections.Generic;
using UnityEngine;

// The ice adrift before the ice wall (W05, unity/docs/sky-and-light.md "Drifting ice"): bergs, bergy bits and big floes laid by the seed in 60 m slots, and growlers and small floes in 20 m slots clear of them, of a frame that the coastal current and the wind off the ice set west along the wall at Speed, so every piece is where the seed and the world's clock say, the same on every machine (D2); none from FirstFrom off the wall, thickening toward it, the bergs first; each kept clear of the face and of the land, sinking from sight where its drift would carry it into them; and each piece's shape as mesh data about its middle, a waterline notch cut round the bergs.
public static class IceDrift
{
    public enum Kind { Growler, Floe, BergyBit, Berg }

    public const float Speed = 0.15f, Slot = 60f, FineSlot = 20f, FirstFrom = 12000f, ThickFrom = 2500f, Clear = 18f, ClearFade = 40f, Gap = 2f;
    public const float BergReach = 9000f, BergyReach = 3500f, FloeReach = 2200f, SmallFloeReach = 1300f, GrowlerReach = 900f, SolidFrom = 2f;
    const int Salt = 7400, ShapeSalt = 7420;

    public struct Piece
    {
        public Kind kind;
        public int column, row, look;
        public bool fine;
        public float u, x, z, size, top, sunk, turn, shade, clear;
    }

    public static float From => -(IceWall.BayDeep + IceWall.Ragged);

    public static float SlotOf(bool fine) => fine ? FineSlot : Slot;

    public static int Rows(bool fine) => Mathf.CeilToInt((FirstFrom - From) / SlotOf(fine));

    public static double Shift(double world) => (Speed * world) % World.Around;

    public static float XAt(float u, double world)
    {
        double x = u - Shift(world);
        x -= System.Math.Floor(x / World.Around) * World.Around;
        return (float)(World.West + x);
    }

    public static float Near01(float off) => Mathf.Clamp01((FirstFrom - off) / (FirstFrom - ThickFrom));

    public static float PerKm2(Kind kind, float off, bool fine)
    {
        if (off >= FirstFrom) return 0f;
        float near = Near01(Mathf.Max(off, 0f)), near3 = near * near * near;
        if (fine) return kind switch
        {
            Kind.Floe => 180f * near3 * near,
            Kind.Growler => 480f * near3 * near,
            _ => 0f,
        };
        return kind switch
        {
            Kind.Berg => 0.3f + 3.7f * near * near,
            Kind.BergyBit => 25f * near * near,
            Kind.Floe => 40f * near3,
            _ => 0f,
        };
    }

    public static float Reach(in Piece p) => p.kind switch
    {
        Kind.Berg => BergReach,
        Kind.BergyBit => BergyReach,
        Kind.Floe => p.fine ? SmallFloeReach : FloeReach,
        _ => GrowlerReach,
    };

    public static bool Solid(in Piece p) => p.size >= SolidFrom;

    public static bool Slotted(int seed, int column, int row, bool fine, out Piece piece)
    {
        piece = default;
        float slot = SlotOf(fine);
        int salt = fine ? Salt + 10 : Salt;
        float off = From + (row + 0.5f) * slot;
        float share = slot * slot / 1e6f;
        float pick = Seeded.Unit(seed, column, row, salt);
        float sum = 0f;
        Kind kind = Kind.Growler;
        bool found = false;
        for (int k = (int)Kind.Berg; k >= 0; k--)
        {
            sum += PerKm2((Kind)k, off, fine) * share;
            if (pick < sum) { kind = (Kind)k; found = true; break; }
        }
        if (!found) return false;
        float a = Seeded.Unit(seed, column, row, salt + 1), b = Seeded.Unit(seed, column, row, salt + 2), c = Seeded.Unit(seed, column, row, salt + 3);
        float size, top;
        switch (kind)
        {
            case Kind.Berg: size = 16f + 28f * a; top = size * (0.4f + 0.3f * b); break;
            case Kind.BergyBit: size = 5f + 9f * a; top = size * (0.3f + 0.25f * b); break;
            case Kind.Floe: size = fine ? 2f + 5f * a : 7f + 15f * a * a; top = 0.35f + 0.35f * b; break;
            default: size = 1f + 3f * a * a; top = 0.25f + size * (0.22f + 0.15f * b); break;
        }
        float margin = Mathf.Min(size * 0.5f + Gap, slot * 0.5f);
        float jx = margin + (slot - 2f * margin) * Seeded.Unit(seed, column, row, salt + 4);
        float jz = margin + (slot - 2f * margin) * Seeded.Unit(seed, column, row, salt + 5);
        int look = (int)(c * 3f);
        if (kind == Kind.Berg && look == 0) top *= 0.7f;
        piece = new Piece
        {
            kind = kind,
            column = column,
            row = row,
            fine = fine,
            look = look,
            u = column * World.Fit(slot) + jx,
            z = IceWall.Line - (From + row * slot + jz),
            size = size,
            top = top,
            sunk = kind == Kind.Floe ? 0.6f + 0.9f * c : size * (0.3f + 0.2f * c),
            turn = Seeded.Unit(seed, column, row, salt + 6) * Mathf.PI * 2f,
            shade = Seeded.Unit(seed, column, row, salt + 7),
        };
        return true;
    }

    public static float Clearance(int seed, float x, float z, float size, IReadOnlyList<Vector3> land)
    {
        float clear = IceWall.FaceZ(seed, x) - z - size * 0.5f;
        if (land != null)
            for (int i = 0; i < land.Count; i++)
            {
                var l = land[i];
                clear = Mathf.Min(clear, World.Distance(new Vector2(x, z), new Vector2(l.x, l.y)) - l.z - size * 0.5f);
            }
        return clear;
    }

    public static float Shown(float clearance) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Clear, Clear + ClearFade, clearance));

    public static void Near(int seed, Vector2 at, double world, float most, IReadOnlyList<Vector3> land, List<Piece> into)
    {
        into.Clear();
        Near(seed, at, world, Mathf.Min(most, BergReach), false, land, into);
        Near(seed, at, world, Mathf.Min(most, SmallFloeReach), true, land, into);
    }

    static void Near(int seed, Vector2 at, double world, float reach, bool fine, IReadOnlyList<Vector3> land, List<Piece> into)
    {
        float off = IceWall.Line - at.y;
        if (off - reach >= FirstFrom) return;
        float slot = SlotOf(fine);
        int around = World.CellsAround(slot);
        float fit = World.Fit(slot);
        int rowFrom = Mathf.Max(0, Mathf.FloorToInt((off - reach - From) / slot)), rowTo = Mathf.Min(Rows(fine) - 1, Mathf.FloorToInt((off + reach - From) / slot));
        double u = at.x - World.West + Shift(world);
        long colFrom = (long)System.Math.Floor((u - reach) / fit), colTo = (long)System.Math.Floor((u + reach) / fit);
        for (int row = rowFrom; row <= rowTo; row++)
            for (long col = colFrom; col <= colTo; col++)
            {
                int column = (int)World.Column(col, around);
                if (!Slotted(seed, column, row, fine, out var p)) continue;
                p.x = XAt(p.u, world);
                float d = World.Distance(at, new Vector2(p.x, p.z));
                if (d > Mathf.Min(reach, Reach(p))) continue;
                if (fine && Crowded(seed, p)) continue;
                p.clear = Clearance(seed, p.x, p.z, p.size, land);
                into.Add(p);
            }
    }

    public static bool Crowded(int seed, in Piece fine)
    {
        int around = World.CellsAround(Slot);
        float fit = World.Fit(Slot);
        long column = (long)Mathf.Floor(fine.u / fit);
        int row = Mathf.FloorToInt((IceWall.Line - fine.z - From) / Slot);
        for (int dr = -1; dr <= 1; dr++)
            for (long dc = -1; dc <= 1; dc++)
            {
                int r = row + dr;
                if (r < 0) continue;
                if (!Slotted(seed, (int)World.Column(column + dc, around), r, false, out var big)) continue;
                float du = World.Toward(big.u, fine.u);
                float apart = new Vector2(du, big.z - fine.z).magnitude;
                if (apart < 0.5f * (big.size + fine.size) + Gap) return true;
            }
        return false;
    }

    public static int Sides(Kind kind) => kind switch
    {
        Kind.Berg => 10,
        Kind.BergyBit => 8,
        Kind.Floe => 10,
        _ => 7,
    };

    static int Levels(in Piece p, float[] y, float[] scale)
    {
        float t = p.top, s = p.size;
        switch (p.kind)
        {
            case Kind.Floe:
                y[0] = -p.sunk; scale[0] = 0.96f;
                y[1] = -0.06f; scale[1] = 1f;
                y[2] = t; scale[2] = 1f;
                y[3] = t + 0.08f; scale[3] = 0.95f;
                return 4;
            case Kind.Growler:
                y[0] = -p.sunk; scale[0] = 0.75f;
                y[1] = -0.1f * t; scale[1] = 1f;
                y[2] = 0.55f * t; scale[2] = 0.85f;
                y[3] = 0.9f * t; scale[3] = 0.5f;
                return 4;
        }
        float notch = 1f - 2f * Mathf.Clamp(0.06f * s, 0.5f, 2.2f) / s;
        y[0] = -p.sunk; scale[0] = 0.8f;
        y[1] = -0.5f; scale[1] = 1f;
        y[2] = 0.25f; scale[2] = notch;
        y[3] = 0.9f + 0.035f * s; scale[3] = 1.02f;
        if (p.kind == Kind.BergyBit)
        {
            y[4] = 0.6f * t; scale[4] = 0.88f;
            y[5] = 0.88f * t; scale[5] = 0.55f;
            return 6;
        }
        switch (p.look)
        {
            case 0:
                y[4] = 0.6f * t; scale[4] = 0.98f;
                y[5] = 0.96f * t; scale[5] = 0.95f;
                y[6] = t; scale[6] = 0.86f;
                return 7;
            case 1:
                y[4] = 0.5f * t; scale[4] = 0.92f;
                y[5] = 0.78f * t; scale[5] = 0.7f;
                y[6] = 0.93f * t; scale[6] = 0.38f;
                return 7;
            default:
                y[4] = 0.4f * t; scale[4] = 0.85f;
                y[5] = 0.65f * t; scale[5] = 0.5f;
                y[6] = 0.85f * t; scale[6] = 0.3f;
                return 7;
        }
    }

    public static void Shape(int seed, in Piece p, List<Vector3> points, List<int> triangles)
    {
        int start = points.Count, sides = Sides(p.kind);
        var y = new float[8];
        var scale = new float[8];
        int levels = Levels(p, y, scale);
        float half = p.size * 0.5f;
        int c = p.column, r = p.row;
        bool walled = p.kind == Kind.Berg || p.kind == Kind.Floe;
        float tipX = 0f, tipZ = 0f, peakX = 0f, peakZ = 0f;
        if (p.kind != Kind.Floe)
        {
            tipX = (Seeded.Unit(seed, c, r, ShapeSalt) - 0.5f) * 0.16f;
            tipZ = (Seeded.Unit(seed, c, r, ShapeSalt + 1) - 0.5f) * 0.16f;
        }
        if (p.kind == Kind.Berg && p.look == 2)
        {
            peakX = (Seeded.Unit(seed, c, r, ShapeSalt + 2) - 0.5f) * half;
            peakZ = (Seeded.Unit(seed, c, r, ShapeSalt + 3) - 0.5f) * half;
        }
        for (int lv = 0; lv < levels; lv++)
            for (int k = 0; k < sides; k++)
            {
                float a = p.turn + (k + 0.4f * (Seeded.Unit(seed, c, r, ShapeSalt + 10 + k) - 0.5f)) * Mathf.PI * 2f / sides;
                float own = Seeded.Unit(seed, c, r, ShapeSalt + 30 + k), level = Seeded.Unit(seed, c, r, ShapeSalt + 50 + k + sides * lv);
                float jag = walled ? 0.72f + 0.38f * own + 0.08f * (level - 0.5f) : 0.6f + 0.5f * own + 0.25f * (level - 0.5f);
                float reach = half * scale[lv] * jag;
                float share = levels > 1 ? (float)lv / (levels - 1) : 0f;
                var at = new Vector3(Mathf.Cos(a) * reach + peakX * share * share, y[lv], Mathf.Sin(a) * reach + peakZ * share * share);
                if (lv >= 3 && p.kind != Kind.Floe) at.y += 0.18f * p.top * (Seeded.Unit(seed, c, r, ShapeSalt + 90 + k + sides * lv) - 0.5f);
                if (y[lv] > 0f) at.y += at.x * tipX + at.z * tipZ;
                points.Add(at);
            }
        float capY = p.kind == Kind.Floe ? p.top + 0.1f : p.kind == Kind.Berg && p.look == 0 ? p.top * 1.01f : p.top;
        points.Add(new Vector3(peakX, capY + peakX * tipX + peakZ * tipZ, peakZ));
        for (int lv = 0; lv + 1 < levels; lv++)
            for (int k = 0; k < sides; k++)
            {
                int a0 = start + lv * sides + k, a1 = start + lv * sides + (k + 1) % sides, b0 = a0 + sides, b1 = a1 + sides;
                triangles.Add(a0); triangles.Add(b0); triangles.Add(a1);
                triangles.Add(a1); triangles.Add(b0); triangles.Add(b1);
            }
        int cap = points.Count - 1, ring = start + (levels - 1) * sides;
        for (int k = 0; k < sides; k++)
        {
            triangles.Add(ring + k); triangles.Add(cap); triangles.Add(ring + (k + 1) % sides);
        }
    }

    public static int VerticesOf(in Piece p) => Sides(p.kind) * (p.kind == Kind.Floe || p.kind == Kind.Growler ? 4 : p.kind == Kind.BergyBit ? 6 : 7) + 1;
}
