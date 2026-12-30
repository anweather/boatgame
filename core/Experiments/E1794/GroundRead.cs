// The ground of a city made land first read where people walk (#1794): a step people dug that neither a wall holds nor lies as a bank grass can keep; and the walls that stand on the hill where nobody walks or lives. Told by E1794 (`ground <kind>:<world>`), held by CityGroundTests.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class GroundRead
{
    public const float Every = 0.5f, GrassKeeps = 1.45f, WallHolds = 1.7f, UnderAHouse = 0.4f, NearAPlace = 7f, Beach = 1.7f, Along = 0.87f, Stands = 0.25f, Trench = 0.5f, Told = 0.05f, Lonely = 10f;

    public readonly List<(Vector2 at, float high, int cells)> bareSteps = new();
    public readonly List<(string wall, Vector2 at, float by)> buried = new(), hollow = new(), lonely = new();
    public int dug, bare, asked;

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
        Faces();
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

    bool Walled(Vector2 p, Vector2 up) => walls.TryGetValue((Mathf.FloorToInt(p.x / Tile), Mathf.FloorToInt(p.y / Tile)), out var list) && list.Exists(w => Off(p, w.a, w.b) < WallHolds && Mathf.Abs(Vector2.Dot(up, (w.b - w.a).normalized)) < Along);

    void Faces()
    {
        foreach (var r in shape.beds.runs)
        {
            if (r.face) continue;
            for (int k = 0; k < r.line.Count; k++)
            {
                Vector2 on = new(r.line[k].x, r.line[k].z), way = r.outward[k].normalized;
                asked++;
                if (r.name == LastWalls.Name && FromAPlace(on) is var off && off > Lonely) lonely.Add((r.name, on, off));
                float over = Mathf.Max(shape.worn.Height(on + way * 0.75f), shape.worn.Height(on + way * 1f)) - r.line[k].y, under = r.line[k].y - shape.worn.Height(on - way * 0.75f);
                if (over > Stands && !plan.streets.Exists(s => s.way.Nearest(on + way * 0.9f, out _) < s.way.halfWidth + 0.5f)) buried.Add((r.name, on, over));
                if (under > Trench) hollow.Add((r.name, on, under));
            }
        }
    }

    float FromAPlace(Vector2 p)
    {
        float least = float.MaxValue;
        foreach (var s in plan.streets) least = Mathf.Min(least, s.way.Nearest(p, out _) - s.way.halfWidth);
        foreach (var o in plan.plots) least = Mathf.Min(least, new SquareOblong(o.at, o.front, o.width, o.depth).Off(p));
        foreach (var a in plan.areas) least = Mathf.Min(least, (a.at - p).magnitude - a.radius);
        return least;
    }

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
            if (h < Beach) continue;
            float slope = Slope(shape.worn.Height, p), was = Slope(q => shape.worn.land[q], p);
            if (Mathf.Abs(h - shape.worn.land[p]) > Told) dug++;
            if (slope < GrassKeeps || slope < was * 1.15f + 0.1f) continue;
            if (Walled(p, Up(shape.worn.Height, p).normalized) || plan.plots.Exists(o => new SquareOblong(o.at, o.front, o.width, o.depth).Off(p) < UnderAHouse)) continue;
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

    static float Slope(System.Func<Vector2, float> of, Vector2 p) => Up(of, p).magnitude / (Every * 2f);

    static Vector2 Up(System.Func<Vector2, float> of, Vector2 p) => new(of(p + Vector2.right * Every) - of(p - Vector2.right * Every), of(p + Vector2.up * Every) - of(p - Vector2.up * Every));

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

    public string Said() => $"{dug} dug, {bare} bare in {bareSteps.Count} steps ({string.Join("; ", bareSteps.Take(12).Select(s => $"{s.cells} at {s.at.x:0.0}:{s.at.y:0.0}, {s.high:0.0} m"))}); of {asked} metres of wall {buried.Count} behind ground ({Worst(buried)}), {hollow.Count} over a trench ({Worst(hollow)}), {lonely.Count} on the hill with nobody by ({Worst(lonely)})";

    static string Worst(List<(string wall, Vector2 at, float by)> of) => string.Join("; ", of.OrderByDescending(o => o.by).Take(4).Select(o => $"{o.wall} {o.by:0.0} m at {o.at.x:0.0}:{o.at.y:0.0}"));
}
