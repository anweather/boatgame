// Rock broken as rock breaks, no columns (-no-columns, 618; LayerPage.masses): a wall is a few great masses parted by cracks that lean, two ways against each other and never upright, over beds tilted one way; some masses are split again into lesser blocks and some are whole, so the gaps are very unlike; each mass stands back by its own measure and its face is turned and tipped by its own, so one hangs and its neighbour leans; the top of each is a ledge. A mass is the place nearest one of the seeds strewn in the cracks' own slanting frame, some seeds stronger than others. Sums of whole-number hashes, + - x / and square roots alone (StoneLayers.Hash), so every machine has the same rock; Shaders/RockMasses.hlsl counts by the same functions (RockMassesTests). Whoever asks keeps the masses last met (MassesKept, one a thread), for the next place asked lies in the same ones; what is kept is told by the mass alone, never by the place asked, so the order of asking changes nothing. Metres round the island's middle, height over the sea.
using UnityEngine;

public sealed class RockMasses
{
    public float wide, deep, tall, lean, leanAside, lesser, split, stands, standsLess, turned, tipped, upright, round, roundFrom, unlike, slack = 1.6f, broadly = 1f;
    public bool bedded;

    public Vector4 Sizes => new(wide, tall, deep, lesser);
    public Vector4 Leaning => new(lean, leanAside, bedded ? 1f + split : split, unlike);

    public Vector4 Rounding => new(round, roundFrom, 0f, 0f);

    public const float Strays = 0.62f, StraysUp = 0.5f;
    public const int GreatSalt = 531, LesserSalt = 532, RowSalt = 533, FaceSalt = 534, SplitSalt = 535;
}

public struct MassHere
{
    public int i, j, k;
    public uint own;
    public Vector3 at;
    public float edge, back, aside, across, tips, nose;
    public bool split;

    public bool Same(in MassHere o) => own == o.own && i == o.i && j == o.j && k == o.k;
}

public struct RockSplit
{
    public MassHere great, lesser;
    public bool split;
    public Vector3 frame;
    public LayerHere bed;

    public bool Same(in RockSplit o) => great.Same(o.great) && (!split || lesser.Same(o.lesser));
}

public sealed class SplitRock
{
    const float East = StoneLayers.East, North = StoneLayers.North;

    readonly RockMasses page;
    readonly LayerPage whole;
    readonly StoneLayers layers;
    readonly int seed;

    public SplitRock(StoneLayers layers)
    {
        (this.layers, whole, page, seed) = (layers, layers.page, layers.page.masses, layers.seed);
    }

    Vector3 Frame(float x, float y, float z, MassesKept kept)
    {
        if (!kept.known || kept.x != x || kept.z != z) (kept.known, kept.x, kept.z, kept.lies) = (true, x, z, layers.Level(x, 0f, z));
        return new Vector3(East * x + North * z + page.lean * y, y + kept.lies, East * z - North * x + page.leanAside * y);
    }

    public Vector3 Across(Vector3 way, Vector3 size)
    {
        float u = way.x / size.x, w = way.y / size.y, v = way.z / size.z;
        return new Vector3(East * u - North * v - layers.dipEast * w, page.lean * u + page.leanAside * v + w, North * u + East * v - layers.dipNorth * w);
    }

    public Vector3 Great => new(page.wide, page.tall, page.deep);
    public Vector3 Lesser => Great * page.lesser;

    void Fill(MassesKept.Square into, int k, int i0, int j0, Vector3 size, int salt, bool strict)
    {
        (into.k, into.i, into.j, into.known) = (k, i0, j0, true);
        for (int c = 0; c < 4; c++)
        {
            int i = i0 + (c & 1), j = j0 + (c >> 1);
            uint h = StoneLayers.Hash(i, j, salt + 1024 * k);
            float strays = (h >> 20 & 1023u) / 1024f - 0.5f;
            into.of[c] = new MassHere { i = i, j = j, k = k, own = h };
            into.at[c] = new Vector3(i + 0.5f + RockMasses.Strays * ((h & 1023u) / 1024f - 0.5f), strict ? 0.9f * strays : k + 0.5f + RockMasses.StraysUp * strays, j + 0.5f + RockMasses.Strays * ((h >> 10 & 1023u) / 1024f - 0.5f));
            into.strong[c] = (strict ? 0.4f * page.unlike : page.unlike) * ((h * 0x9E3779B1u) >> 24) / 256f;
            into.faced[c] = false;
        }
    }

    void Faces(ref MassHere mass, float u, float v, bool great)
    {
        uint h = StoneLayers.Hash((int)(mass.own >> 4), seed, RockMasses.FaceSalt);
        float set = StoneLayers.Low(h);
        mass.aside = page.turned * (2f * StoneLayers.High(h) - 1f);
        mass.across = page.turned * (2f * StoneLayers.Low(h * 0x9E3779B1u) - 1f);
        mass.tips = page.tipped * (1.7f * StoneLayers.High(h * 0x9E3779B1u) - 0.6f);
        mass.back = (great ? page.stands : page.standsLess) * (1.5f * set * set + 0.15f);
        if (!great) return;
        mass.split = page.split > 0f && (page.bedded || StoneLayers.Low(StoneLayers.Hash((int)(mass.own >> 8), seed, RockMasses.SplitSalt)) < page.split);
        float nose = StoneLayers.Noise(u / whole.noseWide, v / whole.noseWide, StoneLayers.NoseSalt) + 0.45f * StoneLayers.Noise(u / (0.41f * whole.noseWide), v / (0.41f * whole.noseWide), StoneLayers.NoseSalt + 16);
        mass.nose = whole.nose * Mathf.Clamp01(0.5f + 0.45f * nose) + layers.Gullied(u, v);
    }

    MassHere Nearest(Vector3 f, Vector3 size, int salt, bool strict, bool great, MassesKept.Level kept)
    {
        float up = f.y / size.y, u0 = f.x / size.x, v0 = f.z / size.z, best = 99f, next = 99f, bestU = 0f, bestV = 0f;
        int low = Mathf.FloorToInt(strict ? up : up - 0.5f), high = strict ? low : low + 1, pick = 0;
        MassesKept.Square from = null;
        Vector3 off = default, other = default;
        for (int k = low; k <= high; k++)
        {
            ref var row = ref kept.rows[k & 1];
            if (!row.known || row.k != k)
            {
                uint h = StoneLayers.Hash(k, seed, salt + 16 * RockMasses.RowSalt);
                row = (true, k, StoneLayers.Low(h), StoneLayers.High(h));
            }
            float u = u0 + row.u, v = v0 + row.v;
            int i0 = Mathf.FloorToInt(u - 0.5f), j0 = Mathf.FloorToInt(v - 0.5f);
            var square = kept.squares[(k & 1) * 4 + (i0 & 1) * 2 + (j0 & 1)];
            if (!square.known || square.k != k || square.i != i0 || square.j != j0) Fill(square, k, i0, j0, size, salt, strict);
            for (int c = 0; c < 4; c++)
            {
                var at = square.at[c];
                float a = at.x - u, b = at.z - v, t = strict ? at.y * (up - k - 0.5f) : at.y - up, d = a * a + b * b + (strict ? t : t * t) - square.strong[c];
                if (d < best)
                {
                    (next, other) = (best, off);
                    (best, off) = (d, new Vector3(a, t, b));
                    (from, pick, bestU, bestV) = (square, c, row.u, row.v);
                }
                else if (d < next) (next, other) = (d, new Vector3(a, t, b));
            }
        }
        if (!from.faced[pick])
        {
            Faces(ref from.of[pick], (from.at[pick].x - bestU) * size.x, (from.at[pick].z - bestV) * size.z, great);
            from.faced[pick] = true;
        }
        var found = from.of[pick];
        found.at = off;
        if (page.round > 0f) found.edge = 0.5f * (next - best) / Mathf.Max(Across(other - off, size).magnitude, 1e-4f);
        if (strict) found.at.y = low + 0.5f - up;
        return found;
    }

    public RockSplit At(float x, float y, float z, MassesKept kept)
    {
        var f = Frame(x, y, z, kept);
        bool broad = kept.broad;
        var of = new RockSplit { frame = f, great = Nearest(f, broad ? page.broadly * Great : Great, RockMasses.GreatSalt, false, true, kept.great) };
        of.split = !broad && of.great.split;
        if (page.bedded)
        {
            of.bed = layers.Lying(f.y, ref kept.bed);
            of.frame.y = (of.bed.layer + of.bed.up / of.bed.thick) * Lesser.y;
        }
        if (of.split) of.lesser = Nearest(of.frame, Lesser, RockMasses.LesserSalt, page.bedded, false, kept.lesser);
        return of;
    }

    public float MiddleOver(float x, float y, float z, MassesKept kept) => Nearest(Frame(x, y, z, kept), kept.broad ? page.broadly * Great : Great, RockMasses.GreatSalt, false, true, kept.great).at.y * page.tall;

    public float Over(in RockSplit of) => page.upright * (of.split ? Mathf.Max(0f, of.lesser.at.y + 0.5f) * (page.bedded ? of.bed.thick : Lesser.y) : Mathf.Max(0f, of.great.at.y + 0.5f) * page.tall);

    static float Face(in MassHere mass, Vector3 size) => Mathf.Max(0f, mass.back - mass.aside * mass.at.x * size.x - mass.across * mass.at.z * size.z - mass.tips * mass.at.y * size.y);

    public float StandsBack(in RockSplit of)
    {
        float u = of.frame.x, v = of.frame.z, back = of.great.nose + Face(of.great, Great);
        if (of.split) back += Face(of.lesser, Lesser);
        if (page.bedded && of.bed.soft > 0f)
        {
            float under = Mathf.Clamp01(1.4f - of.bed.up / of.bed.soft);
            back += whole.softBack * under * under * (3f - 2f * under) * (0.55f + 0.45f * StoneLayers.Noise(u / 9f, v / 9f, StoneLayers.LedgeSalt + 16));
        }
        if (page.round > 0f)
        {
            float near = Mathf.Clamp01(1f - of.great.edge / page.roundFrom), less = of.split ? Mathf.Clamp01(1f - of.lesser.edge / (0.6f * page.roundFrom)) : 0f;
            back += page.round * Mathf.Min(1.2f, near * near + 0.5f * less * less);
        }
        return Mathf.Min(back, StoneLayers.Farthest);
    }

    public Vector3 Crack(in RockSplit a, in RockSplit b, Vector3 way)
    {
        bool great = !a.great.Same(b.great);
        MassHere one = great ? a.great : a.lesser, two = great ? b.great : b.lesser;
        if (!great && !(a.split && b.split)) return way.normalized;
        if (!great && page.bedded && one.k != two.k) return new Vector3(-layers.dipEast, 1f, -layers.dipNorth).normalized * (way.y < 0f ? -1f : 1f);
        var n = Across(two.at - one.at, great ? Great : Lesser);
        if (n.sqrMagnitude < 1e-10f) return way.normalized;
        return n.normalized * (Vector3.Dot(n, way) < 0f ? -1f : 1f);
    }

    public bool Rounded => page.round > 0f;

    public RockSplit Moved(RockSplit of, float dx, float dy, float dz)
    {
        var by = new Vector3(East * dx + North * dz + page.lean * dy, dy - layers.dipEast * dx - layers.dipNorth * dz, East * dz - North * dx + page.leanAside * dy);
        of.frame += by;
        of.great.at -= new Vector3(by.x / page.wide, by.y / page.tall, by.z / page.deep);
        of.lesser.at -= new Vector3(by.x / Lesser.x, by.y / (page.bedded ? of.bed.thick : Lesser.y), by.z / Lesser.z);
        if (page.bedded) of.bed = of.bed.Higher(by.y);
        return of;
    }
}

public sealed class MassesKept
{
    internal sealed class Square
    {
        public int k, i, j;
        public bool known;
        public readonly MassHere[] of = new MassHere[4];
        public readonly Vector3[] at = new Vector3[4];
        public readonly float[] strong = new float[4];
        public readonly bool[] faced = new bool[4];
    }

    internal sealed class Level
    {
        public readonly (bool known, int k, float u, float v)[] rows = new (bool, int, float, float)[2];
        public readonly Square[] squares = { new(), new(), new(), new(), new(), new(), new(), new() };
    }

    internal readonly Level great = new(), lesser = new();
    internal (bool known, float from, float to, LayerHere here) bed;
    internal bool known;
    internal float x, z, lies;
    public readonly bool broad;

    public MassesKept(bool broad = false) => this.broad = broad;
}
