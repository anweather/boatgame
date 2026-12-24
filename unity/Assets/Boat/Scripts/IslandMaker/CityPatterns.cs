using System.Collections.Generic;
using UnityEngine;

// The simple shape each theme's roads are held in the head by (C30): the chalk town's street and its cross, terraces and galleries along the contours, the grid of dikes and its pans, the spine or the walk with its ribs or girths, the stilts' spokes and rings, the caps with their ring and bridges, the hulks' rows.
public static class CityPatterns
{
    public const float ContourEvery = 4f, ContourStep = 12f, ContourJump = 16f;
    public const int MostRays = 720;
    public const int GridWorkCells = 24;
    public const float CrossOffGreat = 60f;
    public const float HulkRingClear = 12f, HullRow = 74f;
    public const float PlotDeep = 26f, CrossEvery = 90f, GridEvery = 30f, RibEvery = 24f, RibCurve = 260f, GirthEvery = 20f;
    public const float RingEvery = 34f, SpokeDegrees = 28f, CapEvery = 52f, CapRing = 11f, CapLane = 6f, CapHigh = 12f, ContourRows = 22f;
    public const int MostCaps = 60, MostContours = 24, MostRibs = 40, MostGirths = 40, MostGridLines = 40;

    internal static void Chalk(CityWork w, Vector2 greatAt)
    {
        var plan = w.plan;
        var up = (plan.market - plan.quay).sqrMagnitude > 1f ? (plan.market - plan.quay).normalized : -plan.seaward;
        CityRoads.MainStreet(w, CityRoads.Major(w, plan.market, greatAt, "Street"));
        Vector2 best = CityLines.Perp(up);
        float longest = 0f, offBest = -1f;
        var toGreat = (greatAt - plan.market).sqrMagnitude > 1f ? (greatAt - plan.market).normalized : up;
        for (int k = -3; k <= 3; k++)
        {
            var dir = (Quaternion.Euler(0f, 0f, k * 12f) * (Vector3)CityLines.Perp(up));
            var d = new Vector2(dir.x, dir.y);
            float run = CityRoads.Run(w, plan.market, d, plan.radius) + CityRoads.Run(w, plan.market, -d, plan.radius);
            float off = Mathf.Min(CrossOffGreat, Mathf.Min(Vector2.Angle(d, toGreat), Vector2.Angle(-d, toGreat)));
            if (off > offBest || off == offBest && run > longest)
            {
                offBest = off;
                longest = run;
                best = d;
            }
        }
        var east = CityRoads.OnLand(w, plan.market, plan.market + best, plan.radius * 0.95f);
        var west = CityRoads.OnLand(w, plan.market, plan.market - best, plan.radius * 0.95f);
        var cross = new List<CityStreet>();
        foreach (var end in new[] { east, west })
            if ((end - plan.market).magnitude > plan.marketRadius + CityPlans.LeastStreet)
            {
                var s = CityRoads.Major(w, plan.market + (end - plan.market).normalized * plan.marketRadius, end, cross.Count == 0 ? "Street" : null);
                if (s != null) cross.Add(s);
            }
        System.Func<Vector2, bool> outside = TownCore.InPlay(plan) ? p => w.Inside(p) && !TownCore.InCore(plan, p) : null;
        var majors = plan.streets.FindAll(s => s.rank == RoadRank.Major);
        foreach (var m in majors)
            for (float at = CrossEvery; at < m.Length - 20f; at += CrossEvery)
            {
                var p = CityLines.Along(m.way, at, out var along);
                foreach (int side in new[] { -1, 1 })
                {
                    var from = p + CityLines.Perp(along) * side * (w.Rules.majorHalf + 1f);
                    w.Street(CityWork.Line(from, from + CityLines.Perp(along) * side * plan.radius * 2f), CityStreetKind.Street, RoadRank.Minor, null, outside);
                }
            }
        foreach (var m in plan.streets.FindAll(s => s.rank == RoadRank.Major && s.way.kind != WayKind.Bridge))
            foreach (int side in new[] { -1, 1 })
                w.Street(CityLines.Offset(m.way, side * (w.Rules.HalfOf(m.rank) + CityPlans.StreetClear + CityPlans.PlotGap + PlotDeep + w.Rules.laneHalf + 1f)), CityStreetKind.Lane, RoadRank.Lane, null, outside);
    }

    static Vector2 Pivot(CityWork w)
    {
        var shape = w.shape;
        float reach = shape.recipe.Reach, most = float.MinValue;
        var best = Vector2.zero;
        for (float y = -reach; y <= reach; y += 25f)
            for (float x = -reach; x <= reach; x += 25f)
            {
                float h = shape.Natural(new Vector2(x, y));
                if (h > most)
                {
                    most = h;
                    best = new Vector2(x, y);
                }
            }
        return best;
    }

    internal static void Terraces(CityWork w, Vector2 greatAt, CityStreetKind along)
    {
        var plan = w.plan;
        var shape = w.shape;
        var pivot = Pivot(w);
        var stairTop = CityRoads.OnLand(w, plan.quay, pivot, plan.radius * 1.6f);
        var stair = plan.Main;
        if (along == CityStreetKind.Gallery)
        {
            var zig = new List<Vector2>();
            var up = (stairTop - plan.market).sqrMagnitude > 1f ? (stairTop - plan.market).normalized : -plan.seaward;
            var side = CityLines.Perp(up);
            float rise = (stairTop - plan.market).magnitude;
            for (int k = 0; k <= 6; k++) zig.Add(plan.market + up * (rise * k / 6f) + side * ((k % 2 == 0 ? -1f : 1f) * Mathf.Min(40f, rise * 0.15f)));
            var line = new List<Vector2>();
            for (int k = 1; k < zig.Count; k++) line.AddRange(CityWork.Line(zig[k - 1], zig[k]));
            var made = w.Street(line, CityStreetKind.Stair, RoadRank.Major, w.Name(3, "Stair"), p => w.Inside(p, 1.2f));
        }
        else CityRoads.Major(w, plan.market, stairTop, "Stair", true);
        CityRoads.Major(w, plan.market, greatAt, null);
        var level = shape.works.Find(x => x.kind == EarthworkKind.Level);
        float baseH = level != null ? level.level : shape.Natural(plan.market);
        float step = level != null && level.terrace > 0f ? level.terrace : Mathf.Max(w.theme.Rules.terrace, 3f);
        float slope = Mathf.Max(0.05f, Mathf.Abs(shape.Natural(stairTop) - shape.Natural(plan.quay)) / Mathf.Max(20f, (stairTop - plan.quay).magnitude));
        int every = Mathf.Max(1, Mathf.CeilToInt(ContourRows * slope / step));
        float top = shape.Natural(stairTop);
        int made2 = 0;
        for (int k = every; made2 < MostContours && baseH + step * k < top; k += every, made2++)
        {
            float h = baseH + step * (k + 0.39f);
            foreach (var line in Contour(w, h, pivot))
                w.Street(line, along == CityStreetKind.Street ? CityStreetKind.Terrace : along, RoadRank.Minor);
        }
        foreach (var line in Contour(w, baseH + step * 0.39f, pivot, 1f))
            w.Street(line, along == CityStreetKind.Street ? CityStreetKind.Terrace : along, along == CityStreetKind.Street ? RoadRank.Major : RoadRank.Minor);
    }

    internal static void Grid(CityWork w, Vector2 greatAt)
    {
        var plan = w.plan;
        var a = -plan.seaward;
        var b = CityLines.Perp(a);
        float half = GridEvery * 2f;
        var corners = new[] { plan.market + (a + b) * half, plan.market + (a - b) * half, plan.market + (-a - b) * half, plan.market + (-a + b) * half };
        for (int k = 0; k < 4; k++) w.Street(CityWork.Line(corners[k], corners[(k + 1) % 4]), CityStreetKind.Dike, RoadRank.Major, k == 0 ? w.Name(4, "Dike") : null, p => w.Inside(p, 1.2f));
        CityRoads.Major(w, plan.market + a * half, greatAt, null, true);
        int lines = Mathf.Min(MostGridLines, Mathf.CeilToInt(plan.radius / GridEvery));
        for (int i = -lines; i <= lines; i++)
        {
            if (Mathf.Abs(i) <= 2) continue;
            var o = plan.market + b * (i * GridEvery);
            w.Street(CityWork.Line(o - a * plan.radius * 1.2f, o + a * plan.radius * 1.2f), CityStreetKind.Dike, RoadRank.Minor);
            var o2 = plan.market + a * (i * GridEvery);
            w.Street(CityWork.Line(o2 - b * plan.radius * 1.2f, o2 + b * plan.radius * 1.2f), CityStreetKind.Dike, RoadRank.Minor);
        }
        for (int i = -2; i <= 2; i++)
        {
            if (i == 0) continue;
            foreach (int s in new[] { -1, 1 })
            {
                var o = plan.market + b * (i * GridEvery);
                w.Street(CityWork.Line(o + a * s * half, o + a * s * plan.radius * 1.2f), CityStreetKind.Dike, RoadRank.Minor);
                var o2 = plan.market + a * (i * GridEvery);
                w.Street(CityWork.Line(o2 + b * s * half, o2 + b * s * plan.radius * 1.2f), CityStreetKind.Dike, RoadRank.Minor);
            }
        }
        var low = new List<(float h, Vector2 c)>();
        int land = 0;
        for (int i = -lines; i <= lines; i++)
            for (int j = -lines; j <= lines; j++)
            {
                var c = plan.market + a * ((i + 0.5f) * GridEvery) + b * ((j + 0.5f) * GridEvery);
                if (!w.Inside(c) || !w.Land(c, CityPlans.PlotLowest)) continue;
                land++;
                if ((c - plan.quay).magnitude > CityStandings.InnFromQuay && w.shape.Natural(c) < w.shape.Natural(plan.market) - 0.6f) low.Add((w.shape.Natural(c), c));
            }
        low.Sort((x, y) => x.h.CompareTo(y.h));
        int need = (plan.housesWanted + CityHousing.HousesFromHomes(w.theme)) / 2 + w.theme.buildings.Length + GridWorkCells;
        int pans = Mathf.Clamp(land - need, 0, low.Count);
        if (pans < low.Count) plan.gave.Add($"the pans kept to the lowest {pans} cells of the {low.Count} low enough for them, so the houses fit");
        for (int k = 0; k < pans; k++) plan.areas.Add(new CityArea { kind = "pan", at = low[k].c, front = a, width = GridEvery - 8f, depth = GridEvery - 8f });
        foreach (var pan in plan.areas)
            if (pan.kind == "pan") w.MarkCircle(pan.at, (GridEvery - 10f) * 0.5f, CityWork.Kept);
    }

    internal static void Ribs(CityWork w, Vector2 greatAt, bool giant)
    {
        var plan = w.plan;
        var shape = w.shape;
        float turn = shape.recipe.turn;
        var axis = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn));
        var head = plan.market + axis * plan.radius;
        var tail = plan.market - axis * plan.radius;
        if (shape.Natural(CityRoads.OnLand(w, plan.market, tail, plan.radius)) > shape.Natural(CityRoads.OnLand(w, plan.market, head, plan.radius)))
        {
            (head, tail) = (tail, head);
            axis = -axis;
        }
        w.headward = axis;
        var spines = w.Street(CityWork.Line(tail, head), CityStreetKind.Spine, RoadRank.Major, w.Name(5, giant ? "Walk" : "Spine"), p => w.Inside(p, 1.05f));
        var across = CityLines.Perp(axis);
        var from = giant ? plan.quay - plan.seaward * 6f : plan.market + across * CityRoads.Run(w, plan.market, across, plan.radius);
        var to = plan.market - across * CityRoads.Run(w, plan.market, -across, plan.radius);
        w.Street(CityWork.Line(from, to), giant ? CityStreetKind.Girth : CityStreetKind.Street, RoadRank.Major, w.Name(8, giant ? "Girth" : "Cross"), p => w.Inside(p, 1.05f));
        if ((greatAt - head).magnitude > 40f) CityRoads.ToTheGreat(w, greatAt, giant);
        float every = giant ? GirthEvery : RibEvery;
        float span = (head - tail).magnitude;
        int ribs = Mathf.Min(2 * (giant ? MostGirths : MostRibs), Mathf.FloorToInt(span / every));
        var side = CityLines.Perp(axis);
        for (int r = 1; r < ribs; r++)
        {
            var p = tail + axis * (r * every);
            if (!spines.Exists(s => s.way.Nearest(p, out _) < s.way.halfWidth + 2f)) continue;
            if ((p - plan.market).magnitude < plan.marketRadius + every * 0.5f) continue;
            foreach (int s in new[] { -1, 1 })
            {
                var line = new List<Vector2>();
                for (float t = w.Rules.majorHalf + 1f; t <= plan.radius; t += CityPlans.Densify)
                {
                    var q = p + side * s * t - axis * (giant ? 0f : t * t / RibCurve);
                    if (giant && shape.Natural(q) < 1.5f) break;
                    line.Add(q);
                }
                w.Street(line, giant ? CityStreetKind.Girth : CityStreetKind.Rib, RoadRank.Minor);
            }
        }
    }

    internal static void Stilts(CityWork w, Vector2 greatAt)
    {
        var plan = w.plan;
        var hub = plan.quay - plan.seaward * 10f;
        var inland = -plan.seaward;
        float baseA = Mathf.Atan2(inland.y, inland.x);
        for (float d = -80f; d <= 80f; d += SpokeDegrees)
        {
            float a = baseA + d * Mathf.Deg2Rad;
            var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            w.Street(CityWork.Line(hub + dir * 12f, hub + dir * plan.radius * 1.6f), CityStreetKind.Walkway, RoadRank.Major, Mathf.Abs(d) < 1f ? w.Name(6, "Walk") : null);
        }
        CityRoads.Major(w, plan.market, greatAt, null, true);
        for (float r = RingEvery; r <= plan.radius * 1.6f; r += RingEvery)
        {
            var line = new List<Vector2>();
            for (float d = -100f; d <= 100f; d += 2f)
            {
                float a = baseA + d * Mathf.Deg2Rad;
                line.Add(hub + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r);
            }
            w.Street(line, CityStreetKind.Walkway, RoadRank.Minor);
        }
    }

    internal static void Caps(CityWork w, Vector2 greatAt)
    {
        var plan = w.plan;
        var ring = new List<Vector2>();
        float ringR = plan.marketRadius + 40f;
        for (int k = 0; k <= 72; k++)
        {
            float a = k * Mathf.PI * 2f / 72f;
            ring.Add(plan.market + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * ringR);
        }
        w.Street(ring, CityStreetKind.Street, RoadRank.Major, w.Name(7, "Ring"));
        CityRoads.Major(w, plan.market, greatAt, null, true);
        var caps = new List<Vector2>();
        int n = Mathf.CeilToInt(plan.radius / CapEvery);
        for (int i = -n; i <= n && caps.Count < MostCaps; i++)
            for (int j = -n; j <= n && caps.Count < MostCaps; j++)
            {
                var c = plan.market + new Vector2(i, j) * CapEvery + new Vector2(w.U(10 + i * 31 + j) - 0.5f, w.U(400 + i * 17 + j) - 0.5f) * CapEvery * 0.4f;
                if ((c - plan.market).magnitude < ringR + CapRing + 10f || !w.Inside(c) || !w.Land(c, CityPlans.PlotLowest + 0.5f)) continue;
                caps.Add(c);
            }
        foreach (var c in caps)
        {
            plan.areas.Add(new CityArea { kind = "cap", at = c, radius = CapRing + 6f });
            var loop = new List<Vector2>();
            for (int k = 0; k <= 24; k++) loop.Add(c + IslandShape.Compass(k * 15f) * CapLane);
            w.Street(loop, CityStreetKind.Lane, RoadRank.Lane);
            w.MarkCircle(c, CapLane - w.Rules.laneHalf - 0.5f, CityWork.Kept);
        }
        foreach (var c in caps)
        {
            var toward = (plan.market - c).normalized;
            w.Street(CityWork.Line(c + toward * CapLane, plan.market - toward * (ringR - w.Rules.majorHalf)), CityStreetKind.Lane, RoadRank.Minor);
            var near = caps.FindAll(o => o != c);
            near.Sort((x, y) => (x - c).sqrMagnitude.CompareTo((y - c).sqrMagnitude));
            for (int k = 0; k < Mathf.Min(2, near.Count); k++)
                if ((near[k] - c).magnitude < CapEvery * 1.6f && c.x + c.y < near[k].x + near[k].y) w.Bridge(c, near[k], CapHigh);
        }
        plan.caps.AddRange(caps);
    }

    internal static void Hulks(CityWork w)
    {
        var plan = w.plan;
        var type = w.theme.Of(BuildingRole.Great);
        float ring = type.depth * 0.5f + HulkRingClear;
        var loop = new List<Vector2>();
        for (int k = 0; k <= 48; k++) loop.Add(plan.market + IslandShape.Compass(k * 7.5f) * ring);
        w.Street(loop, CityStreetKind.Walkway, RoadRank.Major, w.Name(9, "Ring"));
        var along = CityLines.Perp(plan.wind);
        int rows = Mathf.CeilToInt(plan.radius / HullRow);
        for (int k = -rows; k <= rows; k++)
        {
            var o = plan.market + plan.wind * (k * HullRow + HullRow * 0.5f);
            w.Street(CityWork.Line(o - along * plan.radius, o + along * plan.radius), CityStreetKind.Walkway, RoadRank.Minor);
        }
        for (int k = 0; k < 4; k++)
        {
            var d = IslandShape.Compass(k * 90f + 45f);
            w.Street(CityWork.Line(plan.market + d * (ring + w.Rules.majorHalf), plan.market + d * plan.radius), CityStreetKind.Walkway, RoadRank.Minor);
        }
    }

    static List<List<Vector2>> Contour(CityWork w, float height, Vector2 pivot, float share = 1f)
    {
        var (shape, plan) = (w.shape, w.plan);
        var lines = new List<List<Vector2>>();
        var line = new List<Vector2>();
        var toCentre = plan.centre - pivot;
        float dist = toCentre.magnitude, reach = plan.radius * share;
        float mid = Mathf.Atan2(toCentre.y, toCentre.x), span = dist > reach ? Mathf.Asin(reach / dist) : Mathf.PI;
        float near = Mathf.Max(0f, dist - reach), far = dist + reach;
        int rays = Mathf.Clamp(Mathf.CeilToInt(2f * span * Mathf.Max(dist, reach) / ContourEvery), 8, MostRays);
        Vector2? last = null;
        for (int r = 0; r <= rays; r++)
        {
            float a = mid - span + 2f * span * r / rays;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var hit = Falls(shape, pivot, way, near, far, height);
            bool inside = hit.HasValue && w.Inside(hit.Value, share);
            bool ok = inside && (!last.HasValue || (hit.Value - last.Value).magnitude < ContourJump);
            if (!ok && line.Count > 0)
            {
                lines.Add(line);
                line = new List<Vector2>();
            }
            if (inside) line.Add(hit.Value);
            last = inside ? hit : null;
        }
        if (line.Count > 0) lines.Add(line);
        return lines;
    }

    static Vector2? Falls(IslandShape shape, Vector2 pivot, Vector2 way, float near, float far, float height)
    {
        if (shape.Natural(pivot + way * near) < height) return null;
        float lo = near, hi = near + ContourStep;
        while (hi <= far + ContourStep && shape.Natural(pivot + way * hi) >= height)
        {
            lo = hi;
            hi += ContourStep;
        }
        if (hi > far + ContourStep) return null;
        for (int k = 0; k < 5; k++)
        {
            float mid = (lo + hi) * 0.5f;
            if (shape.Natural(pivot + way * mid) < height) hi = mid;
            else lo = mid;
        }
        return pivot + way * ((lo + hi) * 0.5f);
    }
}
