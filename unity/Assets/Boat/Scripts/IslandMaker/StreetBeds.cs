using System.Collections.Generic;
using UnityEngine;

// A city's streets set into the island's ground (C85, the user at the bone city: "the road should run on flat ground when they're running horizontally"): each street on land has a bed, the plan's ground (IslandShape.Height) cut down level across its width at its line's height and Shoulder beside it, never heaped (a heap's edge read as a cliff to the plots beside it), with a bank up into the hill on its high side at Bank (0.6 m a metre, so two banks meeting at a corner stay under the 0.9 that IslandShape.LandAt calls a cliff) until it meets the island's own ground, but not within PlotRoom of a plot's building or a wall's tower or turret (Keep: a bank cut up beside a steep street read as a cliff under the houses there), where the hill stands at the street's edge; on its low side the ground is left as it lies (heaped banks reached over plots and cliff tops) and only the drawn grid (Drawn) is raised to the street, play drawing its side down to the ground, the low wall; a street up a hill climbs with its line and stays level side to side. Before the beds are laid each street's climb is smoothed along it (Smooth, SmoothPasses of a quarter, a half and a quarter; its ends, its stretches on the waterfront's fills, Kept, and the island's own ways as they are), so a step where its grade could not be kept in the ground before is a steeper stretch and not a stair the ground's grid cannot follow, then each is brought to the height of the streets laid before it wherever it meets or crosses one (Meet: a point of its line within MeetWithin of another's edge and no more than MeetMost above or below it), ramped back along it at half its grade, the island's own ways and the streets on the waterfront's fills as they are, then by rank and length, so the beds of two streets that meet agree; after it none is left under the sea's line where it or the ground at its middle or either edge stood at it or over it (a lane on a neighbour's quay fill), and a stretch left steeper than its grade is counted with its steps (Dry). Where beds of two heights overlap the lower wins, so no ground stands above a street. StreetBeds holds an island's beds over a grid of Cell, applied last in IslandShape.Height; the ground's drawn grid carries them (Drawn): a grid point any of whose six triangles of the ground mesh reaches under a street (FromAround: the street's line within its half width of the hexagon they make) takes that street's height there, carried on along each piece of its line that reaches it (at most CarriedSlope a metre, and up only CarriedPast beyond the piece's end, down as far as its triangles reach: C107, Nerarin Lane's low end, where a point 2.5 m past it held 2 m down tipped its triangle 2.2 mm over the street), less DrawnUnder (the lowest, under several; never more than LineUnder under the sea's line where the ground stood at it), so no triangle under a street stands above it (a point in the sea too, under a street at the shore, but beside a walled quay, whose wall stands at the water: Banks.ByAWall) and the triangles under it lie level at its height and not on its bank. Play lays a street with a bed (CityStreet.level) level across at its line's height (CityPaving.Street). A street whose waterfront stretch drops off a terrace to the quay steeper than StairSteepest, with no more than PastTheFoot past the drop, ends at the terrace's edge with a terrace stair down (AtTheTerraceEdge, C88; not one that ends on a square's edge, which it reaches by its own steps, C114), and a plot a bed's cut leaves on a cliff is set down to its street on a plot bed of its own (SetDown, C89), the island's own way whose city street a square cut in pieces held raised with its pieces until Undo puts it back (Hold, C115), cut level under its building and PlotRoom round it and banked beyond as a street's bed; where the plan rules give a door step (C114, chalk's), a home whose ground stands more than it over the street at its door is set down so too. A square whose plan rules level it (squareRise, C114) is laid at its top (Top: of the heights of the streets ending on its edge and of the middle of the most of its ground that lies within squareRise of one height, the one most of those ends lie within MeetMost of, then most of its ground within squareRise of), cut and filled level over its disc wherever the ground stands within squareRise of it and farther off stepped at squareStep (Stepped), a riser between each level, no ground over the sea's line stepped under it and banked beyond its edge at Bank as far (fading to nothing at twice it), so its paving lies on one level surface (Level), but where a street lower than it banks it down, never under the city's shore line (CityShore.Line); the streets that end on its edge within MeetMost of its top are brought to it as to another street's (Meet).
public sealed class StreetBed
{
    public float half;
    public int steps;
    public bool carried;
    public CityStreet street;
    public readonly List<Vector3> path = new(), before = new();

    public int Segments => Mathf.Max(1, path.Count - 1);

    public void Nearest(int k, Vector2 p, out float off, out float y)
    {
        var a3 = path[Mathf.Min(k, path.Count - 1)];
        var b3 = path[Mathf.Min(k + 1, path.Count - 1)];
        var a = new Vector2(a3.x, a3.z);
        var ab = new Vector2(b3.x, b3.z) - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
        off = (a + ab * t - p).magnitude - half;
        y = Mathf.Lerp(a3.y, b3.y, t);
    }

    public void Bounds(int k, out Vector2 low, out Vector2 high)
    {
        var a = path[Mathf.Min(k, path.Count - 1)];
        var b = path[Mathf.Min(k + 1, path.Count - 1)];
        float r = half + StreetBeds.Reach;
        low = Vector2.Min(new Vector2(a.x, a.z), new Vector2(b.x, b.z)) - new Vector2(r, r);
        high = Vector2.Max(new Vector2(a.x, a.z), new Vector2(b.x, b.z)) + new Vector2(r, r);
    }
}

public sealed class StreetBeds
{
    public const float Cell = 16f, Shoulder = 0.5f, Bank = 0.6f, Deepest = 8f, PlotRoom = 2.5f, MeetWithin = 2f, MeetMost = 3f, MeetLeast = 0.01f, RampLeast = 6f;
    public const int SmoothPasses = 8;
    public const float StairSteepest = 0.55f, PastTheFoot = 16f, LandingOn = 0.5f, BankStairOn = 8f;
    public const float CarriedSlope = 1f, CarriedPast = 2f, DrawnUnder = 0.05f, LineUnder = 0.09f;
    public const float Reach = Shoulder + Deepest / Bank + 2f;

    readonly List<StreetBed> all = new();
    readonly List<CityEdge> taken = new();
    readonly List<int> takenAt = new();
    readonly List<CitySign> signs = new();
    readonly List<Vector2> signsAt = new();
    readonly List<(int index, Vector2 at)> landingsAt = new();
    readonly List<(Vector2 at, float radius, float y, float rise, float step, bool whole)> levels = new();
    readonly List<(CityThing thing, Vector2 at)> thingsAt = new();
    float line = float.NegativeInfinity;
    readonly Dictionary<long, List<(StreetBed bed, int segment)>> cells = new();
    readonly List<StairBed> stairs = new();

    public int Count => all.Count;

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

    readonly Dictionary<long, List<(Vector2 at, Vector2 front, float across, float deep, float y)>> plotBeds = new();

    public int PlotBeds { get; private set; }

    public void Level(Vector2 at, float radius, float y, float rise, float step, bool whole = false) => levels.Add((at, radius, y, rise, step, whole));

    public void MoveSign(CitySign g, Vector2 to)
    {
        signs.Add(g);
        signsAt.Add(g.at);
        g.at = to;
    }

    public void KeepStepped(Vector2 at)
    {
        int k = levels.FindLastIndex(l => l.at == at);
        if (k >= 0) levels[k] = (levels[k].at, levels[k].radius, levels[k].y, levels[k].rise, levels[k].step, false);
    }

    float Stepped(float h, float y, float rise, float step, bool whole)
    {
        float stepped = whole || Mathf.Abs(h - y) <= rise ? y : step > 0f ? y + Mathf.Round((h - y) / step) * step : h;
        return h >= line && stepped < line ? line : stepped;
    }

    float Levelled(Vector2 p, float h, out bool held)
    {
        float inside = OnASquare(p, h);
        held = !float.IsNaN(inside);
        if (held) return inside;
        foreach (var (at, radius, y, rise, step, _) in levels)
        {
            float off = Mathf.Max(0f, (p - at).magnitude - radius), bank = off * Bank;
            if (bank > rise) continue;
            float change = Mathf.Clamp(h, y - bank, y + bank) - h, much = Mathf.Abs(change);
            h += much <= rise ? change : change * Mathf.Max(0f, 2f - much / rise);
        }
        return h;
    }

    public void SetDown(Vector2 at, Vector2 front, float width, float depth, float y)
    {
        var f = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        float across = width * 0.5f + PlotRoom, deep = depth * 0.5f + PlotRoom, r = across + deep + Reach;
        for (int j = Mathf.FloorToInt((at.y - r) / Cell); j <= Mathf.FloorToInt((at.y + r) / Cell); j++)
            for (int i = Mathf.FloorToInt((at.x - r) / Cell); i <= Mathf.FloorToInt((at.x + r) / Cell); i++)
            {
                long key = Key(i, j);
                if (!plotBeds.TryGetValue(key, out var list)) plotBeds[key] = list = new List<(Vector2, Vector2, float, float, float)>();
                list.Add((at, f, across, deep, y));
            }
        PlotBeds++;
    }

    public void Clear()
    {
        all.Clear();
        cells.Clear();
        kept.Clear();
        levels.Clear();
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
        if (all.Count == 0 || (h <= 0f && byAWall) || !cells.TryGetValue(Key(p), out var list)) return h;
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
        if (all.Count == 0 || h <= 0f) return h;
        bool square = false, slip = OnTheSlip(p);
        if (levels.Count > 0 && !slip) h = Levelled(p, h, out square);
        bool streets = cells.TryGetValue(Key(p), out var list), plots = plotBeds.TryGetValue(Key(p), out var under);
        if (!streets && !plots) return h;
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
                float bank = Mathf.Max(0f, off - Shoulder) * Bank;
                if (bank > Deepest) continue;
                if (!plot) hi = Mathf.Min(hi, y + bank);
            }
        if (nearest <= Shoulder) on = Mathf.Min(on, height);
        if (plots)
            foreach (var (at, f, across, deep, y) in under)
            {
                var d = p - at;
                float u = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, f)) - deep), v = Mathf.Max(0f, Mathf.Abs(d.x * f.y - d.y * f.x) - across);
                float off = Mathf.Sqrt(u * u + v * v);
                if (off <= 0f) { if (!square) on = Mathf.Min(on, y); continue; }
                float bank = off * Bank;
                if (bank <= Deepest && !plot) hi = Mathf.Min(hi, y + bank);
            }
        float shaped = Mathf.Min(h, Mathf.Min(hi, on));
        if (levels.Count == 0 || slip) return shaped;
        float levelled = OnASquare(p, shaped);
        return float.IsNaN(levelled) ? shaped : Mathf.Min(levelled, Mathf.Min(hi, on));
    }

    float OnASquare(Vector2 p, float h)
    {
        foreach (var (at, radius, y, rise, step, whole) in levels)
            if ((p - at).sqrMagnitude <= radius * radius) return Stepped(h, y, rise, step, whole);
        return float.NaN;
    }

    public static bool Beds(CityPlan plan, CityStreet s) => !plan.theme.afloat && s.kind != CityStreetKind.Bridge && s.kind != CityStreetKind.Walkway && s.way.points.Count > 1;

    public static void Lay(IslandShape shape, CityPlan plan)
    {
        shape.beds.Clear();
        shape.beds.HoldSlip(plan.slip);
        foreach (var s in plan.streets) s.level = false;
        if (plan.theme.afloat) return;
        var bedded = plan.streets.FindAll(s => Beds(plan, s));
        var before = bedded.ConvertAll(s => new List<Vector3>(s.way.points));
        plan.stairs.Clear();
        plan.cutBack.Clear();
        foreach (var s in bedded)
            if (!s.island) AtTheTerraceEdge(plan, s, shape.beds);
        foreach (var t in plan.bankStairs)
        {
            var s = bedded.Find(b => !b.island && !plan.stairs.Exists(x => x.street == b) && BankStairAt(b, t.top));
            if (s != null) plan.stairs.Add(new CityStair { street = s, top = s.way.points[s.way.points.Count - 1], foot = t.foot });
        }
        foreach (var s in bedded)
            if (!s.island) Smooth(s.way.points, SmoothPasses, Kept(plan, s));
        plan.levelled = 0;
        SquareStairs.TakeUp(plan);
        var refused = plan.squareStairs?.refused;
        plan.squareStairs = plan.Rules.squareRise > 0f ? new SquareStairs.Said() : null;
        if (refused != null) plan.squareStairs?.refused.AddRange(refused);
        if (plan.Rules.squareRise > 0f)
            foreach (var a in plan.areas.ToArray())
                if (CitySquares.IsSquare(a))
                {
                    a.top = Mathf.Max(Top(shape, plan, a, bedded), CityShore.Line(shape, plan));
                    shape.beds.Level(a.at, a.radius, a.top, plan.Rules.squareRise, plan.Rules.squareStep, true);
                    a.whole = SquareStairs.Lay(shape, plan, a, bedded, plan.squareStairs);
                    if (!a.whole) shape.beds.KeepStepped(a.at);
                    plan.levelled++;
                }
        Meet(plan, bedded);
        float line = CityShore.Line(shape, plan);
        shape.beds.line = line;
        var steps = bedded.ConvertAll(s => s.way.steps);
        for (int i = 0; i < bedded.Count; i++)
            if (!bedded[i].island) Dry(shape, bedded[i], before[i], line);
        for (int i = 0; i < bedded.Count; i++)
        {
            var s = bedded[i];
            var b = new StreetBed { half = s.way.halfWidth, street = s, steps = steps[i] };
            b.path.AddRange(s.way.points);
            b.before.AddRange(before[i]);
            shape.beds.Add(b);
            s.level = true;
        }
        foreach (var p in plan.plots) shape.beds.Keep(p.Building, p.front, p.BuildingWidth, p.BuildingDepth);
        if (plan.wall == null) return;
        foreach (var t in plan.wall.towers) shape.beds.Keep(t.at, t.facing, t.wide, t.wide);
        foreach (var t in plan.wall.turrets) shape.beds.Keep(t.at, t.facing, t.wide, t.wide);
    }

    static bool BankStairAt(CityStreet s, Vector3 top)
    {
        var end = s.way.points[s.way.points.Count - 1];
        return new Vector2(end.x - top.x, end.z - top.z).magnitude <= BankStairOn && Mathf.Abs(end.y - top.y) <= MeetMost;
    }

    static float Top(IslandShape shape, CityPlan plan, CityArea a, List<CityStreet> streets)
    {
        var ends = new List<float>();
        foreach (var s in streets)
            foreach (var pt in new[] { s.way.points[0], s.way.points[s.way.points.Count - 1] })
                if (Mathf.Abs((new Vector2(pt.x, pt.z) - a.at).magnitude - a.radius) <= MeetWithin) ends.Add(pt.y);
        var ground = new List<float>();
        float rise = plan.Rules.squareRise, step = CitySquares.SpreadEvery;
        for (float z = -a.radius; z <= a.radius + 1e-3f; z += step)
            for (float x = -a.radius; x <= a.radius + 1e-3f; x += step)
                if (x * x + z * z <= a.radius * a.radius) ground.Add(shape.Height(a.at + new Vector2(x, z)));
        var tops = new List<float>(ends) { CitySquares.Level(shape.Height, a.at, a.radius, rise) };
        float best = tops[tops.Count - 1];
        int bestScore = -1;
        foreach (float y in tops)
        {
            int met = ends.FindAll(e => Mathf.Abs(e - y) <= MeetMost).Count, on = ground.FindAll(g => Mathf.Abs(g - y) <= rise).Count;
            int score = met * ground.Count + on;
            if (score > bestScore) (best, bestScore) = (y, score);
        }
        return best;
    }

    static void Dry(IslandShape shape, CityStreet s, List<Vector3> before, float line)
    {
        var pts = s.way.points;
        for (int k = 0; k < pts.Count; k++)
        {
            var at = new Vector2(pts[k].x, pts[k].z);
            var dir = new Vector2(pts[Mathf.Min(k + 1, pts.Count - 1)].x - pts[Mathf.Max(k - 1, 0)].x, pts[Mathf.Min(k + 1, pts.Count - 1)].z - pts[Mathf.Max(k - 1, 0)].z);
            var side = dir.sqrMagnitude > 1e-6f ? new Vector2(dir.y, -dir.x).normalized * s.way.halfWidth : Vector2.zero;
            float stood = Mathf.Max(before[k].y, Mathf.Max(shape.Height(at), Mathf.Max(shape.Height(at + side), shape.Height(at - side))));
            pts[k] = new Vector3(pts[k].x, Mathf.Max(pts[k].y, Mathf.Min(stood, line)), pts[k].z);
        }
        int over = 0;
        for (int k = 1; k < pts.Count; k++)
        {
            float run = new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
            if (run > 1e-3f && Mathf.Abs(pts[k].y - pts[k - 1].y) / run > s.way.grade + 1e-3f) over++;
        }
        s.way.steps = Mathf.Max(s.way.steps, (over + 1) / 2);
    }

    readonly List<(Way way, List<Vector3> before)> held = new();

    public void Hold(Way way, List<Vector3> before)
    {
        if (!held.Exists(h => h.way == way)) held.Add((way, before));
    }

    public static void Undo(IslandShape shape, CityPlan plan = null)
    {
        foreach (var (way, before) in shape.beds.held)
        {
            way.points.Clear();
            way.points.AddRange(before);
            way.Seal();
        }
        shape.beds.held.Clear();
        foreach (var b in shape.beds.All)
        {
            if (b.carried) continue;
            b.street.way.points.Clear();
            b.street.way.points.AddRange(b.before);
            b.street.way.steps = b.steps;
            b.street.level = false;
        }
        if (plan != null)
        {
            for (int k = 0; k < shape.beds.taken.Count; k++) plan.waterfront.Insert(Mathf.Min(shape.beds.takenAt[k], plan.waterfront.Count), shape.beds.taken[k]);
            for (int k = shape.beds.signs.Count - 1; k >= 0; k--) shape.beds.signs[k].at = shape.beds.signsAt[k];
            for (int k = shape.beds.landingsAt.Count - 1; k >= 0; k--) plan.quayLandings[shape.beds.landingsAt[k].index] = shape.beds.landingsAt[k].at;
            for (int k = shape.beds.thingsAt.Count - 1; k >= 0; k--) shape.beds.thingsAt[k].thing.at = shape.beds.thingsAt[k].at;
            plan.stairs.Clear();
            plan.cutBack.Clear();
            SquareStairs.TakeUp(plan);
        }
        shape.beds.Clear();
    }

    static bool Steep(List<Vector3> pts, int k)
    {
        float run = new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
        return Mathf.Abs(pts[k].y - pts[k - 1].y) > StairSteepest * Mathf.Max(run, 1e-3f);
    }

    static void AtTheTerraceEdge(CityPlan plan, CityStreet s, StreetBeds beds)
    {
        var pts = s.way.points;
        int n = pts.Count;
        var kept = Kept(plan, s);
        if (n < 3 || CitySquares.OnADisc(plan, new Vector2(pts[n - 1].x, pts[n - 1].z), LandingOn)) return;
        int foot = n - 1;
        while (foot >= 1 && !(Steep(pts, foot) && (kept[foot] || kept[foot - 1] || foot == n - 1))) foot--;
        if (foot < 1) return;
        float rest = 0f;
        for (int j = foot + 1; j < n; j++) rest += new Vector2(pts[j].x - pts[j - 1].x, pts[j].z - pts[j - 1].z).magnitude;
        if (rest > PastTheFoot) return;
        int cut = foot;
        while (cut >= 1 && Steep(pts, cut)) cut--;
        if (cut < 1 || pts[cut].y <= pts[foot].y) return;
        float length = 0f;
        for (int j = 1; j <= cut; j++) length += new Vector2(pts[j].x - pts[j - 1].x, pts[j].z - pts[j - 1].z).magnitude;
        if (plan.waterfront.Exists(e => e.street == s && e.from < length - 1e-3f && e.to > length + 1e-3f)) return;
        plan.stairs.Add(new CityStair { street = s, top = pts[cut], foot = pts[foot] });
        var end = new Vector2(pts[n - 1].x, pts[n - 1].z);
        foreach (var g in plan.signs)
            if (g.words == s.name && (g.at - end).magnitude < 0.01f)
            {
                beds.signs.Add(g);
                beds.signsAt.Add(g.at);
                g.at = new Vector2(pts[cut].x, pts[cut].z);
            }
        for (int k = 0; k < plan.quayLandings.Count; k++)
        {
            var l = plan.quayLandings[k];
            if (!OnThePart(pts, cut, l) || plan.streets.Exists(o => o != s && o.kind != CityStreetKind.Bridge && o.way.Nearest(l, out _) < LandingOn)) continue;
            beds.landingsAt.Add((k, l));
            plan.quayLandings[k] = new Vector2(pts[cut].x, pts[cut].z);
        }
        pts.RemoveRange(cut + 1, n - 1 - cut);
        for (int j = plan.waterfront.Count - 1; j >= 0; j--)
        {
            var e = plan.waterfront[j];
            if (e.street != s || e.to <= length + 1e-3f) continue;
            beds.taken.Insert(0, e);
            beds.takenAt.Insert(0, j);
            plan.waterfront.RemoveAt(j);
        }
    }

    static bool OnThePart(List<Vector3> pts, int from, Vector2 p)
    {
        if ((new Vector2(pts[from].x, pts[from].z) - p).magnitude < LandingOn) return false;
        for (int j = from + 1; j < pts.Count; j++)
        {
            var a = new Vector2(pts[j - 1].x, pts[j - 1].z);
            var ab = new Vector2(pts[j].x, pts[j].z) - a;
            float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            if ((a + ab * t - p).magnitude < LandingOn) return true;
        }
        return false;
    }

    public static bool[] Kept(CityPlan plan, CityStreet s)
    {
        var pts = s.way.points;
        var kept = new bool[pts.Count];
        float along = 0f;
        for (int k = 0; k < pts.Count; k++)
        {
            if (k > 0) along += new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
            foreach (var e in plan.waterfront)
                if (e.street == s && along >= e.from - 1e-3f && along <= e.to + 1e-3f) kept[k] = true;
        }
        return kept;
    }

    public static void Smooth(List<Vector3> pts, int passes, bool[] kept = null)
    {
        int n = pts.Count;
        if (n < 3) return;
        var y = new float[n];
        for (int k = 0; k < n; k++) y[k] = pts[k].y;
        for (int pass = 0; pass < passes; pass++)
        {
            var s = (float[])y.Clone();
            for (int k = 1; k < n - 1; k++)
                if (kept == null || !kept[k]) s[k] = (y[k - 1] + 2f * y[k] + y[k + 1]) * 0.25f;
            y = s;
        }
        for (int k = 0; k < n; k++) pts[k] = new Vector3(pts[k].x, y[k], pts[k].z);
    }

    public static bool Held(CityPlan plan, CityStreet s) => s.island || plan.waterfront.Exists(e => e.street == s);

    public static int Meet(CityPlan plan, List<CityStreet> streets)
    {
        var order = new List<CityStreet>(streets);
        var index = new Dictionary<CityStreet, int>();
        for (int k = 0; k < streets.Count; k++) index[streets[k]] = k;
        order.Sort((a, b) =>
        {
            int ha = Held(plan, a) ? 0 : 1, hb = Held(plan, b) ? 0 : 1;
            if (ha != hb) return ha.CompareTo(hb);
            if (a.rank != b.rank) return a.rank.CompareTo(b.rank);
            int c = b.Length.CompareTo(a.Length);
            return c != 0 ? c : index[a].CompareTo(index[b]);
        });
        var set = new List<CityStreet>();
        int moved = 0;
        foreach (var s in order)
        {
            if (!Held(plan, s) && !SquareStairs.Holds(plan, s) && Ramp(s, set, plan)) moved++;
            set.Add(s);
        }
        return moved;
    }

    static float Met(List<CityStreet> set, CityStreet s, Vector3 at, CityPlan plan)
    {
        var e = new Vector2(at.x, at.z);
        float best = float.MaxValue, height = float.NaN;
        foreach (var a in plan.areas)
        {
            if (!CitySquares.IsSquare(a) || float.IsNegativeInfinity(a.top)) continue;
            float d = (e - a.at).magnitude - a.radius;
            if (d > MeetWithin || d >= best || Mathf.Abs(a.top - at.y) > MeetMost) continue;
            best = d;
            height = a.top;
        }

        foreach (var o in set)
        {
            if (o == s || !o.way.Near(e)) continue;
            float d = o.way.Nearest(e, out float y) - o.way.halfWidth;
            if (d > MeetWithin || d >= best || Mathf.Abs(y - at.y) > MeetMost) continue;
            best = d;
            height = y;
        }
        return height;
    }

    static bool Ramp(CityStreet s, List<CityStreet> set, CityPlan plan)
    {
        var pts = s.way.points;
        int n = pts.Count;
        var along = new float[n];
        var want = new float[n];
        bool any = false;
        for (int k = 0; k < n; k++)
        {
            if (k > 0) along[k] = along[k - 1] + new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
            float y = Met(set, s, pts[k], plan);
            want[k] = float.IsNaN(y) ? float.NaN : y - pts[k].y;
            if (!float.IsNaN(y) && Mathf.Abs(want[k]) >= MeetLeast) any = true;
        }
        if (!any) return false;
        float grade = Mathf.Max(0.02f, s.way.grade * 0.5f);
        float Fade(float d, float metres) => d * Mathf.Max(0f, 1f - metres / Mathf.Max(RampLeast, Mathf.Abs(d) / grade));
        var shift = new float[n];
        int left = -1;
        for (int k = 0; k < n; k++)
        {
            if (!float.IsNaN(want[k])) { shift[k] = want[k]; left = k; continue; }
            int right = k + 1;
            while (right < n && float.IsNaN(want[right])) right++;
            bool hasLeft = left >= 0, hasRight = right < n;
            if (hasLeft && hasRight)
            {
                float reach = Mathf.Max(RampLeast, Mathf.Abs(want[left]) / grade) + Mathf.Max(RampLeast, Mathf.Abs(want[right]) / grade);
                if (along[right] - along[left] <= reach) shift[k] = Mathf.Lerp(want[left], want[right], (along[k] - along[left]) / Mathf.Max(1e-4f, along[right] - along[left]));
                else shift[k] = Fade(want[left], along[k] - along[left]) + Fade(want[right], along[right] - along[k]);
            }
            else if (hasLeft) shift[k] = Fade(want[left], along[k] - along[left]);
            else if (hasRight) shift[k] = Fade(want[right], along[right] - along[k]);
        }
        for (int k = 0; k < n; k++) pts[k] = new Vector3(pts[k].x, pts[k].y + shift[k], pts[k].z);
        return true;
    }
}
