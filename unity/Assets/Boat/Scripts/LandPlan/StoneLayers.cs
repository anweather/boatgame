// A cliff built as its rock was laid (#1660), the Evening Door's way (LavaFlows) made one rule for any island: layers one on the other, each of its own thickness, all dipping one way; in each a soft foot eaten back, the stone over it parted into columns, blocks or plates that stand whole or are gone, a worn top; each layer standing back from the one beneath. A page of numbers (LayerPage) says how for one kind of rock: basalt flows, chalk with flint lines, sandstone ledges. Sums of whole-number hashes, + - x / and square roots alone, so every machine has the same rock. Shaders/RockLayers.hlsl counts by the same functions (StoneLayersTests). Metres round the island's middle, height over the sea.
using UnityEngine;

public enum LayerBreak { Columns, Blocks, Plates, Buttresses }

public enum LayerPart { Soft, Stone, Mass, Top }

public sealed class LayerPage
{
    public string name, rock, like;
    public float thick, uneven, dip, dipEast, dipNorth, swell;
    public float softLeast, softMost, softBack;
    public LayerBreak breaks;
    public float wide, standing, relief, stubs;
    public float upright, ledge, climbs, nose, noseWide, gully, gullyWide, worn, notch;
    public float softOneIn = 1f, proud, cleft, cleftDeep, geo, geoDeep, runsOn, brow, round, roundFrom;
    public bool turfToTheRim, smoothScars;
    public float lineEvery, lineWide, lineDark, stripes, runs, threads, birds, plants;
    public Vector3 colour, softColour;
    public float own;

    public static readonly LayerPage BasaltFlows = new()
    {
        name = "basalt flows", rock = "basalt", like = "Skaros on Santorini, the Faroes",
        thick = 15f, uneven = 0.8f, dip = 0.045f, dipEast = 0.6f, dipNorth = 0.8f, swell = 1.6f,
        softLeast = 0.9f, softMost = 2.4f, softBack = 1.6f, turfToTheRim = true,
        breaks = LayerBreak.Columns, wide = 1.6f, standing = 0.55f, relief = 0.75f, stubs = 0f,
        upright = 0.5f, ledge = 2.6f, climbs = 0.5f, nose = 3f, noseWide = 27f, gully = 3.6f, gullyWide = 0.15f, worn = 1.5f, notch = 0.8f,
        lineEvery = 0f, lineWide = 0f, lineDark = 0f, stripes = 0.34f, runs = 0.8f, threads = 1f, birds = 0f, plants = 1f,
        colour = new Vector3(0.125f, 0.114f, 0.102f), softColour = new Vector3(0.165f, 0.07f, 0.043f), own = 0.8f,
    };

    public static readonly LayerPage ChalkWithFlints = new()
    {
        name = "chalk with flint lines", rock = "chalk", like = "Møns Klint, the Seven Sisters",
        thick = 9f, uneven = 0.6f, dip = 0.02f, dipEast = -0.8f, dipNorth = 0.6f, swell = 1.1f,
        softLeast = 0f, softMost = 0f, softBack = 0f, turfToTheRim = true, smoothScars = true,
        breaks = LayerBreak.Plates, wide = 9.5f, standing = 1f, relief = 0.8f, stubs = 0f,
        upright = 0f, ledge = 0f, climbs = 0f, nose = 5f, noseWide = 21f, gully = 3.4f, gullyWide = 0.1f, worn = 0f, notch = 1.1f,
        lineEvery = 1.45f, lineWide = 0.09f, lineDark = 0.62f, stripes = 0f, runs = 0.36f, threads = 0f, birds = -0.6f, plants = 0.25f,
        colour = new Vector3(0.58f, 0.56f, 0.495f), softColour = new Vector3(0.4f, 0.375f, 0.285f), own = 0.9f,
    };

    public static readonly LayerPage SandstoneLedges = new()
    {
        name = "sandstone ledges", rock = "sandstone", like = "the Noup of Noss, Kalbarri",
        thick = 4.2f, uneven = 0.95f, dip = 0.03f, dipEast = -0.6f, dipNorth = 0.8f, swell = 0.8f,
        softLeast = 0.6f, softMost = 1.2f, softBack = 1.9f, softOneIn = 3.5f, runsOn = 0.65f, brow = 5.5f, turfToTheRim = true,
        breaks = LayerBreak.Buttresses, wide = 6.4f, standing = 1f, relief = 3f, stubs = 0f, proud = 0.75f,
        cleft = 1.2f, cleftDeep = 3.6f, geo = 3.6f, geoDeep = 8.5f,
        upright = 0.6f, ledge = 0.3f, climbs = 0.05f, nose = 3f, noseWide = 23f, gully = 0f, gullyWide = 0.13f, worn = 0f, notch = 1f,
        lineEvery = 0f, lineWide = 1f, lineDark = 0f, stripes = 0.3f, runs = 0.5f, threads = 0f, birds = 0.7f, plants = 0.5f,
        colour = new Vector3(0.36f, 0.215f, 0.125f), softColour = new Vector3(0.2f, 0.115f, 0.07f), own = 0.85f,
    };

    public static readonly LayerPage JointedGranite = new()
    {
        name = "jointed granite", rock = "granite", like = "Lundy, Land's End",
        thick = 8f, uneven = 0.95f, dip = 0.09f, dipEast = 0.7f, dipNorth = -0.7f, swell = 3f,
        softLeast = 0f, softMost = 0f, softBack = 0f, turfToTheRim = true,
        breaks = LayerBreak.Buttresses, wide = 5.4f, standing = 1f, relief = 4.2f, stubs = 0f, proud = 0.5f,
        cleft = 1.3f, cleftDeep = 4f, geo = 4.4f, geoDeep = 9f, brow = 8f, round = 1.5f, roundFrom = 1.5f,
        upright = 0.3f, ledge = 0.8f, climbs = 0.12f, nose = 4.5f, noseWide = 31f, gully = 0f, gullyWide = 0.13f, worn = 0f, notch = 0.8f,
        lineEvery = 0f, lineWide = 0f, lineDark = 0f, stripes = 0.05f, runs = 0.6f, threads = 0f, birds = 0f, plants = 0.8f,
        colour = new Vector3(0.29f, 0.26f, 0.22f), softColour = new Vector3(0.23f, 0.15f, 0.09f), own = 0.8f,
    };

    public static readonly LayerPage OrganPipes = new()
    {
        name = "organ pipes", rock = "dolerite", like = "Cape Raoul, Tasmania",
        thick = 90f, uneven = 0.5f, dip = 0.02f, dipEast = 0.6f, dipNorth = 0.8f, swell = 1.5f,
        softLeast = 0f, softMost = 0f, softBack = 0f, turfToTheRim = true,
        breaks = LayerBreak.Columns, wide = 2.5f, standing = 1f, relief = 2.6f, stubs = 0f,
        upright = 0.35f, ledge = 0f, climbs = 0f, nose = 5f, noseWide = 24f, gully = 6f, gullyWide = 0.2f, worn = 0f, notch = 0.5f,
        lineEvery = 0f, lineWide = 0f, lineDark = 0f, stripes = 0f, runs = 0.7f, threads = 0f, birds = 0.2f, plants = 0.5f,
        colour = new Vector3(0.2f, 0.165f, 0.13f), softColour = new Vector3(0.24f, 0.13f, 0.065f), own = 0.8f,
    };

    public static readonly LayerPage[] All = { BasaltFlows, ChalkWithFlints, SandstoneLedges, JointedGranite, OrganPipes };

    public static LayerPage Of(string name)
    {
        foreach (var p in All)
            if (p.name == name) return p;
        return null;
    }

    public const float WholeSize = 70f, LeastSize = 0.45f, MostSize = 1.2f;

    public float SizeFor(float tall) => breaks == LayerBreak.Columns ? Mathf.Clamp(tall / WholeSize, softMost > 0f ? LeastSize : 1f, softMost > 0f ? MostSize : 1f) : 1f;
}

public readonly struct LayerHere
{
    public readonly int layer;
    public readonly float up, thick, soft, stone, top;

    public LayerHere(int layer, float up, float thick, float soft, float stone, float top)
    {
        this.layer = layer;
        this.up = up;
        this.thick = thick;
        this.soft = soft;
        this.stone = stone;
        this.top = top;
    }

    public LayerPart Part => up < soft ? LayerPart.Soft : up < stone ? LayerPart.Stone : up < top ? LayerPart.Mass : LayerPart.Top;

    public LayerHere Unsoftened => new(layer, up, thick, 0f, stone, top);

    public LayerHere Higher(float by) => new(layer, up + by, thick, soft, stone, top);
}

public struct LayerJoint
{
    public int i, j, layer, made;
    public float x, z;

    public const int Stone = 1, CleftEast = 2, CleftNorth = 3;

    public bool Any => made != 0;
    public bool Cleft => made > Stone;
    public bool Same(in LayerJoint o) => i == o.i && j == o.j && layer == o.layer && made == o.made;
}

public sealed class StoneLayers
{
    public const float RowApart = 0.866f, Strays = 0.5f, LineStrays = 0.85f, SwellWide = 90f, East = 0.8f, North = 0.6f, BlockLong = 1.35f, SoftMost = 0.3f, TopShare = 0.16f;
    public const int EdgeSalt = 501, SwellSalt = 502, ColumnSalt = 503, BlockSalt = 504, ReliefSalt = 505, NoseSalt = 506, GullySalt = 507, LedgeSalt = 508, MassSalt = 509, SoftSalt = 510, ProudSalt = 511, CleftSalt = 512;
    public const float Flush = 0.45f, BrowBack = 4.5f;
    public const float GeoShare = 0.17f, CleftShare = 0.38f;

    public readonly LayerPage page;
    public readonly int seed;
    public readonly float thick, size, dipEast, dipNorth, threads;

    public StoneLayers(LayerPage page, int seed, float tall, bool wet = false)
    {
        threads = wet ? page.threads : 0f;
        this.page = page;
        this.seed = seed & 0xfff;
        size = page.SizeFor(tall);
        thick = page.thick * size;
        dipEast = page.dip * page.dipEast;
        dipNorth = page.dip * page.dipNorth;
    }

    public Vector4 Laid => new(thick, page.uneven, dipEast, dipNorth);
    public Vector4 Bedded => new(page.swell, seed, page.softLeast * size, page.softMost * size);
    public Vector4 Parted => new((int)page.breaks, page.wide, page.standing, page.softOneIn);
    public Vector4 Lined => new(page.lineEvery, page.lineWide, page.lineDark, page.stripes);
    public Vector4 Watered => new(page.runs, threads, 1f / GullyApart, page.birds);

    public static uint Hash(int i, int j, int k)
    {
        uint h = 0xBE7A0C35u ^ (uint)i * 0x85EBCA77u ^ (uint)j * 0xC2B2AE3Du ^ (uint)k * 0x27D4EB2Fu;
        h ^= h >> 15;
        h *= 0x2C1B3C6Du;
        h ^= h >> 12;
        h *= 0x297A2D39u;
        return h ^ h >> 15;
    }

    public static float Low(uint h) => (h & 4095u) / 4096f;
    public static float High(uint h) => (h >> 12 & 4095u) / 4096f;

    public static float Noise(float u, float v, int salt)
    {
        int i = Mathf.FloorToInt(u), j = Mathf.FloorToInt(v);
        u -= i;
        v -= j;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        float a = Low(Hash(i, j, salt)), b = Low(Hash(i + 1, j, salt)), c = Low(Hash(i, j + 1, salt)), d = Low(Hash(i + 1, j + 1, salt));
        float low = a + (b - a) * u, high = c + (d - c) * u;
        return (low + (high - low) * v) * 2f - 1f;
    }

    public float Level(float x, float y, float z) => y - dipEast * x - dipNorth * z - page.swell * Noise(x / SwellWide, z / SwellWide, SwellSalt + 16 * seed);

    float Edge(int k) => (k + page.uneven * (Low(Hash(k, seed, EdgeSalt)) - 0.5f)) * thick;

    public LayerHere At(float x, float y, float z)
    {
        float level = Level(x, y, z);
        int k = Mathf.FloorToInt(level / thick);
        float from = Edge(k), to = Edge(k + 1);
        if (level < from) (k, from, to) = (k - 1, Edge(k - 1), from);
        else if (level >= to) (k, from, to) = (k + 1, to, Edge(k + 2));
        float tall = to - from, soft = Mathf.Min(SoftMost * tall, (page.softLeast + (page.softMost - page.softLeast) * High(Hash(k, seed, EdgeSalt))) * size);
        if (page.softOneIn > 1f && Low(Hash(k, seed, SoftSalt)) * page.softOneIn >= 1f) soft = 0f;
        float share = page.standing >= 1f ? 1f : Mathf.Clamp(page.standing + 1.3f * (Low(Hash(k, seed, EdgeSalt + 20)) - 0.5f), 0f, 0.95f);
        return new LayerHere(k, level - from, tall, soft, share >= 1f ? tall + 1f : soft + share * (tall - soft), page.worn > 0f ? tall - Mathf.Min(3.5f, TopShare * tall) : tall + 1f);
    }

    public LayerJoint JointAt(in LayerHere here, float x, float z)
    {
        if (page.breaks == LayerBreak.Buttresses) return ButtressAt(x, z, true, true, false);
        return page.breaks == LayerBreak.Blocks ? BlockAt(here.layer, x, z) : ColumnAt(page.breaks == LayerBreak.Plates ? 0 : here.layer, x, z);
    }

    LayerJoint ColumnAt(int layer, float x, float z)
    {
        float wide = page.wide, u = x / wide, v = z / (wide * RowApart), best = 99f;
        int row = Mathf.FloorToInt(v + 0.5f);
        var found = new LayerJoint { layer = layer, made = 1 };
        for (int j = row - 1; j <= row + 1; j++)
        {
            int middle = Mathf.FloorToInt(u - 0.5f * (j & 1) + 0.5f);
            for (int i = middle - 1; i <= middle + 1; i++)
            {
                uint h = Hash(i, j, ColumnSalt);
                float a = i + 0.5f * (j & 1) + Strays * (Low(h) - 0.5f), b = (j + Strays * (High(h) - 0.5f)) * RowApart, dx = a - u, dz = b - v * RowApart, d = dx * dx + dz * dz;
                if (d >= best) continue;
                best = d;
                (found.i, found.j, found.x, found.z) = (i, j, a * wide, b * wide);
            }
        }
        return found;
    }

    public float CleftHalf(int line, int which, bool broad)
    {
        float own = Low(Hash(line, seed, CleftSalt + which));
        return own < GeoShare ? 0.5f * page.geo * (0.75f + 0.5f * High(Hash(line, seed, CleftSalt + which))) : own < CleftShare && !broad ? 0.5f * page.cleft : 0f;
    }

    const int Uncut = int.MinValue;
    const float ThinnestFin = 1.8f;

    int CutBy(int line, float from, float at, float to, float wide, int which, bool broad)
    {
        float before = CleftHalf(line, which, broad), after = CleftHalf(line + 1, which, broad), stone = (to - from) * wide - before - after;
        bool fin = before + after > 0f && stone < ThinnestFin;
        if (before > 0f && (at - from) * wide < before || fin && before >= after) return line;
        return after > 0f && (to - at) * wide < after || fin ? line + 1 : Uncut;
    }

    public LayerJoint ButtressAt(float x, float z, bool east, bool north, bool broad)
    {
        float wide = page.wide, deep = page.wide * BlockLong, u = (East * x + North * z) / wide, v = (East * z - North * x) / deep;
        int i = Between(u, 0, 0, out float u0, out float u1), j = Between(v, 0, 1, out float v0, out float v1);
        var found = new LayerJoint { made = LayerJoint.Stone, i = i, j = j };
        float a = 0.5f * (u0 + u1), b = 0.5f * (v0 + v1);
        int cutEast = east ? CutBy(i, u0, u, u1, wide, 0, broad) : Uncut, cutNorth = north ? CutBy(j, v0, v, v1, deep, 1, broad) : Uncut;
        if (cutEast != Uncut) (found.made, found.i, a) = (LayerJoint.CleftEast, cutEast, cutEast == i ? u0 : u1);
        else if (cutNorth != Uncut) (found.made, found.j, b) = (LayerJoint.CleftNorth, cutNorth, cutNorth == j ? v0 : v1);
        (a, b) = (a * wide, b * deep);
        found.x = East * a - North * b;
        found.z = East * b + North * a;
        return found;
    }

    float CleftDeep(in LayerJoint joint)
    {
        int line = joint.made == LayerJoint.CleftEast ? joint.i : joint.j, which = joint.made - LayerJoint.CleftEast;
        uint h = Hash(line, seed, CleftSalt + which);
        float own = 0.7f + 0.5f * High(Hash(joint.i, joint.j, CleftSalt + 2));
        return (Low(h) < GeoShare ? page.geoDeep : page.cleftDeep) * own;
    }

    static float Line(int i, int layer, int which) => i + LineStrays * (Low(Hash(i, layer, BlockSalt + 16 * which)) - 0.5f);

    static int Between(float v, int layer, int which, out float from, out float to)
    {
        int i = Mathf.FloorToInt(v);
        from = Line(i, layer, which);
        to = Line(i + 1, layer, which);
        if (v < from) (i, from, to) = (i - 1, Line(i - 1, layer, which), from);
        else if (v >= to) (i, from, to) = (i + 1, to, Line(i + 2, layer, which));
        return i;
    }

    LayerJoint BlockAt(int layer, float x, float z)
    {
        float wide = page.wide, deep = page.wide * BlockLong, u = (East * x + North * z) / wide, v = (East * z - North * x) / deep;
        var found = new LayerJoint { layer = layer, made = 1, i = Between(u, layer, 0, out float u0, out float u1), j = Between(v, layer, 1, out float v0, out float v1) };
        float a = 0.5f * (u0 + u1) * wide, b = 0.5f * (v0 + v1) * deep;
        found.x = East * a - North * b;
        found.z = East * b + North * a;
        return found;
    }

    public Vector3 JointWay(in LayerJoint a, in LayerJoint b, Vector3 way)
    {
        Vector3 n;
        if (page.breaks == LayerBreak.Buttresses)
        {
            bool east = a.i != b.i || a.made == LayerJoint.CleftEast != (b.made == LayerJoint.CleftEast), north = a.j != b.j || a.made == LayerJoint.CleftNorth != (b.made == LayerJoint.CleftNorth);
            if (a.made != b.made && a.Cleft != b.Cleft) (east, north) = (Mathf.Max(a.made, b.made) == LayerJoint.CleftEast, Mathf.Max(a.made, b.made) == LayerJoint.CleftNorth);
            n = east && north ? new Vector3(way.x, 0f, way.z) : east ? new Vector3(East, 0f, North) : new Vector3(-North, 0f, East);
        }
        else if (page.breaks != LayerBreak.Blocks) n = new Vector3(b.x - a.x, 0f, b.z - a.z);
        else if (a.i != b.i && a.j != b.j) n = new Vector3(way.x, 0f, way.z);
        else n = a.i != b.i ? new Vector3(East, 0f, North) : new Vector3(-North, 0f, East);
        float l = Mathf.Sqrt(n.x * n.x + n.z * n.z);
        if (l < 1e-5f) return way.normalized;
        return n * ((n.x * way.x + n.z * way.z < 0f ? -1f : 1f) / l);
    }

    public bool Whole => page.breaks < LayerBreak.Plates;

    public bool ThroughAll => page.breaks == LayerBreak.Buttresses;

    float Rounded(in LayerHere here, in LayerJoint joint, float x, float z)
    {
        float wide = page.wide, deep = page.wide * BlockLong, u = (East * x + North * z) / wide, v = (East * z - North * x) / deep;
        float Off(float at, int line, int which, float apart) => Mathf.Min((at - Line(line, 0, which)) * apart - CleftHalf(line, which, false), (Line(line + 1, 0, which) - at) * apart - CleftHalf(line + 1, which, false));
        float R(float off)
        {
            float near = Mathf.Clamp01(1f - off / page.roundFrom);
            return near * near;
        }
        return page.round * Mathf.Min(1f, R(Off(u, joint.i, 0, wide)) + R(Off(v, joint.j, 1, deep)) + R(Mathf.Min(here.up, here.thick - here.up)));
    }

    public float Brow(float x, float z, float under)
    {
        if (page.brow <= 0f) return 0f;
        float tall = page.brow * Mathf.Clamp01(0.45f + 0.6f * Noise(x / 26f, z / 26f, ProudSalt + 1) + 0.35f * Noise(x / 7f, z / 7f, ProudSalt + 2)) + 0.01f, near = Mathf.Clamp01(1f - under / tall);
        return BrowBack * tall / page.brow * near * near;
    }

    public const float GullyApart = 41f, Farthest = 12f;

    public float GullyAt(float x, float z) => Noise(x / GullyApart, z / GullyApart, GullySalt + 16 * seed);

    public float Gullied(float x, float z)
    {
        if (page.gully <= 0f) return 0f;
        float cut = Mathf.Clamp01(1f - Mathf.Abs(GullyAt(x, z)) / page.gullyWide);
        return page.gully * cut * cut * (3f - 2f * cut);
    }

    public float StandsBack(in LayerHere here, in LayerJoint joint, float x, float y, float z, float sea)
    {
        var p = page;
        float own = 0.5f + 0.5f * Noise(x / 33f + 7f * here.layer, z / 33f, LedgeSalt), back = p.ledge * size * own * own * 1.6f + p.climbs * Mathf.Clamp(here.layer - Mathf.Floor(sea / thick), 0f, 6f);
        float nose = Noise(x / p.noseWide, z / p.noseWide, NoseSalt) + 0.45f * Noise(x / (0.41f * p.noseWide), z / (0.41f * p.noseWide), NoseSalt + 16);
        back += p.nose * Mathf.Clamp01(0.5f + 0.45f * nose) + Gullied(x, z);
        if (p.proud > 0f) back += p.proud * High(Hash(here.layer, seed, ProudSalt));
        if (joint.Cleft) back += CleftDeep(joint);
        else if (joint.Any && (ThroughAll || here.up >= here.soft))
        {
            uint h = Hash(joint.i, joint.j, ReliefSalt + 16 * joint.layer);
            float set = ThroughAll ? Mathf.Max(0f, Low(h) - Flush) / (1f - Flush) : Low(h);
            back += p.relief * 1.6f * set * set;
            if (High(h) < p.stubs && here.up > here.soft + (here.thick - here.soft) * (0.25f + 0.6f * ((h >> 24) / 256f))) back += 1.2f * p.wide;
        }
        float under = here.soft <= 0f ? 0f : Mathf.Clamp01(1f - (here.up - 0.5f * here.soft) / (0.65f * here.soft + 0.01f)), foot = 0.35f + 0.65f * Mathf.Clamp01(0.7f + Noise(x / 9f + 3f * here.layer, z / 9f, LedgeSalt + 16));
        foot += (1f - foot) * p.runsOn;
        back += p.softBack * size * foot * under * under * (3f - 2f * under);
        if (p.round > 0f && joint.made == LayerJoint.Stone) back += Rounded(here, joint, x, z);
        if (here.up > here.stone) back += 0.5f + 0.85f * Mathf.Clamp01((here.up - here.stone) / 1.2f) * Noise(x / 2.7f + 0.31f * y, z / 2.7f - 0.4f * y, MassSalt);
        if (p.worn > 0f)
        {
            float over = Mathf.Clamp01((here.up - here.top) / (here.thick - here.top + 0.01f));
            back += p.worn * over * over;
        }
        return Mathf.Min(back, Farthest);
    }
}
