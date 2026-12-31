// The great fall's rock for any cliff (654, -fall-rock; LayerPage.fall): beds of very unlike thickness laid eight to a pack and shuffled, one in each massive and one that crumbles; each bed cracked aslant two ways into blocks, some by cracks of its own and some by cracks that run on through its neighbours; every block stands out or back by itself, is turned a little, and some are gone, most of them where a stretch of the wall has given way, whose blocks lie below. A bed is told by its height alone, so it runs round a corner. Sums of whole-number hashes, + - x / and square roots alone (StoneLayers.Hash), so every machine has the same rock; Shaders/RockFallen.hlsl counts by the same functions (FallBedsTests).
using UnityEngine;

public enum FallKind { Massive, Plain, Crumbling }

public struct FallBed
{
    public int bed, lines;
    public FallKind kind;
    public float up, tall, wide, leanEast, leanNorth, shift, level, middle;
}

public sealed class FallBeds
{
    public const int BedSalt = 551, LineSalt = 552, WideSalt = 553, StandSalt = 554, BaySalt = 555, LeanSalt = 556, CalmSalt = 557, MassSalt = 558, Many = 8;
    public const float Pack = 15f, Wave = 0.7f, WaveWide = 13f, OwnLines = 0.55f, BayWide = 13f, BayFrom = 0.3f, BayBy = 0.25f, CalmWide = 29f, CalmTall = 19f, CalmFrom = 0.16f, CalmBy = 0.35f, CalmKeeps = 0.15f, CrumblesShare = 0.6f, Leans = 1.3f, MassWide = 11f, MassLeanEast = 0.42f, MassLeanNorth = -0.3f, MassBack = 3.2f, Wanders = 0.35f, WandersTall = 2.3f, Turned = 0.2f, Tipped = 0.22f, Step = 0.55f;

    static readonly float[] talls = { 4.6f, 1.5f, 0.7f, 2.3f, 1.3f, 0.6f, 2.7f, 1.1f };

    public static FallKind KindOf(int slot) => slot == 0 ? FallKind.Massive : slot == 4 ? FallKind.Crumbling : FallKind.Plain;

    static FallKind KindOf(uint own, int slot) => KindOf(slot) is var kind && kind == FallKind.Crumbling && StoneLayers.High(own * 0x9E3779B1u) >= CrumblesShare ? FallKind.Plain : kind;

    static float TallOf(uint own, int m) => talls[(m + (int)(own >> 24)) & 7] * (0.7f + 0.085f * (own >> 3 * m & 7u));

    public static FallBed At(float level, int seed)
    {
        int pack = Mathf.FloorToInt(level / Pack);
        uint own = StoneLayers.Hash(pack, seed, BedSalt);
        float whole = 0f;
        for (int m = 0; m < Many; m++) whole += TallOf(own, m);
        float on = (level - pack * Pack) * (whole / Pack), from = 0f, tall = TallOf(own, 0);
        int at = 0;
        while (at < Many - 1 && on >= from + tall)
        {
            from += tall;
            tall = TallOf(own, ++at);
        }
        float scale = Pack / whole;
        var bed = new FallBed { bed = pack * Many + at, kind = KindOf(own, (at + (int)(own >> 24)) & 7), up = (on - from) * scale, tall = tall * scale, level = level - (pack + 0.5f) * Pack, middle = pack * Pack + (from + 0.5f * tall) * scale };
        uint cracks = StoneLayers.Hash(bed.bed, seed, LineSalt);
        bool alone = bed.kind == FallKind.Crumbling || bed.kind == FallKind.Plain && StoneLayers.Low(cracks) < OwnLines;
        bed.lines = alone ? bed.bed : -1 - 2 * pack - (at >> 2);
        uint wide = StoneLayers.Hash(bed.lines, seed, WideSalt), lean = StoneLayers.Hash(bed.lines, seed, LeanSalt);
        float some = StoneLayers.Low(wide);
        bed.wide = !alone ? 4.8f + 3.6f * some : bed.kind == FallKind.Crumbling ? 0.9f + 0.5f * some : 0.7f + bed.tall * (0.8f + 1.9f * some * some);
        bed.leanEast = Leans * (StoneLayers.Low(lean) - 0.4f);
        bed.leanNorth = Leans * (StoneLayers.High(lean) - 0.6f);
        bed.shift = 7f * StoneLayers.High(wide);
        return bed;
    }

    static float Line(int i, int lines, int which) => i + StoneLayers.LineStrays * (StoneLayers.Low(StoneLayers.Hash(i, lines, LineSalt + 16 * (which + 1))) - 0.5f);

    static int Between(float v, int lines, int which, out float from, out float to)
    {
        int i = Mathf.FloorToInt(v);
        from = Line(i, lines, which);
        to = Line(i + 1, lines, which);
        if (v < from) (i, from, to) = (i - 1, Line(i - 1, lines, which), from);
        else if (v >= to) (i, from, to) = (i + 1, to, Line(i + 2, lines, which));
        return i;
    }

    public static LayerJoint BlockAt(in FallBed bed, float x, float z)
    {
        float deep = bed.wide * StoneLayers.BlockLong, slipEast = bed.leanEast * bed.level, slipNorth = bed.leanNorth * bed.level, strays = Wanders * StoneLayers.Noise(bed.level / WandersTall, (x + z) / 7f, LeanSalt + 32), middle = bed.middle - Pack * Mathf.Floor(bed.middle / Pack) - 0.5f * Pack;
        float u = (StoneLayers.East * x + StoneLayers.North * z + slipEast + strays) / bed.wide + bed.shift, v = (StoneLayers.East * z - StoneLayers.North * x + slipNorth - strays) / deep - bed.shift;
        var found = new LayerJoint { layer = bed.bed, made = LayerJoint.Stone, i = Between(u, bed.lines, 0, out float u0, out float u1), j = Between(v, bed.lines, 1, out float v0, out float v1), leanEast = bed.leanEast, leanNorth = bed.leanNorth, middle = bed.middle };
        float a = (0.5f * (u0 + u1) - bed.shift) * bed.wide - slipEast, b = (0.5f * (v0 + v1) + bed.shift) * deep - slipNorth;
        (a, b) = (a + bed.leanEast * (bed.level - middle), b + bed.leanNorth * (bed.level - middle));
        found.x = StoneLayers.East * a - StoneLayers.North * b;
        found.z = StoneLayers.East * b + StoneLayers.North * a;
        float whole = bed.middle - middle + bed.level;
        int k = Between((StoneLayers.East * x + StoneLayers.North * z + MassLeanEast * whole + 2f * strays) / MassWide, 0, 2, out _, out _), l = Between((StoneLayers.East * z - StoneLayers.North * x + MassLeanNorth * whole - 2f * strays) / (MassWide * StoneLayers.BlockLong), 0, 3, out _, out _);
        float set = StoneLayers.High(StoneLayers.Hash(k, l, MassSalt));
        (found.i, found.j, found.mass) = (64 * found.i + (k & 63), 64 * found.j + (l & 63), MassBack * set * set);
        found.wide = Mathf.Min((u1 - u0) * bed.wide, (v1 - v0) * deep);
        return found;
    }

    public static float Bay(float x, float z, int seed) => Mathf.Clamp01((StoneLayers.Noise(x / BayWide, z / BayWide, BaySalt + 16 * seed) - BayFrom) / BayBy);

    public static float Calm(float x, float level, float z, int seed)
    {
        float along = StoneLayers.East * x + StoneLayers.North * z, across = StoneLayers.East * z - StoneLayers.North * x;
        return Mathf.Clamp01((StoneLayers.Noise((along + 0.35f * level) / CalmWide, level / CalmTall + across / (1.3f * CalmWide), CalmSalt + 16 * seed) - CalmFrom) / CalmBy);
    }

    public static float BedBack(int bed, FallKind kind, int seed)
    {
        float own = StoneLayers.High(StoneLayers.Hash(bed, seed, BedSalt + 16));
        return kind == FallKind.Massive ? 0.15f * own : kind == FallKind.Crumbling ? 0.75f + 0.5f * own : 0.75f * own;
    }

    public static float BlockBack(in LayerJoint block, FallKind kind, float tall, float wide, float bay, out uint own, out float gone)
    {
        own = StoneLayers.Hash(block.i + 131 * block.layer, block.j, StandSalt);
        float set = StoneLayers.Low(own), share = (kind == FallKind.Massive ? 0.07f : 0.14f) + 0.5f * bay;
        gone = StoneLayers.High(own) < share ? Mathf.Clamp(0.55f * wide, 0.4f, kind == FallKind.Massive ? 2.4f : 1.5f) : 0f;
        return set * set * (kind == FallKind.Massive ? 0.7f : kind == FallKind.Crumbling ? 0.5f : 0.35f + 0.25f * tall);
    }

    public static float Stepped(float back) => Step * Mathf.Floor(back / Step + 0.5f);

    public static float Wedge(in LayerJoint block, uint own, float x, float z)
    {
        float dx = x - block.x, dz = z - block.z, across = StoneLayers.East * dx + StoneLayers.North * dz + StoneLayers.East * dz - StoneLayers.North * dx;
        return Mathf.Clamp01(0.55f + ((own >> 26 & 1u) == 0u ? 1.1f : -1.1f) * across / Mathf.Max(block.wide, 0.5f));
    }

    public static float Leaning(in LayerJoint block, uint own, float up, float tall, float x, float z)
    {
        float dx = x - block.x, dz = z - block.z, across = StoneLayers.East * dx + StoneLayers.North * dz + StoneLayers.East * dz - StoneLayers.North * dx;
        float turned = Mathf.Clamp(Turned * ((own >> 24 & 15u) / 15f - 0.5f) * across, -0.4f, 0.4f);
        return turned + Tipped * ((own >> 28) / 15f - 0.6f) * (up - 0.5f * tall);
    }
}
