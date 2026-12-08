using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Each quarter of a great city laid to its look (C125, chalk's, by its plan rules' CityQuarterLook; the user's town design by the five, "district"): its lanes narrowed to the look's half width where no other street ends on them and every home keeps the building line (Lanes, before the street beds), its homes packed close where its look has no gap use, each slid along its street's side toward the last up to PackMost so their buildings stand its apart, on ground, off a cliff, a street, a square, the wall, the furniture and every other plot, its door over the shore's line (Pack, before the street beds), or standing apart, every one closer than the look's apart to the last kept along its street's side left an open plot of the look's gap use while two households a home still house the households wanted (Gardens), and its streets dressed with the look's things every dressEvery metres, alternating sides, within dressWithin of a plot of its dressBy zone where it names one (ByItsWork: the works' sheds by the works, the quay's racks by the waterfront), each stood clear by CityClear (Dress). The quarter of a point is its nearest quarter's middle (CityPlans.QuarterAt), as the plots' own; the floors are CityPlans.Tall's. A plan whose rules give no looks is laid as before.
public static class CityQuarterLooks
{
    public const float EndReach = 0.5f, DressOff = 1.4f, DressFromEnd = 4f, DressStep = 2f, DressAbove = 0.6f, PackMost = 16f, PackStep = 0.5f, PackSlack = 0.25f, BuildingRoom = 0.3f, DoorOver = 0.3f;

    public static string KindOf(CityPlan plan, CityStreet s)
    {
        var counts = new Dictionary<string, int>();
        string best = null;
        foreach (var p in s.way.points)
        {
            var kind = CityPlans.QuarterAt(plan, new Vector2(p.x, p.z))?.kind;
            if (kind == null) continue;
            counts[kind] = counts.GetValueOrDefault(kind) + 1;
            if (best == null || counts[kind] > counts[best]) best = kind;
        }
        return best;
    }

    public static bool Narrowable(CityPlan plan, CityStreet s) => s.rank == RoadRank.Lane && s.kind != CityStreetKind.Bridge && !s.island && !s.main && s.way.points.Count >= 2 && !plan.stairs.Exists(st => st.street == s) && !plan.bankStairs.Exists(st => st.street == s);

    public static int Lanes(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.Quartered || w.afloat) return 0;
        int narrowed = 0, kept = 0;
        var off = new HashSet<CityPlot>(plan.plots.FindAll(p => CityPlans.Home(p) && CityLayouts.OffTheLine(plan, p)));
        foreach (var s in plan.streets)
        {
            if (!Narrowable(plan, s)) continue;
            float half = plan.Rules.LaneHalfIn(KindOf(plan, s)), was = s.way.halfWidth;
            if (half >= was - 1e-4f) continue;
            if (EndsOn(plan, s))
            {
                kept++;
                continue;
            }
            s.way.halfWidth = half;
            if (plan.plots.Exists(p => CityPlans.Home(p) && !off.Contains(p) && s.way.Near(CityLayouts.Face(p)) && CityLayouts.OffTheLine(plan, p)))
            {
                s.way.halfWidth = was;
                kept++;
                continue;
            }
            narrowed++;
        }
        plan.lanesNarrowed = narrowed;
        if (narrowed + kept > 0) plan.gave.Add($"{narrowed} lanes narrowed to their quarter's width, {kept} kept wide where another street ends on them or a home would leave the building line");
        return narrowed;
    }

    static bool EndsOn(CityPlan plan, CityStreet s)
    {
        foreach (var t in plan.streets)
        {
            if (t == s || t.way.points.Count < 2) continue;
            foreach (bool first in new[] { true, false })
            {
                var e = CityLayouts.End(t, first);
                if (s.way.Near(e) && s.way.Nearest(e, out _) <= s.way.halfWidth + EndReach) return true;
            }
        }
        return false;
    }

    public static int Pack(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.Quartered || w.afloat) return 0;
        int packed = 0;
        foreach (var look in plan.Rules.quarters)
        {
            if (look.gap != null || look.apart <= 0f) continue;
            foreach (var list in Fronts(plan, look, p => CityPlans.Home(p) && p.street != null && !p.row && !p.byYard && !p.street.main && (plan.wall == null || !plan.wall.outside.Contains(p))))
            {
                var prev = list[0];
                for (int k = 1; k < list.Count; k++)
                {
                    var p = list[k];
                    var side = prev.Side;
                    float gap = Gap(prev, p, side);
                    if (gap > look.apart + PackSlack && gap - look.apart <= PackMost && Slid(w, prev, p, gap - look.apart)) packed++;
                    prev = p;
                }
            }
        }
        plan.packed = packed;
        if (packed > 0) plan.gave.Add($"{packed} homes slid along their street toward the next so their quarter's houses stand close");
        return packed;
    }

    static List<List<CityPlot>> Fronts(CityPlan plan, CityQuarterLook look, System.Predicate<CityPlot> which)
    {
        var fronts = new Dictionary<(CityStreet, int), List<CityPlot>>();
        var order = new List<(CityStreet, int)>();
        foreach (var p in plan.plots)
        {
            if (!which(p) || CityPlans.LookAt(plan, p.at) != look) continue;
            if (!fronts.TryGetValue((p.street, p.side), out var list))
            {
                fronts[(p.street, p.side)] = list = new List<CityPlot>();
                order.Add((p.street, p.side));
            }
            list.Add(p);
        }
        var all = new List<List<CityPlot>>();
        foreach (var key in order)
        {
            var list = fronts[key];
            var side = list[0].Side;
            list.Sort((a, b) => Vector2.Dot(a.Building, side).CompareTo(Vector2.Dot(b.Building, side)));
            all.Add(list);
        }
        return all;
    }

    static bool Slid(CityWork w, CityPlot prev, CityPlot p, float by)
    {
        var plan = w.plan;
        var toward = Vector2.Dot(prev.Building - p.Building, p.Side) >= 0f ? p.Side : -p.Side;
        Vector2 at = p.at;
        float width = p.width, prevWidth = prev.width;
        for (float d = by; d >= PackStep; d -= PackStep)
        {
            p.at = at + toward * d;
            p.width = p.BuildingWidth;
            prev.width = prev.BuildingWidth;
            if (Stands(w, p, prev, at, width))
            {
                int place = plan.plots.IndexOf(p);
                w.Unplace(p);
                plan.plots.Insert(place, p);
                w.MarkPlot(p);
                return true;
            }
            p.at = at;
            p.width = width;
            prev.width = prevWidth;
        }
        return false;
    }

    static bool Stands(CityWork w, CityPlot p, CityPlot prev, Vector2 was, float wasWidth)
    {
        var plan = w.plan;
        var shape = w.shape;
        float line = CityShore.Line(shape, plan);
        var face = CityLayouts.Face(p);
        if (shape.Height(face) < line + DoorOver) return false;
        float lowest = float.MaxValue, highest = float.MinValue;
        foreach (var q in p.Points(CityPlans.Cell, true))
        {
            if (shape.GroundAt(q) == IslandGround.Cliff) return false;
            float h = shape.Height(q);
            lowest = Mathf.Min(lowest, h);
            highest = Mathf.Max(highest, h);
        }
        if (lowest < CityPlans.PlotLowest || highest - lowest > CityPlans.PlotMostRise) return false;
        foreach (var o in plan.plots)
            if (o != p && Overlaps(o, p)) return false;
        foreach (var o in plan.open)
            if (Overlaps(o, p)) return false;
        foreach (var (at, r) in CitySquares.Discs(plan))
            if (Corners(p).Exists(c => (c - at).magnitude < r) || (p.at - at).magnitude < r) return false;
        foreach (var a in plan.areas)
            if (a.radius > 0f && (p.at - a.at).magnitude < a.radius + (p.width + p.depth) * 0.5f) return false;
        if (CityLayouts.Across(plan, p) || CityLayouts.OffTheLine(plan, p)) return false;
        if (plan.wall != null && plan.wall.Stands && CityWalls.Crowds(plan.wall, p)) return false;
        var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
        foreach (var f in plan.furniture)
            if (CityClear.InADoorway(f.at, face, front) || InBuilding(p, f.at)) return false;
        foreach (var sign in plan.signs)
            if (InBuilding(p, sign.at)) return false;
        foreach (var e in plan.waterfront)
            if (e.door && e.line.Exists(q => (q - (was + front * (p.depth * 0.5f))).magnitude < wasWidth)) return false;
        return CityPlans.LookAt(plan, p.at) == CityPlans.LookAt(plan, was);
    }

    static bool InBuilding(CityPlot p, Vector2 at)
    {
        var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
        var d = at - p.Building;
        return Mathf.Abs(Vector2.Dot(d, front)) < p.BuildingDepth * 0.5f + BuildingRoom && Mathf.Abs(Vector2.Dot(d, p.Side)) < p.BuildingWidth * 0.5f + BuildingRoom;
    }

    static List<Vector2> Corners(CityPlot p)
    {
        var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
        var corners = new List<Vector2>();
        foreach (int i in new[] { -1, 1 })
            foreach (int j in new[] { -1, 1 })
                corners.Add(p.at + p.Side * (i * p.width * 0.5f) + front * (j * p.depth * 0.5f));
        return corners;
    }

    public static bool Overlaps(CityPlot a, CityPlot b)
    {
        var ca = Corners(a);
        var cb = Corners(b);
        foreach (var axis in new[] { a.Side, a.front.normalized, b.Side, b.front.normalized })
        {
            float aMin = float.MaxValue, aMax = float.MinValue, bMin = float.MaxValue, bMax = float.MinValue;
            foreach (var c in ca)
            {
                float t = Vector2.Dot(c, axis);
                aMin = Mathf.Min(aMin, t);
                aMax = Mathf.Max(aMax, t);
            }
            foreach (var c in cb)
            {
                float t = Vector2.Dot(c, axis);
                bMin = Mathf.Min(bMin, t);
                bMax = Mathf.Max(bMax, t);
            }
            if (aMax <= bMin + 1e-3f || bMax <= aMin + 1e-3f) return false;
        }
        return true;
    }

    public static int Gardens(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.Quartered || w.afloat) return 0;
        int homes = plan.plots.FindAll(CityPlans.Home).Count, most = homes - Mathf.CeilToInt(plan.housesWanted / (float)Mathf.Max(1, plan.Rules.mostHouseholds)), opened = 0;
        foreach (var look in plan.Rules.quarters)
        {
            if (look.apart <= 0f || look.gap == null) continue;
            foreach (var list in Fronts(plan, look, p => Gardenable(plan, p)))
            {
                var side = list[0].Side;
                var kept = list[0];
                for (int k = 1; k < list.Count; k++)
                {
                    var p = list[k];
                    if (opened < most && Gap(kept, p, side) < look.apart)
                    {
                        CityOpen.Keep(w, p);
                        p.use = look.gap;
                        opened++;
                    }
                    else kept = p;
                }
            }
        }
        plan.gardens = opened;
        if (opened > 0) plan.gave.Add($"{opened} homes left open plots so the houses of their quarter stand apart, two households to a home where wanted");
        return opened;
    }

    static bool Gardenable(CityPlan plan, CityPlot p) => p.type.role == BuildingRole.House && p.street != null && !p.row && !p.byYard && !p.street.main && p.street.rank != RoadRank.Major && (plan.wall == null || !plan.wall.outside.Contains(p));

    public static float Gap(CityPlot a, CityPlot b, Vector2 side) => Mathf.Abs(Vector2.Dot(b.Building - a.Building, side)) - (a.BuildingWidth + b.BuildingWidth) * 0.5f;

    public static bool ByItsWork(CityPlan plan, CityQuarterLook look, Vector2 at) => look.dressBy == null || plan.plots.Exists(p => p.zone == look.dressBy && (p.at - at).magnitude <= look.dressWithin + (p.width + p.depth) * 0.5f);

    public static int Dress(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.Quartered || w.afloat) return 0;
        var laid = new Dictionary<CityQuarterLook, int>();
        foreach (var s in plan.streets)
        {
            if (s.island || s.main || s.kind == CityStreetKind.Bridge || s.kind == CityStreetKind.Stair || s.way.points.Count < 2) continue;
            var pts = s.way.points;
            float since = float.PositiveInfinity, along = 0f;
            int sideOf = 1;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var b = new Vector2(pts[k].x, pts[k].z);
                float len = (b - a).magnitude;
                if (len < 1e-4f) continue;
                var dir = (b - a) / len;
                var n = new Vector2(-dir.y, dir.x);
                for (float t = 0f; t < len; t += DressStep)
                {
                    float at = along + t;
                    since += DressStep;
                    if (at < DressFromEnd || at > s.Length - DressFromEnd) continue;
                    var q = a + dir * t;
                    var look = CityPlans.LookAt(plan, q);
                    if (look == null || !look.Dressed || since < look.dressEvery || CityClear.InTheSquare(plan, q)) continue;
                    var asked = q + n * (sideOf * (s.way.halfWidth + DressOff));
                    if (!CityClear.Stand(plan, asked, dir, out var stood) || w.shape.Height(stood) < DressAbove || CityPlans.LookAt(plan, stood) != look || !ByItsWork(plan, look, stood)) continue;
                    int count = laid.GetValueOrDefault(look);
                    plan.furniture.Add(new CityThing { kind = look.dressing[count % look.dressing.Length], at = stood, facing = (q - stood).sqrMagnitude > 1e-6f ? (q - stood).normalized : -n * sideOf });
                    laid[look] = count + 1;
                    since = 0f;
                    sideOf = -sideOf;
                }
                along += len;
            }
        }
        int all = 0;
        foreach (var n in laid.Values) all += n;
        plan.dressed = all;
        if (all > 0) plan.gave.Add($"{all} things dressing the quarters' streets");
        return all;
    }

    static string KindAt(CityPlan plan, Vector2 at) => CityPlans.QuarterAt(plan, at)?.kind;

    public sealed class Reading
    {
        public int houses, cottages, open, gardens;
        public float floors, footprint, apart, touching, laneWidth, laneMetres;
        public readonly SortedDictionary<int, int> byFloors = new();
        public readonly SortedDictionary<string, int> dressing = new();
    }

    public static Reading Read(CityPlan plan, string kind)
    {
        var r = new Reading();
        var homes = plan.plots.Where(p => CityPlans.Home(p) && KindAt(plan, p.at) == kind).ToList();
        r.houses = homes.Count(p => p.type.role == BuildingRole.House);
        r.cottages = homes.Count(p => p.type.role == BuildingRole.PoorHouse);
        foreach (var p in homes) r.byFloors[p.storeys] = r.byFloors.GetValueOrDefault(p.storeys) + 1;
        r.floors = homes.Count == 0 ? 0f : (float)homes.Average(p => p.storeys);
        r.footprint = homes.Count == 0 ? 0f : homes.Average(p => p.BuildingWidth * p.BuildingDepth);
        var gaps = new List<float>();
        foreach (var p in homes)
        {
            if (p.street == null) continue;
            float best = float.MaxValue;
            foreach (var o in plan.plots)
            {
                if (o == p || o.street != p.street || o.side != p.side || !CityClear.Drawn(o)) continue;
                best = Mathf.Min(best, Mathf.Max(0f, Gap(p, o, p.Side)));
            }
            if (best < float.MaxValue) gaps.Add(best);
        }
        gaps.Sort();
        r.apart = gaps.Count == 0 ? 0f : gaps[gaps.Count / 2];
        r.touching = gaps.Count == 0 ? 0f : gaps.FindAll(g => g <= 1f).Count / (float)gaps.Count;
        float widthMetres = 0f;
        foreach (var s in plan.streets.Where(s => s.rank == RoadRank.Lane && s.kind != CityStreetKind.Bridge && !s.island && KindOf(plan, s) == kind))
        {
            r.laneMetres += s.Length;
            widthMetres += s.Length * s.way.halfWidth * 2f;
        }
        r.laneWidth = r.laneMetres > 0f ? widthMetres / r.laneMetres : 0f;
        var look = plan.Rules.LookOf(kind);
        foreach (var o in plan.open.Where(o => KindAt(plan, o.at) == kind))
        {
            r.open++;
            if (look?.gap != null && o.use == look.gap) r.gardens++;
        }
        foreach (var f in plan.furniture.Where(f => plan.Rules.quarters.Any(l => l.dressing.Contains(f.kind)) && KindAt(plan, f.at) == kind)) r.dressing[f.kind] = r.dressing.GetValueOrDefault(f.kind) + 1;
        return r;
    }
}
