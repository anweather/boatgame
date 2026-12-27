using System.Collections.Generic;
using UnityEngine;

// A city's streets set into the island's ground (C85, the user at the bone city: "the road should run on flat ground when they're running horizontally"): each street on land has a bed, the plan's ground (IslandShape.Height) cut down level across its width at its line's height and Shoulder beside it, never heaped (a heap's edge read as a cliff to the plots beside it), with a bank up into the hill on its high side at Bank (0.6 m a metre, so two banks meeting at a corner stay under the 0.9 that IslandShape.LandAt calls a cliff) until it meets the island's own ground, but not within PlotRoom of a plot's building or a wall's tower or turret (Keep: a bank cut up beside a steep street read as a cliff under the houses there), where the hill stands at the street's edge; on its low side the ground is left as it lies (heaped banks reached over plots and cliff tops) and only the drawn grid (Drawn) is raised to the street, play drawing its side down to the ground, the low wall; a street up a hill climbs with its line and stays level side to side. Before the beds are laid each street's climb is smoothed along it (Smooth, SmoothPasses of a quarter, a half and a quarter; its ends, its stretches on the waterfront's fills, Kept, and the island's own ways as they are), so a step where its grade could not be kept in the ground before is a steeper stretch and not a stair the ground's grid cannot follow, then each is brought to the height of the streets laid before it wherever it meets or crosses one (Meet: a point of its line within MeetWithin of another's edge and no more than MeetMost above or below it), ramped back along it at half its grade, the island's own ways and the streets on the waterfront's fills as they are, then by rank and length, so the beds of two streets that meet agree; after it none is left under the sea's line where it or the ground at its middle or either edge stood at it or over it (a lane on a neighbour's quay fill), and a stretch left steeper than its grade is counted with its steps (Dry). Where beds of two heights overlap the lower wins, so no ground stands above a street. StreetBeds holds an island's beds over a grid of Cell, applied last in IslandShape.Height; the ground's drawn grid carries them (Drawn): a grid point any of whose six triangles of the ground mesh reaches under a street (FromAround: the street's line within its half width of the hexagon they make) takes that street's height there, carried on along each piece of its line that reaches it (at most CarriedSlope a metre, and up only CarriedPast beyond the piece's end, down as far as its triangles reach: C107, Nerarin Lane's low end, where a point 2.5 m past it held 2 m down tipped its triangle 2.2 mm over the street), less DrawnUnder (the lowest, under several; never more than LineUnder under the sea's line where the ground stood at it), so no triangle under a street stands above it (a point in the sea too, under a street at the shore, but beside a walled quay, whose wall stands at the water: Banks.ByAWall) and the triangles under it lie level at its height and not on its bank. Play lays a street with a bed (CityStreet.level) level across at its line's height (CityPaving.Street). A street whose waterfront stretch drops off a terrace to the quay steeper than StairSteepest, with no more than PastTheFoot past the drop, ends at the terrace's edge with a terrace stair down (AtTheTerraceEdge, C88; not one that ends on a square's edge, which it reaches by its own steps, C114), and a plot a bed's cut leaves on a cliff is set down to its street on a plot bed of its own (SetDown, C89), the island's own way whose city street a square cut in pieces held raised with its pieces until Undo puts it back (Hold, C115), cut level under its building and PlotRoom round it and banked beyond as a street's bed; where the plan rules give a door step (C114, chalk's), a home whose ground stands more than it over the street at its door is set down so too. A city's open places (LevelPlaces) lie level at their tops (Level, LevelGround): over a place's disc the ground is cut and filled to it, over the sea too where it says so, and beyond its edge banked up or down to the hill at Bank, steeper past SteepFrom; where it has a shelf (SquareShelf) the level reaches to the shelf's own edge and the ground beyond it steps down in terraces or up in benches, for a retaining wall or a cut face to stand on (EarthworksLaid); the bank undercuts no street that runs over it, and by the quay the place slopes to the shore as it lay (OpenToTheQuay), so a boat still lands there. The drawn grid carries a place's height to every point whose triangles reach it, but for a lower street's outside it.
public sealed class StreetBeds
{
    public const float Cell = 16f, Shoulder = 0.5f, Bank = 0.6f, CutBank = 1f / SquareShelf.Lean, ShelfReaches = 16f, Deepest = 8f, PadBank = 1f, PlotRoom = 2.5f, KeptFade = 6f;
    public const float CarriedSlope = 1f, CarriedPast = 4f, DrawnUnder = 0.05f, LineUnder = 0.09f;
    public const float Reach = Shoulder + Deepest / Bank + 2f;
    readonly List<StreetBed> all = new();
    internal readonly List<CityEdge> taken = new();
    internal readonly List<int> takenAt = new();
    internal readonly List<CitySign> signs = new();
    internal readonly List<Vector2> signsAt = new();
    internal readonly List<(int index, Vector2 at)> landingsAt = new();
    readonly List<LevelGround> levels = new();
    readonly Dictionary<long, List<LevelGround>> levelCells = new();
    internal readonly List<(CityThing thing, Vector2 at)> thingsAt = new();
    internal float line = float.NegativeInfinity;
    readonly Dictionary<long, List<(StreetBed bed, int segment)>> cells = new();
    readonly List<StairBed> stairs = new();

    public int Count => all.Count + levels.Count;

    public IReadOnlyList<StreetBed> All => all;

    public IReadOnlyList<StairBed> Stairs => stairs;

    public void AddStair(StairBed b) => stairs.Add(b);

    public void ClearStairs() => stairs.Clear();

    static long Key(int i, int j) => ((long)i << 32) ^ (uint)j;

    static long Key(Vector2 p) => Key(Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell));

    public void Add(StreetBed b)
    {
        all.Add(b);
        for (int k = 0; k < b.Segments; k++)
        {
            b.Bounds(k, out var low, out var high);
            for (int j = Mathf.FloorToInt(low.y / Cell); j <= Mathf.FloorToInt(high.y / Cell); j++)
                for (int i = Mathf.FloorToInt(low.x / Cell); i <= Mathf.FloorToInt(high.x / Cell); i++)
                {
                    long key = Key(i, j);
                    if (!cells.TryGetValue(key, out var list)) cells[key] = list = new List<(StreetBed, int)>();
                    list.Add((b, k));
                }
        }
    }

    public StreetBed Carry(CityStreet s, List<Vector3> on)
    {
        var b = new StreetBed { half = s.way.halfWidth, street = s, steps = 0, carried = true };
        b.path.Add(s.way.points[s.way.points.Count - 1]);
        b.path.AddRange(on);
        b.before.AddRange(b.path);
        Add(b);
        return b;
    }

    public void Uncarry(StreetBed b)
    {
        all.Remove(b);
        foreach (var list in cells.Values) list.RemoveAll(e => e.bed == b);
    }

    public void Moved(CityThing thing)
    {
        if (!thingsAt.Exists(e => e.thing == thing)) thingsAt.Add((thing, thing.at));
    }

    readonly Dictionary<long, List<(Vector2 at, Vector2 front, float across, float deep)>> kept = new();

    public void Keep(Vector2 at, Vector2 front, float width, float depth)
    {
        var f = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        float across = width * 0.5f + PlotRoom, deep = depth * 0.5f + PlotRoom, r = across + deep;
        for (int j = Mathf.FloorToInt((at.y - r) / Cell); j <= Mathf.FloorToInt((at.y + r) / Cell); j++)
            for (int i = Mathf.FloorToInt((at.x - r) / Cell); i <= Mathf.FloorToInt((at.x + r) / Cell); i++)
            {
                long key = Key(i, j);
                if (!kept.TryGetValue(key, out var list)) kept[key] = list = new List<(Vector2, Vector2, float, float)>();
                list.Add((at, f, across, deep));
            }
    }

    public bool Kept(Vector2 p)
    {
        if (!kept.TryGetValue(Key(p), out var list)) return false;
        foreach (var (at, f, across, deep) in list)
        {
            var d = p - at;
            if (Mathf.Abs(Vector2.Dot(d, f)) <= deep && Mathf.Abs(d.x * f.y - d.y * f.x) <= across) return true;
        }
        return false;
    }

    readonly Dictionary<long, List<(Vector2 at, Vector2 front, float across, float deep, float y, bool fills)>> plotBeds = new();

    public int PlotBeds { get; private set; }

    public void Level(Vector2 at, float radius, float y, bool fillsTheSea, bool small = false, SquareShelf shelf = null)
    {
        var l = new LevelGround { at = at, radius = radius, y = y, fillsTheSea = fillsTheSea, small = small, shelf = shelf };
        levels.Add(l);
        float r = shelf != null ? shelf.widest + SquareShelf.Beyond : radius + LevelGround.BankReach;
        for (int j = Mathf.FloorToInt((at.y - r) / Cell); j <= Mathf.FloorToInt((at.y + r) / Cell); j++)
            for (int i = Mathf.FloorToInt((at.x - r) / Cell); i <= Mathf.FloorToInt((at.x + r) / Cell); i++)
            {
                long key = Key(i, j);
                if (!levelCells.TryGetValue(key, out var list)) levelCells[key] = list = new List<LevelGround>();
                list.Add(l);
            }
    }

    List<LevelGround> LevelsAbout(Vector2 p) => levels.Count > 0 && levelCells.TryGetValue(Key(p), out var list) && !OnTheSlip(p) ? list : null;

    static LevelGround On(List<LevelGround> about, Vector2 p)
    {
        LevelGround by = null;
        if (about != null)
            foreach (var l in about)
            {
                float off = l.Off(p);
                if (off <= 0f) return l;
                if (off <= Shoulder && !l.small && l.shelf == null && by == null) by = l;
            }
        return by;
    }

    readonly List<(Vector2 at, float round)> keptOff = new();

    public void KeepOff(Vector2 at, float round) => keptOff.Add((at, round));

    bool Fills(LevelGround l, Vector2 p) => l.fillsTheSea && (p - l.at).magnitude <= l.radius && OffWhatIsKept(p) >= 1f;

    Vector2 quay;
    float quayRound = -1f;

    public void OpenToTheQuay(Vector2 at, float round)
    {
        KeepOff(at, round);
        (quay, quayRound) = (at, round);
    }

    float ToTheQuay(Vector2 p, float h, float y) => quayRound < 0f ? y : Mathf.Lerp(h, y, ((p - quay).magnitude - quayRound) / KeptFade);

    float OffWhatIsKept(Vector2 p)
    {
        float share = 1f;
        foreach (var (at, round) in keptOff) share = Mathf.Min(share, Mathf.Clamp01(((p - at).magnitude - round) / KeptFade));
        return share;
    }

    public bool Works(Vector2 low, float across, out bool shelf)
    {
        shelf = false;
        var mid = low + new Vector2(across, across) * 0.5f;
        if (levelCells.TryGetValue(Key(mid), out var about))
            foreach (var l in about)
                if (l.shelf != null && l.shelf.Off(mid) is > -8f and <= 26f) return shelf = true;
        if (!cells.TryGetValue(Key(mid), out var list)) return false;
        foreach (var (bed, k) in list)
        {
            bed.Nearest(k, mid, out float off, out _);
            if (Mathf.Abs(off) <= across) return true;
        }
        return false;
    }

    public bool NearALevel(Vector2 p, float within)
    {
        if (levels.Count > 0 && levelCells.TryGetValue(Key(p), out var list))
            foreach (var l in list)
                if (l.Off(p) <= Mathf.Min(within, LevelGround.BankReach)) return true;
        return false;
    }

    public void LandingGone(int index)
    {
        landingsAt.RemoveAll(l => l.index == index);
        for (int k = 0; k < landingsAt.Count; k++)
            if (landingsAt[k].index > index) landingsAt[k] = (landingsAt[k].index - 1, landingsAt[k].at);
    }

    public void MoveSign(CitySign g, Vector2 to)
    {
        signs.Add(g);
        signsAt.Add(g.at);
        g.at = to;
    }

    public void SetDown(Vector2 at, Vector2 front, float width, float depth, float y, bool fills = false)
    {
        y = Mathf.Max(y, line);
        var f = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        float across = width * 0.5f + PlotRoom, deep = depth * 0.5f + PlotRoom, r = across + deep + Reach;
        for (int j = Mathf.FloorToInt((at.y - r) / Cell); j <= Mathf.FloorToInt((at.y + r) / Cell); j++)
            for (int i = Mathf.FloorToInt((at.x - r) / Cell); i <= Mathf.FloorToInt((at.x + r) / Cell); i++)
            {
                long key = Key(i, j);
                if (!plotBeds.TryGetValue(key, out var list)) plotBeds[key] = list = new List<(Vector2, Vector2, float, float, float, bool)>();
                list.Add((at, f, across, deep, y, fills));
            }
        PlotBeds++;
    }

    public void Clear()
    {
        all.Clear();
        cells.Clear();
        kept.Clear();
        levels.Clear();
        levelCells.Clear();
        keptOff.Clear();
        quayRound = -1f;
        plotBeds.Clear();
        PlotBeds = 0;
        taken.Clear();
        takenAt.Clear();
        signs.Clear();
        signsAt.Clear();
        landingsAt.Clear();
        thingsAt.Clear();
        stairs.Clear();
        line = float.NegativeInfinity;
        slipHalf = -1f;
    }

    Vector2 slipHead, slipFoot;
    float slipHalf = -1f;

    public void HoldSlip(CitySlip slip)
    {
        if (slip == null || slip.afloat || slip.yard == null) return;
        slipHead = slip.head;
        slipFoot = slip.foot;
        slipHalf = slip.yard.width * 0.5f;
    }

    public bool OnTheSlip(Vector2 p) => slipHalf >= 0f && ToSegment(p, slipHead, slipFoot) <= slipHalf;

    public float Apply(Vector2 p, float h) => Shaped(p, h);

    public float Drawn(Vector2 p, float h, float grid, bool byAWall = false)
    {
        float drawn = Streets(p, h, grid, byAWall);
        if (stairs.Count == 0 || (h <= 0f && byAWall)) return drawn;
        foreach (var b in stairs)
            if (b.Reaches(p, grid)) drawn = Mathf.Min(drawn, b.Cut(p));
        return drawn;
    }

    float Streets(Vector2 p, float h, float grid, bool byAWall)
    {
        var about = LevelsAbout(p);
        var level = On(about, p);
        if (level != null && !level.small && (h > 0f || Fills(level, p))) return ToTheQuay(p, h, level.y - DrawnUnder);
        if (h <= 0f && byAWall) return h;
        LevelGround by = null;
        if (about != null)
            foreach (var l in about)
                if (l.shelf == null && (h > 0f || Fills(l, p)) && l.Off(p) < grid * 1.5f && FromAround(p, grid, l.at, l.at) <= l.radius && (by == null || l.Off(p) < by.Off(p))) by = l;
        if (!cells.TryGetValue(Key(p), out var list)) return by != null ? by.y - DrawnUnder : h <= 0f ? h : Shaped(p, h);
        float top = float.MaxValue;
        foreach (var (b, k) in list)
        {
            var a3 = b.path[Mathf.Min(k, b.path.Count - 1)];
            var b3 = b.path[Mathf.Min(k + 1, b.path.Count - 1)];
            var a = new Vector2(a3.x, a3.z);
            var ab = new Vector2(b3.x, b3.z) - a;
            if (FromAround(p, grid, a, a + ab) > b.half) continue;
            float t = Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f), on = Mathf.Clamp01(t), run = ab.magnitude;
            float slope = Mathf.Clamp((b3.y - a3.y) / Mathf.Max(run, 1e-3f), -CarriedSlope, CarriedSlope);
            float past = (t - on) * run, carried = slope * past;
            if (carried > 0f) carried = slope * Mathf.Clamp(past, -CarriedPast, CarriedPast);
            top = Mathf.Min(top, Mathf.Lerp(a3.y, b3.y, on) + carried);
            if (k == 0) top = Mathf.Min(top, HeldAtItsFoot(p, grid, b, b3, a3));
            if (k == b.Segments - 1) top = Mathf.Min(top, HeldAtItsFoot(p, grid, b, a3, b3));
        }
        if (by != null) top = Mathf.Min(top, by.small ? by.y - DrawnUnder : by.y);
        if (top < float.MaxValue) return Mathf.Max(top - DrawnUnder, Mathf.Min(h, line) - LineUnder);
        return h <= 0f ? h : Shaped(p, h);
    }

    float HeldAtItsFoot(Vector2 p, float grid, StreetBed b, Vector3 inner, Vector3 end)
    {
        var e = new Vector2(end.x, end.z);
        float run = new Vector2(inner.x - end.x, inner.z - end.z).magnitude, fall = (inner.y - end.y) / Mathf.Max(run, 1e-3f);
        if (fall <= 0f || end.y - Mathf.Min(fall, CarriedSlope) * grid >= line - LineUnder || FromAround(p, grid, e, e) > b.half) return float.MaxValue;
        return end.y;
    }

    static readonly Vector2[] Around = { new(1f, 0f), new(0f, 1f), new(-1f, 1f), new(-1f, 0f), new(0f, -1f), new(1f, -1f) };

    public static float FromAround(Vector2 p, float grid, Vector2 a, Vector2 b)
    {
        if (InAround(p, grid, a) || InAround(p, grid, b)) return 0f;
        float best = float.MaxValue;
        for (int k = 0; k < Around.Length; k++)
        {
            var c = p + Around[k] * grid;
            var d = p + Around[(k + 1) % Around.Length] * grid;
            if (Cross(a, b, c, d)) return 0f;
            best = Mathf.Min(best, Mathf.Min(Mathf.Min(ToSegment(a, c, d), ToSegment(b, c, d)), Mathf.Min(ToSegment(c, a, b), ToSegment(d, a, b))));
        }
        return best;
    }

    static bool InAround(Vector2 p, float grid, Vector2 q)
    {
        for (int k = 0; k < Around.Length; k++)
        {
            var c = p + Around[k] * grid;
            var d = p + Around[(k + 1) % Around.Length] * grid;
            if ((d.x - c.x) * (q.y - c.y) - (d.y - c.y) * (q.x - c.x) < 0f) return false;
        }
        return true;
    }

    static float Side(Vector2 a, Vector2 b, Vector2 q) => (b.x - a.x) * (q.y - a.y) - (b.y - a.y) * (q.x - a.x);

    static bool Cross(Vector2 a, Vector2 b, Vector2 c, Vector2 d) => Side(a, b, c) * Side(a, b, d) < 0f && Side(c, d, a) * Side(c, d, b) < 0f;

    static float ToSegment(Vector2 q, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(q - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
        return (a + ab * t - q).magnitude;
    }

    float Shaped(Vector2 p, float h)
    {
        if (Count == 0) return h;
        var about = LevelsAbout(p);
        var level = On(about, p);
        if (level != null && !level.small && (h > 0f || Fills(level, p))) return ToTheQuay(p, h, level.y);
        if (h <= 0f) return h;
        float natural = h;
        if (level != null) natural = h = level.y;
        else if (about != null && LevelGround.Round(about, p, h) is var round && round != h) h = Mathf.Lerp(natural, round, OffWhatIsKept(p));
        bool worked = about != null && LevelGround.ByAShelf(about, p);
        float side = worked ? CutBank : Bank, drop = worked ? CutBank : 1f;
        bool streets = cells.TryGetValue(Key(p), out var list), plots = plotBeds.TryGetValue(Key(p), out var under);
        if (!streets && !plots) return h;
        if (streets && h < natural)
            foreach (var (bed, k) in list)
            {
                bed.Nearest(k, p, out float off, out float y);
                h = Mathf.Max(h, Mathf.Min(natural, y - Mathf.Max(0f, off - Shoulder) * drop));
            }
        bool plot = kept.Count > 0 && Kept(p);
        float hi = float.MaxValue, on = float.MaxValue, nearest = float.MaxValue, height = 0f;
        StreetBed was = null;
        if (streets)
            foreach (var (bed, k) in list)
            {
                if (bed != was)
                {
                    if (nearest <= Shoulder) on = Mathf.Min(on, height);
                    was = bed;
                    nearest = float.MaxValue;
                }
                bed.Nearest(k, p, out float off, out float y);
                if (off < nearest) { nearest = off; height = y; }
                if (off - Shoulder > Deepest / Bank) continue;
                float bank = Mathf.Max(0f, off - Shoulder) * side;
                if (!plot) hi = Mathf.Min(hi, y + bank);
            }
        if (nearest <= Shoulder) on = Mathf.Min(on, height);
        bool onStreet = on < float.MaxValue;
        if (plots)
            foreach (var (at, f, across, deep, y, fills) in under)
            {
                var d = p - at;
                float u = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, f)) - deep), v = Mathf.Max(0f, Mathf.Abs(d.x * f.y - d.y * f.x) - across);
                float off = Mathf.Sqrt(u * u + v * v);
                if (fills && !onStreet) h = Mathf.Max(h, y - off * PadBank);
                if (off <= 0f) { on = Mathf.Min(on, y); continue; }
                float bank = off * Bank;
                if (bank <= Deepest && !plot) hi = Mathf.Min(hi, y + bank);
            }
        return Mathf.Min(h, Mathf.Min(hi, on));
    }

    internal readonly List<(Way way, List<Vector3> before)> held = new();

    public void Hold(Way way, List<Vector3> before)
    {
        if (!held.Exists(h => h.way == way)) held.Add((way, before));
    }
}
