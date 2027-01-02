// The drawn skin of an island's broken cliffs (#1660), a chunk at a time: a point in every cell of a grid the stone's surface passes through, put where the flat planes found on the cell's edges meet (dual contouring, Ju 2002), so a scar is flat and its edges sharp whatever the grid. A grid edge belongs to one chunk, so chunks laid side by side join; places are snapped to 1/256 m. What has no hold (CliffHold) is left out, asked a tile at a time so that both chunks it lies in say the same, and the break is flat where a crack ran. Where stone is thinner than Behind cubes no point of the skin comes nearer than Covered to the middle of a cube that stands, so neither a bitten edge nor a sharp corner cuts through a neck that something hangs on. Each triangle keeps what it is made of. How the skin fills the squares left out of the ground to their very edge is BrokenSkinRim.cs.
using System;
using System.Collections.Generic;
using UnityEngine;

public struct StoneFace
{
    public RockSide side;
    public byte young, tone;
    public bool soft, scar, column, fresh, grit, stone;
}

public sealed partial class BrokenSkin
{
    public const int Cells = 32;

    public readonly List<Vector3> at;
    public readonly List<int> tris;
    public readonly List<StoneFace> faces;

    readonly BrokenCliffs of;
    readonly BrokenCliffs.Seen seen;
    readonly float cell;
    readonly CliffHold hold;

    BrokenSkin(BrokenCliffs of, float cell)
    {
        this.of = of;
        this.cell = cell;
        seen = new BrokenCliffs.Seen(cell >= 2f);
        hold = of.Hold(cell);
        lists = SkinBench.Here.Lists();
        (at, tris, faces, sides, rims, farther, leftOff, borders, crossed, crossings, rimAt) = (lists.at, lists.tris, lists.faces, lists.sides, lists.rims, lists.farther, lists.leftOff, lists.borders, lists.crossed, lists.crossings, lists.rimAt);
    }

    internal sealed class Lists
    {
        public readonly List<Vector3> at = new();
        public readonly List<int> tris = new(), leftOff = new();
        public readonly List<StoneFace> faces = new();
        public readonly List<bool> sides = new(), rims = new(), farther = new();
        public readonly List<byte> borders = new();
        public readonly Dictionary<int, int> crossed = new();
        public readonly List<(Vector3 at, Vector3 n, StoneFace face)> crossings = new();
        public readonly Dictionary<Vector3, int> rimAt = new();
    }

    readonly Lists lists;

    public void Spent()
    {
        at.Clear();
        tris.Clear();
        leftOff.Clear();
        faces.Clear();
        sides.Clear();
        rims.Clear();
        farther.Clear();
        borders.Clear();
        crossed.Clear();
        crossings.Clear();
        rimAt.Clear();
        SkinBench.Here.lists = lists;
    }

    public static float Size(float cell) => Cells * cell;

    public static List<(int x, int y, int z)> Chunks(BrokenCliffs of, float cell)
    {
        float size = Size(cell);
        var spans = new Dictionary<(int x, int z), (float lo, float hi)>();
        int q = of.n - 1;
        var low = of.LowestBeside;
        for (int k = 0; k < q * q; k++)
        {
            if (!of.hole[k]) continue;
            int i = k % q, j = k / q;
            float lo = low[j * of.n + i], hi = float.MinValue;
            for (int c = 0; c < 4; c++)
            {
                int o = (j + c / 2) * of.n + i + c % 2;
                hi = Mathf.Max(hi, Mathf.Max(of.heights[o], of.HeapAt(o)));
            }
            hi = Mathf.Max(hi, of.FanOver(i, j));
            int x0 = Mathf.FloorToInt((i * of.step - of.half - cell) / size), x1 = Mathf.FloorToInt(((i + 1) * of.step - of.half + cell) / size), z0 = Mathf.FloorToInt((j * of.step - of.half - cell) / size), z1 = Mathf.FloorToInt(((j + 1) * of.step - of.half + cell) / size);
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++) spans[(x, z)] = spans.TryGetValue((x, z), out var had) ? (Mathf.Min(had.lo, lo), Mathf.Max(had.hi, hi)) : (lo, hi);
        }
        of.WedgedInto(spans, size);
        var all = new List<(int, int, int)>();
        var columns = new List<(int x, int z)>(spans.Keys);
        columns.Sort();
        foreach (var at in columns)
            for (int y = Mathf.FloorToInt((spans[at].lo - BrokenCliffs.CutsTo) / size); y <= Mathf.FloorToInt((spans[at].hi + cell) / size); y++) all.Add((at.x, y, at.z));
        return all;
    }

    const float Undercut = BrokenCliffs.CutsTo + BrokenCliffs.Gully + 2f;

    public static float[] LowestBeside(BrokenCliffs of)
    {
        int n = of.n, around = Mathf.CeilToInt(Undercut / of.step) + 1;
        float[] along = new float[n * n], low = new float[n * n];
        for (int k = 0; k < low.Length; k++)
        {
            int i = k % n, row = k - i;
            along[k] = of.heights[k];
            for (int a = Mathf.Max(0, i - around); a <= Mathf.Min(n - 1, i + around); a++) along[k] = Mathf.Min(along[k], of.heights[row + a]);
        }
        for (int k = 0; k < low.Length; k++)
        {
            int i = k % n, j = k / n;
            low[k] = along[k];
            if (j == n - 1 || i == n - 1 || !of.hole[j * (n - 1) + i]) continue;
            for (int b = Mathf.Max(0, j - around); b <= Mathf.Min(n - 1, j + around); b++) low[k] = Mathf.Min(low[k], along[b * n + i]);
        }
        return low;
    }

    readonly List<bool> sides;
    float[] ground, heaped;
    KeptHere[] spares;
    bool[] solid, joints;
    readonly Dictionary<int, int> crossed;
    readonly List<(Vector3 at, Vector3 n, StoneFace face)> crossings;

    public const int S = Cells + 2;

    internal sealed class Bench
    {
        public readonly float[] ground = new float[S * S], heaped = new float[S * S];
        public readonly KeptHere[] spares = new KeptHere[S * S];
        public readonly bool[] joints = new bool[S * S];
        public readonly bool[] solid = new bool[S * S * S], raw = new bool[W * W * W];
        public readonly int[] index = new int[S * S * S];
    }

    static Bench mine => SkinBench.Here.grid;

    public const float Slack = 0.035f;

    public Dictionary<Vector3, byte> seams;

    public static BrokenSkin Made(BrokenCliffs of, float cell, int cx, int cy, int cz, bool merged = true, bool[] only = null)
    {
        var skin = new BrokenSkin(of, cell) { only = only };
        skin.Make(cx * Cells - 1, cy * Cells - 1, cz * Cells - 1);
        skin.LetGo();
        if (of.shut) skin.seams = skin.Borders();
        if (of.Faced && cell <= 1f) skin.Blunt();
        if (merged) FlatFaces.Merge(skin.at, skin.tris, skin.faces, skin.Fixed(), Slack * (0.5f + 0.5f * cell));
        return skin;
    }

    int originX, originY, originZ;
    bool[] only;

    void Make(int ox, int oy, int oz)
    {
        (originX, originY, originZ) = (ox, oy, oz);
        var bench = mine;
        (ground, heaped, spares, joints, solid) = (bench.ground, bench.heaped, bench.spares, bench.joints, bench.solid);
        Array.Clear(solid, 0, solid.Length);
        if (of.Faced)
            for (int c = 0; c < S * S; c++)
            {
                float px = (ox + c % S) * cell, pz = (oz + c / S) * cell;
                spares[c] = of.Spare(px, pz);
                joints[c] = !of.InHole(px, pz) || BesideTheEdge(new Vector3(px, 0f, pz));
            }
        if (!Stones(ox, oy, oz)) return;
        for (int z = 0; z < S; z++)
            for (int x = 0; x < S; x++)
            {
                float px = (ox + x) * cell, pz = (oz + z) * cell;
                int c = z * S + x;
                ground[c] = of.Ground(px, pz, cell >= 2f);
                heaped[c] = of.Heap(px, pz, cell >= 2f);
                spares[c] = of.Spare(px, pz);
            }
        var index = bench.index;
        Span<Vector3> hits = stackalloc Vector3[12], slopes = stackalloc Vector3[12];
        for (int z = 0; z + 1 < S; z++)
            for (int x = 0; x + 1 < S; x++)
                for (int y = 0; y + 1 < S; y++)
                {
                    if (only != null && !only[z * S + x])
                    {
                        index[(z * S + x) * S + y] = -1;
                        continue;
                    }
                    int me = (z * S + x) * S + y, sum = 0, stands = 0;
                    index[me] = -1;
                    for (int c = 0; c < 8; c++)
                        if (solid[me + (c & 1) + (c >> 1 & 1) * S + (c >> 2) * S * S])
                        {
                            sum++;
                            stands |= 1 << c;
                        }
                    if (sum == 0 || sum == 8) continue;
                    float mx = (ox + x + 0.5f) * cell, mz = (oz + z + 0.5f) * cell;
                    bool about = of.InHole(mx, mz) || of.InHole(mx - cell, mz) || of.InHole(mx + cell, mz) || of.InHole(mx, mz - cell) || of.InHole(mx, mz + cell);
                    if (!about && !of.HoleWithin(mx - 1.5f * cell, mz - 1.5f * cell, mx + 1.5f * cell, mz + 1.5f * cell)) continue;
                    var corner = new Vector3(ox + x, oy + y, oz + z) * cell;
                    int count = 0;
                    for (int axis = 0; axis < 3; axis++)
                        for (int e = 0; e < 4; e++)
                        {
                            int u = e & 1, w = e >> 1, x0 = x + (axis == 0 ? 0 : u), y0 = y + (axis == 1 ? 0 : axis == 0 ? u : w), z0 = z + (axis == 2 ? 0 : w);
                            int p = (z0 * S + x0) * S + y0, r = p + (axis == 0 ? S : axis == 1 ? 1 : S * S);
                            if (solid[p] == solid[r]) continue;
                            Vector3 a = new Vector3(ox + x0, oy + y0, oz + z0) * cell, b = a + new Vector3(axis == 0 ? cell : 0f, axis == 1 ? cell : 0f, axis == 2 ? cell : 0f);
                            if (!crossed.TryGetValue(p * 3 + axis, out int known))
                            {
                                Cross(solid[p] ? a : b, solid[p] ? b : a, out var hit, out var slope, out var made);
                                crossed[p * 3 + axis] = known = crossings.Count;
                                crossings.Add((hit, slope, made));
                            }
                            (hits[count], slopes[count], _) = crossings[known];
                            count++;
                        }
                    int border = (x is 0 or S - 2 ? 1 : 0) | (y is 0 or S - 2 ? 2 : 0) | (z is 0 or S - 2 ? 4 : 0);
                    bool plain = border != 0 && of.Faced && cell <= 1f && !Joint(x, z);
                    var met = OnTheRim(hits, count, corner, plain ? Middle(hits, count) : Meet(hits, slopes, count, corner, cell), out bool rim);
                    if (!rim && cell <= 1f)
                    {
                        if (sum < 4 && !Soft && !plain) met -= Bitten(met, slopes, count) * (of.layers?.page.masses is { eaten: > 0f } ? BiteInBeds : 1f);
                        if (!InMasses && Bares(met, corner, stands, out var covers) && !Thick(ox + x, oy + y, oz + z, stands)) met = covers;
                    }
                    index[me] = Point(new Vector3(Snap(met.x), Snap(met.y), Snap(met.z)), (byte)border, rim, !about);
                }
        for (int z = 1; z + 1 < S; z++)
            for (int x = 1; x + 1 < S; x++)
                for (int y = 1; y + 1 < S; y++)
                {
                    int me = (z * S + x) * S + y;
                    bool here = solid[me];
                    if (here != solid[me + S]) Quad(here, index[me - 1 - S * S], index[me - S * S], index[me], index[me - 1], me * 3);
                    if (here != solid[me + 1]) Quad(here, index[me - S - S * S], index[me - S], index[me], index[me - S * S], me * 3 + 1);
                    if (here != solid[me + S * S]) Quad(here, index[me - S - 1], index[me - 1], index[me], index[me - S], me * 3 + 2);
                }
    }

    bool Soft => of.layers != null && of.layers.page.smoothScars;

    bool InMasses => of.layers?.masses != null;

    const float BiteDeep = 0.42f, BiteInBeds = 0.3f, BiteWide = 1.15f, BiteFrom = 0f, Covered = 0.15f, SharpEdge = 0.6f;

    static Vector3 Bitten(Vector3 p, Span<Vector3> slopes, int count)
    {
        float least = 1f;
        var outward = Vector3.zero;
        for (int k = 0; k < count; k++)
        {
            outward += slopes[k];
            for (int o = 0; o < k; o++) least = Mathf.Min(least, Vector3.Dot(slopes[k], slopes[o]));
        }
        if (least > SharpEdge) return Vector3.zero;
        float gone = BrokenCliffs.Noise((p.x + 0.7f * p.y) / BiteWide, (p.z - 0.6f * p.y) / BiteWide, 51) - BiteFrom;
        return gone > 0f ? outward.normalized * (BiteDeep * Mathf.Min(1f, 1.6f * gone)) : Vector3.zero;
    }

    const int Behind = 3, Up = 0, Along = 1, Across = 2;

    static int Into(int stands, int c, int axis) => (stands >> (c ^ 1 << axis) & 1) != 0 ? 0 : (c >> axis & 1) == 0 ? -1 : 1;

    bool Bares(Vector3 p, Vector3 corner, int stands, out Vector3 covers)
    {
        float Kept(float v, float lo, int axis)
        {
            float least = lo, most = lo + cell;
            for (int c = 0; c < 8; c++)
            {
                if ((stands >> c & 1) == 0) continue;
                int into = Into(stands, c, axis);
                if (into < 0) least = lo + Covered;
                else if (into > 0) most = lo + cell - Covered;
            }
            return Mathf.Clamp(v, least, most);
        }
        covers = new Vector3(Kept(p.x, corner.x, Along), Kept(p.y, corner.y, Up), Kept(p.z, corner.z, Across));
        return covers != p;
    }

    bool Thick(int x, int y, int z, int stands)
    {
        for (int c = 0; c < 8; c++)
            if ((stands >> c & 1) != 0 && !Solid(x + (c >> 1 & 1), y + (c & 1), z + (c >> 2), Into(stands, c, Along), Into(stands, c, Up), Into(stands, c, Across))) return false;
        return true;
    }

    bool Solid(int x, int y, int z, int along, int up, int across)
    {
        for (int k = 1; k < Behind * Behind * Behind; k++)
        {
            int i = k % Behind, j = k / Behind % Behind, l = k / (Behind * Behind);
            if (along == 0 && i > 0 || up == 0 && j > 0 || across == 0 && l > 0) continue;
            if (!hold.Stands(x + i * along, y + j * up, z + l * across, seen)) return false;
        }
        return true;
    }

    const int Rim = 2, W = Cells + 2 * Rim;
    static readonly int[] beside = { W, -W, W * W, -W * W, 1, -1 };

    bool Stones(int ox, int oy, int oz)
    {
        var raw = mine.raw;
        Array.Clear(raw, 0, raw.Length);
        if (!Raw(raw, ox, oy, oz)) return false;
        bool any = false;
        for (int z = 0; z < S; z++)
            for (int x = 0; x < S; x++)
                for (int y = 0; y < S; y++) any |= solid[(z * S + x) * S + y] = cell > 1f ? raw[((z + 1) * W + x + 1) * W + y + 1] : of.Faced ? Blunted(raw, x, y, z) : Tidy(raw, ((z + 1) * W + x + 1) * W + y + 1);
        return any;
    }

    static bool Tidy(bool[] raw, int at)
    {
        int stone = 0;
        foreach (int to in beside)
            if (raw[at + to]) stone++;
        return raw[at] ? stone > 1 : stone >= 5;
    }

    bool Raw(bool[] raw, int ox, int oy, int oz)
    {
        bool any = false;
        for (int t = 0; t < 27; t++)
        {
            int a = t % 3 - 1, b = t / 3 % 3 - 1, c = t / 9 - 1, tx = (ox + 1 >> 5) + a, ty = (oy + 1 >> 5) + b, tz = (oz + 1 >> 5) + c;
            var rock = hold.Rock(tx, ty, tz, seen);
            if (CliffHold.Empty(rock)) continue;
            int x0 = a < 0 ? 32 - Rim : 0, x1 = a > 0 ? Rim : 32, y0 = b < 0 ? 32 - Rim : 0, y1 = b > 0 ? Rim : 32, z0 = c < 0 ? 32 - Rim : 0, z1 = c > 0 ? Rim : 32;
            var gone = hold.Fell(tx, ty, tz, x0, x1, z0, z1, b < 0 ? 3u << 30 : b > 0 ? 3u : uint.MaxValue, seen);
            for (int z = z0; z < z1; z++)
                for (int x = x0; x < x1; x++)
                {
                    uint bits = CliffHold.Column(rock, z * 32 + x) & ~CliffHold.Column(gone, z * 32 + x);
                    if (bits == 0u) continue;
                    int at = ((c * 32 + z + Rim) * W + a * 32 + x + Rim) * W + b * 32 + Rim;
                    for (int y = y0; y < y1; y++) any |= raw[at + y] = (bits >> y & 1u) != 0u;
                }
        }
        return any;
    }

    static float Snap(float v) => Mathf.Floor(v * 256f + 0.5f) / 256f;

    void Quad(bool here, int a, int b, int c, int d, int edge)
    {
        if (a < 0 || b < 0 || c < 0 || d < 0 || BesideTheHole(a, b, c, d))
        {
            LeaveOff(a, b, c, d);
            return;
        }
        var face = crossings[crossed[edge]].face;
        if (!here) (b, d) = (d, b);
        if ((at[a] - at[c]).sqrMagnitude <= (at[b] - at[d]).sqrMagnitude) (a, b, c, d) = (b, c, d, a);
        Three(b, c, d, face);
        Three(b, d, a, face);
    }

    void Three(int a, int b, int c, StoneFace face)
    {
        if (a == b || b == c || c == a || !(rims[a] && rims[b] && rims[c]) && Vector3.Cross(at[b] - at[a], at[c] - at[a]).sqrMagnitude < 1e-8f) return;
        tris.Add(a);
        tris.Add(b);
        tris.Add(c);
        faces.Add(face);
    }

    void Cross(Vector3 rock, Vector3 air, out Vector3 hit, out Vector3 n, out StoneFace face)
    {
        bool upright = rock.x == air.x && rock.z == air.z;
        int column = (Mathf.RoundToInt(rock.z / cell) - originZ) * S + Mathf.RoundToInt(rock.x / cell) - originX;
        float gr = ground[column], hr = heaped[column];
        var sr = spares[column];
        RockSide At(Vector3 p, out BrokenCliffs.Place place) => upright ? of.At(p, gr, hr, sr, seen, out place) : of.At(p, seen, out place);
        bool broke = At(air, out var far) != RockSide.Air;
        if (At(rock, out var near) == RockSide.Air)
        {
            hit = (rock + air) * 0.5f;
            n = of.Faced && cell <= 1f ? Leaves(rock, air) : (air - rock).normalized;
            face = new StoneFace { side = RockSide.Wall, scar = near.bite > 0, fresh = near.bite > 0 };
            return;
        }
        bool parted = broke && Parted(near, far);
        if (broke && of.Faced && cell <= 1f && near.side != RockSide.Heap)
        {
            hit = (rock + air) * 0.5f;
            n = Leaves(rock, air);
            face = new StoneFace { side = RockSide.Wall };
            return;
        }
        for (int k = 0; k < 5 && (!broke || parted); k++)
        {
            var half = (rock + air) * 0.5f;
            if (At(half, out var there) != RockSide.Air && (!broke || !Parted(near, there))) rock = half;
            else air = half;
        }
        var way = (air - rock).normalized;
        At(rock, out var inside);
        At(air, out var outside);
        hit = (rock + air) * 0.5f;
        face = new StoneFace { side = inside.side };
        if (outside.hewn && !broke)
        {
            n = of.cuts.Slope(hit);
            face = new StoneFace { side = RockSide.Wall, scar = true, young = 2, fresh = n.y > TroddenBare };
            return;
        }
        if (inside.piece != null)
        {
            ref readonly var l = ref inside.piece.Leaf(inside.leaf);
            face.soft = l.soft;
            face.tone = (byte)(l.tone >> 2);
        }
        if (inside.side == RockSide.Heap)
        {
            n = of.HeapSlope(hit.x, hit.z, way, out var stone, out bool old);
            if (of.feet)
            {
                face.fresh = of.scars.Heaped(hit.x, hit.z);
                return;
            }
            face.tone = stone.tone;
            bool tumbled = of.Tumbled(hit.x, hit.z);
            face.young = (byte)(old || of.stoned && !tumbled ? 0 : 1 + (stone.stone & 3));
            face.grit = of.stoned && !tumbled && n.y > (of.Faced ? GritBanks : GritLies);
            face.stone = of.stoned && !face.grit;
            face.fresh = of.scars.Heaped(hit.x, hit.z);
            return;
        }
        if (outside.bite > 0) face.scar = face.fresh = true;
        if (outside.bite > 0 && !broke && outside.scar.Smooth)
        {
            n = of.ShellSlope(outside.scar, hit, seen);
            return;
        }
        if (outside.bite > 0 && !broke && (inside.piece == null || outside.piece == null))
        {
            var into = of.Inward(Mathf.RoundToInt(hit.x * BrokenCliffs.Unit), Mathf.RoundToInt(hit.y * BrokenCliffs.Unit), Mathf.RoundToInt(hit.z * BrokenCliffs.Unit), seen);
            n = inside.block == outside.block ? -into : outside.scar.Between(inside.block, outside.block, air - rock);
            return;
        }
        if (of.layers != null && of.layers.page.turfToTheRim && !broke && inside.side != RockSide.Heap)
        {
            bool eaten = outside.layered || outside.bite > 0;
            if (eaten) face.side = RockSide.Wall;
            else
            {
                n = of.DrawnSlope(hit.x, hit.z);
                face.side = RockSide.Ground;
                return;
            }
        }
        if (inside.layered)
        {
            var part = inside.here.Part;
            face.soft = part == LayerPart.Soft && (of.layers.masses == null || inside.here.soft > 0f);
            face.column = part == LayerPart.Stone && of.Columned;
            face.tone = (byte)(hit.y > of.Ground(hit.x, hit.z) - RimDeep && !of.layers.page.turfToTheRim ? 7 : 0);
            face.scar = broke;
            n = broke && !parted ? way : outside.layered ? of.LayerSlope(inside, outside, hit, air - rock, of.Ground(hit.x, hit.z), sr, seen) : of.DrawnSlope(hit.x, hit.z);
            return;
        }
        if (outside.layered)
        {
            n = -of.Inward(Mathf.RoundToInt(hit.x * BrokenCliffs.Unit), Mathf.RoundToInt(hit.y * BrokenCliffs.Unit), Mathf.RoundToInt(hit.z * BrokenCliffs.Unit), seen);
            return;
        }
        if (outside.piece == null)
        {
            n = of.DrawnSlope(hit.x, hit.z);
            return;
        }
        if (inside.piece == null)
        {
            n = Vector3.zero;
            return;
        }
        if (broke)
        {
            face.scar = true;
            face.young = 3;
            face.column = inside.drum.high > 0;
            if (!parted)
            {
                n = way;
                return;
            }
        }
        ref readonly var gone = ref outside.piece.Leaf(outside.leaf);
        if (gone.gone)
        {
            face.scar = true;
            face.young = gone.young;
        }
        if (outside.piece.cut == WallCut.Shells)
        {
            n = Vector3.zero;
            return;
        }
        if (inside.drum.high > 0 && outside.drum.high > 0)
        {
            face.tone = inside.drum.Tone;
            face.column = true;
            if (inside.drum.OneColumn(outside.drum)) n = way;
            else n = new Vector3(outside.drum.x - inside.drum.x, 0f, outside.drum.z - inside.drum.z).normalized;
            return;
        }
        if (inside.cell != outside.cell)
        {
            n = Beside(inside, outside, air - rock);
            return;
        }
        int x = Mathf.RoundToInt(hit.x * BrokenCliffs.Unit), y = Mathf.RoundToInt(hit.y * BrokenCliffs.Unit), z = Mathf.RoundToInt(hit.z * BrokenCliffs.Unit);
        var inward = of.Inward(x, y, z, seen);
        if (outside.bite > 0 && !broke)
        {
            n = inside.block == outside.block ? -inward : outside.scar.Between(inside.block, outside.block, air - rock);
            return;
        }
        if (inside.leaf != outside.leaf && (broke || !BrokenCliffs.WornAway(outside, inside)) && inside.piece.Between(inside.s, inside.y, inside.deep, outside.s, outside.y, outside.deep, out var cut))
        {
            n = of.InWorld(inside, cut, inward).normalized;
            if (Vector3.Dot(n, air - rock) < 0f) n = -n;
            return;
        }
        n = of.WornSlope(inside, inward);
    }

    const float RimDeep = 1.8f, GritLies = 0.62f, GritBanks = 0.36f;

    const float TroddenBare = 0.6f;

    static bool Parted(in BrokenCliffs.Place a, in BrokenCliffs.Place b)
    {
        if (a.layered && b.layered && a.split.great.own != 0u) return !a.split.Same(b.split);
        if (a.layered && b.layered) return a.here.layer != b.here.layer || !a.joint.Same(b.joint);
        if (a.piece == null || b.piece == null) return false;
        if (a.drum.high > 0 && b.drum.high > 0) return !a.drum.OneColumn(b.drum) || a.drum.k != b.drum.k;
        return a.cell != b.cell || a.leaf != b.leaf;
    }

    static Vector3 Beside(in BrokenCliffs.Place a, in BrokenCliffs.Place b, Vector3 way)
    {
        if (a.cx == b.cx && a.cz == b.cz)
        {
            if (a.part == b.part) return way.normalized;
            var side = new Vector3(-a.oz, 0f, a.ox).normalized;
            return Vector3.Dot(side, way) < 0f ? -side : side;
        }
        var n = new Vector3(b.cx - a.cx, 0f, b.cz - a.cz).normalized;
        return Vector3.Dot(n, way) > 0f ? n : way.normalized;
    }

    static Vector3 Meet(Span<Vector3> hits, Span<Vector3> slopes, int count, Vector3 corner, float step)
    {
        var p = SkinCorner.Of(hits, slopes, count, 0.05f);
        return Vector3.Max(corner, Vector3.Min(corner + Vector3.one * step, p));
    }
}
