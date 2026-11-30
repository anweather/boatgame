using System.Collections.Generic;
using UnityEngine;

// How much of its island a great city covers (C95, the user: "City should be like 10% of the island area in most cases"): its built extent, every land cell of a Step grid within Pad of a plot, a green, a square or a street of the city's own, with the holes those enclose filled (the yards, the greens and the closes between its streets), on the water too for a city that floats, and its island's land, the cells of the same grid above the sea out to the island's reach.
public readonly struct CityExtent
{
    public const float Step = 4f, Pad = 12f;

    static readonly Vector2Int[] Steps = { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) };

    public readonly float city, land;

    public CityExtent(float city, float land)
    {
        this.city = city;
        this.land = land;
    }

    public float Share => land > 0f ? city / land : 0f;

    public static CityExtent Of(IslandShape shape, CityPlan plan)
    {
        float reach = shape.recipe.Reach;
        int n = Mathf.CeilToInt(2f * reach / Step) + 1;
        float landCells = 0f;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
                if (shape.Height(new Vector2(-reach + i * Step, -reach + j * Step)) > 0f) landCells++;
        return new CityExtent(plan == null ? 0f : Cells(shape, plan).Count * Step * Step, landCells * Step * Step);
    }

    public static HashSet<Vector2Int> Cells(IslandShape shape, CityPlan plan)
    {
        var cover = new HashSet<Vector2Int>();
        void Mark(Vector2 p, float pad)
        {
            int r = Mathf.CeilToInt(pad / Step);
            var c = Cell(p);
            for (int dj = -r; dj <= r; dj++)
                for (int di = -r; di <= r; di++)
                    if ((di * di + dj * dj) * Step * Step <= pad * pad) cover.Add(new Vector2Int(c.x + di, c.y + dj));
        }
        foreach (var p in plan.plots)
            foreach (var q in p.Points(Step)) Mark(q, Pad);
        foreach (var p in plan.open)
            foreach (var q in p.Points(Step)) Mark(q, Pad);
        foreach (var a in plan.areas) Mark(a.at, Mathf.Max(a.radius, Mathf.Max(a.width, a.depth) * 0.5f) + Pad);
        foreach (var s in plan.streets)
        {
            if (s.island || s.way == null) continue;
            var pts = s.way.points;
            for (int k = 0; k + 1 < pts.Count; k++)
            {
                var a = new Vector2(pts[k].x, pts[k].z);
                var b = new Vector2(pts[k + 1].x, pts[k + 1].z);
                int m = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Step));
                for (int t = 0; t <= m; t++) Mark(Vector2.Lerp(a, b, t / (float)m), Pad);
            }
        }
        if (cover.Count == 0) return cover;
        int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
        foreach (var c in cover)
        {
            x0 = Mathf.Min(x0, c.x);
            y0 = Mathf.Min(y0, c.y);
            x1 = Mathf.Max(x1, c.x);
            y1 = Mathf.Max(y1, c.y);
        }
        x0--;
        y0--;
        x1++;
        y1++;
        var outside = new HashSet<Vector2Int>();
        var open = new Stack<Vector2Int>();
        open.Push(new Vector2Int(x0, y0));
        outside.Add(new Vector2Int(x0, y0));
        while (open.Count > 0)
        {
            var c = open.Pop();
            foreach (var d in Steps)
            {
                var e = c + d;
                if (e.x < x0 || e.x > x1 || e.y < y0 || e.y > y1 || cover.Contains(e) || outside.Contains(e)) continue;
                outside.Add(e);
                open.Push(e);
            }
        }
        var cells = new HashSet<Vector2Int>();
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                var c = new Vector2Int(x, y);
                if (outside.Contains(c)) continue;
                if (plan.theme.afloat || shape.Height(Centre(c)) > 0f) cells.Add(c);
            }
        return cells;
    }

    public static Vector2Int Cell(Vector2 p) => new Vector2Int(Mathf.RoundToInt(p.x / Step), Mathf.RoundToInt(p.y / Step));

    public static Vector2 Centre(Vector2Int c) => new Vector2(c.x * Step, c.y * Step);
}
