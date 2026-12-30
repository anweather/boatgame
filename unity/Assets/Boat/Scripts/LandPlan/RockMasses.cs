// Rock broken as rock breaks, no columns (-no-columns, 618; LayerPage.masses): a wall is a few great masses parted by cracks that lean, two ways against each other and never upright, over beds tilted one way; some masses are split again into lesser blocks and some are whole, so the gaps are very unlike; each mass stands back by its own measure and its face is turned and tipped by its own, so one hangs and its neighbour leans; the top of each is a ledge. A mass is the place nearest one of the seeds strewn in the cracks' own slanting frame, some seeds stronger than others. Sums of whole-number hashes, + - x / and square roots alone (StoneLayers.Hash), so every machine has the same rock; Shaders/RockMasses.hlsl counts by the same functions (RockMassesTests). Metres round the island's middle, height over the sea.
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
    public Vector3 at, beside;
    public float edge;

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

    Vector3 Frame(float x, float y, float z) => new(East * x + North * z + page.lean * y, layers.Level(x, y, z), East * z - North * x + page.leanAside * y);

    public Vector3 Across(Vector3 way, Vector3 size)
    {
        float u = way.x / size.x, w = way.y / size.y, v = way.z / size.z;
        return new Vector3(East * u - North * v - layers.dipEast * w, page.lean * u + page.leanAside * v + w, North * u + East * v - layers.dipNorth * w);
    }

    public Vector3 Great => new(page.wide, page.tall, page.deep);
    public Vector3 Lesser => Great * page.lesser;

    MassHere Nearest(Vector3 f, Vector3 size, int salt, bool strict)
    {
        float up = f.y / size.y, best = 99f, next = 99f, unlike = strict ? 0.4f * page.unlike : page.unlike;
        int low = Mathf.FloorToInt(strict ? up : up - 0.5f), high = strict ? low : low + 1;
        var found = new MassHere();
        Vector3 off = default, other = default;
        for (int k = low; k <= high; k++)
        {
            uint row = StoneLayers.Hash(k, seed, salt + 16 * RockMasses.RowSalt);
            float u = f.x / size.x + StoneLayers.Low(row), v = f.z / size.z + StoneLayers.High(row);
            int i0 = Mathf.FloorToInt(u - 0.5f), j0 = Mathf.FloorToInt(v - 0.5f);
            for (int c = 0; c < 4; c++)
            {
                int i = i0 + (c & 1), j = j0 + (c >> 1);
                uint h = StoneLayers.Hash(i, j, salt + 1024 * k);
                float a = i + 0.5f + RockMasses.Strays * ((h & 1023u) / 1024f - 0.5f) - u, b = j + 0.5f + RockMasses.Strays * ((h >> 10 & 1023u) / 1024f - 0.5f) - v, t = strict ? (0.9f * ((h >> 20 & 1023u) / 1024f - 0.5f)) * (up - k - 0.5f) : k + 0.5f + RockMasses.StraysUp * ((h >> 20 & 1023u) / 1024f - 0.5f) - up;
                float d = a * a + b * b + (strict ? t : t * t) - unlike * ((h * 0x9E3779B1u) >> 24) / 256f;
                if (d < best)
                {
                    (next, other) = (best, off);
                    (best, off) = (d, new Vector3(a, t, b));
                    (found.i, found.j, found.k, found.own) = (i, j, k, h);
                }
                else if (d < next) (next, other) = (d, new Vector3(a, t, b));
            }
        }
        found.at = off;
        found.beside = other - off;
        found.edge = 0.5f * (next - best) / Mathf.Max(Across(found.beside, size).magnitude, 1e-4f);
        if (strict) found.at.y = low + 0.5f - up;
        return found;
    }

    public RockSplit At(float x, float y, float z, bool broad)
    {
        var f = Frame(x, y, z);
        var of = new RockSplit { frame = f, great = Nearest(f, broad ? page.broadly * Great : Great, RockMasses.GreatSalt, false) };
        of.split = !broad && page.split > 0f && (page.bedded || StoneLayers.Low(StoneLayers.Hash((int)(of.great.own >> 8), seed, RockMasses.SplitSalt)) < page.split);
        if (page.bedded)
        {
            of.bed = layers.At(x, y, z);
            of.frame.y = (of.bed.layer + of.bed.up / of.bed.thick) * Lesser.y;
        }
        if (of.split) of.lesser = Nearest(of.frame, Lesser, RockMasses.LesserSalt, page.bedded);
        return of;
    }

    public float Over(in RockSplit of) => page.upright * (of.split ? Mathf.Max(0f, of.lesser.at.y + 0.5f) * (page.bedded ? of.bed.thick : Lesser.y) : Mathf.Max(0f, of.great.at.y + 0.5f) * page.tall);

    float Face(in MassHere mass, Vector3 size, float stands)
    {
        uint h = StoneLayers.Hash((int)(mass.own >> 4), seed, RockMasses.FaceSalt);
        float set = StoneLayers.Low(h), u = -mass.at.x * size.x, w = -mass.at.y * size.y, v = -mass.at.z * size.z;
        float aside = page.turned * (2f * StoneLayers.High(h) - 1f), across = page.turned * (2f * StoneLayers.Low(h * 0x9E3779B1u) - 1f), tips = page.tipped * (1.7f * StoneLayers.High(h * 0x9E3779B1u) - 0.6f);
        return stands * (1.5f * set * set + 0.15f) + aside * u + across * v + tips * w;
    }

    public float StandsBack(in RockSplit of)
    {
        float u = of.frame.x + of.great.at.x * page.wide, v = of.frame.z + of.great.at.z * page.deep;
        float nose = StoneLayers.Noise(u / whole.noseWide, v / whole.noseWide, StoneLayers.NoseSalt) + 0.45f * StoneLayers.Noise(u / (0.41f * whole.noseWide), v / (0.41f * whole.noseWide), StoneLayers.NoseSalt + 16);
        float back = whole.nose * Mathf.Clamp01(0.5f + 0.45f * nose) + layers.Gullied(u, v);
        (u, v) = (of.frame.x, of.frame.z);
        back += Mathf.Max(0f, Face(of.great, Great, page.stands));
        if (of.split) back += Mathf.Max(0f, Face(of.lesser, Lesser, page.standsLess));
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
