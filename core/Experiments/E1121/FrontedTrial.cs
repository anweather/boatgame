// The experiment's copy of CityRows.Fronted (C118) with each building a four-cornered footprint instead of a plot's rectangle: the same walk every metre along both sides of a street, the same metres left out (outside the core, met by another street or the market, beside a stall or a small square), the same look up to the building line for a building; on a test lane nothing is left out.
using System.Collections.Generic;
using UnityEngine;

public static class FrontedTrial
{
    public static CityRows.Frontage Fronted(CityPlan plan, CityStreet s, float reach, List<FootprintTrial> buildings, List<(Vector2 from, float length)> gaps = null)
    {
        var unhoused = CityRows.Unhoused(plan);
        float line = CityRows.Line(plan);
        return Walk(Points(s), s.way.halfWidth, line, buildings, (c, edge, normal) => !CityRows.Core(plan, c, reach) || CityRows.Met(plan, s, edge + normal * CityRows.Clear, line) || Beside(unhoused, edge, normal), gaps);
    }

    public static CityRows.Frontage Fronted(List<Vector2> lane, float half, float line, List<FootprintTrial> buildings, List<(Vector2 from, float length)> gaps = null) => Walk(lane, half, line, buildings, (c, edge, normal) => false, gaps);

    public static List<Vector2> Points(CityStreet s) => s.way.points.ConvertAll(p => new Vector2(p.x, p.z));

    static CityRows.Frontage Walk(List<Vector2> pts, float half, float line, List<FootprintTrial> buildings, System.Func<Vector2, Vector2, Vector2, bool> leftOut, List<(Vector2 from, float length)> gaps)
    {
        float measured = 0f, fronted = 0f, widest = 0f;
        var widestAt = pts[0];
        foreach (int side in new[] { 1, -1 })
        {
            float run = 0f;
            var runFrom = pts[0];
            float carry = 0f;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = pts[k - 1];
                var b = pts[k];
                float len = (b - a).magnitude;
                if (len < 1e-4f) continue;
                var along = (b - a) / len;
                var normal = new Vector2(-along.y, along.x) * side;
                for (float t = carry; t < len; t += CityRows.Every)
                {
                    var c = a + along * t;
                    var edge = c + normal * half;
                    if (leftOut(c, edge, normal))
                    {
                        Gap(ref run, ref widest, ref widestAt, runFrom, gaps);
                        continue;
                    }
                    measured += CityRows.Every;
                    if (Building(buildings, edge, normal, line))
                    {
                        fronted += CityRows.Every;
                        Gap(ref run, ref widest, ref widestAt, runFrom, gaps);
                    }
                    else
                    {
                        if (run == 0f) runFrom = edge;
                        run += CityRows.Every;
                    }
                }
                carry = Mathf.Repeat(carry - len, CityRows.Every);
            }
            Gap(ref run, ref widest, ref widestAt, runFrom, gaps);
        }
        return new CityRows.Frontage(measured, fronted, widest, widestAt);
    }

    static bool Beside(List<(Vector2 at, float radius)> unhoused, Vector2 edge, Vector2 normal)
    {
        foreach (var (at, radius) in unhoused)
        {
            float ahead = Vector2.Dot(at - edge, normal);
            if (ahead < 0f || ahead > CityRows.BesideMost + radius) continue;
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

    static bool Building(List<FootprintTrial> buildings, Vector2 edge, Vector2 normal, float line)
    {
        for (float k = 0f; k <= line + 1e-3f; k += CityRows.Clear)
        {
            var q = edge + normal * k;
            foreach (var b in buildings)
                if (b.Contains(q)) return true;
        }
        return false;
    }
}
