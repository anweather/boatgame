// The basalt of the Evening Door as lines through the stone (#1660), after Akun Island, Fingal's Cave and Staffa's south face: slender columns, five and six sided, side by side. Four sets of them, each with lines of its own: a leg's stand and spread towards the water like a fan, the vault's turn about the arch's shoulders and point at whoever sails under, the coast's go on from the legs all round the ring in bays, each with its own lean and its own top, parted by faults, and over all lies a mass of thin stone in clumps that lie every way. Says of any place which set, which column of it and how far from its middle; what is broken off is DoorBody's. Shaders/RockColumns.hlsl paints from the same sums, number for number (RockColumnsTests holds them together).
using System;
using UnityEngine;

public enum ColumnSet { Leg, Vault, Tangle, Coast }

public readonly struct RockColumn
{
    public readonly ColumnSet set;
    public readonly int i, j, clump;

    public RockColumn(ColumnSet set, int clump, int i, int j)
    {
        this.set = set;
        this.clump = clump;
        this.i = i;
        this.j = j;
    }

    public int Salt => clump * 16 + (int)set;
    public bool Same(RockColumn o) => set == o.set && clump == o.clump && i == o.i && j == o.j;
}

public readonly struct ColumnFrame
{
    public readonly ColumnSet set;
    public readonly int clump;
    public readonly float side;
    public readonly Vector3 middle, across, along, aside;

    public ColumnFrame(ColumnSet set, int clump, float side, Vector3 middle, Vector3 across, Vector3 along, Vector3 aside)
    {
        this.set = set;
        this.clump = clump;
        this.side = side;
        this.middle = middle;
        this.across = across;
        this.along = along;
        this.aside = aside;
    }
}

public static class RockColumns
{
    public const float North = -10f, Wide = 1.16f, ThinWide = 0.95f, Uneven = 0.8f, Row = 0.866f, Clump = 8f, BayWide = 54f;

    public static uint Hash(int i, int j, int k)
    {
        unchecked
        {
            uint h = 0xBE7A0C35u ^ (uint)i * 0x85EBCA77u ^ (uint)j * 0xC2B2AE3Du ^ (uint)k * 0x27D4EB2Fu;
            h ^= h >> 15;
            h *= 0x2C1B3C6Du;
            h ^= h >> 12;
            h *= 0x297A2D39u;
            return h ^ h >> 15;
        }
    }

    public static float Low(uint h) => (h & 4095u) / 4096f;

    public static float High(uint h) => (h >> 12 & 4095u) / 4096f;

    static Vector3 Swayed(Vector3 p) => new(p.x + 0.35f * Mathf.Sin(p.y / 11f + p.z / 29f), p.y, p.z + 0.35f * Mathf.Sin(p.y / 13f + p.x / 17f));

    public static float LegTop(float x, float z) => (z > 0f ? 57f : 46f) + 5f * Mathf.Sin(x / 21f + z / 17f + 0.7f) + 2.5f * Mathf.Sin(z / 7.3f - x / 9f + 2f);

    static float Turned(Vector3 p)
    {
        float off = 1.9f * (p.z - Mathf.Clamp(p.z, -14f, 12f)), up = p.y - 40f;
        return Mathf.Sqrt(off * off + up * up);
    }

    static float VaultTo(Vector3 p) => 65f + 5f * Mathf.Sin(p.x / 8.3f + p.z / 11f) + 4f * Mathf.Sin(p.z / 6.1f - p.x / 15f + 1f);

    public static float Tongue(Vector3 p)
    {
        int i = Mathf.FloorToInt((p.x + 1.1f * Mathf.Sin(p.z / 2.3f + p.y / 9f)) / 2.7f), j = Mathf.FloorToInt((p.z + 1.1f * Mathf.Sin(p.x / 2.1f - p.y / 8f)) / 2.3f);
        float h = Low(Hash(i, j, 301));
        return 13f * h * h - 4f;
    }

    public static bool AtArch(Vector3 p) => p.x < -190f + 6f * Mathf.Sin(p.z / 17f + p.y / 13f) && Mathf.Abs(p.z) < 112f + 0.2f * (50f - Mathf.Min(p.y, 110f)) + 9f * Mathf.Sin(p.y / 19f + p.x / 31f) + 4f * Mathf.Sin(p.x / 7f - p.y / 9f);

    public static uint Bay(Vector3 p, out Vector2 middle, out float edge)
    {
        var at = new Vector2(p.x + 6f * Mathf.Sin(p.z / 31f + p.y / 47f), p.z + 6f * Mathf.Sin(p.x / 27f - p.y / 53f)) / BayWide;
        int x = Mathf.FloorToInt(at.x - 0.5f), y = Mathf.FloorToInt(at.y - 0.5f);
        float best = 99f, next = 99f;
        uint own = 0u;
        middle = default;
        for (int c = 0; c < 4; c++)
        {
            int i = x + (c & 1), j = y + (c >> 1);
            uint h = Hash(i, j, 401);
            var to = new Vector2(i + 0.25f + 0.5f * Low(h), j + 0.25f + 0.5f * High(h));
            float d = (to - at).magnitude;
            if (d < best)
            {
                next = best;
                best = d;
                own = h;
                middle = to * BayWide;
            }
            else next = Mathf.Min(next, d);
        }
        edge = 0.5f * (next - best) * BayWide;
        return own * 0x9E3779B1u ^ own >> 13;
    }

    public static float BayTop(Vector3 p, uint own, Vector2 middle) => 28f + 44f * Low(own) + 0.3f * (High(own) - 0.5f) * (p.x - middle.x + p.z - middle.y) + 5f * Mathf.Sin(p.x / 23f + p.z / 19f) + 2.5f * Mathf.Sin(p.z / 7.3f - p.x / 9f + 2f);

    static ColumnFrame Coasted(uint own, Vector2 middle)
    {
        float turn = 6.2832f * Low(own * 0x85EBCA77u), lean = 0.4f * High(own * 0x85EBCA77u);
        float fan = 0.5f * Mathf.Clamp01((230f - Mathf.Abs(middle.y)) / 90f) * Mathf.Clamp01((-170f - middle.x) / 40f);
        var along = new Vector3(lean * Mathf.Cos(turn), 1f, lean * Mathf.Sin(turn) - (middle.y > 0f ? fan : -fan)).normalized;
        var across = new Vector3(along.y, -along.x, 0f).normalized;
        return new ColumnFrame(ColumnSet.Coast, (int)(own >> 8 & 0xffffu), 1f, Vector3.zero, across, along, Vector3.Cross(across, along));
    }

    static Vector3 Drifted(Vector3 p) => (p + 2.4f * new Vector3(Mathf.Sin(p.y / 9f + p.z / 13f), Mathf.Sin(p.z / 10f + p.x / 12f), Mathf.Sin(p.x / 9f - p.y / 11f))) / Clump;

    static ColumnFrame Tangled(Vector3 p)
    {
        var at = Drifted(p);
        int x = Mathf.FloorToInt(at.x - 0.5f), y = Mathf.FloorToInt(at.y - 0.5f), z = Mathf.FloorToInt(at.z - 0.5f);
        float best = 99f;
        uint own = 0u;
        for (int c = 0; c < 8; c++)
        {
            int i = x + (c & 1), j = y + (c >> 1 & 1), k = z + (c >> 2);
            uint h = Hash(i, j, k);
            var middle = new Vector3(i + 0.25f + 0.5f * Low(h), j + 0.25f + 0.5f * High(h), k + 0.25f + 0.5f * (h >> 24) / 256f);
            float d = (middle - at).sqrMagnitude;
            if (d >= best) continue;
            best = d;
            own = h;
        }
        own = own * 0x9E3779B1u ^ own >> 13;
        float turn = 1.2f * Mathf.Sin(p.x / 37f + p.z / 29f) + 1.7f * (Low(own) - 0.5f), lean = 1.5f * (High(own) - 0.5f);
        float a = Mathf.Sin(turn), b = Mathf.Cos(turn), c0 = Mathf.Sin(lean), d0 = Mathf.Cos(lean);
        return new ColumnFrame(ColumnSet.Tangle, (int)(own >> 8 & 0xffffu), 1f, Vector3.zero, new Vector3(d0, -c0 * b, -c0 * a), new Vector3(c0, d0 * b, d0 * a), new Vector3(0f, -a, b));
    }

    public static ColumnFrame FrameAt(Vector3 world)
    {
        var p = new Vector3(world.x, world.y, world.z - North);
        float tongue = Tongue(p);
        if (!AtArch(p))
        {
            uint own = Bay(p, out var middle, out _);
            return p.y < BayTop(p, own, middle) + tongue ? Coasted(own, middle) : Tangled(p);
        }
        var set = p.y < LegTop(p.x, p.z) + tongue ? ColumnSet.Leg : Turned(p) < VaultTo(p) + 1.7f * tongue ? ColumnSet.Vault : ColumnSet.Tangle;
        return set == ColumnSet.Tangle ? Tangled(p) : new ColumnFrame(set, 0, p.z < 0f ? -1f : 1f, Vector3.zero, Vector3.right, Vector3.up, Vector3.forward);
    }

    static float Fanned(float side) => side > 0f ? 0.0075f : 0.0055f;

    static float Leant(float side) => side > 0f ? 0.24f : 0.3f;

    public static Vector3 Laid(in ColumnFrame f, Vector3 world)
    {
        var p = new Vector3(world.x, world.y, world.z - North);
        if (f.set == ColumnSet.Tangle) return new Vector3(Vector3.Dot(p, f.across), Vector3.Dot(p, f.along), Vector3.Dot(p, f.aside));
        p = Swayed(p);
        if (f.set == ColumnSet.Coast) return new Vector3(Vector3.Dot(p, f.across), Vector3.Dot(p, f.along), Vector3.Dot(p, f.aside));
        if (f.set == ColumnSet.Leg)
        {
            float down = 45f - p.y, spread = Fanned(f.side);
            return new Vector3(p.x, p.y, f.side * (f.side * p.z - down * (Leant(f.side) - 41f * spread)) / (1f + spread * down));
        }
        float c = Mathf.Clamp(p.z, -14f, 12f), off = p.z - c, up = p.y - 40f;
        return new Vector3(p.x, Mathf.Sqrt(off * off + up * up), c + 40f * Mathf.Atan2(off, up));
    }

    public static Vector3 Back(in ColumnFrame f, Vector3 q)
    {
        if (f.set == ColumnSet.Tangle) return f.across * q.x + f.along * q.y + f.aside * q.z + Vector3.forward * North;
        Vector3 to;
        if (f.set == ColumnSet.Coast) to = f.across * q.x + f.along * q.y + f.aside * q.z;
        else if (f.set == ColumnSet.Leg)
        {
            float down = 45f - q.y, spread = Fanned(f.side);
            to = new Vector3(q.x, q.y, f.side * (f.side * q.z * (1f + spread * down) + down * (Leant(f.side) - 41f * spread)));
        }
        else
        {
            float c = Mathf.Clamp(q.z, -14f, 12f), a = (q.z - c) / 40f;
            to = new Vector3(q.x, 40f + q.y * Mathf.Cos(a), c + q.y * Mathf.Sin(a));
        }
        var p = to;
        for (int k = 0; k < 4; k++) p += to - Swayed(p);
        return new Vector3(p.x, p.y, p.z + North);
    }

    public static float WideOf(ColumnSet set) => set == ColumnSet.Tangle ? ThinWide : Wide;

    static Vector2 Place(int salt, float wide, int i, int j)
    {
        uint h = Hash(i, j, salt);
        return new Vector2(i + 0.5f * (j & 1) + Uneven * (Low(h) - 0.5f), (j + Uneven * (High(h) - 0.5f)) * Row) * wide;
    }

    public static Vector2 Place(in RockColumn c) => Place(c.Salt, WideOf(c.set), c.i, c.j);

    public static RockColumn At(in ColumnFrame f, Vector3 q)
    {
        float wide = WideOf(f.set), best = float.MaxValue;
        int row = Mathf.RoundToInt(q.z / (wide * Row)), i = 0, j = 0, salt = f.clump * 16 + (int)f.set;
        for (int b = row - 1; b <= row + 1; b++)
        {
            int at = Mathf.RoundToInt(q.x / wide - 0.5f * (b & 1));
            for (int a = at - 1; a <= at + 1; a++)
            {
                float d = (Place(salt, wide, a, b) - new Vector2(q.x, q.z)).sqrMagnitude;
                if (d >= best) continue;
                best = d;
                i = a;
                j = b;
            }
        }
        return new RockColumn(f.set, f.clump, i, j);
    }

    public static float Own(in RockColumn c, int what) => Low(Hash(c.i, c.j, c.Salt + 0x100000 * (what + 1)));
}
