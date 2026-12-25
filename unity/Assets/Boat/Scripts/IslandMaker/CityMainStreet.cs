using System.Collections.Generic;
using UnityEngine;

// A city's one main street (C123, from C121's eye-height read; the user's town design by the five, docs/design/research_notes/town-design-five-ingredients.md: a path the player can follow): for a city whose plan rules give its street order (CityPlanRules.mainStreet, street, lane: each order's width, floor and what fronts it), the way a walker takes from the quay through the harbour square to the market and on to the great building, by the streets and squares (CityNetwork), the wider and higher-ranked streets dearer to leave (Cost); Mark makes that way's major streets the main street (CityStreet.main), and Floors gives each street its order's floor (CityStreet.floor, which play draws: CityPaving); Measure reads any plan's way: its length, the metres on the main street, its narrowest and the widest other street, and its two sides fronted at the building line (CityRows) and by shops and works, every Every metres, where a square, the market or another street meets it left out.
public static class CityMainStreet
{
    public const float Every = 2f, MajorCost = 1.5f, MinorCost = 4f, LaneCost = 10f;

    public sealed class Read
    {
        public float length, onMain, measured, fronted, shops, narrowest = float.PositiveInfinity, widestOther;
        public readonly List<(CityStreet street, float metres)> pieces = new();
        public readonly List<Vector2> line = new();

        public float FrontedShare => measured > 0f ? fronted / measured : 0f;

        public float ShopShare => fronted > 0f ? shops / fronted : 0f;

        public float MainShare => length > 0f ? onMain / length : 0f;
    }

    public static float Cost(CityStreet s)
    {
        if (s == null || s.main) return 1f;
        return s.rank == RoadRank.Major ? MajorCost : s.rank == RoadRank.Minor ? MinorCost : LaneCost;
    }

    public static Vector2 GreatDoor(CityPlan plan) => plan.great == null ? plan.market : plan.great.at + plan.great.front * (plan.great.depth * 0.5f);

    public static List<int> Way(CityNetwork net)
    {
        var plan = net.plan;
        var way = net.RouteNodes(net.Nearest(plan.quay), net.market, Cost);
        if (plan.great != null)
        {
            var on = net.RouteNodes(net.market, net.Nearest(GreatDoor(plan)), Cost);
            if (on.Count > 0 && way.Count > 0) way.AddRange(on.GetRange(1, on.Count - 1));
        }
        return way;
    }

    public static int Mark(CityPlan plan)
    {
        if (!plan.Rules.Ordered) return 0;
        var net = new CityNetwork(plan);
        int marked = 0;
        foreach (int n in Way(net))
        {
            var s = net.streetOf[n];
            if (s == null || s.main || s.rank != RoadRank.Major) continue;
            s.main = true;
            marked++;
        }
        return marked;
    }

    public static Read Measure(CityPlan plan)
    {
        var read = new Read();
        var net = new CityNetwork(plan);
        var way = Way(net);
        float line = CityRows.Line(plan);
        var seen = new HashSet<CityStreet>();
        for (int k = 0; k < way.Count; k++)
        {
            read.line.Add(net.nodes[way[k]]);
            if (k == 0) continue;
            var a = net.nodes[way[k - 1]];
            var b = net.nodes[way[k]];
            float len = (b - a).magnitude;
            read.length += len;
            var s = net.streetOf[way[k]] ?? net.streetOf[way[k - 1]];
            if (s == null) continue;
            if (read.pieces.Count > 0 && read.pieces[read.pieces.Count - 1].street == s) read.pieces[read.pieces.Count - 1] = (s, read.pieces[read.pieces.Count - 1].metres + len);
            else read.pieces.Add((s, len));
            seen.Add(s);
            if (s.main) read.onMain += len;
            read.narrowest = Mathf.Min(read.narrowest, s.way.halfWidth * 2f);
            if (len < 1e-3f || net.streetOf[way[k]] != net.streetOf[way[k - 1]]) continue;
            var along = (b - a) / len;
            foreach (int side in new[] { 1, -1 })
            {
                var normal = new Vector2(-along.y, along.x) * side;
                var edge = (a + b) * 0.5f + normal * s.way.halfWidth;
                if (CityRows.Met(plan, s, edge + normal * CityRows.Clear, line)) continue;
                read.measured += len;
                var by = CityRows.FrontedBy(plan.plots, edge, normal, line);
                if (by == null) continue;
                read.fronted += len;
                if (!CityPlans.Home(by)) read.shops += len;
            }
        }
        foreach (var s in plan.streets)
            if (!seen.Contains(s) && !s.main && s.kind != CityStreetKind.Bridge && CityNetwork.Belongs(plan, s)) read.widestOther = Mathf.Max(read.widestOther, s.way.halfWidth * 2f);
        if (float.IsPositiveInfinity(read.narrowest)) read.narrowest = 0f;
        return read;
    }

    public static int Floors(CityPlan plan)
    {
        if (!plan.Rules.Ordered) return 0;
        int set = 0;
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge || s.kind == CityStreetKind.Stair) continue;
            s.floor = plan.Rules.OrderOf(s).floor;
            set++;
        }
        return set;
    }
}
