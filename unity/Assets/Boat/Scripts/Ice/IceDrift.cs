using System.Collections.Generic;
using UnityEngine;

// The ice adrift before the ice wall (W05, W06; unity/docs/sky-and-light.md "Drifting ice"): bergs, bergy bits and big floes laid by the seed in 60 m slots, growlers and small floes in 20 m slots clear of them, and brash packed in 8 m slots in the last BrashOff before the face, of a frame that the coastal current and the wind off the ice set west along the wall at Speed, so every piece is where the seed and the world's clock say, the same on every machine (D2); none from FirstFrom off the wall, thickening toward it, the bergs first; each kept clear of the face and of the land, sinking from sight where its drift would carry it into them; each piece's shape is IceShape's.
public static class IceDrift
{
    public enum Kind { Growler, Floe, BergyBit, Berg, Brash }

    public enum Layer { Big, Fine, Brash }

    public const float Speed = 0.15f, Slot = 60f, FineSlot = 20f, BrashSlot = 8f, FirstFrom = 12000f, ThickFrom = 2500f, Clear = 18f, ClearFade = 40f, Gap = 2f;
    public const float BergReach = 9000f, BergyReach = 3500f, FloeReach = 2200f, SmallFloeReach = 1300f, GrowlerReach = 900f, BrashReach = 650f, BrashOff = 700f, SolidFrom = 2f;
    const int Salt = 7400;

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
}
