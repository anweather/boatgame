using System.Collections.Generic;
using UnityEngine;

// A city's streets measured as play lays them on the ground as drawn (C85): each street a ribbon along its line every Step, in strips AcrossEvery wide, each corner Above the ground under it (as play laid every street before C85) or, for a street with a bed (CityStreet.level), Above its line's height level across (CityPaving.Street); its side-to-side tilt (the two edges' heights against its width) at every point along it, and the ground as drawn read every SampleEvery over each strip against the ribbon's own triangles: where the ground stands above the surface (Above), where the surface stands more than Floats over the ground (floating), and of those the points on a street's own edges that lie on no other street (sides: where it would be seen standing over its ground from beside), outside the market's square, which is laid over the streets.
public sealed class CityStreetLevel
{
    public const float Step = 2f, AcrossEvery = 1.5f, Above = 0.05f, SampleEvery = 0.5f, Floats = 0.3f;

    public struct Spot
    {
        public CityStreet street;
        public Vector2 at;
        public float by;
    }

    public readonly CityPlan plan;
    public readonly System.Func<Vector2, float> ground;
    public readonly List<Spot> above = new(), floating = new(), sides = new(), tilts = new();
    public readonly Dictionary<CityStreet, Spot> worst = new();
    public int samples;

    public CityStreetLevel(CityPlan plan, System.Func<Vector2, float> ground, bool level)
    {
        this.plan = plan;
        this.ground = ground;
        foreach (var s in plan.streets) Measure(s, level && s.level);
    }

    public static void Line(CityStreet street, List<Vector2> line, List<float> laid)
    {
        var pts = street.way.points;
        line.Clear();
        laid.Clear();
        if (pts.Count < 2) return;
        line.Add(new Vector2(pts[0].x, pts[0].z));
        laid.Add(pts[0].y);
        for (int i = 1; i < pts.Count; i++)
        {
            var a = new Vector2(pts[i - 1].x, pts[i - 1].z);
            var b = new Vector2(pts[i].x, pts[i].z);
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Step));
            for (int j = 1; j <= n; j++)
            {
                line.Add(Vector2.Lerp(a, b, j / (float)n));
                laid.Add(Mathf.Lerp(pts[i - 1].y, pts[i].y, j / (float)n));
            }
        }
    }

    public static Vector2 Side(List<Vector2> line, int i)
    {
        var dir = (i + 1 < line.Count ? line[i + 1] : line[i]) - (i > 0 ? line[i - 1] : line[i]);
        if (dir.sqrMagnitude < 1e-6f) dir = Vector2.up;
        dir.Normalize();
        return new Vector2(dir.y, -dir.x);
    }

    public bool InMarket(Vector2 p)
    {
        foreach (var a in plan.areas)
            if (a.kind == CityYard.Square && (p - a.at).magnitude <= a.radius) return true;
        return false;
    }

    void Measure(CityStreet s, bool level)
    {
        var line = new List<Vector2>();
        var laid = new List<float>();
        Line(s, line, laid);
        if (line.Count < 2) return;
        float half = Mathf.Max(0.6f, s.way.halfWidth);
        int across = Mathf.Max(1, Mathf.CeilToInt(half * 2f / AcrossEvery));
        var corners = new Vector2[line.Count, across + 1];
        var heights = new float[line.Count, across + 1];
        var most = new Spot { street = s, by = -1f };
        for (int i = 0; i < line.Count; i++)
        {
            var side = Side(line, i);
            for (int c = 0; c <= across; c++)
            {
                var q = line[i] + side * (-half + half * 2f * c / across);
                corners[i, c] = q;
                heights[i, c] = (level ? laid[i] : ground(q)) + Above;
            }
            if (InMarket(line[i])) continue;
            float tilt = Mathf.Atan(Mathf.Abs(heights[i, across] - heights[i, 0]) / (half * 2f)) * Mathf.Rad2Deg;
            var t = new Spot { street = s, at = line[i], by = tilt };
            tilts.Add(t);
            if (tilt > most.by) most = t;
        }
        if (most.by >= 0f) worst[s] = most;
        for (int i = 0; i + 1 < line.Count; i++)
        {
            int along = Mathf.Max(1, Mathf.CeilToInt((line[i + 1] - line[i]).magnitude / SampleEvery));
            for (int c = 0; c < across; c++)
            {
                int wide = Mathf.Max(1, Mathf.CeilToInt(half * 2f / across / SampleEvery));
                for (int a = 0; a <= along; a++)
                    for (int b = 0; b <= wide; b++)
                    {
                        float u = a / (float)along, v = b / (float)wide;
                        var p = Vector2.Lerp(Vector2.Lerp(corners[i, c], corners[i + 1, c], u), Vector2.Lerp(corners[i, c + 1], corners[i + 1, c + 1], u), v);
                        if (InMarket(p)) continue;
                        float l0 = heights[i, c], l1 = heights[i + 1, c], r0 = heights[i, c + 1], r1 = heights[i + 1, c + 1];
                        float surface = u + v <= 1f ? l0 + u * (l1 - l0) + v * (r0 - l0) : r1 + (1f - u) * (r0 - r1) + (1f - v) * (l1 - r1);
                        float g = ground(p);
                        samples++;
                        if (g > surface + 1e-3f) above.Add(new Spot { street = s, at = p, by = g - surface });
                        else if (surface - g > Floats)
                        {
                            floating.Add(new Spot { street = s, at = p, by = surface - g });
                            if (((c == 0 && b == 0) || (c == across - 1 && b == wide)) && !OnAnother(s, p)) sides.Add(new Spot { street = s, at = p, by = surface - g });
                        }
                    }
            }
        }
    }

    public bool OnAnother(CityStreet s, Vector2 p)
    {
        foreach (var o in plan.streets)
            if (o != s && o.way.Near(p) && o.way.Nearest(p, out _) <= Mathf.Max(0.6f, o.way.halfWidth) + 0.05f) return true;
        return false;
    }

    public Spot Worst()
    {
        var best = new Spot { by = -1f };
        foreach (var kv in worst)
            if (kv.Value.by > best.by) best = kv.Value;
        return best;
    }
}
