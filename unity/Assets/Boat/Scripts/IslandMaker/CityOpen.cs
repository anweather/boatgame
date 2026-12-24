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
    public const int HomesAQuarter = 60, MostGreens = 6, GreenMost = 4, LeastFront = 2, OpenFrom = 5011, GreenFrom = 5021, UseFrom = 5031;
    public const float WaterWithin = 24f, EdgeShare = 0.6f;

    public static OpenUse[] UsesOf(CityTheme theme) => theme.open ?? System.Array.Empty<OpenUse>();

    public static KitType[] PlayOf(CityTheme theme) => CityThemes.KitOf(theme)?.play ?? System.Array.Empty<KitType>();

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
        CityGreens.Greens(w, house);
        Plots(w, house, keep);
        plan.rungs += Across(w);
    }

    public static int Across(CityWork w)
    {
        var plan = w.plan;
        foreach (var p in plan.open) w.Unplace(p);
        int before = plan.streets.Count, made = CityKnits.Rungs(w, false, null, 0, AcrossDetour);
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
                if (d >= best || d > CityRoads.FrontWithin) continue;
                best = d;
                p.street = s;
                p.side = ab.x * off.y - ab.y * off.x >= 0f ? 1 : -1;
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

    public static int KeptOpen(CityWork w, BuildingType house, int most)
    {
        var plan = w.plan;
        var fronts = new Dictionary<(CityStreet, int), int>();
        foreach (var p in plan.plots)
            if ((p.type == house || p.type.role == BuildingRole.PoorHouse) && p.street != null)
                fronts[(p.street, p.side)] = fronts.GetValueOrDefault((p.street, p.side)) + 1;
        var homes = plan.plots.FindAll(p => p.type == house && p.street != null && !p.row && !p.byYard && p.street.kind != CityStreetKind.Main && p.street.rank != RoadRank.Major);
        homes.Sort((a, b) => (b.at - plan.market).sqrMagnitude.CompareTo((a.at - plan.market).sqrMagnitude));
        int opened = 0;
        foreach (var p in homes)
        {
            if (opened >= most) break;
            if (fronts[(p.street, p.side)] <= LeastFront || house.forms != null && !HouseForms.Spared(plan, new List<CityPlot> { p })) continue;
            fronts[(p.street, p.side)]--;
            Open(w, p);
            opened++;
        }
        return opened;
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
            if (p.type != house || p.street == null || p.byYard || p.row) continue;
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
        bool downwind = CityStandings.Upwind(plan, p.at) < 0f;
        var suit = new List<OpenUse>();
        foreach (var u in UsesOf(plan.theme))
            if (u.where == OpenWhere.Any || u.where == OpenWhere.Water && (water || w.afloat) || u.where == OpenWhere.Edge && edge || u.where == OpenWhere.Downwind && downwind) suit.Add(u);
        return suit[Mathf.FloorToInt(Seeded.Unit(w.seed, HouseForms.Key(p.at), UseFrom) * suit.Count) % suit.Count].name;
    }
}
