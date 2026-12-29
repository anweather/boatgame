using System.Collections.Generic;
using UnityEngine;

// A great city while it is laid (C30): the plan so far, the ground it takes (CityCells), and the few ways everything is put on it: a building fitted and placed, a street laid with the pieces that hold, a row of houses along one, and either taken up again.
public sealed class CityWork
{
    public const byte Free = CityCells.Free, Road = CityCells.Road, Plot = CityCells.Plot, Kept = CityCells.Kept;
    public const float StreetClearOf = 1f;
    public const int MostTrims = 3, TrimPoints = 2;

    public readonly IslandShape shape;
    public readonly CityPlan plan;
    public readonly CityTheme theme;
    public readonly int seed;
    public readonly NameBook names = new();
    readonly CityCells cells;
    public bool wet, afloat, nearestSpur;
    public Vector2 greatAt, headward = Vector2.up;
    public System.Func<Vector2, bool> reach, blocked;
    public System.Func<CityStreet, bool> serves = _ => true;
    public float narrow, shallow;
    public int spare;
    public readonly Dictionary<CityStreet, List<CityPlot>> formed = new();
    public readonly Dictionary<Way, Way> islandWays = new();
    public readonly Dictionary<CityArea, List<Vector2>> meets = new();
    public readonly Dictionary<CityArea, List<Vector2>> rims = new();
    public CityArea harbour;
    public readonly HashSet<CityStreet> joining = new();
    public readonly List<CityStreet> coreLanes = new();

    public CityPlanRules Rules => theme.Rules;

    public CityWork(IslandShape shape, CityPlan plan, int seed)
    {
        this.shape = shape;
        this.plan = plan;
        theme = plan.theme;
        this.seed = seed;
        cells = new CityCells(shape, plan.centre, plan.radius + CityPlans.Margin);
        names.Take(seed);
    }

    public float U(int k) => Seeded.Plan(seed, 1300 + k);

    public string Name(int salt, string word, bool owner = false) => owner ? names.Take(seed, salt) + "'s " + word : names.Take(seed, salt) + " " + word;

    public float H(Vector2 p) => cells.H(p, out _);

    public float H(Vector2 p, out bool lake) => cells.H(p, out lake);

    public bool Even(Vector2 p, Vector2[] ways, float most) => cells.Even(p, ways, most);

    public byte State(Vector2 p) => cells.State(p);

    public void Mark(Vector2 a, Vector2 b, float half, byte state) => cells.Mark(a, b, half, state);

    public void Mark(Vector2 a, Vector2 b, float half, byte state, byte only) => cells.Mark(a, b, half, state, only);

    public void MarkCircle(Vector2 at, float radius, byte state) => cells.MarkCircle(at, radius, state);

    public void MarkPlot(CityPlot p) => cells.Mark(p);

    public void Unplace(CityPlot p)
    {
        plan.plots.Remove(p);
        cells.Unmark(p);
    }

    public List<Vector2> Route(List<Vector2> from, System.Func<Vector2, bool> goal, System.Func<Vector2, bool> pass, int most) => cells.Route(from, goal, pass, most);

    public int FreeLandCells(float share) => cells.Count(p => Inside(p, share) && H(p) >= CityPlans.PlotLowest);

    public bool Land(Vector2 p, float lowest = CityPlans.StreetLowest)
    {
        float h = H(p, out bool lake);
        if (afloat) return h <= -CityPlans.BerthDepth && !lake;
        return wet ? h >= CityPlans.WetLowest || lake : h >= lowest && !lake;
    }

    public bool Fits(CityPlot p)
    {
        float lowest = float.MaxValue, highest = float.MinValue;
        int wetPoints = 0, allPoints = 0;
        int nw = Mathf.Max(1, Mathf.CeilToInt(p.width / CityPlans.Cell)), nd = Mathf.Max(1, Mathf.CeilToInt(p.depth / CityPlans.Cell));
        var row = new float[nw + 1];
        bool slip = p.type.role == BuildingRole.Shipyard && !p.type.floating;
        for (int j = 0; j <= nd; j++)
        {
            float before = float.NaN;
            for (int i = 0; i <= nw; i++)
            {
                var q = p.at + p.Side * (p.width * (i / (float)nw - 0.5f)) + p.front * (p.depth * (j / (float)nd - 0.5f));
                if (!cells.Holds(q, p.row)) return false;
                float h = H(q, out bool lake);
                if (afloat)
                {
                    if (h > -CityPlans.BerthDepth || lake) return false;
                    continue;
                }
                if (p.type.water && !lake && h >= -CityPlans.WaterfrontDeep)
                {
                    if (h < CityPlans.PlotLowest) wetPoints++;
                    allPoints++;
                }
                else if (wet ? h < CityPlans.WetLowest && !lake : h < CityPlans.PlotLowest || lake) return false;
                float step = Mathf.Min(p.width / nw, p.depth / nd);
                if (!slip && !float.IsNaN(before) && Mathf.Abs(h - before) > CityPlans.CliffSlope * p.width / nw) return false;
                if (!slip && j > 0 && Mathf.Abs(h - row[i]) > CityPlans.CliffSlope * p.depth / nd) return false;
                before = h;
                row[i] = h;
                lowest = Mathf.Min(lowest, h);
                highest = Mathf.Max(highest, h);
            }
        }
        if (afloat)
        {
            p.floor = CityPlans.Freeboard;
            return true;
        }
        if (wetPoints * 2 > allPoints && !p.type.wades && !slip) return false;
        if (highest - lowest > CityPlans.PlotMostRise + (p.type.water ? CityPlans.WaterfrontDeep : 0f) && !slip) return false;
        float bl = float.MaxValue, bh = float.MinValue;
        foreach (var q in p.Points(CityPlans.Cell, true))
        {
            float h = H(q);
            bl = Mathf.Min(bl, h);
            bh = Mathf.Max(bh, h);
        }
        if (bh - bl > (p.type.water ? CityPlans.WaterfrontRise : CityPlans.BuildingMostRise) && !slip) return false;
        foreach (var q in p.Points(CityPlans.Cell * 2f, true))
            if (shape.OnACliff(q)) return false;
        p.floor = bh;
        return true;
    }

    public CityPlot Put(BuildingType type, Vector2 at, Vector2 front, float width, float depth)
    {
        var p = new CityPlot { type = type, at = at, front = front.normalized, width = width, depth = depth };
        if ((reach != null && !reach(at)) || !Fits(p)) return null;
        MarkPlot(p);
        plan.plots.Add(p);
        return p;
    }

    public CityPlot PutBack(CityPlot p)
    {
        if ((reach != null && !reach(p.at)) || !Fits(p)) return null;
        MarkPlot(p);
        plan.plots.Add(p);
        return p;
    }

    public CityPlot PlaceNear(BuildingType type, Vector2 target, Vector2? facing = null, float within = 120f, System.Func<CityPlot, bool> ok = null)
    {
        float w = type.width + CityPlans.NearPad, d = type.depth + CityPlans.NearPad;
        int rings = Mathf.Min(CityPlans.MostPlaceRings, Mathf.CeilToInt(within / 6f));
        for (int r = 0; r <= rings; r++)
        {
            int around = r == 0 ? 1 : Mathf.Max(6, r * 6);
            for (int k = 0; k < around; k++)
            {
                float a = (k + 0.5f * (r % 2)) * Mathf.PI * 2f / around;
                var at = target + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (r * 6f);
                var toward = facing ?? (target - at);
                if (toward.sqrMagnitude < 1e-3f) toward = NearestStreet(at) - at;
                if (toward.sqrMagnitude < 1e-3f) toward = Vector2.up;
                foreach (var f in new[] { toward, new Vector2(-toward.y, toward.x) })
                {
                    var p = new CityPlot { type = type, at = at, front = f.normalized, width = w, depth = d };
                    if ((reach != null && !reach(at)) || !Fits(p) || (ok != null && !ok(p))) continue;
                    MarkPlot(p);
                    plan.plots.Add(p);
                    return p;
                }
            }
        }
        return null;
    }

    public Vector2 NearestStreet(Vector2 at)
    {
        var best = at;
        float most = float.MaxValue;
        foreach (var s in plan.streets)
        {
            s.way.Nearest(at, out _);
            foreach (var p in s.way.points)
            {
                float d = (new Vector2(p.x, p.z) - at).sqrMagnitude;
                if (d < most)
                {
                    most = d;
                    best = new Vector2(p.x, p.z);
                }
            }
        }
        return best;
    }

    public static List<Vector2> Line(Vector2 a, Vector2 b)
    {
        var line = new List<Vector2>();
        int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / CityPlans.Densify));
        for (int k = 0; k <= steps; k++) line.Add(Vector2.Lerp(a, b, k / (float)steps));
        return line;
    }

    public bool Placed(CityPlot p) => cells.Has(p);

    public bool Inside(Vector2 p, float share = 1f) => (p - plan.centre).magnitude <= plan.radius * share;

    public List<CityStreet> Street(List<Vector2> line, CityStreetKind kind, RoadRank rank, string name = null, System.Func<Vector2, bool> keep = null)
    {
        var made = new List<CityStreet>();
        var piece = new List<Vector2>();
        void Close()
        {
            float len = 0f;
            for (int k = 1; k < piece.Count; k++) len += (piece[k] - piece[k - 1]).magnitude;
            if (piece.Count >= 2 && len >= CityPlans.LeastStreet)
            {
                var trimmed = new List<Vector2>(piece);
                CityStreet s = null;
                for (int tries = 0; tries < MostTrims && s == null && trimmed.Count >= 2; tries++)
                {
                    s = Lay(new List<Vector2>(trimmed), kind, rank, made.Count == 0 ? name : null);
                    if (s != null || trimmed.Count < 2 * TrimPoints + 2) break;
                    trimmed.RemoveRange(trimmed.Count - TrimPoints, TrimPoints);
                    trimmed.RemoveRange(0, TrimPoints);
                }
                if (s != null) made.Add(s);
            }
            piece.Clear();
        }
        float half = Rules.HalfOf(rank) + StreetClearOf;
        for (int k = 0; k < line.Count; k++)
        {
            var p = line[k];
            var d = line[Mathf.Min(line.Count - 1, k + 1)] - line[Mathf.Max(0, k - 1)];
            var n = d.sqrMagnitude > 1e-6f ? new Vector2(-d.y, d.x).normalized * half : Vector2.zero;
            bool ok = (keep == null ? Inside(p) : keep(p)) && Land(p) && State(p) != Plot && State(p + n) != Plot && State(p - n) != Plot && (blocked == null || rank == RoadRank.Major || !blocked(p));
            if (ok) piece.Add(p);
            else Close();
        }
        Close();
        return made;
    }

    public CityStreet Lay(List<Vector2> line, CityStreetKind kind, RoadRank rank, string name)
    {
        var way = WayFinder.Along(shape.Height, line, CityLayouts.WayOf(rank));
        if (afloat)
        {
            for (int k = 0; k < way.points.Count; k++) way.points[k] = new Vector3(way.points[k].x, CityPlans.Freeboard, way.points[k].z);
            way.steps = 0;
        }
        way.halfWidth = Rules.HalfOf(rank);
        way.laid = true;
        way.Seal();
        if (Blocked(way) || blocked != null && rank != RoadRank.Major && way.points.Exists(q => blocked(new Vector2(q.x, q.z)))) return null;
        var s = new CityStreet { name = name, kind = kind, rank = rank, way = way };
        Add(s);
        return s;
    }

    public bool Blocked(Way way)
    {
        var pts = way.points;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            var d = b - a;
            if (d.sqrMagnitude < 1e-6f) continue;
            var n = new Vector2(-d.y, d.x).normalized;
            for (float t = 0f; t <= 1f; t += 0.5f)
                for (float o = -way.halfWidth; o <= way.halfWidth + 1e-3f; o += CityPlans.Cell * 0.5f)
                    if (State(Vector2.Lerp(a, b, t) + n * o) == Plot) return true;
        }
        foreach (var e in new[] { pts[0], pts[pts.Count - 1] })
            for (int k = 0; k < 16; k++)
                for (float r = CityPlans.Cell; r <= way.halfWidth + 1e-3f; r += CityPlans.Cell)
                    if (State(new Vector2(e.x, e.z) + new Vector2(Mathf.Cos(k * Mathf.PI / 8f), Mathf.Sin(k * Mathf.PI / 8f)) * r) == Plot) return true;
        return false;
    }

    public CityStreet Bridge(Vector2 a, Vector2 b, float high)
    {
        var way = WayFinder.Span(a, H(a) + high, b, H(b) + high, IslandMaker.BridgeSag);
        way.laid = true;
        var s = new CityStreet { kind = CityStreetKind.Bridge, rank = RoadRank.Lane, way = way };
        plan.streets.Add(s);
        return s;
    }

    public void Add(CityStreet s)
    {
        plan.streets.Add(s);
        var pts = s.way.points;
        if (s.kind == CityStreetKind.Bridge) return;
        float half = s.way.halfWidth + CityPlans.StreetClear;
        for (int k = 1; k < pts.Count; k++) Mark(new Vector2(pts[k - 1].x, pts[k - 1].z), new Vector2(pts[k].x, pts[k].z), half, Road);
    }

    public void Take(CityStreet s)
    {
        plan.streets.Remove(s);
        var pts = s.way.points;
        float half = s.way.halfWidth + CityPlans.StreetClear;
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        for (int k = 0; k < pts.Count; k++)
        {
            var q = new Vector2(pts[k].x, pts[k].z);
            lo = Vector2.Min(lo, q);
            hi = Vector2.Max(hi, q);
            if (k > 0) Mark(new Vector2(pts[k - 1].x, pts[k - 1].z), q, half, Free, Road);
        }
        lo -= Vector2.one * (half + CityPlans.Cell + Rules.majorHalf * 2f);
        hi += Vector2.one * (half + CityPlans.Cell + Rules.majorHalf * 2f);
        foreach (var o in plan.streets)
        {
            if (o.kind == CityStreetKind.Bridge) continue;
            var op = o.way.points;
            float oh = o.way.halfWidth + CityPlans.StreetClear;
            for (int k = 1; k < op.Count; k++)
            {
                var a = new Vector2(op[k - 1].x, op[k - 1].z);
                var b = new Vector2(op[k].x, op[k].z);
                if (Mathf.Max(a.x, b.x) < lo.x || Mathf.Min(a.x, b.x) > hi.x || Mathf.Max(a.y, b.y) < lo.y || Mathf.Min(a.y, b.y) > hi.y) continue;
                Mark(a, b, oh, Road);
            }
        }
        MarkCircle(plan.market, plan.marketRadius, Kept);
    }

    public int FrontAlong(CityStreet s, int side, System.Func<Vector2, BuildingType> pick, float frontage, float depth, int most, float from = 0f, float to = float.MaxValue)
    {
        if (most <= 0 || s.kind == CityStreetKind.Bridge) return 0;
        var pts = s.way.points;
        var first = pick(new Vector2(pts[0].x, pts[0].z));
        if (first?.forms != null) return HouseForms.FrontAlong(this, s, side, first, depth, most, from, to);
        float half = s.way.halfWidth + CityPlans.StreetClear + CityPlans.PlotGap;
        int placed = 0;
        float walked = 0f, next = from + frontage * 0.5f;
        for (int k = 1; k < pts.Count && placed < most; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            float len = (b - a).magnitude;
            if (len < 1e-3f) continue;
            var along = (b - a) / len;
            var normal = new Vector2(-along.y, along.x) * side;
            for (int guard = 0; next <= walked + len && next + frontage * 0.5f <= to && guard < 64 && placed < most; guard++)
            {
                var p = a + along * (next - walked);
                var type = pick(p);
                if (type != null)
                {
                    bool done = false;
                    foreach (float d in new[] { depth, Mathf.Min(depth, Mathf.Max(type.depth + CityPlans.PlotGap, depth * 0.6f)) })
                    {
                        var put = Put(type, p + normal * (half + d * 0.5f), -normal, frontage - CityPlans.PlotGap, d);
                        if (put == null) continue;
                        put.street = s;
                        put.side = side;
                        placed++;
                        done = true;
                        break;
                    }
                    next += done ? frontage : frontage * 0.5f;
                }
                else next += frontage;
            }
            walked += len;
        }
        return placed;
    }

    public int UphillSide(CityStreet s)
    {
        var pts = s.way.points;
        int m = pts.Count / 2;
        var a = new Vector2(pts[Mathf.Max(0, m - 1)].x, pts[Mathf.Max(0, m - 1)].z);
        var b = new Vector2(pts[Mathf.Min(pts.Count - 1, m + 1)].x, pts[Mathf.Min(pts.Count - 1, m + 1)].z);
        var along = (b - a).normalized;
        var normal = new Vector2(-along.y, along.x);
        var mid = new Vector2(pts[m].x, pts[m].z);
        return shape.Natural(mid + normal * 12f) >= shape.Natural(mid - normal * 12f) ? 1 : -1;
    }
}
