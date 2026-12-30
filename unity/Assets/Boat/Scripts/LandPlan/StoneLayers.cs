// A cliff built as its rock was laid (#1660), the Evening Door's way (LavaFlows) made one rule for any island: layers one on the other, each of its own thickness, all dipping one way; in each a soft foot eaten back, the stone over it parted into columns, blocks or plates that stand whole or are gone, a worn top; each layer standing back from the one beneath. A page of numbers (LayerPage) says how for one kind of rock: basalt flows, chalk with flint lines, sandstone ledges. Sums of whole-number hashes, + - x / and square roots alone, so every machine has the same rock. Shaders/RockLayers.hlsl counts by the same functions (StoneLayersTests). Metres round the island's middle, height over the sea.
using UnityEngine;

public enum LayerBreak { Columns, Blocks, Plates, Buttresses, Masses }

public enum LayerPart { Soft, Stone, Mass, Top }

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
    public const int EdgeSalt = 501, SwellSalt = 502, ColumnSalt = 503, BlockSalt = 504, ReliefSalt = 505, NoseSalt = 506, GullySalt = 507, LedgeSalt = 508, MassSalt = 509, SoftSalt = 510, ProudSalt = 511, CleftSalt = 512, StepSalt = 513;
    public const float Flush = 0.45f, BrowBack = 4.5f;
    public const float GeoShare = 0.17f, CleftShare = 0.38f, TwiceWide = 0.62f, TwiceHigh = 0.3f;

    public readonly LayerPage page;
    readonly LayerFlows flows;
    public readonly SplitRock masses;
    public readonly int seed;
    public readonly float thick, size, dipEast, dipNorth, threads;

    public StoneLayers(LayerPage page, int seed, float tall, bool wet = false)
    {
        threads = wet ? page.threads : 0f;
        this.page = page;
        flows = page.flows;
        this.seed = seed & 0xfff;
        size = page.SizeFor(tall);
        thick = page.thick * size;
        dipEast = page.dip * page.dipEast;
        dipNorth = page.dip * page.dipNorth;
        if (page.masses != null) masses = new SplitRock(this);
    }

    public Vector4 Laid => new(thick, page.uneven, dipEast, dipNorth);
    public Vector4 Bedded => new(page.swell, seed, page.softLeast * size, page.softMost * size);
    public Vector4 Parted => new((int)page.breaks, page.wide, page.standing + page.steps, page.softOneIn);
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

    public LayerHere At(float x, float y, float z) => flows == null ? Lying(Level(x, y, z)) : Flowing(Level(x, y, z), x, z);

    LayerHere Flowing(float level, float x, float z)
    {
        int k = flows.At(level, x, z, out float from, out float to);
        float tall = Mathf.Max(to - from, 0.01f), soft = High(Hash(k, seed, SoftSalt)) < LayerFlows.SoftShare ? Mathf.Min(SoftMost * tall, (page.softLeast + (page.softMost - page.softLeast) * High(Hash(k, seed, EdgeSalt))) * size) : 0f;
        float share = flows.Tall(k) < flows.columnsFrom ? 0f : Mathf.Clamp(page.standing + 0.5f * (Low(Hash(k, seed, EdgeSalt + 20)) - 0.5f), 0f, 0.95f);
        return new LayerHere(k, level - from, tall, soft, soft + share * (tall - soft), tall - Mathf.Min(3.5f, TopShare * tall));
    }

    public bool Fell(ref LayerHere here, in LayerJoint joint)
    {
        if (flows == null || !joint.Any || flows.FallenAt(here.layer, joint.x, joint.z) <= 0.5f) return false;
        here = new LayerHere(here.layer, here.up, here.thick, here.soft, here.soft, here.top);
        return true;
    }

    public bool Unlike => flows != null;

    public bool Crumbles(in LayerHere here) => flows != null && here.Part >= LayerPart.Mass;

    static float Length(uint own, int layer, bool crumbles) => crumbles && layer >= LayerFlows.PierMark ? LayerFlows.PierTall : crumbles ? LayerFlows.ChunkLeast + LayerFlows.ChunkMore * Low(own) : LayerFlows.LengthLeast + LayerFlows.LengthMore * Low(own);

    LayerJoint Broken(LayerJoint one, in LayerHere here, int mark)
    {
        uint own = Hash(one.i, one.j, LayerFlows.ChunkSalt + 16 * here.layer);
        float tall = Length(own, mark, Crumbles(here));
        one.layer = mark + 64 * here.layer + 1 + Mathf.FloorToInt((here.up + tall * High(own)) / tall);
        return one;
    }

    public LayerJoint ChunkAt(in LayerHere here, float x, float z) => Broken(ColumnAt(here.layer, x, z, LayerFlows.ChunkWide), here, 0);

    public LayerJoint PierAt(in LayerHere here, float x, float z) => Broken(ColumnAt(here.layer, x, z, LayerFlows.PierWide), here, 2 * LayerFlows.PierMark);

    public float Keeps(in LayerHere here, in LayerJoint joint) => joint.layer >= LayerFlows.PierMark ? LayerFlows.PierKeeps : Crumbles(here) ? LayerFlows.ChunkKeeps : 1f;

    static float Brokenness(float x, float z) => 0.12f + 1.15f * Mathf.Clamp01(0.3f + 0.95f * Noise(x / LayerFlows.WholeWide, z / LayerFlows.WholeWide, LayerFlows.WholeSalt));

    float PierBack(int layer, float x, float z)
    {
        var pier = ColumnAt(layer, x, z, LayerFlows.PierWide);
        float set = Low(Hash(pier.i, pier.j, LayerFlows.PierSalt + 16 * layer));
        return LayerFlows.PierDeep * set * set * Brokenness(x, z);
    }

    float Lifts(in LayerHere here, in LayerJoint joint)
    {
        uint own = Hash(joint.i, joint.j, LayerFlows.ChunkSalt + 16 * here.layer);
        float tall = Length(own, joint.layer, Crumbles(here)), from = here.up + tall * High(own);
        return Mathf.Min(tall * Mathf.Floor(from / tall + 1f) - from, here.thick - here.up);
    }

    public float Upright(in LayerHere here, in LayerJoint joint, float rises) => flows == null ? page.upright * here.thick - here.up : Mathf.Max(Mathf.Min(page.upright * here.thick, flows.uprightMost) - here.up, joint.Any ? Mathf.Clamp01((rises - LayerFlows.BreaksFrom) / LayerFlows.BreaksBy) * (Crumbles(here) ? LayerFlows.CrumblesLess : 1f) * Lifts(here, joint) : 0f);

    float WideOf(int layer) => flows == null ? page.wide : page.wide * Mathf.Clamp(0.8f + flows.Tall(layer) / 60f, 0.85f, 1.4f);

    float ShiftOf(int layer) => flows == null ? 0f : 5.3f * (layer & 63);

    public LayerHere At(float x, float y, float z, in LayerJoint joint)
    {
        if (page.steps <= 0f || joint.Cleft) return At(x, y, z);
        uint own = Hash(joint.i, joint.j, StepSalt);
        var here = Lying(Level(x, y, z) + page.steps * thick * (Low(own) - 0.5f));
        int pair = here.layer >> 1, lower = 2 * pair;
        if (High(Hash((int)(own >> 24), pair, StepSalt)) >= TwiceHigh) return here;
        float from = Edge(lower), to = Edge(lower + 2), up = here.up + (here.layer == lower ? 0f : Edge(lower + 1) - from), tall = to - from + 1f;
        return new LayerHere(lower, up, to - from, here.soft, tall, tall);
    }

    internal LayerHere Lying(float level, ref (bool known, float from, float to, LayerHere here) last)
    {
        if (!last.known || level < last.from || level >= last.to)
        {
            var here = Lying(level, out float from, out float to);
            last = (true, from, to, here);
            return here;
        }
        var bed = last.here;
        return new LayerHere(bed.layer, level - last.from, bed.thick, bed.soft, bed.stone, bed.top);
    }

    LayerHere Lying(float level) => Lying(level, out _, out _);

    LayerHere Lying(float level, out float from, out float to)
    {
        int k = Mathf.FloorToInt(level / thick);
        (from, to) = (Edge(k), Edge(k + 1));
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

    LayerJoint ColumnAt(int layer, float x, float z, float wider = 1f)
    {
        float wide = wider * WideOf(layer), shift = ShiftOf(layer), u = (x + shift) / wide, v = z / (wide * RowApart), best = 99f;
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
                (found.i, found.j, found.x, found.z) = (i, j, a * wide - shift, b * wide);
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
        int past = Past(line, which);
        float before = CleftHalf(line, which, broad), after = CleftHalf(past, which, broad), stone = (to - from) * wide - before - after;
        bool fin = before + after > 0f && stone < ThinnestFin;
        if (before > 0f && (at - from) * wide < before || fin && before >= after) return line;
        return after > 0f && (to - at) * wide < after || fin ? past : Uncut;
    }

    public LayerJoint ButtressAt(float x, float z, bool east, bool north, bool broad)
    {
        float wide = page.wide, deep = page.wide * BlockLong, u = (East * x + North * z) / wide, v = (East * z - North * x) / deep;
        int i = Joined(u, 0, out float u0, out float u1), j = Joined(v, 1, out float v0, out float v1);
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

    bool Missing(int line, int which) => page.steps > 0f && (line & 1) != 0 && Low(Hash(line, seed, CleftSalt + which)) >= TwiceWide;

    int Past(int line, int which) => Missing(line + 1, which) ? line + 2 : line + 1;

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

    int Joined(float v, int which, out float from, out float to)
    {
        int i = Between(v, 0, which, out from, out to);
        if (Missing(i, which)) from = Line(--i, 0, which);
        else if (Missing(i + 1, which)) to = Line(i + 2, 0, which);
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

    public const float HollowApart = 14f, HollowShare = 0.42f, HollowLeast = 2.4f, HollowMost = 5.2f, HollowAbove = 3f, HollowLopsided = 0.6f, HollowLumpy = 0.3f, HollowDeep = 1.5f, CrystalWide = 1.5f, CrystalLong = 2.3f, CrystalShare = 0.5f;
    public const int HollowSalt = 514, CrystalSalt = 515;

    public float Hollow(float x, float y, float z, bool broad, out float round)
    {
        int i = Mathf.FloorToInt(x / HollowApart), j = Mathf.FloorToInt(y / HollowApart), k = Mathf.FloorToInt(z / HollowApart);
        uint a = Hash(i, k, HollowSalt + 64 * (j + 8)), b = Hash(i, k, HollowSalt + 64 * (j + 8) + 32);
        round = HollowLeast + (HollowMost - HollowLeast) * High(a) * High(a);
        if (Low(a) >= HollowShare) return -99f;
        float room = HollowApart - 2f * round, up = (j + 0.5f) * HollowApart + room * ((b >> 24) / 256f - 0.5f);
        if (up - round < HollowAbove) return -99f;
        float dx = x - (i + 0.5f) * HollowApart - room * (Low(b) - 0.5f), dy = y - up, dz = z - (k + 0.5f) * HollowApart - room * (High(b) - 0.5f);
        uint c = Hash(i, k, HollowSalt + 64 * (j + 8) + 16);
        float wide = 1f + HollowLopsided * Low(c), tall = 1f + HollowLopsided * High(c), lump = HollowLumpy * Noise(x / 3.1f + y / 2.3f, z / 3.1f - y / 2.9f, HollowSalt), off = Mathf.Sqrt(dx * dx * wide * wide + dy * dy * tall * tall + dz * dz) * (1f + lump);
        if (broad || off < 0.01f || off > round) return round - off;
        return round - off - Crystal(x + dx * (round / off - 1f), y + dy * (round / off - 1f), z + dz * (round / off - 1f), dx / off, dy / off, dz / off) * Mathf.Min(CrystalLong, CrystalShare * round);
    }

    static float Crystal(float x, float y, float z, float nx, float ny, float nz)
    {
        float u = x / CrystalWide, v = y / CrystalWide, w = z / CrystalWide;
        int i = Mathf.FloorToInt(u), j = Mathf.FloorToInt(v), k = Mathf.FloorToInt(w);
        uint own = Hash(i, k, CrystalSalt + 64 * (j + 40));
        u -= i + 0.5f;
        v -= j + 0.5f;
        w -= k + 0.5f;
        float along = u * nx + v * ny + w * nz;
        u -= along * nx;
        v -= along * ny;
        w -= along * nz;
        return (0.35f + 0.65f * Low(own)) * Mathf.Clamp01(1.5f * (1f - 1.9f * Mathf.Sqrt(u * u + v * v + w * w)));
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
        float Off(float at, int line, int which, float apart) => Mathf.Min((at - Line(line, 0, which)) * apart - CleftHalf(line, which, false), (Line(Past(line, which), 0, which) - at) * apart - CleftHalf(Past(line, which), which, false));
        float R(float off)
        {
            float near = Mathf.Clamp01(1f - off / page.roundFrom);
            return near * near;
        }
        return page.round * Mathf.Min(1f, R(Off(u, joint.i, 0, wide)) + R(Off(v, joint.j, 1, deep)) + R(Mathf.Min(here.up, here.thick - here.up)));
    }

    public float Brow(float x, float z, float under)
    {
        if (page.brow <= 0f || under >= page.brow + 0.01f) return 0f;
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
        float own = flows == null ? 0.5f + 0.5f * Noise(x / 33f + 7f * here.layer, z / 33f, LedgeSalt) : Mathf.Clamp01(0.15f + 0.95f * Noise(x / 41f + 7f * here.layer, z / 41f, LedgeSalt)), back = p.ledge * size * own * own * 1.6f + p.climbs * Mathf.Clamp(here.layer - Mathf.Floor(sea / thick), 0f, 6f);
        float nose = Noise(x / p.noseWide, z / p.noseWide, NoseSalt) + 0.45f * Noise(x / (0.41f * p.noseWide), z / (0.41f * p.noseWide), NoseSalt + 16);
        back += p.nose * Mathf.Clamp01(0.5f + 0.45f * nose) + Gullied(x, z);
        if (p.proud > 0f) back += p.proud * High(Hash(here.layer, seed, ProudSalt));
        if (flows != null) back += flows.fallenDeep * flows.FallenAt(here.layer, x, z) + PierBack(here.layer, x, z) + (Crumbles(here) ? LayerFlows.CrumbledBack : 0f);
        if (joint.Cleft) back += CleftDeep(joint);
        else if (joint.Any && joint.layer < LayerFlows.PierMark && (ThroughAll || flows != null || here.up >= here.soft))
        {
            uint h = Hash(joint.i, joint.j, ReliefSalt + 16 * joint.layer);
            float set = ThroughAll ? Mathf.Max(0f, Low(h) - Flush) / (1f - Flush) : Low(h);
            back += p.relief * 1.6f * set * set * (flows == null ? 1f : Brokenness(x, z));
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
