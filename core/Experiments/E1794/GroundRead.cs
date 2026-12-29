// The ground of a city made land first read where people walk (#1794): a step people dug that neither a wall holds nor lies as a bank grass can keep. Told by E1794 (`ground <kind>:<world>`), held by CityGroundTests.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class GroundRead
{
    public const float Every = 0.5f, GrassKeeps = 1.26f, WallHolds = 1.7f, UnderAHouse = 0.4f, NearAPlace = 7f, Told = 0.05f;

    public readonly List<(Vector2 at, float high, int cells)> bareSteps = new();
    public int dug, bare;

    readonly CityPlan plan;
    readonly IslandShape shape;
    readonly Dictionary<(int, int), List<(Vector2 a, Vector2 b)>> walls = new();
    const float Tile = 8f;

    public GroundRead(CityPlan plan, IslandShape shape)
    {
        this.plan = plan;
        this.shape = shape;
        foreach (var r in shape.beds.runs)
            for (int k = 1; k < r.line.Count; k++) Put(new Vector2(r.line[k - 1].x, r.line[k - 1].z), new Vector2(r.line[k].x, r.line[k].z));
        if (shape.worn == null || plan.uncut) return;
        Steps();
    }

    void Put(Vector2 a, Vector2 b)
    {
        for (int x = Mathf.FloorToInt((Mathf.Min(a.x, b.x) - 2f) / Tile); x <= Mathf.FloorToInt((Mathf.Max(a.x, b.x) + 2f) / Tile); x++)
            for (int z = Mathf.FloorToInt((Mathf.Min(a.y, b.y) - 2f) / Tile); z <= Mathf.FloorToInt((Mathf.Max(a.y, b.y) + 2f) / Tile); z++)
            {
                if (!walls.TryGetValue((x, z), out var list)) walls[(x, z)] = list = new();
                list.Add((a, b));
            }
    }

    static float Off(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        return (p - a - ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude))).magnitude;
    }

    bool Walled(Vector2 p) => walls.TryGetValue((Mathf.FloorToInt(p.x / Tile), Mathf.FloorToInt(p.y / Tile)), out var list) && list.Exists(w => Off(p, w.a, w.b) < WallHolds);

    void Steps()
    {
        var places = new HashSet<(int, int)>();
        void Near(Vector2 at, float round)
        {
            int n = Mathf.CeilToInt(round / Every), x = Mathf.RoundToInt(at.x / Every), y = Mathf.RoundToInt(at.y / Every);
            for (int j = -n; j <= n; j++)
                for (int i = -n; i <= n; i++)
                    if (i * i + j * j <= n * n) places.Add((x + i, y + j));
        }
        foreach (var s in plan.streets)
            foreach (var p in s.way.points) Near(new Vector2(p.x, p.z), s.way.halfWidth + NearAPlace);
        foreach (var p in plan.plots) Near(p.at, (p.width + p.depth) * 0.5f + NearAPlace);
        var steep = new Dictionary<(int, int), float>();
        foreach (var (i, j) in places)
        {
            var p = new Vector2(i, j) * Every;
            float h = shape.worn.Height(p);
            if (h < 0.5f) continue;
            float slope = Slope(shape.worn.Height, p), was = Slope(q => shape.worn.land[q], p);
            if (Mathf.Abs(h - shape.worn.land[p]) > Told) dug++;
            if (slope < GrassKeeps || slope < was * 1.15f + 0.1f) continue;
            if (Walled(p) || plan.plots.Exists(o => new SquareOblong(o.at, o.front, o.width, o.depth).Off(p) < UnderAHouse)) continue;
            steep[(i, j)] = slope;
        }
        bare = steep.Count;
        foreach (var part in Parts(steep.Keys))
        {
            var at = part.Aggregate(Vector2.zero, (sum, c) => sum + new Vector2(c.Item1, c.Item2) * Every) / part.Count;
            var heights = part.SelectMany(c => new[] { (0, 0), (1, 0), (-1, 0), (0, 1), (0, -1) }.Select(o => shape.worn.Height(new Vector2(c.Item1 + o.Item1, c.Item2 + o.Item2) * Every))).ToList();
            bareSteps.Add((at, heights.Max() - heights.Min(), part.Count));
        }
        bareSteps.Sort((a, b) => b.cells.CompareTo(a.cells));
    }

    static float Slope(System.Func<Vector2, float> of, Vector2 p) => new Vector2(of(p + Vector2.right * Every) - of(p - Vector2.right * Every), of(p + Vector2.up * Every) - of(p - Vector2.up * Every)).magnitude / (Every * 2f);

    static List<List<(int, int)>> Parts(IEnumerable<(int, int)> cells)
    {
        var left = new HashSet<(int, int)>(cells);
        var parts = new List<List<(int, int)>>();
        while (left.Count > 0)
        {
            var part = new List<(int, int)> { left.First() };
            left.Remove(part[0]);
            for (int k = 0; k < part.Count; k++)
                for (int j = -1; j <= 1; j++)
                    for (int i = -1; i <= 1; i++)
                        if (left.Remove((part[k].Item1 + i, part[k].Item2 + j))) part.Add((part[k].Item1 + i, part[k].Item2 + j));
            parts.Add(part);
        }
        return parts;
    }

    public string Said() => $"{dug} dug, {bare} bare in {bareSteps.Count} steps ({string.Join("; ", bareSteps.Take(12).Select(s => $"{s.cells} at {s.at.x:0.0}:{s.at.y:0.0}, {s.high:0.0} m"))})";
}
