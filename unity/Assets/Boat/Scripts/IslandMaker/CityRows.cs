using System.Collections.Generic;
using UnityEngine;

// A city's town core and how well its lanes read as corridors (C118, the user after C114's stills: "the lanes still don't read as corridors"; in the core houses join wall to wall along the lane): for a city whose plan rules name a core (CityPlanRules.rowCore), its core is the ground within rowCore of the market's edge, which TownCore lays in blocks and its core streets the minor streets and lanes of the city's own with a point there; Fronted measures a street's two sides within the core as play draws them, every metre: the share of its length a building stands at the building line of (a metre where another street, the market or a square meets it left out) and its widest gap, against a lane's mouth (Mouth: the lane's width and the building line either side), and every gap (Gap); TerraceLanes are the lanes of the plan lying along the lines TownCore laid on the market's terrace (within OnALine of them at more than half their points: a laid lane is cut into pieces later), the ones the share wanted is judged on. C135: a lane's metres beside the market's stalls and troughs or a small square (Unhoused: within BesideMost of its edge, where no house stands by design) are left out of the measure, and each gap's ends and side are given (spans) for the rows to fill.
public static class CityRows
{
    public const float Every = 1f, Clear = 0.5f, OnALine = 1.5f, BesideMost = 12f, MarketReach = 20f, ThingRoom = 3f;
    public const string Stall = "stall", Trough = "trough";

    public readonly struct Frontage
    {
        public readonly float measured, fronted, widestGap;
        public readonly Vector2 gapAt;

        public Frontage(float measured, float fronted, float widestGap, Vector2 gapAt)
        {
            this.measured = measured;
            this.fronted = fronted;
            this.widestGap = widestGap;
            this.gapAt = gapAt;
        }

        public float Share => measured > 0f ? fronted / measured : 1f;
    }

    public static bool InPlay(CityPlan plan) => plan.Rules.rowCore > 0f;

    public static float Mouth(CityPlan plan) => 2f * (plan.Rules.laneHalf + plan.Rules.buildingLine);

    public static bool Core(CityPlan plan, Vector2 p) => InPlay(plan) && Core(plan, p, plan.Rules.rowCore);

    public static bool Core(CityPlan plan, Vector2 p, float reach)
    {
        return (p - plan.market).magnitude <= plan.marketRadius + reach;
    }

    public static bool CoreStreet(CityPlan plan, CityStreet s) => InPlay(plan) && CoreStreet(plan, s, plan.Rules.rowCore);

    public static bool CoreStreet(CityPlan plan, CityStreet s, float reach)
    {
        if (s.island || s.kind == CityStreetKind.Bridge || s.rank == RoadRank.Major || s.way.points.Count < 2) return false;
        foreach (var p in s.way.points)
            if (Core(plan, new Vector2(p.x, p.z), reach)) return true;
        return false;
    }

    public static List<CityStreet> CoreStreets(CityPlan plan, float reach) => plan.streets.FindAll(s => CoreStreet(plan, s, reach));

    public static List<CityStreet> TerraceLanes(CityPlan plan) => plan.streets.FindAll(s => s.rank == RoadRank.Lane && !s.island && s.way.points.Count >= 2 && OnATerraceLane(plan, s));

    static bool OnATerraceLane(CityPlan plan, CityStreet s)
    {
        int on = 0;
        foreach (var p in s.way.points)
            if (NearALine(plan.terraceLanes, new Vector2(p.x, p.z))) on++;
        return on * 2 > s.way.points.Count;
    }

    static bool NearALine(List<List<Vector2>> lines, Vector2 p)
    {
        foreach (var line in lines)
            for (int k = 1; k < line.Count; k++)
            {
                var a = line[k - 1];
                var d = line[k] - a;
                float t = d.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude) : 0f;
                if ((a + d * t - p).magnitude <= OnALine) return true;
            }
        return false;
    }

    public static Vector2 Middle(CityStreet s)
    {
        float half = s.Length * 0.5f, walked = 0f;
        var pts = s.way.points;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            float len = (b - a).magnitude;
            if (walked + len >= half && len > 1e-4f) return Vector2.Lerp(a, b, (half - walked) / len);
            walked += len;
        }
        return new Vector2(pts[pts.Count - 1].x, pts[pts.Count - 1].z);
    }

    public static Frontage Fronted(CityPlan plan, CityStreet s) => Fronted(plan, s, plan.Rules.rowCore);

    public static Frontage Fronted(CityPlan plan, CityStreet s, float reach) => Fronted(plan, s, reach, null);

    public static Frontage Fronted(CityPlan plan, CityStreet s, float reach, List<(Vector2 from, float length)> gaps) => Fronted(plan, s, reach, gaps, null);

    public static Frontage Fronted(CityPlan plan, CityStreet s, float reach, List<(Vector2 from, float length)> gaps, List<(Vector2 from, Vector2 to, Vector2 normal)> spans)
    {
        float line = Line(plan), half = s.way.halfWidth;
        var unhoused = Unhoused(plan);
        var near = new List<CityPlot>();
        var mid = Middle(s);
        float around = s.Length * 0.5f + 40f;
        foreach (var p in plan.plots)
            if ((p.at - mid).magnitude <= around + p.width + p.depth) near.Add(p);
        float measured = 0f, fronted = 0f, widest = 0f;
        var widestAt = mid;
        foreach (int side in new[] { 1, -1 })
        {
            float run = 0f;
            var runFrom = mid;
            var runTo = mid;
            var runNormal = Vector2.zero;
            var pts = s.way.points;
            float carry = 0f;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var b = new Vector2(pts[k].x, pts[k].z);
                float len = (b - a).magnitude;
                if (len < 1e-4f) continue;
                var along = (b - a) / len;
                var normal = new Vector2(-along.y, along.x) * side;
                for (float t = carry; t < len; t += Every)
                {
                    var c = a + along * t;
                    var edge = c + normal * half;
                    if (!Core(plan, c, reach) || Met(plan, s, edge + normal * Clear, line) || Beside(unhoused, edge, normal))
                    {
                        Span(run, runFrom, runTo, runNormal, spans);
                        Gap(ref run, ref widest, ref widestAt, runFrom, gaps);
                        continue;
                    }
                    measured += Every;
                    if (Building(near, edge, normal, line))
                    {
                        fronted += Every;
                        Span(run, runFrom, runTo, runNormal, spans);
                        Gap(ref run, ref widest, ref widestAt, runFrom, gaps);
                    }
                    else
                    {
                        if (run == 0f) runFrom = edge;
                        runTo = edge;
                        runNormal = normal;
                        run += Every;
                    }
                }
                carry = Mathf.Repeat(carry - len, Every);
            }
            Span(run, runFrom, runTo, runNormal, spans);
            Gap(ref run, ref widest, ref widestAt, runFrom, gaps);
        }
        return new Frontage(measured, fronted, widest, widestAt);
    }

    static void Span(float run, Vector2 from, Vector2 to, Vector2 normal, List<(Vector2 from, Vector2 to, Vector2 normal)> spans)
    {
        if (run > 0f) spans?.Add((from, to, normal));
    }

    public static List<(Vector2 at, float radius)> Unhoused(CityPlan plan)
    {
        var unhoused = new List<(Vector2, float)>();
        if (!plan.Rules.Blocks) return unhoused;
        foreach (var t in plan.furniture)
            if ((t.kind == Stall || t.kind == Trough) && (t.at - plan.market).magnitude <= plan.marketRadius + MarketReach) unhoused.Add((t.at, ThingRoom));
        foreach (var a in plan.areas)
            if (CityJoins.IsJoint(a) && a.radius > 0f) unhoused.Add((a.at, a.radius));
        return unhoused;
    }

    static bool Beside(List<(Vector2 at, float radius)> unhoused, Vector2 edge, Vector2 normal)
    {
        foreach (var (at, radius) in unhoused)
        {
            float ahead = Vector2.Dot(at - edge, normal);
            if (ahead < 0f || ahead > BesideMost + radius) continue;
            if (Mathf.Abs(Vector2.Dot(at - edge, new Vector2(normal.y, -normal.x))) <= radius) return true;
        }
        return false;
    }

    static void Gap(ref float run, ref float widest, ref Vector2 widestAt, Vector2 runFrom, List<(Vector2 from, float length)> gaps)
    {
        if (run > 0f) gaps?.Add((runFrom, run));
        if (run > widest) { widest = run; widestAt = runFrom; }
        run = 0f;
    }

    public static float Line(CityPlan plan) => Mathf.Max(plan.Rules.buildingLine, CityPlans.StreetClear + CityPlans.PlotGap) + Clear;

    public static bool Met(CityPlan plan, CityStreet s, Vector2 p, float line)
    {
        if ((p - plan.market).magnitude <= plan.marketRadius + line) return true;
        foreach (var a in plan.areas)
            if (CityJoins.IsJoint(a) && a.radius > 0f && (p - a.at).magnitude <= a.radius + line) return true;
        foreach (var o in plan.streets)
        {
            if (o == s || o.kind == CityStreetKind.Bridge || o.way.points.Count < 2) continue;
            if (o.way.Near(p) && o.way.Nearest(p, out _) <= o.way.halfWidth + line) return true;
        }
        return false;
    }

    static bool Building(List<CityPlot> near, Vector2 edge, Vector2 normal, float line) => FrontedBy(near, edge, normal, line) != null;

    public static CityPlot FrontedBy(List<CityPlot> near, Vector2 edge, Vector2 normal, float line)
    {
        for (float k = 0f; k <= line + 1e-3f; k += Clear)
        {
            var q = edge + normal * k;
            foreach (var p in near)
                if (Within(p, q)) return p;
        }
        return null;
    }

    public static bool Within(CityPlot p, Vector2 q)
    {
        var d = q - p.Building;
        return Mathf.Abs(Vector2.Dot(d, p.Side)) <= p.BuildingWidth * 0.5f + 1e-3f && Mathf.Abs(Vector2.Dot(d, p.front)) <= p.BuildingDepth * 0.5f + 1e-3f;
    }
}
