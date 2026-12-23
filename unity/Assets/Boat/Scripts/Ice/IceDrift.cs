using System.Collections.Generic;
using UnityEngine;

// The ice adrift before the ice wall (W05, W06; unity/docs/sky-and-light.md "Drifting ice"): bergs, bergy bits and big floes laid by the seed in 60 m slots, growlers and small floes in 20 m slots clear of them, and brash packed in 8 m slots in the last BrashOff before the face, of a frame that the coastal current and the wind off the ice set west along the wall at Speed, so every piece is where the seed and the world's clock say, the same on every machine (D2); none from FirstFrom off the wall, thickening toward it, the bergs first; each kept clear of the face and of the land, sinking from sight where its drift would carry it into them; and each piece's shape as mesh data about its middle: a plan lobed, drawn out and broken by the seed, rings rounded by melt (fewer sides from CoarseFrom off), a waterline notch and a skirt wider below the water.
public static class IceDrift
{
    public enum Kind { Growler, Floe, BergyBit, Berg, Brash }

    public enum Layer { Big, Fine, Brash }

    public const float Speed = 0.15f, Slot = 60f, FineSlot = 20f, BrashSlot = 8f, FirstFrom = 12000f, ThickFrom = 2500f, Clear = 18f, ClearFade = 40f, Gap = 2f;
    public const float BergReach = 9000f, BergyReach = 3500f, FloeReach = 2200f, SmallFloeReach = 1300f, GrowlerReach = 900f, BrashReach = 650f, BrashOff = 700f, SolidFrom = 2f;
    const int Salt = 7400, ShapeSalt = 7420;

    public struct Piece
    {
        public Kind kind;
        public Layer layer;
        public int column, row, look;
        public float u, x, z, size, top, sunk, turn, shade, clear;
        public double born;
        public bool fine => layer != Layer.Big;
    }

    public static float From => -(IceWall.BayDeep + IceWall.Ragged);

    public static float SlotOf(Layer layer) => layer switch
    {
        Layer.Fine => FineSlot,
        Layer.Brash => BrashSlot,
        _ => Slot,
    };

    public static int Rows(Layer layer) => Mathf.CeilToInt(((layer == Layer.Brash ? BrashOff : FirstFrom) - From) / SlotOf(layer));

    public static double Shift(double world) => (Speed * world) % World.Around;

    public static float XAt(float u, double world)
    {
        double x = u - Shift(world);
        x -= System.Math.Floor(x / World.Around) * World.Around;
        return (float)(World.West + x);
    }

    public static float Near01(float off) => Mathf.Clamp01((FirstFrom - off) / (FirstFrom - ThickFrom));

    public static float PerKm2(Kind kind, float off, Layer layer)
    {
        if (off >= FirstFrom) return 0f;
        float near = Near01(Mathf.Max(off, 0f)), near3 = near * near * near;
        switch (layer)
        {
            case Layer.Brash:
                if (kind != Kind.Brash || off >= BrashOff) return 0f;
                float close = 1f - Mathf.Max(off, 0f) / BrashOff;
                return 11000f * close * close;
            case Layer.Fine:
                return kind switch
                {
                    Kind.Floe => 180f * near3 * near,
                    Kind.Growler => 480f * near3 * near,
                    _ => 0f,
                };
        }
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
        Kind.Brash => BrashReach,
        _ => GrowlerReach,
    };

    public static bool Solid(in Piece p) => p.size >= SolidFrom;

    static int SaltOf(Layer layer) => Salt + 10 * (int)layer;

    public static bool Slotted(int seed, int column, int row, Layer layer, out Piece piece)
    {
        piece = default;
        float slot = SlotOf(layer);
        int salt = SaltOf(layer);
        float off = From + (row + 0.5f) * slot;
        float share = slot * slot / 1e6f;
        float pick = Seeded.Unit(seed, column, row, salt);
        float sum = 0f;
        Kind kind = Kind.Growler;
        bool found = false;
        for (int k = (int)Kind.Brash; k >= 0; k--)
        {
            sum += PerKm2((Kind)k, off, layer) * share;
            if (pick < sum) { kind = (Kind)k; found = true; break; }
        }
        if (!found) return false;
        float a = Seeded.Unit(seed, column, row, salt + 1), b = Seeded.Unit(seed, column, row, salt + 2), c = Seeded.Unit(seed, column, row, salt + 3);
        float size, top;
        switch (kind)
        {
            case Kind.Berg: size = 16f + 28f * a; top = size * (0.4f + 0.3f * b); break;
            case Kind.BergyBit: size = 5f + 9f * a; top = size * (0.3f + 0.25f * b); break;
            case Kind.Floe: size = layer == Layer.Fine ? 2f + 5f * a : 7f + 15f * a * a; top = 0.35f + 0.35f * b; break;
            case Kind.Brash: size = 0.35f + 1.3f * a * a; top = 0.08f + size * (0.18f + 0.2f * b); break;
            default: size = 1f + 3f * a * a; top = 0.25f + size * (0.22f + 0.15f * b); break;
        }
        float margin = Mathf.Min(size * 0.5f + (layer == Layer.Brash ? 0.3f : Gap), slot * 0.5f);
        float jx = margin + (slot - 2f * margin) * Seeded.Unit(seed, column, row, salt + 4);
        float jz = margin + (slot - 2f * margin) * Seeded.Unit(seed, column, row, salt + 5);
        int look = (int)(c * 3f);
        if (kind == Kind.Berg && look == 0) top *= 0.7f;
        piece = new Piece
        {
            kind = kind,
            column = column,
            row = row,
            layer = layer,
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

    public static float Clearance(int seed, float x, float z, float size, IReadOnlyList<Vector3> land, float dent = 0f)
    {
        float clear = IceWall.FaceZ(seed, x) + dent - z - size * 0.5f;
        if (land != null)
            for (int i = 0; i < land.Count; i++)
            {
                var l = land[i];
                clear = Mathf.Min(clear, World.Distance(new Vector2(x, z), new Vector2(l.x, l.y)) - l.z - size * 0.5f);
            }
        return clear;
    }

    public static float ClearanceOf(int seed, in Piece p, float x, double world, IReadOnlyList<Vector3> land, float dent = 0f) => Clearance(seed, x, p.z, p.size, land, dent) + BornLift(p, world);

    public static float BornLift(in Piece p, double world)
    {
        if (p.column >= 0) return 0f;
        float drifted = Speed * (float)System.Math.Max(0.0, world - p.born);
        return (Clear + ClearFade) * Mathf.Clamp01(1f - drifted / ClearFade);
    }

    public static float Shown(float clearance) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Clear, Clear + ClearFade, clearance));

    public static void LandNear(int seed, Vector2 at, float range, List<IslandSeen> islands, List<Vector3> into)
    {
        into.Clear();
        IslandsSeen.NearInWorld(seed, at, range, islands);
        foreach (var island in islands) into.Add(new Vector3(island.centre.x, island.centre.y, island.half));
    }

    public static void Near(int seed, Vector2 at, double world, float most, IReadOnlyList<Vector3> land, List<Piece> into, IceBreaks.Seen seen = null)
    {
        into.Clear();
        Near(seed, at, world, Mathf.Min(most, BergReach), Layer.Big, land, into, seen);
        Near(seed, at, world, Mathf.Min(most, SmallFloeReach), Layer.Fine, land, into, seen);
        Near(seed, at, world, Mathf.Min(most, BrashReach), Layer.Brash, land, into, seen);
        IceBreaks.Into(seed, at, Mathf.Min(most, BergReach), land, seen, into);
    }

    public static void Near(int seed, Vector2 at, double world, float reach, Layer layer, IReadOnlyList<Vector3> land, List<Piece> into, IceBreaks.Seen seen)
    {
        float off = IceWall.Line - at.y;
        float slot = SlotOf(layer);
        if (off - reach >= From + Rows(layer) * slot) return;
        int around = World.CellsAround(slot);
        float fit = World.Fit(slot);
        int rowFrom = Mathf.Max(0, Mathf.FloorToInt((off - reach - From) / slot)), rowTo = Mathf.Min(Rows(layer) - 1, Mathf.FloorToInt((off + reach - From) / slot));
        double u = at.x - World.West + Shift(world);
        long colFrom = (long)System.Math.Floor((u - reach) / fit), colTo = (long)System.Math.Floor((u + reach) / fit);
        for (int row = rowFrom; row <= rowTo; row++)
            for (long col = colFrom; col <= colTo; col++)
            {
                int column = (int)World.Column(col, around);
                if (!Slotted(seed, column, row, layer, out var p)) continue;
                p.x = XAt(p.u, world);
                float d = World.Distance(at, new Vector2(p.x, p.z));
                if (d > Mathf.Min(reach, Reach(p))) continue;
                if (layer != Layer.Big && Crowded(seed, p, Layer.Big)) continue;
                if (layer == Layer.Brash && Crowded(seed, p, Layer.Fine)) continue;
                p.clear = Clearance(seed, p.x, p.z, p.size, land, seen != null ? seen.Dent(p.x) : 0f);
                into.Add(p);
            }
    }

    public static bool Crowded(int seed, in Piece small, Layer by)
    {
        float slot = SlotOf(by);
        int around = World.CellsAround(slot);
        float fit = World.Fit(slot);
        long column = (long)Mathf.Floor(small.u / fit);
        int row = Mathf.FloorToInt((IceWall.Line - small.z - From) / slot);
        float gap = small.layer == Layer.Brash ? 0.4f : Gap;
        for (int dr = -1; dr <= 1; dr++)
            for (long dc = -1; dc <= 1; dc++)
            {
                int r = row + dr;
                if (r < 0) continue;
                if (!Slotted(seed, (int)World.Column(column + dc, around), r, by, out var big)) continue;
                float du = World.Toward(big.u, small.u);
                float apart = new Vector2(du, big.z - small.z).magnitude;
                if (apart < 0.5f * (big.size + small.size) * 1.1f + gap) return true;
            }
        return false;
    }

    public static int Sides(Kind kind) => kind switch
    {
        Kind.Berg => 18,
        Kind.BergyBit => 13,
        Kind.Floe => 14,
        Kind.Brash => 6,
        _ => 9,
    };

    public static int Sides(Kind kind, bool coarse) => coarse ? Mathf.Max(4, Mathf.RoundToInt(Sides(kind) * 0.6f)) : Sides(kind);

    public static float CoarseFrom(Kind kind) => kind switch
    {
        Kind.Berg => 2500f,
        Kind.BergyBit => 1200f,
        Kind.Floe => 700f,
        Kind.Brash => 250f,
        _ => 400f,
    };

    public const int MostLevels = 11;

    static int Levels(in Piece p, float[] y, float[] scale)
    {
        float t = p.top, s = p.size, k = p.sunk;
        int n = 0;
        void L(float height, float wide) { y[n] = height; scale[n] = wide; n++; }
        switch (p.kind)
        {
            case Kind.Floe:
                L(-k, 0.84f);
                L(-0.55f * k, 1.07f);
                L(-0.07f, 1f);
                L(0.5f * t, 0.99f);
                L(0.88f * t, 0.97f);
                L(t, 0.92f);
                L(t + 0.05f, 0.7f);
                return n;
            case Kind.Brash:
                L(-k, 0.7f);
                L(0f, 1f);
                L(0.65f * t, 0.78f);
                return n;
            case Kind.Growler:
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
        if (p.kind == Kind.BergyBit)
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

    public static float PlanAt(int seed, in Piece p, float angle)
    {
        int c = p.column, r = p.row, salt = ShapeSalt + 200 * (int)p.layer;
        float axis = Seeded.Unit(seed, c, r, salt + 4) * Mathf.PI;
        float drawn = p.kind == Kind.Berg && p.look == 0 ? 0.55f + 0.35f * Seeded.Unit(seed, c, r, salt + 5) : 0.62f + 0.38f * Seeded.Unit(seed, c, r, salt + 5);
        float ca = Mathf.Cos(angle - axis), sa = Mathf.Sin(angle - axis);
        float plan = 1f / Mathf.Sqrt(ca * ca + sa * sa / (drawn * drawn));
        float lobes = 0f;
        for (int h = 2; h <= 5; h++)
        {
            float amp = (0.09f + 0.1f * Seeded.Unit(seed, c, r, salt + 10 + h)) / (h - 0.8f);
            lobes += amp * Mathf.Cos(h * angle + Seeded.Unit(seed, c, r, salt + 20 + h) * Mathf.PI * 2f);
        }
        plan *= 1f + lobes;
        if (p.kind == Kind.Floe || p.kind == Kind.BergyBit || p.kind == Kind.Brash || (p.kind == Kind.Berg && p.look == 0))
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

    public static void Shape(int seed, in Piece p, List<Vector3> points, List<int> triangles, bool coarse = false)
    {
        int start = points.Count, sides = Sides(p.kind, coarse);
        var y = new float[MostLevels];
        var scale = new float[MostLevels];
        int levels = Levels(p, y, scale);
        float half = p.size * 0.5f;
        int c = p.column, r = p.row, salt = ShapeSalt + 200 * (int)p.layer;
        bool lumpy = p.kind == Kind.Growler || p.kind == Kind.Brash;
        float tipX = 0f, tipZ = 0f, peakX = 0f, peakZ = 0f;
        if (p.kind != Kind.Floe && !(p.kind == Kind.Berg && p.look == 0))
        {
            tipX = (Seeded.Unit(seed, c, r, salt) - 0.5f) * 0.22f;
            tipZ = (Seeded.Unit(seed, c, r, salt + 1) - 0.5f) * 0.22f;
        }
        if (p.kind == Kind.Berg && p.look != 0 || p.kind == Kind.BergyBit || p.kind == Kind.Growler)
        {
            peakX = (Seeded.Unit(seed, c, r, salt + 2) - 0.5f) * half * (p.look == 2 ? 1f : 0.5f);
            peakZ = (Seeded.Unit(seed, c, r, salt + 3) - 0.5f) * half * (p.look == 2 ? 1f : 0.5f);
        }
        float slump = p.kind == Kind.Berg || p.kind == Kind.BergyBit ? 0.15f + 0.35f * Seeded.Unit(seed, c, r, salt + 8) : 0f;
        float slumpAt = Seeded.Unit(seed, c, r, salt + 9) * Mathf.PI * 2f;
        var plan = new float[sides];
        var angle = new float[sides];
        float widest = 0f;
        for (int k = 0; k < sides; k++)
        {
            angle[k] = p.turn + (k + 0.3f * (Seeded.Unit(seed, c, r, salt + 60 + k) - 0.5f)) * Mathf.PI * 2f / sides;
            plan[k] = PlanAt(seed, p, angle[k]);
            widest = Mathf.Max(widest, plan[k]);
        }
        float fit = 1f / Mathf.Max(widest, 0.8f);
        for (int lv = 0; lv < levels; lv++)
        {
            float share = levels > 1 ? (float)lv / (levels - 1) : 0f;
            float above = Mathf.Clamp01(y[lv] / Mathf.Max(p.top, 0.1f));
            for (int k = 0; k < sides; k++)
            {
                float own = Seeded.Unit(seed, c, r, salt + 90 + k + sides * lv);
                float lump = lumpy ? 0.72f + 0.42f * own : p.kind == Kind.Berg || p.kind == Kind.BergyBit ? 0.86f + 0.2f * own : 0.93f + 0.12f * own;
                if (p.kind == Kind.Floe && lv < 2) lump = 0.9f + 0.2f * own;
                float reach = half * scale[lv] * plan[k] * fit * lump;
                float lean = above * above;
                var at = new Vector3(Mathf.Cos(angle[k]) * reach + peakX * lean, y[lv], Mathf.Sin(angle[k]) * reach + peakZ * lean);
                if (slump > 0f && y[lv] > 1.5f)
                {
                    float toward = 0.5f + 0.5f * Mathf.Cos(angle[k] - slumpAt);
                    at.y -= slump * (y[lv] - 1.5f) * toward * toward * toward;
                }
                if (y[lv] > 0.5f && p.kind != Kind.Floe && p.kind != Kind.Brash)
                    at.y += (p.kind == Kind.Berg && p.look == 0 ? 0.05f : 0.12f) * p.top * (Seeded.Unit(seed, c, r, salt + 140 + k + sides * lv) - 0.5f) * share;
                if (p.kind == Kind.Floe && lv >= levels - 2)
                    at.y += 0.12f * (Seeded.Unit(seed, c, r, salt + 140 + k + sides * lv) - 0.5f);
                if (y[lv] > 0f) at.y += at.x * tipX + at.z * tipZ;
                points.Add(at);
            }
        }
        float capY = p.kind == Kind.Floe ? p.top + 0.08f + 0.1f * Seeded.Unit(seed, c, r, salt + 7) : p.kind == Kind.Brash || p.kind == Kind.Growler ? p.top : p.kind == Kind.Berg && p.look == 0 ? p.top * 1.015f : p.top;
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

    public static int VerticesOf(in Piece p, bool coarse = false)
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
