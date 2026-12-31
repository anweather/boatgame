using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A great city's streets laid with the material library's paving (#1769; -paved-streets), as plain sums: every street, square, quay's way and path from a door one piece of it, its flags in rows across the way that go round a bend with it, a square's in its own rows. Where pieces meet, one lies through (Wins: a square before a street, a greater street before a lesser, and never a street's end over the side of the one it runs into) and a kerb of long flags runs along its edge over the other's cut stones; the great and the side streets have that kerb on both sides, a lane only across what comes into it. Where two at different heights meet, the lesser is brought to the greater's (Meets). How old and how kept a place is comes from StreetUpkeep and passes from one piece into the next over Mingles metres. No flag lies half under a wall: a building's foot ends the paving as a street's edge does. All the stones are one map (PavingLaid) of the pieces laid side by side in the stones' own metres (Packed), so the whole city is one material; the mesh is cut into square tiles, its corners carrying the place, the light's way, the distance to the paving's edge with the far look's mean, and the place in the stones' metres with the way a row runs (Corner's fields in the order Unity lays them). Growths are the weeds in it.
public sealed partial class PavedStreets
{
    public const float Tile = 64f, Mingles = 5f, Over = CityPaving.Above, KerbWide = 0.44f, KerbOver = 0.018f, SquareOver = 0.035f, Ledge = 0.24f, Skirt = 0.62f, Sunk = -0.07f, Hidden = 0.12f, Fine = 0.5f, FineWithin = 0.8f, Coarse = 2f, WallClear = 0.27f, WallUnder = 0.16f, DoorHalf = 0.55f, Reach = 7f, EarthUnderFrom = 1.5f, ShelfEdge = 0.15f, Rooted = 0.012f, Eases = 8f, EasesLeast = 3f, Passes = 1.2f, Mouths = 1.6f, TurnsBy = 0.06f;
    public const string Flag = "-paved-streets";
    public const int KerbStones = 200, Seed = 488;
    const float Cell = 8f, EndsWithin = 1.6f;
    const int Stride = 6;

    public struct Corner
    {
        public Vector3 at, normal;
        public Vector4 lies, way;
    }

    public sealed class Cut
    {
        public Vector3 middle;
        public readonly List<Corner> corners = new();
        public readonly List<int> triangles = new();
    }

    sealed class Piece
    {
        public int order;
        public bool square, kerbed, bridge, slabbed;
        public float half, top = float.NegativeInfinity;
        public Vector2[] line, way;
        public float[] along, level;
        public List<int> rows;
        public Func<Vector2, (float age, float upkeep)> kept;
        public readonly List<Piece>[] yields = { new(), new() };
        public Vector2 from;
        public SquareShelf shelf;
        public SquareForm form;

        public float Top(Vector2 at) => form != null ? form.YAt(at) : top;

        public float Inner => form != null ? form.Within : half;

        public float Rim(Vector2 way) => shelf != null ? Mathf.Min(half, shelf.Reach(way)) : half;

        public float Length => square ? 0f : along[along.Length - 1];
        public Vector2 Side(int k) => new(way[k].y, -way[k].x);
    }

    sealed class Block
    {
        public Piece piece;
        public int x, y, wide, deep;
        public Vector2 from;
        public Vector2[] kerb, kerbWay;
        public float[] kerbAlong;
        public List<int> rows;
        public float scale = 1f;
        public bool inlaid;
        public Set[,] sets;
    }

    public static PavingSubstance PavingOf(CityPlan plan) => plan?.theme != null ? CityThemes.KitOf(plan.theme)?.paving : null;

    static readonly CityPaving.Surface[] Paves = { CityPaving.Surface.Paved, CityPaving.Surface.Trodden, CityPaving.Surface.Kerb, CityPaving.Surface.Worn, CityPaving.Surface.Smooth, CityPaving.Surface.Square, CityPaving.Surface.Path };

    public readonly StreetUpkeep upkeep;
    public readonly PavingLaid laid;
    public readonly List<Cut> cuts = new();
    public int pieces, kerbs;
    public float kerbMetres, patternMetres;

    readonly PavingLaying how;
    readonly bool partly;
    readonly Dictionary<Piece, Block> drawnOn = new();
    readonly Func<Vector2, float> ground;
    readonly List<Piece> all = new();
    readonly List<Block> blocks = new();
    readonly Dictionary<(int, int), List<(Piece piece, int from, int to)>> near = new();
    readonly Dictionary<(int, int), List<(Vector2 mid, Vector2 front, float wide, float deep)>> walls = new();
    readonly Dictionary<(int, int), Cut> tiles = new();
    Block[] owner;
    int packedWide, packedDeep;

    public int Triangles => cuts.Sum(c => c.triangles.Count) / 3;

    public PavedStreets(CityPlan plan, Func<Vector2, float> ground, IEnumerable<(Vector2 mid, Vector2 front, float wide, float deep)> buildings, IEnumerable<(Vector2 from, Vector2 to)> doors)
    {
        this.ground = ground;
        var paving = PavingOf(plan) ?? throw new ArgumentException($"the city {plan.name} has no paving of its own");
        how = paving.laying;
        upkeep = new StreetUpkeep(plan);
        foreach (var b in buildings) Walled(b);
        partly = CityFloors.Earthen(plan);
        foreach (var a in plan.areas)
            if (CityFloors.Paved(plan, a) && a.radius > 0f && (a.kind == CityYard.Square || CityJoins.IsJoint(a))) Square(a);
        foreach (var s in plan.streets)
            if (s.way.points.Count > 1 && (!partly || CityFloors.Flagged(plan, s))) Ribbon(s.way.points, Mathf.Max(0.6f, s.way.halfWidth), s.level || StreetBridges.Is(plan, s), (s.main ? 2 : StreetUpkeep.Lane(s) ? 5 : s.rank == RoadRank.Major ? 3 : 4) * 100000, !StreetUpkeep.Lane(s), upkeep.Along(s), StreetBridges.Is(plan, s));
        foreach (var e in plan.waterfront)
            if (!partly && e.door && e.kind == CityEdgeKind.Quay && e.line.Count > 1) Ribbon(e.line.Select(p => new Vector3(p.x, 0f, p.y)).ToList(), Mathf.Max(0.6f, e.half), false, 600000, false, upkeep.Quay);
        if (!partly)
            foreach (var (from, to) in doors) Ribbon(new List<Vector3> { new(from.x, 0f, from.y), new(to.x, 0f, to.y) }, DoorHalf, false, 700000, false, upkeep.Door);
        pieces = all.Count;
        Yield();
        foreach (var p in all.Where(p => p.level != null).OrderBy(p => p.order)) Meets(p);
        LowWork.For(0, all.Count, i => Rows(all[i]));
        var kerbed = new List<Block>[all.Count];
        LowWork.For(0, all.Count, i => Kerb(all[i], kerbed[i] = new List<Block>()));
        foreach (var b in kerbed.SelectMany(k => k)) Kept(b);
        Pack();
        laid = new PavingLaid(paving, Seed, new Vector2(0.01f, 0.01f), new Vector2(packedWide * how.wide - 0.01f, packedDeep * how.deep - 0.01f), Lies, share: LowWork.For);
        LowWork.For(0, blocks.Count, i => blocks[i].sets = Sets(blocks[i]));
        foreach (var b in blocks)
        {
            if (b.piece.slabbed) continue;
            Grid(b.sets);
            foreach (var ends in RunOut(b)) Grid(ends);
            if (b.kerb == null) drawnOn[b.piece] = b;
        }
        foreach (var c in tiles.Values.Where(c => c.triangles.Count > 0))
        {
            var sum = Vector3.zero;
            foreach (var k in c.corners) sum += k.at;
            c.middle = sum / c.corners.Count;
            cuts.Add(c);
        }
        tiles.Clear();
    }

    static (int, int) CellOf(Vector2 p) => (Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell));

    static void Put<T>(Dictionary<(int, int), List<T>> into, Vector2 low, Vector2 high, T what)
    {
        var (x0, y0) = CellOf(low);
        var (x1, y1) = CellOf(high);
        for (int x = x0; x <= x1; x++)
            for (int y = y0; y <= y1; y++)
            {
                if (!into.TryGetValue((x, y), out var list)) into[(x, y)] = list = new List<T>();
                list.Add(what);
            }
    }

    void Walled((Vector2 mid, Vector2 front, float wide, float deep) b)
    {
        var reach = Vector2.one * (0.5f * Mathf.Sqrt(b.wide * b.wide + b.deep * b.deep) + 1f);
        Put(walls, b.mid - reach, b.mid + reach, b);
    }

    float FromWalls(Vector2 p)
    {
        float least = 9f;
        if (walls.TryGetValue(CellOf(p), out var list))
            foreach (var b in list)
            {
                var side = new Vector2(b.front.y, -b.front.x);
                float x = Mathf.Abs(Vector2.Dot(p - b.mid, side)) - b.wide * 0.5f, z = Mathf.Abs(Vector2.Dot(p - b.mid, b.front)) - b.deep * 0.5f;
                least = Mathf.Min(least, x > 0f && z > 0f ? Mathf.Sqrt(x * x + z * z) : Mathf.Max(x, z));
            }
        return least;
    }

    void Square(CityArea a)
    {
        var front = a.front.sqrMagnitude > 1e-6f ? a.front.normalized : Vector2.up;
        var p = new Piece { square = true, slabbed = SquareFlights.Floors(a), kerbed = true, half = a.radius, top = a.top, shelf = a.shelf ?? a.form?.Shelf(), form = a.form, order = Mathf.RoundToInt(99999f - a.radius * 100f), line = new[] { a.at }, way = new[] { front }, kept = at => upkeep.Square(a, at) };
        all.Add(p);
        Put(near, a.at - Vector2.one * (a.radius + Reach), a.at + Vector2.one * (a.radius + Reach), (p, 0, 0));
    }

    void Ribbon(IReadOnlyList<Vector3> points, float half, bool level, int order, bool kerbed, Func<Vector2, (float, float)> kept, bool bridge = false)
    {
        var line = new List<Vector2> { new(points[0].x, points[0].z) };
        var high = new List<float> { points[0].y };
        for (int i = 1; i < points.Count; i++)
        {
            Vector2 a = new(points[i - 1].x, points[i - 1].z), b = new(points[i].x, points[i].z);
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Fine));
            if ((b - a).magnitude < 1e-3f) continue;
            for (int j = 1; j <= n; j++)
            {
                line.Add(Vector2.Lerp(a, b, j / (float)n));
                high.Add(Mathf.Lerp(points[i - 1].y, points[i].y, j / (float)n));
            }
        }
        if (line.Count < 2) return;
        int most = Mathf.CeilToInt(Mathf.Max(1.5f, 1.3f * half) / Fine), count = line.Count;
        var smooth = new Vector2[count];
        var levels = new float[count];
        for (int i = 0; i < count; i++)
        {
            int w = Mathf.Min(most, Mathf.Min(i, count - 1 - i));
            var sum = Vector2.zero;
            float up = 0f, share = 0f;
            bool steps = false;
            for (int j = -w; j <= w; j++)
            {
                float by = w + 1 - Mathf.Abs(j);
                sum += line[i + j] * by;
                up += high[i + j] * by;
                share += by;
                steps |= j > -w && Mathf.Abs(high[i + j] - high[i + j - 1]) > StreetGrades.StepsFrom * (line[i + j] - line[i + j - 1]).magnitude;
            }
            smooth[i] = sum / share;
            levels[i] = steps ? high[i] : up / share;
        }
        var p = new Piece { half = half, bridge = bridge, kerbed = kerbed, line = smooth, way = new Vector2[count], along = new float[count], level = level ? levels : null, kept = kept };
        for (int i = 1; i < count; i++) p.along[i] = p.along[i - 1] + (smooth[i] - smooth[i - 1]).magnitude;
        for (int i = 0; i < count; i++) p.way[i] = (smooth[Mathf.Min(i + 1, count - 1)] - smooth[Mathf.Max(i - 1, 0)]).normalized;
        p.order = order + 50000 - Mathf.Min(49000, Mathf.RoundToInt(p.Length * 20f));
        all.Add(p);
        var reach = Vector2.one * (half + Reach);
        for (int i = 1; i < count; i++) Near(Vector2.Min(smooth[i - 1], smooth[i]) - reach, Vector2.Max(smooth[i - 1], smooth[i]) + reach, p, i);
    }

    void Near(Vector2 low, Vector2 high, Piece p, int seg)
    {
        var (x0, y0) = CellOf(low);
        var (x1, y1) = CellOf(high);
        for (int x = x0; x <= x1; x++)
            for (int y = y0; y <= y1; y++)
            {
                if (!near.TryGetValue((x, y), out var list)) near[(x, y)] = list = new List<(Piece, int, int)>();
                int last = list.Count - 1;
                if (last >= 0 && list[last].piece == p && list[last].to == seg - 1) list[last] = (p, list[last].from, seg);
                else list.Add((p, seg, seg));
            }
    }

    struct Hit
    {
        public Piece piece;
        public float edge, along;
    }

    [ThreadStatic] static List<Hit> hits;

    List<Hit> About(Vector2 p)
    {
        var found = hits ??= new List<Hit>();
        found.Clear();
        if (!near.TryGetValue(CellOf(p), out var list)) return found;
        foreach (var (piece, from, to) in list)
        {
            var hit = piece.square ? new Hit { piece = piece, edge = Mathf.Min(piece.half - (p - piece.line[0]).magnitude, piece.shelf != null ? -piece.shelf.Off(p) - ShelfEdge : 9f) } : Nearest(piece, from, to, p);
            if (hit.edge < -Reach) continue;
            int at = Of(found, piece);
            if (at < 0) found.Add(hit);
            else if (found[at].edge < hit.edge) found[at] = hit;
        }
        return found;
    }

    static int Of(List<Hit> found, Piece piece)
    {
        for (int k = 0; k < found.Count; k++)
            if (found[k].piece == piece) return k;
        return -1;
    }

    static Hit Nearest(Piece piece, int from, int to, Vector2 p)
    {
        int last = piece.line.Length - 1, first = Mathf.Max(from, 2), until = Mathf.Min(to, last - 1);
        var best = new Hit { piece = piece, edge = float.NegativeInfinity };
        if (from == 1) Segment(piece, 1, p, ref best);
        if (to == last && last > 1) Segment(piece, last, p, ref best);
        if (first > until) return Ended(best, p);
        float least = piece.half + Reach;
        for (int k = first; k <= until; k += Stride) least = Mathf.Min(least, (piece.line[k] - p).magnitude + 1e-3f);
        for (int k = first; k <= until;)
        {
            float off = Segment(piece, k, p, ref best);
            least = Mathf.Min(least, off);
            k += off > least ? Mathf.Max(1, (int)((off - least) / Fine)) : 1;
        }
        return Ended(best, p);
    }

    static Hit Ended(Hit h, Vector2 p)
    {
        if (h.piece == null || h.edge <= 0f) return h;
        int last = h.piece.line.Length - 1;
        float from = Vector2.Dot(p - h.piece.line[0], h.piece.way[0]), left = Vector2.Dot(h.piece.line[last] - p, h.piece.way[last]);
        if (h.along < EndsWithin && from < 0f) h.edge = Mathf.Min(h.edge, from);
        if (h.piece.Length - h.along < EndsWithin && left < 0f) h.edge = Mathf.Min(h.edge, left);
        return h;
    }

    static float Segment(Piece piece, int k, Vector2 p, ref Hit best)
    {
        Vector2 a = piece.line[k - 1], ab = piece.line[k] - a;
        float raw = Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-9f), t = Mathf.Clamp01(raw), off = (p - (a + ab * t)).magnitude, edge = piece.half - off;
        bool before = k == 1 && raw < 0f, past = k == piece.line.Length - 1 && raw > 1f;
        if (before || past)
        {
            float beyond = (before ? -raw : raw - 1f) * ab.magnitude, across = Mathf.Sqrt(Mathf.Max(0f, off * off - beyond * beyond));
            edge = across > piece.half ? -Mathf.Sqrt((across - piece.half) * (across - piece.half) + beyond * beyond) : -beyond;
        }
        if (edge > best.edge) best = new Hit { piece = piece, edge = edge, along = Mathf.Lerp(piece.along[k - 1], piece.along[k], t) };
        return off;
    }

    static bool AtEnd(in Hit h, Piece other, int end) => !h.piece.square && (end == 0 ? h.along : h.piece.Length - h.along) < 2f * (h.piece.half + (other.square ? 2f : other.half)) + 1f;

    static bool GivesWay(in Hit h, Piece to) => h.piece.yields[0].Contains(to) && AtEnd(h, to, 0) || h.piece.yields[1].Contains(to) && AtEnd(h, to, 1);

    static bool Wins(in Hit a, in Hit b)
    {
        bool mine = GivesWay(a, b.piece), theirs = GivesWay(b, a.piece);
        if (mine != theirs) return theirs;
        return a.piece.order != b.piece.order ? a.piece.order < b.piece.order : a.piece.line[0].x != b.piece.line[0].x ? a.piece.line[0].x < b.piece.line[0].x : a.piece.line[0].y < b.piece.line[0].y;
    }

    void Yield()
    {
        foreach (var p in all)
        {
            if (p.square) continue;
            YieldAt(p, 0);
            YieldAt(p, 1);
        }
    }

    void YieldAt(Piece p, int end)
    {
        foreach (var h in About(p.line[end == 0 ? 0 : p.line.Length - 1]))
        {
            if (h.piece == p || h.piece.square || h.edge < -0.3f) continue;
            if (h.along > h.piece.half + p.half && h.along < h.piece.Length - h.piece.half - p.half || h.piece.order < p.order) p.yields[end].Add(h.piece);
        }
    }

    float Under(Piece piece, Vector2 p, float along, List<Hit> found)
    {
        var mine = new Hit { piece = piece, along = along };
        float deepest = -9f;
        foreach (var h in found)
            if (h.piece != piece && h.edge > deepest && Wins(h, mine)) deepest = h.edge;
        return deepest;
    }

    static Hit Owner(List<Hit> found)
    {
        var best = new Hit { edge = -9f };
        foreach (var h in found)
            if (h.edge >= Within && (best.piece == null || Wins(h, best))) best = h;
        return best;
    }

    public PavingAt At(Vector2 p) => At(p, About(p), FromWalls(p));

    static PavingAt At(Vector2 p, List<Hit> found, float walls)
    {
        float edge = -9f, half = 1f, age = 0f, upkeep = 0f, sum = 0f;
        foreach (var h in found)
        {
            if (h.edge > edge)
            {
                edge = h.edge;
                half = Mathf.Min(h.piece.half, 5f);
            }
            float by = 1f - Mathf.Clamp01(-h.edge / Mingles);
            by *= by;
            if (by <= 0f) continue;
            var (a, u) = h.piece.kept(p);
            age += a * by;
            upkeep += u * by;
            sum += by;
        }
        edge = Mathf.Min(edge, walls - WallClear);
        return sum > 0f ? new PavingAt(edge, half, age / sum, upkeep / sum, 0.35f) : new PavingAt(edge, half, 0.7f, 0.5f, 0.35f);
    }
}
