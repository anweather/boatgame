// Rock broken as rock breaks, no columns (-no-columns, 618; LayerPage.masses): a wall is a few great masses parted by cracks that lean, two ways against each other and never upright, over beds tilted one way; some masses are split again into lesser blocks and some are whole, so the gaps are very unlike; each mass stands back by its own measure and its face is turned and tipped by its own, so one hangs and its neighbour leans; the top of each is a ledge. A mass is the place nearest one of the seeds strewn in the cracks' own slanting frame, some seeds stronger than others. Sums of whole-number hashes, + - x / and square roots alone (StoneLayers.Hash), so every machine has the same rock; Shaders/RockMasses.hlsl counts by the same functions (RockMassesTests). Whoever asks keeps the masses last met (MassesKept, one a thread), for the next place asked lies in the same ones; what is kept is told by the mass alone, never by the place asked, so the order of asking changes nothing. Metres round the island's middle, height over the sea.
using UnityEngine;

public sealed class RockMasses
{
    public float wide, deep, tall, lean, leanAside, lesser, split, stands, standsLess, turned, tipped, upright, round, roundFrom, unlike, slack = 1.6f, broadly = 1f, eaten, caves, planed, evened, hollow, vault, bellies, red = 1.27f, blue = 0.72f, crack = 0.07f;
    public bool bedded;

    public const float HollowLeast = 0.4f, HollowMore = 0.2f;

    public bool Faced => hollow > 0f;

    public Vector4 Sizes => new(wide, tall, deep, lesser);
    public Vector4 Leaning => new(lean, leanAside, bedded ? 1f + split : split, unlike);

    public Vector4 Rounding => new(round, round > 0f ? roundFrom : crack, red, blue);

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
        Great = new Vector3(page.wide, page.tall, page.deep);
        Lesser = Great * page.lesser;
    }

    Vector3 Frame(float x, float y, float z, MassesKept kept)
    {
        if (!kept.known || kept.x != x || kept.z != z)
        {
            (kept.known, kept.x, kept.z, kept.lies) = (true, x, z, layers.Level(x, 0f, z));
            kept.great.run.to = kept.lesser.run.to = float.MinValue;
        }
        return new Vector3(East * x + North * z + page.lean * y, y + kept.lies, East * z - North * x + page.leanAside * y);
    }

    public Vector3 Across(Vector3 way, Vector3 size)
    {
        float u = way.x / size.x, w = way.y / size.y, v = way.z / size.z;
        return new Vector3(East * u - North * v - layers.dipEast * w, page.lean * u + page.leanAside * v + w, North * u + East * v - layers.dipNorth * w);
    }

    public Vector3 Great { get; }
    public Vector3 Lesser { get; }

    void Fill(MassesKept.Square into, int k, int i0, int j0, int salt, bool strict)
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

    void Nearest(Vector3 f, float y, float risesBy, Vector3 size, int salt, bool strict, bool great, MassesKept.Level kept, ref MassHere found)
    {
        float up = f.y / size.y, u0 = f.x / size.x, v0 = f.z / size.z;
        ref var run = ref kept.run;
        if (!(y > run.from && y < run.to)) Look(up, u0, v0, y, new Vector3(page.lean / size.x, risesBy, page.leanAside / size.z), size, salt, strict, great, kept);
        float a = run.best.x - (u0 + run.bestU), b = run.best.z - (v0 + run.bestV);
        found = run.square.of[run.pick];
        if (page.round > 0f)
        {
            var off = new Vector3(a, strict ? run.best.y * (up - run.low - 0.5f) : run.best.y - up, b);
            var other = new Vector3(run.next.x - (u0 + run.nextU), strict ? run.next.y * (up - run.low - 0.5f) : run.next.y - up, run.next.z - (v0 + run.nextV));
            float best = Far(off, strict) - run.bestStrong, next = Far(other, strict) - run.nextStrong;
            found.edge = 0.5f * (next - best) / Mathf.Max(Across(other - off, size).magnitude, 1e-4f);
        }
        found.at = new Vector3(a, strict ? run.low + 0.5f - up : run.best.y - up, b);
    }

    static float Far(Vector3 off, bool strict) => off.x * off.x + off.z * off.z + (strict ? off.y : off.y * off.y);

    const float Sure = 1e-3f;

    void Look(float up, float u0, float v0, float y, Vector3 rises, Vector3 size, int salt, bool strict, bool great, MassesKept.Level kept)
    {
        int low = Mathf.FloorToInt(strict ? up : up - 0.5f), high = strict ? low : low + 1, many = 0;
        float down = 1e3f, on = 1e3f;
        void Until(float at, float slope)
        {
            if (slope == 0f) return;
            float by = at / slope;
            if (by >= 0f) on = Mathf.Min(on, by);
            else down = Mathf.Min(down, -by);
        }
        void Floors(float at, float slope)
        {
            float into = at - Mathf.Floor(at);
            if (slope > 0f) (on, down) = (Mathf.Min(on, (1f - into) / slope), Mathf.Min(down, into / slope));
            else if (slope < 0f) (on, down) = (Mathf.Min(on, -into / slope), Mathf.Min(down, -(1f - into) / slope));
        }
        Floors(strict ? up : up - 0.5f, rises.y);
        System.Span<float> far = stackalloc float[8], leans = stackalloc float[8];
        int best = -1, next = -1;
        for (int k = low; k <= high; k++)
        {
            ref var row = ref kept.rows[k & 1];
            if (!row.known || row.k != k)
            {
                uint h = StoneLayers.Hash(k, seed, salt + 16 * RockMasses.RowSalt);
                row = (true, k, StoneLayers.Low(h), StoneLayers.High(h));
            }
            float u = u0 + row.u, v = v0 + row.v;
            Floors(u - 0.5f, rises.x);
            Floors(v - 0.5f, rises.z);
            int i0 = Mathf.FloorToInt(u - 0.5f), j0 = Mathf.FloorToInt(v - 0.5f);
            var square = kept.squares[(k & 1) * 4 + (i0 & 1) * 2 + (j0 & 1)];
            if (!square.known || square.k != k || square.i != i0 || square.j != j0) Fill(square, k, i0, j0, salt, strict);
            for (int c = 0; c < 4; c++, many++)
            {
                var at = square.at[c];
                float a = at.x - u, b = at.z - v, t = strict ? at.y * (up - k - 0.5f) : at.y - up;
                far[many] = a * a + b * b + (strict ? t : t * t) - square.strong[c];
                leans[many] = -2f * (a * rises.x + b * rises.z) + (strict ? at.y : -2f * t) * rises.y;
                if (best < 0 || far[many] < far[best]) (next, best) = (best, many);
                else if (next < 0 || far[many] < far[next]) next = many;
            }
        }
        for (int c = 0; c < many; c++)
        {
            if (c != best) Until(far[c] - far[best], leans[best] - leans[c]);
            if (page.round > 0f && c != best && c != next) Until(far[c] - far[next], leans[next] - leans[c]);
        }
        ref var run = ref kept.run;
        (run.from, run.to, run.low) = (y - Mathf.Max(0f, down - Sure), y + Mathf.Max(0f, on - Sure), low);
        Found(kept, best, next, u0, v0);
        if (run.square.faced[run.pick]) return;
        Faces(ref run.square.of[run.pick], (run.best.x - run.bestU) * size.x, (run.best.z - run.bestV) * size.z, great);
        run.square.faced[run.pick] = true;
    }

    static void Found(MassesKept.Level kept, int best, int next, float u0, float v0)
    {
        ref var run = ref kept.run;
        int low = run.low;
        MassesKept.Square Of(int c, out int pick, out float rowU, out float rowV)
        {
            int k = low + (c >> 2);
            ref var row = ref kept.rows[k & 1];
            (pick, rowU, rowV) = (c & 3, row.u, row.v);
            return kept.squares[(k & 1) * 4 + (Mathf.FloorToInt(u0 + row.u - 0.5f) & 1) * 2 + (Mathf.FloorToInt(v0 + row.v - 0.5f) & 1)];
        }
        var second = Of(next, out int other, out run.nextU, out run.nextV);
        (run.next, run.nextStrong) = (second.at[other], second.strong[other]);
        run.square = Of(best, out run.pick, out run.bestU, out run.bestV);
        (run.best, run.bestStrong) = (run.square.at[run.pick], run.square.strong[run.pick]);
    }

    public RockSplit At(float x, float y, float z, MassesKept kept)
    {
        var of = new RockSplit();
        At(x, y, z, kept, ref of);
        return of;
    }

    public void At(float x, float y, float z, MassesKept kept, ref RockSplit of)
    {
        of.frame = Frame(x, y, z, kept);
        bool broad = kept.broad;
        Nearest(of.frame, y, 1f / (broad ? page.broadly * page.tall : page.tall), broad ? page.broadly * Great : Great, RockMasses.GreatSalt, false, true, kept.great, ref of.great);
        of.split = !broad && of.great.split;
        if (page.bedded)
        {
            of.bed = layers.Lying(of.frame.y, ref kept.bed);
            if (kept.lesser.bed != of.bed.layer) (kept.lesser.bed, kept.lesser.run.to) = (of.bed.layer, float.MinValue);
            of.frame.y = (of.bed.layer + of.bed.up / of.bed.thick) * Lesser.y;
        }
        if (of.split) Nearest(of.frame, y, 1f / (page.bedded ? of.bed.thick : Lesser.y), Lesser, RockMasses.LesserSalt, page.bedded, false, kept.lesser, ref of.lesser);
        else of.lesser = default;
    }

    public float MiddleOver(float x, float y, float z, MassesKept kept)
    {
        Nearest(Frame(x, y, z, kept), y, 1f / (kept.broad ? page.broadly * page.tall : page.tall), kept.broad ? page.broadly * Great : Great, RockMasses.GreatSalt, false, true, kept.great, ref kept.over);
        return kept.over.at.y * page.tall;
    }

    public float Over(in RockSplit of) => page.upright * (page.Faced ? ToTheLedge(of.bed) : of.split ? Mathf.Max(0f, of.lesser.at.y + 0.5f) * (page.bedded ? of.bed.thick : Lesser.y) : Mathf.Max(0f, of.great.at.y + 0.5f) * page.tall);

    float ToTheLedge(in LayerHere bed) => bed.thick - bed.up + ((bed.layer & 1) == 0 ? layers.Thick(bed.layer + 1) : 0f);

    static float Face(in MassHere mass, Vector3 size) => Mathf.Max(0f, mass.back - mass.aside * mass.at.x * size.x - mass.across * mass.at.z * size.z - mass.tips * mass.at.y * size.y);

    const float HardShare = 0.45f, HollowWide = 13f, HollowFrom = 0.1f, HollowDeeper = 1.6f, Thinnest = 0.9f;

    float Eaten(in LayerHere bed, float u, float v)
    {
        float soft = StoneLayers.High(StoneLayers.Hash(bed.layer, seed, StoneLayers.ProudSalt)), gives = Mathf.Max(0f, soft - HardShare) / (1f - HardShare) * Mathf.Clamp01((bed.thick - Thinnest) / Thinnest);
        if (gives <= 0f) return 0f;
        float along = StoneLayers.Noise(u / HollowWide + 5.3f * (bed.layer & 63), v / HollowWide, StoneLayers.ProudSalt), up = bed.up / bed.thick;
        float scooped = 4f * up * (1f - up), hollow = Mathf.Clamp01((along - HollowFrom) * 2.2f);
        return page.eaten * gives * (0.35f + 0.65f * scooped + HollowDeeper * hollow * scooped);
    }

    const float OpenWide = 31f, OpenFrom = -0.12f, OpenSteep = 2.6f, VaultTall = 2.6f, BrowTall = 2.2f, BrowEaten = 0.9f, BellyWide = 23f, RoofTall = 2.1f, RoofEased = 0.25f, JoinsOver = 1.3f;

    float HollowOpen(int pair, float u, float v) => Mathf.Clamp01((StoneLayers.Noise(u / OpenWide + 5.3f * (pair & 63), v / OpenWide, StoneLayers.ProudSalt) - OpenFrom) * OpenSteep);

    float Belly(int layer, float u, float v) => page.bellies * (0.5f + 0.5f * StoneLayers.Noise(u / BellyWide + 3.7f * (layer & 63), v / BellyWide, StoneLayers.LedgeSalt));

    float Hollowed(in LayerHere bed, float u, float v)
    {
        float up = bed.up / bed.thick, below = Belly(bed.layer - 1, u, v), roof = Mathf.Max(0f, 1f - (bed.thick - bed.up) / RoofTall);
        float eaten = page.hollow * up * (2f - up) - (page.hollow - page.vault) * roof * roof * (1f + RoofEased) / (roof + RoofEased);
        return below + (Belly(bed.layer + 1, u, v) - below) * up + BrowEaten * (1f - up) + HollowOpen(bed.layer >> 1, u, v) * eaten;
    }

    float Faced(in LayerHere bed, float u, float v)
    {
        float back = Belly(bed.layer, u, v), roof = 1f - bed.up / VaultTall, brow = 1f - (bed.thick - bed.up) / BrowTall;
        if (roof > 0f) back += page.vault * HollowOpen(bed.layer >> 1, u, v) * roof * roof;
        if (brow > 0f) back += BrowEaten * brow * brow;
        return back;
    }

    const float CaveWide = 27f, CaveFrom = 0.16f;

    public float CaveOpen(float x, float z) => page.caves <= 0f ? 0f : Mathf.Clamp01((StoneLayers.Noise(x / CaveWide, z / CaveWide, StoneLayers.NotchSalt + 16 * seed) - CaveFrom) * 2.4f);

    public float Cave(float open, float y)
    {
        if (open <= 0f || y > CaveTall || y < -CaveTall) return 0f;
        float up = y / (CaveTall * (0.45f + 0.55f * open));
        return page.caves * open * Mathf.Max(0f, 1f - up * up);
    }

    const float CaveTall = 14f;

    public float StandsBack(in RockSplit of)
    {
        float u = of.frame.x, v = of.frame.z, back = of.great.nose + Face(of.great, Great);
        if (of.split) back += Face(of.lesser, Lesser) * (page.Faced ? Mathf.Clamp01(Mathf.Min(of.bed.up, of.bed.thick - of.bed.up) / JoinsOver) : 1f);
        if (page.bedded && of.bed.soft > 0f)
        {
            float under = Mathf.Clamp01(1.4f - of.bed.up / of.bed.soft);
            back += whole.softBack * under * under * (3f - 2f * under) * (0.55f + 0.45f * StoneLayers.Noise(u / 9f, v / 9f, StoneLayers.LedgeSalt + 16));
        }
        if (page.Faced) back += (of.bed.layer & 1) == 0 ? Hollowed(of.bed, u, v) : Faced(of.bed, u, v);
        else if (page.eaten > 0f) back += Eaten(of.bed, u, v);
        if (page.round > 0f)
        {
            float near = Mathf.Clamp01(1f - of.great.edge / page.roundFrom), less = of.split ? Mathf.Clamp01(1f - of.lesser.edge / (0.6f * page.roundFrom)) : 0f;
            back += page.round * Mathf.Min(1.2f, near * near + 0.5f * less * less);
        }
        return Mathf.Min(back, StoneLayers.Farthest);
    }

    static Vector3 Mixed(Vector3 a, Vector3 b, float by) => a + (b - a) * by;

    static Vector3 BedTint(uint bed)
    {
        float kind = StoneLayers.High(bed);
        var tint = kind < 0.45f ? new Vector3(1.3f, 0.93f, 0.76f) : kind < 0.8f ? new Vector3(1.2f, 1f, 0.74f) : new Vector3(1.09f, 1f, 0.87f);
        return Vector3.Scale(tint, new Vector3(1.27f, 0.88f, 0.72f)) * (1f + BedsApart * (2f * StoneLayers.Low(bed) - 1f));
    }

    const float BedsApart = 0.16f;

    public uint MassOf(float x, float y, float z, MassesKept kept)
    {
        var of = At(x, y, z, kept);
        return of.great.own ^ (of.split && !page.bedded ? of.lesser.own * 0x9E3779B1u : 0u);
    }

    public Vector3 ColourAfar(Vector3 stone, float x, float y, float z, MassesKept kept)
    {
        var of = At(x, y, z, kept);
        float grey = (stone.x + stone.y + stone.z) / 3f, tone = StoneLayers.Low(of.great.own * 0x9E3779B1u) - 0.5f, hue = StoneLayers.High(of.great.own);
        float shade = 1f + (Rounded ? 0.2f : 0.42f) * tone;
        if (page.bedded) return grey * shade * BedTint(StoneLayers.Hash(of.bed.layer, seed, StoneLayers.ReliefSalt));
        if (Rounded) return grey * shade * new Vector3(1.47f, 1.21f, 0.97f);
        return whole.hollows ? shade * Mixed(stone, grey * Mixed(new Vector3(0.72f, 1.12f, 1f), new Vector3(0.84f, 1.1f, 1.16f), hue), 0.85f) : shade * Mixed(stone, grey * Mixed(new Vector3(1.3f, 0.96f, 0.7f), new Vector3(1.02f, 1f, 0.94f), hue), 0.7f);
    }

    public float SameUntil(in RockSplit of, MassesKept kept) => of.split ? Mathf.Min(kept.great.run.to, kept.lesser.run.to) : kept.great.run.to;

    public float Slides(in RockSplit of) => Slides(of.great) + (of.split ? Slides(of.lesser) : 0f);

    float Slides(in MassHere mass) => Mathf.Abs(mass.aside * page.lean) + Mathf.Abs(mass.across * page.leanAside) + Mathf.Abs(mass.tips);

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

    public bool OneFace(in RockSplit a, in RockSplit b) => page.Faced && a.great.Same(b.great) && a.bed.layer != b.bed.layer && (Mathf.Min(a.bed.layer, b.bed.layer) & 1) == 0;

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

    internal struct Run
    {
        public float from, to, bestU, bestV, nextU, nextV, bestStrong, nextStrong;
        public int low, pick;
        public Square square;
        public Vector3 best, next;
    }

    internal sealed class Level
    {
        public Run run;
        public int bed;
        public readonly (bool known, int k, float u, float v)[] rows = new (bool, int, float, float)[2];
        public readonly Square[] squares = { new(), new(), new(), new(), new(), new(), new(), new() };
    }

    internal readonly Level great = new(), lesser = new();
    internal (bool known, float from, float to, LayerHere here) bed;
    internal bool known;
    internal float x, z, lies;
    internal MassHere over;
    internal RockSplit here;
    public readonly bool broad;

    public MassesKept(bool broad = false) => this.broad = broad;
}
