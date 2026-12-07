using System.Collections.Generic;
using UnityEngine;

// A town core laid in blocks before its houses (C118, the user, 2026-12-04, "Lay blocks first", and 2026-12-05, round 3: "lay the blocks along the market's own terrace, lanes on its contour, cross lanes down the banks as stairs"; chalk's, by its plan rules): within rowCore of the market's edge, lanes square to the hill's fall (Fall: the plane fitted to the island's own ground over the core, so they lie along the terraces' contour) every blockEvery (a row, its yard, the next row's yard and its row), kept to the market's own terrace (OnTheMarketsTerrace: within TerraceSlack of the market's height and flat, Tread), and cross lanes down the fall line at the blocks' ends every blockLong, a piece on each terrace with a terrace stair between them down each bank (CityPlan.bankStairs, which StreetBeds puts in the plan's stairs where the pieces still end there); none inside a block and no later street or lane on the market's terrace in the core but one within WorkReach of a building that is not a home (its way to the street, ByAWork); then, before the works are placed, rows of the city's house, side wall to side wall, along both sides of each of those lanes and each major road in the core, their fronts at the building line and as deep as half the block (Rows), never on the quay's ground (QuaysGround: within QuayKeep of the quay or ShoreKeep of the sea, which the fish landing and the inn by the quay keep by rule); and last, before the street beds, the gaps along the market's terrace's lanes as laid at the end (CityPlan.terraceLanes, CityRows.TerraceLanes; the user, 2026-12-05: the 80% is theirs alone) filled with row plots as narrow as 4.5 m and as shallow as a corner needs, an end house's yard given up to the house facing the lane beside it (Yard, Trimmed). A kind whose plan rules name no blocks lays none. C135: after the rows, each gap left along a lane (CityRows' spans) first draws the row house standing back off it up to EndShift to the building line (Closer: the end houses at a bend or a crossing), then is filled with row plots as wide as it allows (Gaps); a row may be laid outside the core along the main street (C123).
public static class TownCore
{
    public const float Overlap = 0.3f, SetBack = 0.5f, Closed = 4f, Slide = 1f, WorkReach = 12f, FallCell = 8f, TerraceSlack = 2f, TreadReach = 3f, TreadSlope = 0.2f, QuayKeep = 40f, ShoreKeep = 16f, BankDrop = 3f, BankAcross = 40f, YardKept = 0.5f, CornerShare = 0.6f, EndShift = 6f;

    public static bool InPlay(CityPlan plan) => plan.theme != null && plan.Rules.Blocks;

    public static bool InCore(CityPlan plan, Vector2 p) => (p - plan.market).magnitude <= plan.marketRadius + plan.Rules.rowCore;

    public static int Lay(CityWork w)
    {
        var plan = w.plan;
        if (!InPlay(plan) || w.afloat) return 0;
        float reach = plan.marketRadius + plan.Rules.rowCore, every = plan.Rules.blockEvery, apart = plan.Rules.blockLong;
        var down = Fall(w.shape, plan.market, reach);
        var along = new Vector2(-down.y, down.x);
        float terrace = w.H(plan.market);
        bool InTheCore(Vector2 p) => w.Inside(p) && InCore(plan, p) && (p - plan.market).magnitude > plan.marketRadius + w.Rules.majorHalf;
        bool OnTheTerrace(Vector2 p) => InTheCore(p) && OnTheMarketsTerrace(w, p, terrace);
        bool OnATread(Vector2 p) => InTheCore(p) && Tread(w, p);
        var lanes = new List<CityStreet>();
        for (int k = 1; k * every < reach; k++)
            foreach (int side in new[] { 1, -1 })
            {
                float off = side * k * every, run = Mathf.Sqrt(reach * reach - off * off);
                var mid = plan.market + down * off;
                lanes.AddRange(w.Street(CityWork.Line(mid - along * run, mid + along * run), CityStreetKind.Lane, RoadRank.Lane, null, OnTheTerrace));
            }
        var cross = new List<CityStreet>();
        for (int j = 1; j * apart - apart * 0.5f < reach; j++)
            foreach (int side in new[] { 1, -1 })
            {
                float at = side * (j * apart - apart * 0.5f), run = Mathf.Sqrt(Mathf.Max(0f, reach * reach - at * at));
                var mid = plan.market + along * at;
                var pieces = w.Street(CityWork.Line(mid - down * run, mid + down * run), CityStreetKind.Lane, RoadRank.Lane, null, OnATread);
                for (int k = 0; k + 1 < pieces.Count; k++)
                {
                    var top = pieces[k].way.points[pieces[k].way.points.Count - 1];
                    var foot = pieces[k + 1].way.points[0];
                    if (top.y - foot.y >= BankDrop && new Vector2(top.x - foot.x, top.z - foot.z).magnitude <= BankAcross) plan.bankStairs.Add(new CityStair { street = pieces[k], top = top, foot = foot });
                }
                cross.AddRange(pieces);
                foreach (var c in pieces.FindAll(c => OnTheMarketsTerrace(w, CityRows.Middle(c), terrace))) plan.terraceLanes.Add(Line(c));
            }
        w.blocked = p => (p - plan.market).magnitude <= reach - Closed && OnTheMarketsTerrace(w, p, terrace) && !ByAWork(plan, p);
        plan.terraceLanes.InsertRange(0, lanes.ConvertAll(Line));
        w.coreLanes.AddRange(lanes);
        w.coreLanes.AddRange(cross);
        plan.gave.Add($"the town core laid in blocks first, along the market's terrace: {lanes.Count} lanes on its contour {every:0} m apart and {cross.Count} cross lanes down the banks at their ends");
        return lanes.Count;
    }

    static List<Vector2> Line(CityStreet s) => s.way.points.ConvertAll(p => new Vector2(p.x, p.z));

    public static Vector2 Fall(IslandShape shape, Vector2 middle, float reach)
    {
        float sxx = 0f, sxy = 0f, syy = 0f, sxh = 0f, syh = 0f, sh = 0f;
        int n = 0;
        for (float y = -reach; y <= reach; y += FallCell)
            for (float x = -reach; x <= reach; x += FallCell)
            {
                if (x * x + y * y > reach * reach) continue;
                float h = shape.Unworked(middle + new Vector2(x, y));
                sxx += x * x; sxy += x * y; syy += y * y; sxh += x * h; syh += y * h; sh += h;
                n++;
            }
        float det = sxx * syy - sxy * sxy;
        if (n == 0 || Mathf.Abs(det) < 1e-6f) return Vector2.down;
        var up = new Vector2((sxh * syy - syh * sxy) / det, (syh * sxx - sxh * sxy) / det);
        return up.sqrMagnitude > 1e-10f ? -up.normalized : Vector2.down;
    }

    public static bool OnTheMarketsTerrace(CityWork w, Vector2 p, float terrace) => Mathf.Abs(w.H(p) - terrace) <= TerraceSlack && Tread(w, p);

    public static bool Tread(CityWork w, Vector2 p)
    {
        float h = w.H(p);
        foreach (var d in new[] { Vector2.right, Vector2.up, Vector2.left, Vector2.down })
            if (Mathf.Abs(w.H(p + d * TreadReach) - h) > TreadReach * TreadSlope) return false;
        return true;
    }

    public static int Rows(CityWork w)
    {
        var plan = w.plan;
        if (!InPlay(plan) || w.afloat) return 0;
        var majors = plan.streets.FindAll(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge && s.way.points.Count >= 2);
        var house = plan.theme.Of(BuildingRole.House);
        int laid = 0;
        foreach (var s in w.coreLanes.FindAll(plan.streets.Contains)) laid += Rows(w, s, house);
        foreach (var s in majors) laid += Rows(w, s, house);
        plan.gave.Add($"{laid} houses in rows along the core's lanes and major roads");
        return laid;
    }

    public static bool ByAWork(CityPlan plan, Vector2 p)
    {
        foreach (var q in plan.plots)
            if (!q.row && !CityPlans.Home(q) && (q.at - p).magnitude <= q.width + q.depth + WorkReach) return true;
        return false;
    }

    public static List<CityPlot> RowsLast(List<CityPlot> plots)
    {
        var order = plots.FindAll(p => !p.row);
        order.AddRange(plots.FindAll(p => p.row));
        return order;
    }

    public static float DepthFor(CityPlan plan, CityStreet s) => (plan.Rules.blockEvery - plan.Rules.laneHalf - s.way.halfWidth) * 0.5f - CityPlans.StreetClear - CityPlans.PlotGap - CityPlans.PlotGap * 0.5f;

    public static int Rows(CityWork w, CityStreet s, BuildingType house) => Rows(w, s, house, house == null ? 0f : house.width, null);

    public static int Rows(CityWork w, CityStreet s, BuildingType house, float pitch, System.Func<CityPlot, bool> ok, bool core = true)
    {
        var plan = w.plan;
        if (house == null) return 0;
        float deep = Mathf.Max(house.depth, DepthFor(plan, s));
        float front = s.way.halfWidth + CityPlans.StreetClear + CityPlans.PlotGap;
        int laid = 0;
        foreach (int side in new[] { 1, -1 })
            for (float t = pitch * 0.5f, step = pitch; t <= s.Length - pitch * 0.5f; t += step)
            {
                step = Slide;
                var p = At(s, t, out var dir);
                var normal = new Vector2(-dir.y, dir.x) * side;
                foreach (var (back, depth) in ok == null ? new[] { (0f, deep), (SetBack, deep - SetBack) } : new[] { (0f, deep), (SetBack, deep - SetBack), (0f, house.depth), (0f, house.depth * CornerShare), (0f, house.depth * CornerShare * CornerShare) })
                {
                    var at = p + normal * (front + back + (depth + back) * 0.5f);
                    if (core && !InCore(plan, at) || !core && !w.Inside(at)) break;
                    var put = Put(w, house, at, -normal, pitch, depth, ok);
                    if (put == null) continue;
                    put.street = s;
                    put.side = side;
                    laid++;
                    step = pitch;
                    break;
                }
            }
        return laid;
    }

    public static int Gaps(CityWork w, CityStreet s, BuildingType house, float narrowest, System.Func<CityPlot, bool> ok, bool core, System.Func<CityPlot, bool> drawn)
    {
        var plan = w.plan;
        if (house == null) return 0;
        var spans = new List<(Vector2 from, Vector2 to, Vector2 normal)>();
        CityRows.Fronted(plan, s, core ? plan.Rules.rowCore : float.PositiveInfinity, null, spans);
        float front = CityPlans.StreetClear + CityPlans.PlotGap;
        float deep = Mathf.Max(house.depth, DepthFor(plan, s));
        int laid = 0;
        foreach (var (from, to, normal) in spans)
            foreach (var at in new[] { from, (from + to) * 0.5f, to })
                Closer(w, at, normal, front, ok, drawn);
        spans.Clear();
        CityRows.Fronted(plan, s, core ? plan.Rules.rowCore : float.PositiveInfinity, null, spans);
        foreach (var (from, to, normal) in spans)
        {
            float length = (to - from).magnitude + CityRows.Every;
            if (length < narrowest) continue;
            var along = (to - from).sqrMagnitude > 1e-6f ? (to - from).normalized : new Vector2(normal.y, -normal.x);
            var start = from - along * (CityRows.Every * 0.5f);
            for (float cursor = 0f; length - cursor >= narrowest;)
            {
                CityPlot put = null;
                float width = Mathf.Min(house.width, length - cursor);
                for (; width >= narrowest - 1e-3f && put == null; width -= 1f)
                    foreach (float depth in new[] { deep, house.depth, house.depth * CornerShare, house.depth * CornerShare * CornerShare })
                    {
                        var at = start + along * (cursor + width * 0.5f) + normal * (front + depth * 0.5f);
                        if (core && !InCore(plan, at) || !core && !w.Inside(at)) continue;
                        put = Put(w, house, at, -normal, width, depth, ok);
                        if (put != null) break;
                    }
                if (put == null)
                {
                    cursor += Slide;
                    continue;
                }
                put.street = s;
                put.side = SideOf(s, put.at);
                laid++;
                cursor += put.width;
            }
        }
        return laid;
    }

    static bool Closer(CityWork w, Vector2 edge, Vector2 normal, float front, System.Func<CityPlot, bool> ok, System.Func<CityPlot, bool> drawn)
    {
        var plan = w.plan;
        CityPlot q = null;
        float off = 0f;
        for (float k = CityRows.Line(plan); k <= CityRows.Line(plan) + EndShift && q == null; k += CityRows.Clear)
            foreach (var p in plan.plots)
                if (p.row && drawn(p) && (p.at - edge).magnitude <= p.width + p.depth + EndShift && CityRows.Within(p, edge + normal * k))
                {
                    q = p;
                    off = k;
                    break;
                }
        if (q == null) return false;
        var was = q.at;
        var move = -normal * (off - front);
        w.Unplace(q);
        q.at = was + move;
        bool clear = ok(q) && !plan.plots.Exists(o => (o.at - q.at).magnitude < o.width + o.depth + q.width + q.depth && Overlaps(o, q)) && !plan.open.Exists(o => (o.at - q.at).magnitude < o.width + o.depth + q.width + q.depth && Overlaps(o, q));
        if (clear && w.PutBack(q) != null) return true;
        q.at = was;
        w.PutBack(q);
        return false;
    }

    static int SideOf(CityStreet s, Vector2 p)
    {
        var pts = s.way.points;
        int best = 1;
        float near = float.MaxValue;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var ab = new Vector2(pts[k].x, pts[k].z) - a;
            if (ab.sqrMagnitude < 1e-8f) continue;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            float d = (a + ab * t - p).sqrMagnitude;
            if (d >= near) continue;
            near = d;
            best = ab.x * (p - a).y - ab.y * (p - a).x > 0f ? 1 : -1;
        }
        return best;
    }

    public static bool QuaysGround(CityWork w, Vector2 at)
    {
        if ((at - w.plan.quay).magnitude <= QuayKeep) return true;
        for (int k = 0; k < 8; k++)
            if (w.H(at + new Vector2(Mathf.Cos(k * Mathf.PI / 4f), Mathf.Sin(k * Mathf.PI / 4f)) * ShoreKeep) < 0f) return true;
        return false;
    }

    static CityPlot Put(CityWork w, BuildingType house, Vector2 at, Vector2 front, float width, float depth, System.Func<CityPlot, bool> ok)
    {
        if (QuaysGround(w, at)) return null;
        var p = new CityPlot { type = house, at = at, front = front.normalized, width = width, depth = depth, row = true };
        var over = new List<CityPlot>();
        foreach (var q in w.plan.plots)
            if ((q.at - at).magnitude < width + depth + q.width + q.depth && Overlaps(p, q)) over.Add(q);
        if (ok != null)
            foreach (var q in w.plan.open)
                if ((q.at - at).magnitude < width + depth + q.width + q.depth && Overlaps(p, q)) return null;
        if (over.Count > 0 && (ok == null || !over.TrueForAll(q => Yard(q) > 0f && !Overlaps(p, Trimmed(q))))) return null;
        if (ok != null && !ok(p)) return null;
        var kept = new List<(CityPlot q, Vector2 at, float depth)>();
        foreach (var q in over)
        {
            kept.Add((q, q.at, q.depth));
            w.Unplace(q);
            var t = Trimmed(q);
            q.at = t.at;
            q.depth = t.depth;
        }
        foreach (var (q, _, _) in kept) w.PutBack(q);
        var r = kept.TrueForAll(k => w.plan.plots.Contains(k.q)) ? w.PutBack(p) : null;
        if (r == null)
        {
            foreach (var (q, was, deep) in kept)
            {
                w.Unplace(q);
                q.at = was;
                q.depth = deep;
            }
            foreach (var (q, _, _) in kept) w.PutBack(q);
            return null;
        }
        return r;
    }

    static float Yard(CityPlot q) => q.row && CityPlans.Home(q) ? q.depth - q.BuildingDepth - YardKept : 0f;

    static CityPlot Trimmed(CityPlot q)
    {
        float depth = q.depth - Mathf.Max(0f, Yard(q));
        return new CityPlot { type = q.type, at = q.at + q.front * ((q.depth - depth) * 0.5f), front = q.front, width = q.width, depth = depth, form = q.form };
    }

    public static bool Overlaps(CityPlot a, CityPlot b)
    {
        foreach (var q in Inner(a))
            if (Inside(b, q)) return true;
        foreach (var q in Inner(b))
            if (Inside(a, q)) return true;
        return false;
    }

    static IEnumerable<Vector2> Inner(CityPlot p)
    {
        float hw = p.width * 0.5f - Overlap, hd = p.depth * 0.5f - Overlap;
        foreach (float i in new[] { -1f, -0.5f, 0f, 0.5f, 1f })
            foreach (float j in new[] { -1f, -0.5f, 0f, 0.5f, 1f })
                yield return p.at + p.Side * (hw * i) + p.front * (hd * j);
    }

    static bool Inside(CityPlot p, Vector2 q)
    {
        var d = q - p.at;
        return Mathf.Abs(Vector2.Dot(d, p.Side)) < p.width * 0.5f && Mathf.Abs(Vector2.Dot(d, p.front)) < p.depth * 0.5f;
    }

    static Vector2 At(CityStreet s, float at, out Vector2 dir)
    {
        var pts = s.way.points;
        float walked = 0f;
        dir = Vector2.right;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            float len = (b - a).magnitude;
            if (len < 1e-4f) continue;
            dir = (b - a) / len;
            if (walked + len >= at) return a + dir * (at - walked);
            walked += len;
        }
        return new Vector2(pts[pts.Count - 1].x, pts[pts.Count - 1].z);
    }
}
