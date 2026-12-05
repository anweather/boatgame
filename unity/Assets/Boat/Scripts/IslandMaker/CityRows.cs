using System.Collections.Generic;
using UnityEngine;

// A city's town core and how well its lanes read as corridors (C118, the user after C114's stills: "the lanes still don't read as corridors"; in the core houses join wall to wall along the lane): for a city whose plan rules name a core (CityPlanRules.rowCore), its core is the ground within rowCore of the market's or a square's edge and its core streets the minor streets and lanes of the city's own with a point there; Fronted measures a street's two sides within the core as play draws them, every metre: the share of its length a building stands at the building line of (a metre where another street, the market or a square meets it left out) and its widest gap, against a lane's mouth (Mouth: the lane's width and the building line either side).
public static class CityRows
{
    public const float Every = 1f, Clear = 0.5f;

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
        if ((p - plan.market).magnitude <= plan.marketRadius + reach) return true;
        foreach (var a in plan.areas)
            if (CitySquares.IsSquare(a) && (p - a.at).magnitude <= a.radius + reach) return true;
        return false;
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

    public static Frontage Fronted(CityPlan plan, CityStreet s, float reach)
    {
        float line = Mathf.Max(plan.Rules.buildingLine, CityPlans.StreetClear + CityPlans.PlotGap) + Clear, half = s.way.halfWidth;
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
                    if (!Core(plan, c, reach) || Met(plan, s, edge + normal * Clear, line))
                    {
                        if (run > widest) { widest = run; widestAt = runFrom; }
                        run = 0f;
                        continue;
                    }
                    measured += Every;
                    if (Building(near, edge, normal, line))
                    {
                        fronted += Every;
                        if (run > widest) { widest = run; widestAt = runFrom; }
                        run = 0f;
                    }
                    else
                    {
                        if (run == 0f) runFrom = edge;
                        run += Every;
                    }
                }
                carry = Mathf.Repeat(carry - len, Every);
            }
            if (run > widest) { widest = run; widestAt = runFrom; }
        }
        return new Frontage(measured, fronted, widest, widestAt);
    }

    static bool Met(CityPlan plan, CityStreet s, Vector2 p, float line)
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

    static bool Building(List<CityPlot> near, Vector2 edge, Vector2 normal, float line)
    {
        for (float k = 0f; k <= line + 1e-3f; k += Clear)
        {
            var q = edge + normal * k;
            foreach (var p in near)
                if (Within(p, q)) return true;
        }
        return false;
    }

    public static bool Within(CityPlot p, Vector2 q)
    {
        var d = q - p.Building;
        return Mathf.Abs(Vector2.Dot(d, p.Side)) <= p.BuildingWidth * 0.5f + 1e-3f && Mathf.Abs(Vector2.Dot(d, p.front)) <= p.BuildingDepth * 0.5f + 1e-3f;
    }
}
