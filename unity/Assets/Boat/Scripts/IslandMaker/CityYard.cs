using System.Collections.Generic;
using UnityEngine;

// A great city's ship yard reaching the water (C42): the slip is ground that runs from its head at the street (at the quay's height or over it) down into the water: the bed, where the ship lies and is built, along the yard's plot at BedGrade (steeper, to BedSteepest, where its head stands high, so the bed comes down to the quay's height), then the ways she is launched down at the grade that brings them to her draught (ShipAccess.Draft) and FootBelow at its foot, a pocket of that depth Beyond it (an EarthworkKind.Slip), and on out by water of that depth to the city's anchorage and the open sea beyond it (WayOut, over a grid of Step); where it does not, the yard's run is dredged (an EarthworkKind.Dredge cut along the water's shortest way to deep water). The plan's slip (CitySlip) says where the ship lies on it, her keel's heights, the foot's depth and the way out. The floating pontoon and the hulks' breaking yard hold her afloat: their foot is their seaward end. Squares: every city's market is laid as an open square (CityArea of kind Square), what each city's design promises (docs/design/cities/<kit>/plan.md, its Squares line). Doors: a door whose step lies under the sea's reach (CityShore) and on no quay or boardwalk opens onto a quay laid before it at the quay's height (DoorQuays: heaped earth to its street, walled where a boat floats alongside).
public sealed class CitySlip
{
    public CityPlot yard;
    public Vector2 head, foot, along, shipFrom, shipTo;
    public float headHeight, footHeight, depth, keelFrom, keelTo;
    public bool afloat, dredged;
    public readonly List<Vector2> wayOut = new();

    public bool Holds => depth >= ShipAccess.Draft - 1e-3f && wayOut.Count > 0;
}

public static class CityYard
{
    public const float Step = 4f, BedGrade = 1f / 24f, BedSteepest = 1f / 9f, WaysGrade = 1f / 8f, FootBelow = 0.3f, Beyond = 8f, DredgeHalf = 10f, DredgeBelow = 0.6f, DoorStep = 1f, DoorHalf = 2f, PlotClear = 2f, OnLand = 0.5f;
    public const string Square = "market";

    public static float FootDepth => ShipAccess.Draft + FootBelow;

    public static Vector2 Head(CityPlot p) => p.at + p.front * (p.depth * 0.5f);

    public static Vector2 Back(CityPlot p) => p.at - p.front * (p.depth * 0.5f);

    public static float Depth(IslandShape shape, Vector2 at)
    {
        float h = shape.Height(at, out _, out bool lake);
        return lake ? 0f : -h;
    }

    public static float HeadHeight(float ground) => Mathf.Max(ground, CityPlans.Freeboard);

    public static float GradeOf(float head, float bed) => Mathf.Clamp((head - CityPlans.Freeboard) / bed, BedGrade, BedSteepest);

    public static float HeadMost(float bed) => CityPlans.Freeboard + bed * BedSteepest;

    public static float Run(float head, float bed) => bed + Mathf.Max(0f, (head - bed * GradeOf(head, bed) + FootDepth) / WaysGrade);

    public static float SlopeAt(Earthwork slip, float along)
    {
        float grade = GradeOf(slip.level, slip.terrace);
        if (along <= slip.terrace) return slip.level - along * grade;
        return Mathf.Max(-slip.depth, slip.level - slip.terrace * grade - (along - slip.terrace) * WaysGrade);
    }

    public static bool Slips(CityWork w, CityPlot p)
    {
        var dir = -p.front;
        var head = Head(p);
        float ground = w.H(head, out bool lake);
        if (lake || ground < 0f || ground > HeadMost(p.depth)) return false;
        float run = Run(HeadHeight(ground), p.depth), half = p.BuildingWidth * 0.5f;
        if (w.H(head + dir * (p.depth * OnLand)) < 0f) return false;
        for (float t = 0f; t <= run + Beyond; t += CityPlans.Cell)
            foreach (float s in new[] { -1f, 0f, 1f })
            {
                var q = head + dir * t + p.Side * (s * (half - 1f));
                float h = w.H(q, out lake);
                if (lake) return false;
                if (t > p.depth && (h >= 0f || w.State(q) != CityWork.Free)) return false;
            }
        return true;
    }

    public static void KeepRun(CityWork w, CityPlot p)
    {
        if (p.type.floating || w.afloat) return;
        float run = Run(HeadHeight(w.H(Head(p))), p.depth);
        w.Mark(Back(p), Head(p) - p.front * (run + Beyond), p.BuildingWidth * 0.5f + 1f, CityWork.Kept);
    }

    public static void Undo(IslandShape shape) => shape.works.RemoveAll(x => x.kind == EarthworkKind.Slip || x.kind == EarthworkKind.Dredge);

    public static CitySlip Lay(IslandShape shape, CityPlan plan)
    {
        var yard = plan.shipyard;
        if (yard == null) return null;
        var slip = new CitySlip { yard = yard, along = -yard.front, head = Head(yard) };
        if (yard.type.floating || plan.theme.afloat)
        {
            slip.afloat = true;
            slip.foot = Back(yard);
            slip.headHeight = slip.footHeight = CityPlans.Freeboard;
        }
        else
        {
            slip.headHeight = HeadHeight(shape.Height(slip.head));
            slip.foot = slip.head + slip.along * Run(slip.headHeight, yard.depth);
            slip.footHeight = -FootDepth;
            var work = new Earthwork { kind = EarthworkKind.Slip, at = slip.head, to = slip.foot, radius = yard.width * 0.5f, level = slip.headHeight, terrace = yard.depth, depth = FootDepth, rim = Beyond };
            shape.works.Add(work);
            var recipe = KitBuildings.Make(CityThemes.KitOf(plan.theme).id, yard.type.kit, yard.BuildingWidth, yard.BuildingDepth, 1);
            float z0 = recipe.HoldsShip ? recipe.shipLo.z : yard.BuildingDepth - ShipBerth.Needs.z, z1 = recipe.HoldsShip ? recipe.shipHi.z : yard.BuildingDepth;
            slip.shipFrom = slip.head + slip.along * z0;
            slip.shipTo = slip.head + slip.along * z1;
            slip.keelFrom = SlopeAt(work, z0);
            slip.keelTo = SlopeAt(work, z1);
        }
        var way = WayOut(shape, plan, slip.foot);
        if (way.Count == 0 && !plan.theme.uncut && !plan.theme.afloat && Dredge(shape, plan, slip.foot))
        {
            slip.dredged = true;
            way = WayOut(shape, plan, slip.foot);
        }
        slip.depth = Depth(shape, slip.foot);
        slip.wayOut.AddRange(way);
        return slip;
    }

    sealed class Grid
    {
        public readonly Vector2 lo;
        public readonly int nx, ny;

        public Grid(CityPlan plan, Vector2 from, Vector2 offing)
        {
            float r = plan.radius + CityPlans.Margin;
            lo = Vector2.Min(Vector2.Min(plan.centre - new Vector2(r, r), plan.anchorage), from) - Vector2.one * 60f;
            var hi = Vector2.Max(Vector2.Max(plan.centre + new Vector2(r, r), plan.anchorage), from) + Vector2.one * 60f;
            nx = Mathf.CeilToInt((hi.x - lo.x) / Step) + 1;
            ny = Mathf.CeilToInt((hi.y - lo.y) / Step) + 1;
        }

        public int Count => nx * ny;

        public Vector2 At(int c) => lo + new Vector2(c % nx, c / nx) * Step;

        public int Of(Vector2 p)
        {
            int i = Mathf.RoundToInt((p.x - lo.x) / Step), j = Mathf.RoundToInt((p.y - lo.y) / Step);
            return i < 0 || j < 0 || i >= nx || j >= ny ? -1 : j * nx + i;
        }

        public IEnumerable<int> Round(int c)
        {
            int ci = c % nx, cj = c / nx;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    int i = ci + di, j = cj + dj;
                    if (i < 0 || j < 0 || i >= nx || j >= ny || di == 0 && dj == 0) continue;
                    yield return j * nx + i;
                }
        }

        public List<int> Search(IEnumerable<int> starts, System.Func<int, bool> through, System.Func<int, bool> done, out int end)
        {
            var parent = new int[Count];
            var seen = new bool[Count];
            var queue = new Queue<int>();
            foreach (int s in starts)
            {
                if (s < 0 || seen[s] || !through(s)) continue;
                seen[s] = true;
                parent[s] = s;
                queue.Enqueue(s);
            }
            end = -1;
            var all = new List<int>();
            while (queue.Count > 0)
            {
                int c = queue.Dequeue();
                all.Add(c);
                if (done != null && done(c))
                {
                    end = c;
                    var path = new List<int>();
                    for (int k = c; ; k = parent[k])
                    {
                        path.Add(k);
                        if (parent[k] == k) break;
                    }
                    path.Reverse();
                    return path;
                }
                foreach (int k in Round(c))
                {
                    if (seen[k] || !through(k)) continue;
                    seen[k] = true;
                    parent[k] = c;
                    queue.Enqueue(k);
                }
            }
            return all;
        }
    }

    static System.Func<int, float> Depths(IslandShape shape, Grid g)
    {
        var known = new float[g.Count];
        for (int k = 0; k < known.Length; k++) known[k] = float.NaN;
        return c =>
        {
            if (float.IsNaN(known[c])) known[c] = Depth(shape, g.At(c));
            return known[c];
        };
    }

    public static List<Vector2> WayOut(IslandShape shape, CityPlan plan, Vector2 from, float depth = ShipAccess.Draft)
    {
        var way = new List<Vector2>();
        if (Depth(shape, from) < depth - 1e-3f) return way;
        var offing = Offing(shape, plan.anchorage);
        var g = new Grid(plan, from, offing);
        var deep = Depths(shape, g);
        int start = g.Of(from);
        var starts = new List<int> { start };
        starts.AddRange(g.Round(start));
        var path = g.Search(starts, c => deep(c) >= depth - 1e-3f, c => Segment(g.At(c), plan.anchorage, offing) <= Step * 1.5f, out int end);
        if (end < 0) return way;
        way.Add(from);
        foreach (int c in path) way.Add(g.At(c));
        way.Add(plan.anchorage);
        way.Add(offing);
        return way;
    }

    static bool Dredge(IslandShape shape, CityPlan plan, Vector2 foot)
    {
        var offing = Offing(shape, plan.anchorage);
        var g = new Grid(plan, foot, offing);
        var deep = Depths(shape, g);
        var outs = new List<int>();
        for (int c = 0; c < g.Count; c++)
            if (Segment(g.At(c), plan.anchorage, offing) <= Step * 1.5f) outs.Add(c);
        var open = new HashSet<int>(g.Search(outs, c => deep(c) >= ShipAccess.Draft, null, out _));
        if (open.Count == 0) return false;
        var near = plan.plots.FindAll(p => p != plan.shipyard && (p.at - foot).magnitude < CityPlans.Margin + plan.radius);
        bool Clear(Vector2 q)
        {
            foreach (var p in near)
            {
                var d = q - p.at;
                if (Mathf.Abs(Vector2.Dot(d, p.Side)) <= p.width * 0.5f + PlotClear + DredgeHalf && Mathf.Abs(Vector2.Dot(d, p.front)) <= p.depth * 0.5f + PlotClear + DredgeHalf) return false;
            }
            return true;
        }
        int start = g.Of(foot);
        var path = g.Search(new[] { start }, c => c == start || deep(c) > 0f && Clear(g.At(c)), c => open.Contains(c), out int end);
        if (end < 0) return false;
        var line = new List<Vector2> { foot };
        foreach (int c in path) line.Add(g.At(c));
        for (int k = 1; k < line.Count; k++)
            shape.works.Add(new Earthwork { kind = EarthworkKind.Dredge, at = line[k - 1], to = line[k], radius = DredgeHalf, depth = ShipAccess.Draft + DredgeBelow });
        return true;
    }

    public static Vector2 Offing(IslandShape shape, Vector2 anchorage) => anchorage.sqrMagnitude > 1f ? anchorage.normalized * (shape.recipe.Reach + ShipAccess.Swing) : anchorage;

    public static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-4f));
        return (a + ab * t - p).magnitude;
    }

    public static int PromisedSquares(string planText)
    {
        var m = System.Text.RegularExpressions.Regex.Match(planText, @"\*\*Squares promised:\*\* (\d+)");
        return m.Success ? int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) : -1;
    }

    public static void Squares(CityPlan plan)
    {
        plan.areas.RemoveAll(a => a.kind == Square);
        plan.areas.Add(new CityArea { kind = Square, at = plan.market, radius = plan.marketRadius, top = plan.theme.afloat ? CityPlans.Freeboard : float.NegativeInfinity });
    }

    public static int SquaresLaid(CityPlan plan)
    {
        int n = 0;
        foreach (var a in plan.areas)
            if (a.kind == Square || a.kind == CityShore.MarketDeck && !plan.areas.Exists(b => b.kind == Square && (b.at - a.at).magnitude < 1f)) n++;
        return n;
    }

    public static Vector2 DoorStepAt(CityPlot p) => Head(p) + p.front * DoorStep;

    public static bool OnQuay(CityPlan plan, Vector2 at)
    {
        foreach (var e in plan.waterfront)
        {
            if (e.kind == CityEdgeKind.Embankment && !e.door) continue;
            for (int k = 1; k < e.line.Count; k++)
                if (Segment(at, e.line[k - 1], e.line[k]) <= e.half + DoorStep) return true;
        }
        if (plan.floatingQuay && Segment(at, plan.quay, plan.quayEnd) <= CityPlans.QuayDepth * 0.5f) return true;
        return false;
    }

    public static bool OverWater(IslandShape shape, CityPlan plan, CityPlot p)
    {
        if (p.type.floating || CityShore.Floats(plan)) return false;
        var at = DoorStepAt(p);
        float h = shape.Height(at, out _, out bool lake);
        if (lake && CityShore.Boards(plan)) return false;
        return (h < plan.reach - 1e-3f || lake) && !OnQuay(plan, at);
    }

    public static int DoorQuays(IslandShape shape, CityPlan plan)
    {
        if (CityShore.Floats(plan)) return 0;
        int laid = 0;
        foreach (var p in plan.plots.ToArray())
        {
            if (!OverWater(shape, plan, p)) continue;
            var door = Head(p);
            var street = NearestStreet(plan, door, out var to);
            if (street == null) continue;
            if ((to - door).magnitude < DoorStep * 2f) to = door + p.front * (DoorStep * 2f);
            var e = DoorQuay(shape, plan, street, door, to, Mathf.Min(p.BuildingWidth * 0.5f, DoorHalf));
            plan.waterfront.Add(e);
            laid++;
            if (e.kind == CityEdgeKind.Boardwalk) continue;
            var fill = new Embankment { half = e.half + CityShore.FillPad, face = e.kind == CityEdgeKind.Quay ? Embankment.WalledFace : Embankment.BankedFace };
            foreach (var q in e.line) fill.path.Add(new Vector3(q.x, e.top, q.y));
            shape.banks.Add(fill);
        }
        return laid;
    }

    static CityStreet NearestStreet(CityPlan plan, Vector2 door, out Vector2 to)
    {
        CityStreet street = null;
        to = door;
        float most = float.MaxValue;
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge) continue;
            for (int k = 1; k < s.way.points.Count; k++)
            {
                var a = new Vector2(s.way.points[k - 1].x, s.way.points[k - 1].z);
                var ab = new Vector2(s.way.points[k].x, s.way.points[k].z) - a;
                var q = a + ab * Mathf.Clamp01(Vector2.Dot(door - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
                float d = (q - door).magnitude - s.way.halfWidth;
                if (d >= most) continue;
                most = d;
                street = s;
                to = q;
            }
        }
        return street;
    }

    static CityEdge DoorQuay(IslandShape shape, CityPlan plan, CityStreet street, Vector2 door, Vector2 to, float half)
    {
        float length = (to - door).magnitude;
        var dir = (to - door) / length;
        var side = new Vector2(dir.y, -dir.x);
        var e = new CityEdge { street = street, door = true, from = 0f, to = length, top = CityPlans.Freeboard, half = half };
        int deep = 0, n = Mathf.Max(1, Mathf.CeilToInt(length / CityPlans.Cell));
        float lastMooring = float.NegativeInfinity;
        for (int i = 0; i <= n; i++)
        {
            float along = length * i / n;
            var at = door + dir * along;
            e.line.Add(at);
            e.alongs.Add(along);
            e.heights.Add(e.top);
            float hl = shape.Height(at - side * (half + 1.5f)), hr = shape.Height(at + side * (half + 1.5f));
            var sea = hl < hr ? -side : side;
            if (Mathf.Min(hl, hr) < 0f) e.edge.Add(at + sea * half);
            if (Mathf.Min(hl, hr) > -CityPlans.BerthDepth) continue;
            deep++;
            if (along - lastMooring < CityShore.MooringEvery) continue;
            e.moorings.Add(at + sea * (half + 1f));
            lastMooring = along;
        }
        e.kind = CityShore.Boards(plan) ? CityEdgeKind.Boardwalk : deep > 0 && deep * 2 >= n + 1 ? CityEdgeKind.Quay : CityEdgeKind.Embankment;
        if (e.kind != CityEdgeKind.Quay) e.moorings.Clear();
        return e;
    }

    public static List<CityPlot> DoorsOverWater(IslandShape shape, CityPlan plan)
    {
        var over = new List<CityPlot>();
        foreach (var p in plan.plots)
            if (OverWater(shape, plan, p)) over.Add(p);
        return over;
    }
}
