using System.Collections.Generic;
using UnityEngine;

// A great city's open space (C50, the owner: "we shouldn't try to fill every single plot of land"): the plan lays its houses with plots to spare, then leaves a share of the house plots along each street unbuilt by a rule from the seed (more toward the city's edge, fewer on the major roads and fewest on the main street, never a whole street front), each open plot given a use from the city's own life (the bone city's yards, kelp drying grounds, boats hauled up, bone middens and garden patches); a plot laid for a shallow house form only because no deeper one fitted is left open too; and in each residential quarter (the homes in turn round the market, about HomesAQuarter to a quarter) a run of three or four house plots side by side is one play green, with the city's play things laid in it where its kit has them. A green's play things stand together in rows centred near its street side (C54, the curator: "a children's place from the street"), their beaten sand PlaySand round them (PlayGround) and a worn path on from it to the green's back (PlayPath).
public enum OpenWhere
{
    Any,
    Water,
    Edge,
    Downwind,
}

public sealed class OpenUse
{
    public readonly string name;
    public readonly OpenWhere where;

    public OpenUse(string name, OpenWhere where = OpenWhere.Any)
    {
        this.name = name;
        this.where = where;
    }
}

public static class CityOpen
{
    public const string Green = "play green";
    public const float InnerShare = 0.01f, OuterShare = 0.24f, MajorShare = 0.5f, MainShare = 0.2f, MostOfAFront = 0.5f, SpareShare = 0.16f, AcrossDetour = 1.4f;
    public const int HomesAQuarter = 60, MostGreens = 6, GreenMost = 4, GreenLeast = 3, LeastFront = 2, OpenFrom = 5011, GreenFrom = 5021, UseFrom = 5031;
    public const float RowAlong = 6f, RowAcross = 1.5f, RowAligned = 0.95f, MajorAway = 80f, WaterWithin = 24f, EdgeShare = 0.6f, PlayGap = 1.2f, PlayKerb = 1.5f, PairShare = 0.75f, SingleLeast = 150f;

    static readonly Dictionary<string, OpenUse[]> uses = new()
    {
        ["bone"] = new[] { new OpenUse("a yard"), new OpenUse("a kelp drying ground", OpenWhere.Water), new OpenUse("a boat hauled up", OpenWhere.Water), new OpenUse("a bone midden", OpenWhere.Downwind), new OpenUse("a garden patch") },
        ["chalk"] = new[] { new OpenUse("a kitchen garden"), new OpenUse("an apple garth"), new OpenUse("a hurdle fold", OpenWhere.Edge), new OpenUse("a drying green"), new OpenUse("a boat drawn up", OpenWhere.Water) },
        ["cone"] = new[] { new OpenUse("a terrace garden"), new OpenUse("an ash heap", OpenWhere.Downwind), new OpenUse("a sulphur drying floor", OpenWhere.Edge), new OpenUse("a fern patch"), new OpenUse("a canoe drawn up", OpenWhere.Water) },
        ["grid"] = new[] { new OpenUse("a date-palm court"), new OpenUse("a salt heap"), new OpenUse("a shaded mat court"), new OpenUse("a goat yard", OpenWhere.Edge), new OpenUse("a boat drawn up", OpenWhere.Water) },
        ["giant"] = new[] { new OpenUse("a weed meadow"), new OpenUse("a goat tether"), new OpenUse("a net-mending ground"), new OpenUse("a lashing ground for loose gear", OpenWhere.Edge), new OpenUse("a boat lashed down", OpenWhere.Water) },
        ["stilt"] = new[] { new OpenUse("a fish drying deck"), new OpenUse("a canoe berth", OpenWhere.Water), new OpenUse("a stack of crab pots"), new OpenUse("a mud garden", OpenWhere.Edge), new OpenUse("a hive log stand") },
        ["caps"] = new[] { new OpenUse("a spawn bed"), new OpenUse("a spore drying floor"), new OpenUse("a puffball patch"), new OpenUse("a stone fire pit clear of the flesh", OpenWhere.Edge), new OpenUse("a boat drawn up", OpenWhere.Water) },
        ["cliff"] = new[] { new OpenUse("a cleit yard where birds dry"), new OpenUse("a turf patch"), new OpenUse("an egg-sorting ground"), new OpenUse("a rope coiling ground", OpenWhere.Edge), new OpenUse("a boat hauled up", OpenWhere.Water) },
        ["hulks"] = new[] { new OpenUse("a berth for small boats"), new OpenUse("a salvage raft"), new OpenUse("a net-drying float"), new OpenUse("a crab-pot raft", OpenWhere.Edge), new OpenUse("a stripped hull kept for her timbers") },
    };

    public static OpenUse[] UsesOf(CityTheme theme) => uses.TryGetValue(theme.id, out var u) ? u : uses["bone"];

    public static IReadOnlyCollection<string> Themes => uses.Keys;

    public static KitType[] PlayOf(CityTheme theme) => theme.kit == "bone" ? BonePlay.Things : System.Array.Empty<KitType>();

    public static int Quarters(int homes) => Mathf.Clamp(Mathf.RoundToInt(homes / (float)HomesAQuarter), 1, MostGreens);

    public static int Spare(int want) => Mathf.CeilToInt(want * SpareShare) + GreenSpare(want);

    public static int GreenSpare(int want) => Quarters(want) * GreenMost;

    public static float Share(CityPlan plan, CityPlot p)
    {
        float share = Mathf.Lerp(InnerShare, OuterShare, Mathf.Clamp01((p.at - plan.market).magnitude / Mathf.Max(plan.radius, 1f)));
        if (p.street == null) return share;
        if (p.street.kind == CityStreetKind.Main) return share * MainShare;
        return p.street.rank == RoadRank.Major ? share * MajorShare : share;
    }

    public static void Open(CityWork w, CityPlot p)
    {
        Keep(w, p);
        p.use = UseOf(w, p);
    }

    public static void Keep(CityWork w, CityPlot p)
    {
        w.Unplace(p);
        w.MarkPlot(p);
        w.plan.open.Add(p);
    }

    public static void Leave(CityWork w, BuildingType house, int keep)
    {
        var plan = w.plan;
        foreach (var p in plan.plots)
            if (p.type == house && p.street == null) Front(plan, p);
        Greens(w, house);
        Plots(w, house, keep);
        plan.rungs += Across(w);
    }

    public static int Across(CityWork w)
    {
        var plan = w.plan;
        foreach (var p in plan.open) w.Unplace(p);
        int before = plan.streets.Count, made = CityLayouts.Rungs(w, false, null, 0, AcrossDetour);
        var lanes = plan.streets.GetRange(before, plan.streets.Count - before);
        plan.open.RemoveAll(p => lanes.Exists(s => s.way.Nearest(p.at, out _) < (p.width + p.depth) * 0.5f + s.way.halfWidth && Crosses(p, s)));
        foreach (var p in plan.open) w.MarkPlot(p);
        return made;
    }

    static bool Crosses(CityPlot p, CityStreet s)
    {
        float pad = s.way.halfWidth + CityPlans.StreetClear;
        foreach (var q in s.way.points)
        {
            var d = new Vector2(q.x, q.z) - p.at;
            if (Mathf.Abs(Vector2.Dot(d, p.Side)) <= p.width * 0.5f + pad && Mathf.Abs(Vector2.Dot(d, p.front)) <= p.depth * 0.5f + pad) return true;
        }
        return false;
    }

    static void Front(CityPlan plan, CityPlot p)
    {
        var edge = p.at + p.front * (p.depth * 0.5f);
        float best = float.MaxValue;
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge) continue;
            var pts = s.way.points;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var ab = new Vector2(pts[k].x, pts[k].z) - a;
                if (ab.sqrMagnitude < 1e-6f) continue;
                float t = Mathf.Clamp01(Vector2.Dot(edge - a, ab) / ab.sqrMagnitude);
                var off = p.at - (a + ab * t);
                float d = (a + ab * t - edge).magnitude - s.way.halfWidth;
                if (d >= best || d > CityLayouts.FrontWithin) continue;
                best = d;
                p.street = s;
                p.side = ab.x * off.y - ab.y * off.x >= 0f ? 1 : -1;
            }
        }
    }

    static bool Beside(CityPlot a, CityPlot b, out float along)
    {
        along = Vector2.Dot(b.at - a.at, a.Side);
        if (Vector2.Dot(a.front, b.front) < RowAligned) return false;
        float across = Vector2.Dot(b.at - a.at, a.front) + (b.depth - a.depth) * 0.5f;
        return Mathf.Abs(across) <= RowAcross && Mathf.Abs(along) - (a.width + b.width) * 0.5f <= RowAlong;
    }

    static List<CityPlot> Run(List<CityPlot> homes, CityPlot from, int length)
    {
        var run = new List<CityPlot> { from };
        var at = from;
        while (run.Count < length)
        {
            CityPlot next = null;
            float nearest = float.MaxValue;
            foreach (var q in homes)
            {
                if (run.Contains(q) || !Beside(at, q, out float along) || along <= 0f || along >= nearest) continue;
                nearest = along;
                next = q;
            }
            if (next == null) return null;
            run.Add(next);
            at = next;
        }
        return run;
    }

    static void Greens(CityWork w, BuildingType house)
    {
        var plan = w.plan;
        var homes = plan.plots.FindAll(p => p.type == house && !p.byYard);
        if (homes.Count < GreenLeast) return;
        int quarters = Quarters(homes.Count);
        float turn = Seeded.Unit(w.seed, GreenFrom) * Mathf.PI * 2f;
        float Angle(CityPlot p)
        {
            var d = p.at - plan.market;
            return Mathf.Repeat(Mathf.Atan2(d.y, d.x) - turn, Mathf.PI * 2f);
        }
        homes.Sort((a, b) => Angle(a).CompareTo(Angle(b)));
        for (int q = 0; q < quarters; q++)
        {
            var mine = homes.GetRange(homes.Count * q / quarters, homes.Count * (q + 1) / quarters - homes.Count * q / quarters);
            mine.RemoveAll(p => !plan.plots.Contains(p));
            if (mine.Count < GreenLeast) continue;
            var mean = Vector2.zero;
            foreach (var p in mine) mean += p.at;
            mean /= mine.Count;
            bool four = Seeded.Unit(w.seed, GreenFrom + 1, q) < 0.5f;
            List<CityPlot> best = null;
            foreach (int length in four ? new[] { GreenMost, GreenLeast } : new[] { GreenLeast, GreenMost })
            {
                float most = float.MaxValue;
                foreach (var p in mine)
                {
                    var run = Run(mine, p, length);
                    if (run == null || !Clear(w, run) || house.forms != null && !HouseForms.Spared(plan, run)) continue;
                    var c = Vector2.zero;
                    foreach (var r in run) c += r.at;
                    c /= run.Count;
                    float score = (c - mean).magnitude + (p.street != null && p.street.rank == RoadRank.Major ? MajorAway : 0f);
                    if (score >= most) continue;
                    most = score;
                    best = run;
                }
                if (best != null) break;
            }
            best ??= Pair(w, mine, house) ?? Short(w, mine, mean) ?? Single(mine, mean);
            if (best == null) continue;
            Lay(w, best);
        }
    }

    static List<CityPlot> Pair(CityWork w, List<CityPlot> homes, BuildingType house)
    {
        float least = GreenLeast * house.width * house.depth * PairShare;
        List<CityPlot> best = null;
        float most = float.MaxValue;
        foreach (var a in homes)
            foreach (var b in homes)
            {
                if (a == b || Vector2.Dot(a.front, b.front) > -RowAligned || Mathf.Abs(Vector2.Dot(b.at - a.at, a.Side)) > RowAcross) continue;
                float apart = Mathf.Abs(Vector2.Dot(b.at - a.at, a.front)) - (a.depth + b.depth) * 0.5f;
                float area = Mathf.Max(a.width, b.width) * (a.depth + b.depth);
                if (apart > RowAcross || area < least || apart >= most || !Clear(w, new List<CityPlot> { a, b })) continue;
                most = apart;
                best = new List<CityPlot> { a, b };
            }
        return best;
    }

    static List<CityPlot> Short(CityWork w, List<CityPlot> homes, Vector2 mean)
    {
        List<CityPlot> best = null;
        foreach (var p in homes)
        {
            var run = Run(homes, p, GreenLeast - 1);
            if (run == null || !Clear(w, run)) continue;
            float area = 0f;
            foreach (var q in run) area += q.width * q.depth;
            if (area < SingleLeast) continue;
            if (best == null || (p.at - mean).sqrMagnitude < (best[0].at - mean).sqrMagnitude) best = run;
        }
        return best;
    }

    static List<CityPlot> Single(List<CityPlot> homes, Vector2 mean)
    {
        CityPlot best = null;
        foreach (var p in homes)
            if (p.width * p.depth >= SingleLeast && (best == null || (p.at - mean).sqrMagnitude < (best.at - mean).sqrMagnitude)) best = p;
        return best == null ? null : new List<CityPlot> { best };
    }

    public static CityArea Rect(List<CityPlot> run)
    {
        var first = run[0];
        var side = first.Side;
        float lo = float.MaxValue, hi = float.MinValue, near = float.MaxValue, far = float.MinValue;
        foreach (var p in run)
        {
            float along = Vector2.Dot(p.at - first.at, side), across = Vector2.Dot(p.at - first.at, first.front);
            float halfAlong = Mathf.Abs(Vector2.Dot(p.Side, side)) > 0.5f ? p.width * 0.5f : p.depth * 0.5f;
            float halfAcross = Mathf.Abs(Vector2.Dot(p.front, first.front)) > 0.5f ? p.depth * 0.5f : p.width * 0.5f;
            lo = Mathf.Min(lo, along - halfAlong);
            hi = Mathf.Max(hi, along + halfAlong);
            near = Mathf.Min(near, across - halfAcross);
            far = Mathf.Max(far, across + halfAcross);
        }
        if (run.Count > 2 || Vector2.Dot(run[run.Count - 1].front, first.front) > 0f)
        {
            float edge = float.MaxValue;
            foreach (var p in run) edge = Mathf.Min(edge, Vector2.Dot(p.at - first.at, first.front) + p.depth * 0.5f);
            float shallow = float.MaxValue;
            foreach (var p in run) shallow = Mathf.Min(shallow, p.depth);
            far = edge;
            near = edge - shallow;
        }
        var at = first.at + side * ((lo + hi) * 0.5f) + first.front * ((near + far) * 0.5f);
        return new CityArea { kind = Green, at = at, front = first.front, width = hi - lo, depth = far - near, plots = run.Count };
    }

    static bool Clear(CityWork w, List<CityPlot> run)
    {
        var plan = w.plan;
        var a = Rect(run);
        var side = new Vector2(a.front.y, -a.front.x);
        for (float y = -a.depth * 0.5f + 0.5f; y <= a.depth * 0.5f - 0.5f; y += CityPlans.Cell)
            for (float x = -a.width * 0.5f + 0.5f; x <= a.width * 0.5f - 0.5f; x += CityPlans.Cell)
            {
                byte state = w.State(a.at + side * x + a.front * y);
                if (state == CityWork.Road || state == CityWork.Kept) return false;
            }
        foreach (var p in plan.plots)
        {
            if (run.Contains(p) || (p.at - a.at).magnitude > (a.width + a.depth + p.width + p.depth) * 0.5f) continue;
            foreach (var q in p.Points(1f))
            {
                var d = q - a.at;
                if (Mathf.Abs(Vector2.Dot(d, side)) < a.width * 0.5f - 0.5f && Mathf.Abs(Vector2.Dot(d, a.front)) < a.depth * 0.5f - 0.5f) return false;
            }
        }
        return true;
    }

    static void Lay(CityWork w, List<CityPlot> run)
    {
        var plan = w.plan;
        var green = Rect(run);
        foreach (var p in run) w.Unplace(p);
        w.MarkPlot(new CityPlot { type = run[0].type, at = green.at, front = green.front, width = green.width, depth = green.depth });
        Play(plan, green);
        plan.areas.Add(green);
    }

    public static void Play(CityPlan plan, CityArea green)
    {
        var things = PlayOf(plan.theme);
        var side = new Vector2(green.front.y, -green.front.x);
        float wide = green.width - 2f * PlayGap, deep = green.depth - PlayKerb - PlayGap;
        var rows = new List<List<KitType>> { new() };
        float x = 0f, rowDeep = 0f, y = 0f;
        var rowY = new List<float> { 0f };
        foreach (var t in things)
        {
            if (t.frontage > wide || t.depth > deep) continue;
            if (x + t.frontage > wide)
            {
                y += rowDeep + PlayGap;
                x = 0f;
                rowDeep = 0f;
                rows.Add(new List<KitType>());
                rowY.Add(y);
            }
            if (y + t.depth > deep)
            {
                rows.RemoveAt(rows.Count - 1);
                break;
            }
            rows[rows.Count - 1].Add(t);
            x += t.frontage + PlayGap;
            rowDeep = Mathf.Max(rowDeep, t.depth);
        }
        for (int i = 0; i < rows.Count; i++)
        {
            float used = -PlayGap;
            foreach (var t in rows[i]) used += t.frontage + PlayGap;
            float at = -used * 0.5f;
            foreach (var t in rows[i])
            {
                var c = green.at + side * (at + t.frontage * 0.5f) + green.front * (green.depth * 0.5f - PlayKerb - rowY[i] - t.depth * 0.5f);
                green.things.Add(new CityThing { kind = t.name, at = c, facing = green.front });
                at += t.frontage + PlayGap;
            }
        }
    }

    public const float PlaySand = 1.2f, PlayPathWide = 1.1f;

    public static bool PlayGround(CityPlan plan, CityArea green, out Vector2 at, out float width, out float depth)
    {
        at = green.at;
        width = depth = 0f;
        var kinds = PlayOf(plan.theme);
        if (green.things.Count == 0 || kinds.Length == 0) return false;
        var front = green.front.normalized;
        var side = new Vector2(front.y, -front.x);
        float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
        foreach (var t in green.things)
        {
            var k = System.Array.Find(kinds, q => q.name == t.kind);
            if (k == null) continue;
            var off = t.at - green.at;
            float x = Vector2.Dot(off, side), z = Vector2.Dot(off, front);
            x0 = Mathf.Min(x0, x - k.frontage * 0.5f);
            x1 = Mathf.Max(x1, x + k.frontage * 0.5f);
            z0 = Mathf.Min(z0, z - k.depth * 0.5f);
            z1 = Mathf.Max(z1, z + k.depth * 0.5f);
        }
        if (x0 > x1) return false;
        x0 = Mathf.Max(-green.width * 0.5f + 0.5f, x0 - PlaySand);
        x1 = Mathf.Min(green.width * 0.5f - 0.5f, x1 + PlaySand);
        z0 = Mathf.Max(-green.depth * 0.5f + 0.5f, z0 - PlaySand);
        z1 = green.depth * 0.5f;
        at = green.at + side * ((x0 + x1) * 0.5f) + front * ((z0 + z1) * 0.5f);
        width = x1 - x0;
        depth = z1 - z0;
        return true;
    }

    public static (Vector2 from, Vector2 to) PlayPath(CityPlan plan, CityArea green)
    {
        var front = green.front.normalized;
        var side = new Vector2(front.y, -front.x);
        float back = -green.depth * 0.5f + 0.6f, start = green.depth * 0.5f;
        if (PlayGround(plan, green, out var at, out _, out var d)) start = Vector2.Dot(at - green.at, front) - d * 0.5f + 0.5f;
        float lean = Seeded.Unit(GreenFrom + 7, Mathf.RoundToInt(green.at.x * 4f), Mathf.RoundToInt(green.at.y * 4f)) < 0.5f ? -1f : 1f;
        return (green.at + front * start, green.at + front * back + side * (lean * green.width * 0.28f));
    }

    static void Plots(CityWork w, BuildingType house, int keep)
    {
        var plan = w.plan;
        var fronts = new Dictionary<(CityStreet, int), List<CityPlot>>();
        foreach (var p in plan.plots)
        {
            if (p.type != house || p.street == null) continue;
            if (!fronts.TryGetValue((p.street, p.side), out var list)) fronts[(p.street, p.side)] = list = new List<CityPlot>();
            list.Add(p);
        }
        var opened = new Dictionary<(CityStreet, int), int>();
        bool Allowed(CityPlot p)
        {
            var f = fronts[(p.street, p.side)];
            opened.TryGetValue((p.street, p.side), out int n);
            return f.Count >= LeastFront && n + 1 <= Mathf.FloorToInt(f.Count * MostOfAFront) && (house.forms == null || HouseForms.Spared(plan, new List<CityPlot> { p }));
        }
        void Open(CityPlot p)
        {
            opened.TryGetValue((p.street, p.side), out int n);
            opened[(p.street, p.side)] = n + 1;
            w.Unplace(p);
            w.MarkPlot(p);
            p.use = UseOf(w, p);
            plan.open.Add(p);
        }
        foreach (var p in plan.open)
        {
            p.use ??= UseOf(w, p);
            if (p.street == null) continue;
            opened.TryGetValue((p.street, p.side), out int n);
            opened[(p.street, p.side)] = n + 1;
        }
        var chosen = new List<(CityPlot p, float by)>();
        foreach (var p in plan.plots)
        {
            if (p.type != house || p.street == null || p.byYard) continue;
            float u = Seeded.Unit(w.seed, HouseForms.Key(p.at), OpenFrom);
            chosen.Add((p, u / Share(plan, p)));
        }
        chosen.Sort((a, b) => a.by.CompareTo(b.by));
        foreach (var (p, _) in chosen)
        {
            if (plan.Houses <= keep) break;
            if (Allowed(p)) Open(p);
        }
    }

    static string UseOf(CityWork w, CityPlot p)
    {
        var plan = w.plan;
        bool water = false;
        for (int k = 0; k < 8 && !water; k++) water = w.H(p.at + IslandShape.Compass(k * 45f) * WaterWithin) < 0f;
        bool edge = (p.at - plan.market).magnitude >= plan.radius * EdgeShare;
        bool downwind = CityLayouts.Upwind(plan, p.at) < 0f;
        var suit = new List<OpenUse>();
        foreach (var u in UsesOf(plan.theme))
            if (u.where == OpenWhere.Any || u.where == OpenWhere.Water && (water || w.afloat) || u.where == OpenWhere.Edge && edge || u.where == OpenWhere.Downwind && downwind) suit.Add(u);
        return suit[Mathf.FloorToInt(Seeded.Unit(w.seed, HouseForms.Key(p.at), UseFrom) * suit.Count) % suit.Count].name;
    }
}
