using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A grown thing's skin in a building kit recipe: a soft body no box, post or dome can say (a mushroom's cap, its gills, a stem, a root, a wall carved round), laid as sheets of points with smooth normals, one skin a look, drawn whole, plain or always (GrownShown) and outside or within a room; Grown gathers a recipe's sheets, KitMesh lays them beside its solids, and KitCanopy says how much sky a broad cap hides from what stands under it.
public enum GrownShown { Always, Whole, Plain }

public readonly struct KitCanopy
{
    public readonly Vector3 at;
    public readonly float reach;

    public KitCanopy(Vector3 at, float reach)
    {
        this.at = at;
        this.reach = reach;
    }
}

public sealed class GrownSkin
{
    public readonly string look;
    public readonly GrownShown shown;
    public readonly bool within;
    public readonly List<Vector3> vertices = new(), normals = new();
    public readonly List<Vector2> uvs = new();
    public readonly List<int> triangles = new();

    public GrownSkin(string look, GrownShown shown, bool within)
    {
        this.look = look;
        this.shown = shown;
        this.within = within;
    }

    public GrownSkin Looked(string other)
    {
        var g = new GrownSkin(other, shown, within);
        g.vertices.AddRange(vertices);
        g.normals.AddRange(normals);
        g.uvs.AddRange(uvs);
        g.triangles.AddRange(triangles);
        return g;
    }

    public GrownSkin Bare(string other)
    {
        var g = new GrownSkin(other, shown, within);
        g.vertices.AddRange(vertices);
        g.normals.AddRange(normals);
        g.triangles.AddRange(triangles);
        return g;
    }

    public Vector2 UvOf(int vertex) => vertex < uvs.Count ? uvs[vertex] : Vector2.zero;

    public static void Lay(List<Vector2> uvs, int vertex, Vector2 uv)
    {
        while (uvs.Count < vertex) uvs.Add(Vector2.zero);
        if (uvs.Count == vertex) uvs.Add(uv);
        else uvs[vertex] = uv;
    }

    public void Painted(Vector3[,] p, Vector3[,] n, Vector2[,] uv, Func<int, int, bool> open = null)
    {
        int across = p.GetLength(0), up = p.GetLength(1);
        var at = new int[across, up];
        int Placed(int i, int j)
        {
            if (at[i, j] > 0) return at[i, j] - 1;
            int k = vertices.Count;
            vertices.Add(p[i, j]);
            normals.Add(n[i, j]);
            Lay(uvs, k, uv[i, j]);
            at[i, j] = k + 1;
            return k;
        }
        void Face((int i, int j) a, (int i, int j) b, (int i, int j) c)
        {
            Vector3 pa = p[a.i, a.j], cross = Vector3.Cross(p[b.i, b.j] - pa, p[c.i, c.j] - pa);
            if (cross.sqrMagnitude < 1e-12f) return;
            if (Vector3.Dot(cross, n[a.i, a.j] + n[b.i, b.j] + n[c.i, c.j]) < 0f) (b, c) = (c, b);
            foreach (var (i, j) in new[] { a, b, c }) triangles.Add(Placed(i, j));
        }
        for (int i = 0; i + 1 < across; i++)
            for (int j = 0; j + 1 < up; j++)
            {
                if (open != null && open(i, j)) continue;
                Face((i, j), (i + 1, j), (i + 1, j + 1));
                Face((i, j), (i + 1, j + 1), (i, j + 1));
            }
    }

    public bool Drawn(bool plain) => shown == GrownShown.Always || (shown == GrownShown.Plain) == plain;
}

public sealed class Grown
{
    readonly KitRecipe r;
    public GrownShown shown = GrownShown.Always;
    public bool within, thrifty;
    public float least = 0.3f;
    public Vector3 at = Vector3.zero;
    public Quaternion turn = Quaternion.identity;
    public Func<int, int, Vector2> painted;

    public Grown(KitRecipe r)
    {
        this.r = r;
        Coarser = r.coarse;
    }

    public Vector3 Placed(Vector3 p) => at + turn * p;

    public void Handled(string what, Action draw) => r.Handled(what, draw);

    public void Ladder(Vector3 foot, Vector3 head, float wide) => r.Ladder(Placed(foot), Placed(head), wide);

    public void Rest(Vector3 p, float facing, RestPose pose, int takes, string piece) => r.rests.Add(new KitRest(Placed(p), KitRest.Bearing(turn, facing), pose, takes, piece));

    public void Rail(Vector3 from, Vector3 to, float high = 1f) => r.Rail(Placed(from), Placed(to), high);

    public GrownSkin Of(string look)
    {
        foreach (var g in r.grown)
            if (g.look == look && g.shown == shown && g.within == within) return g;
        var made = new GrownSkin(look, shown, within);
        r.grown.Add(made);
        return made;
    }

    static int Fewer(int parts, bool closed) => closed ? Mathf.Clamp(Mathf.CeilToInt(parts / 4f), 3, 6) : Mathf.Max(1, Mathf.CeilToInt(parts / 6f));

    bool Seen(IEnumerable<Vector3> points)
    {
        Vector3 lo = points.First(), hi = lo;
        foreach (var p in points) (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
        return (hi - lo).magnitude >= least;
    }

    void Both(Action whole, Action plain)
    {
        shown = GrownShown.Whole;
        whole();
        shown = GrownShown.Plain;
        plain();
        shown = GrownShown.Always;
    }

    const int FewFaces = 9;

    float Coarser { get; set; }

    static int Less(int parts, float share, int least) => Mathf.Min(parts, Mathf.Max(least, Mathf.RoundToInt(parts * share)));

    void Coarsened(int across, int along, Func<int, int, Vector3> point, Func<int, int, string> look, bool closed, bool turned, Func<int, int, bool> open)
    {
        float share = Coarser;
        int a = Less(across, share, closed ? 4 : 2), b = Less(along, share, 2);
        int I(int i) => i * across / a;
        int J(int j) => j * along / b;
        var whole = painted;
        Coarser = 0f;
        if (whole != null) painted = (i, j) => whole(I(i), J(j));
        Sheet(a, b, (i, j) => point(I(i), J(j)), (i, j) => look(Mathf.Min(across - 1, (I(i) + I(i + 1)) / 2), Mathf.Min(along - 1, (J(j) + J(j + 1)) / 2)), closed, turned, open == null ? null : (i, j) => open(I(i), J(j)));
        painted = whole;
        Coarser = share;
    }

    readonly Dictionary<(GrownSkin, int, int), int> placed = new();

    public void Sheet(int across, int along, Func<int, int, Vector3> point, Func<int, int, string> look, bool closed = false, bool turned = false, Func<int, int, bool> open = null)
    {
        if (thrifty && !within && shown == GrownShown.Always)
        {
            int a = Fewer(across, closed), b = Fewer(along, false);
            int I(int i) => i * across / a;
            int J(int j) => j * along / b;
            Both(() => Sheet(across, along, point, look, closed, turned, open), () =>
            {
                var whole = painted;
                if (whole != null) painted = (i, j) => whole(I(i), J(j));
                if (Seen(Enumerable.Range(0, 9).Select(k => point(across * (k % 3) / (closed ? 3 : 2), along * (k / 3) / 2)))) Sheet(a, b, (i, j) => point(I(i), J(j)), (i, j) => look(Mathf.Min(across - 1, (I(i) + I(i + 1)) / 2), (J(j) + J(j + 1)) / 2), closed, turned, open == null ? null : (i, j) => open(Mathf.Min(across - 1, (I(i) + I(i + 1)) / 2), (J(j) + J(j + 1)) / 2));
                painted = whole;
            });
            return;
        }
        if (Coarser > 0f && across * along > FewFaces)
        {
            Coarsened(across, along, point, look, closed, turned, open);
            return;
        }
        bool ring = closed && painted == null;
        int rows = along + 1, columns = ring ? across : across + 1;
        var p = new Vector3[columns, rows];
        for (int i = 0; i < columns; i++)
            for (int j = 0; j < rows; j++) p[i, j] = at + turn * point(i, j);
        var n = new Vector3[columns, rows];
        for (int i = 0; i < columns; i++)
            for (int j = 0; j < rows; j++)
            {
                int before = closed ? (i + across - 1) % across : Mathf.Max(0, i - 1), after = closed ? (i + 1) % across : Mathf.Min(columns - 1, i + 1);
                var u = p[after, j] - p[before, j];
                if (u.sqrMagnitude < 1e-8f)
                {
                    int inner = j == 0 ? Mathf.Min(1, rows - 1) : j - 1;
                    u = p[after, inner] - p[before, inner];
                }
                var v = p[i, Mathf.Min(rows - 1, j + 1)] - p[i, Mathf.Max(0, j - 1)];
                if (v.sqrMagnitude < 1e-8f && !closed)
                {
                    int beside = i == columns - 1 ? Mathf.Max(0, i - 1) : i + 1;
                    v = p[beside, Mathf.Min(rows - 1, j + 1)] - p[beside, Mathf.Max(0, j - 1)];
                }
                n[i, j] = Vector3.Cross(v, u) * (turned ? -1f : 1f);
            }
        foreach (int j in new[] { 0, rows - 1 })
        {
            if (!closed || (p[0, j] - p[columns / 2, j]).sqrMagnitude > 1e-6f) continue;
            var sum = Vector3.zero;
            for (int i = 0; i < columns; i++) sum += n[i, j].normalized;
            for (int i = 0; i < columns; i++) n[i, j] = sum;
        }
        for (int i = 0; i < columns; i++)
            for (int j = 0; j < rows; j++)
            {
                n[i, j] = n[i, j].normalized;
                p[i, j] += n[i, j] * lift;
            }
        placed.Clear();
        int Placed(GrownSkin g, int i, int j)
        {
            if (placed.TryGetValue((g, i, j), out int k)) return k;
            placed[(g, i, j)] = k = g.vertices.Count;
            g.vertices.Add(p[i, j]);
            g.normals.Add(n[i, j]);
            if (painted != null && (KitPaintings.Of(g.look) != null || HomeGrain.Runs(g.look))) GrownSkin.Lay(g.uvs, k, painted(i, j));
            return k;
        }
        void Face(GrownSkin g, (int i, int j) a, (int i, int j) b, (int i, int j) c)
        {
            var cross = Vector3.Cross(p[b.i, b.j] - p[a.i, a.j], p[c.i, c.j] - p[a.i, a.j]);
            if (cross.sqrMagnitude < 1e-12f) return;
            if (Vector3.Dot(cross, n[a.i, a.j] + n[b.i, b.j] + n[c.i, c.j]) < 0f) (b, c) = (c, b);
            g.triangles.Add(Placed(g, a.i, a.j));
            g.triangles.Add(Placed(g, b.i, b.j));
            g.triangles.Add(Placed(g, c.i, c.j));
        }
        for (int i = 0; i < across; i++)
            for (int j = 0; j < along; j++)
            {
                if (open != null && open(i, j)) continue;
                string l = look(i, j);
                if (l == null) continue;
                var g = Of(l);
                int e = ring ? (i + 1) % columns : i + 1;
                Face(g, (i, j), (e, j), (e, j + 1));
                Face(g, (i, j), (e, j + 1), (i, j + 1));
            }
    }

    public void Facet(Vector3 a, Vector3 b, Vector3 c, string look)
    {
        a = at + turn * a;
        b = at + turn * b;
        c = at + turn * c;
        var n = Vector3.Cross(b - a, c - a);
        if (n.sqrMagnitude < 1e-10f) return;
        n = n.normalized;
        var g = Of(look);
        foreach (var p in new[] { a, b, c })
        {
            g.triangles.Add(g.vertices.Count);
            g.vertices.Add(p);
            g.normals.Add(n);
        }
    }

    const float LeafThick = 0.002f;
    float lift;

    public void Leaf(int across, int along, Func<int, int, Vector3> point, string look, string under = null)
    {
        lift = LeafThick;
        Sheet(across, along, point, (_, _) => look);
        Sheet(across, along, point, (_, _) => under ?? look, false, true);
        lift = 0f;
    }

    public void Tube(IReadOnlyList<Vector3> path, Func<float, float> round, int sides, Func<int, int, string> look, Func<float, float, float> swell = null, bool capped = true)
    {
        if (thrifty && !within && shown == GrownShown.Always)
        {
            int last = path.Count - 1, far = path.Count < 4 ? 1 : Mathf.Max(1, Mathf.Min(4, last / 4));
            Both(() => Tube(path, round, sides, look, swell, capped), () =>
            {
                float thick = Mathf.Max(round(0f), round(0.5f));
                if (thick >= 0.03f && Seen(path)) Tube(Enumerable.Range(0, far + 1).Select(k => path[k * last / far]).ToArray(), round, thick > 0.3f ? 5 : 3, (i, _) => look(i * sides / 5, last / 2), null, false);
            });
            return;
        }
        if (Coarser > 0f)
        {
            float share = Coarser;
            int last = path.Count - 1, parts = Less(last, share, 1);
            Coarser = 0f;
            Tube(Enumerable.Range(0, parts + 1).Select(k => path[k * last / parts]).ToArray(), round, Less(sides, share, 4), look, swell, capped);
            Coarser = share;
            return;
        }
        int n = path.Count;
        var ways = new Vector3[n];
        for (int j = 0; j < n; j++) ways[j] = (path[Mathf.Min(n - 1, j + 1)] - path[Mathf.Max(0, j - 1)]).normalized;
        var side = Vector3.Cross(ways[0], Mathf.Abs(ways[0].y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var sides0 = new Vector3[n];
        for (int j = 0; j < n; j++)
        {
            side = (side - ways[j] * Vector3.Dot(side, ways[j])).normalized;
            sides0[j] = side;
        }
        int ends = capped ? 1 : 0;
        Vector3 P(int i, int j)
        {
            int k = Mathf.Clamp(j - ends, 0, n - 1);
            if (capped && (j == 0 || j == n + 1)) return path[k];
            float t = k / (float)(n - 1), a = 2f * Mathf.PI * i / sides, s = round(t) * (swell?.Invoke(a, t) ?? 1f);
            return path[k] + (sides0[k] * Mathf.Cos(a) + Vector3.Cross(ways[k], sides0[k]) * Mathf.Sin(a)) * s;
        }
        bool grained = painted == null && HomeGrain.Runs(look(0, ends));
        if (grained)
        {
            var from = new float[n];
            for (int j = 1; j < n; j++) from[j] = from[j - 1] + (path[j] - path[j - 1]).magnitude;
            float turns = Mathf.Max(1f, Mathf.Round(HomeGrain.Along(look(0, ends), 2f * Mathf.PI * round(0.4f), 0f).x));
            painted = (i, j) => new Vector2(turns * i / sides, 0.013f + HomeGrain.Along(look(0, ends), 0f, from[Mathf.Clamp(j - ends, 0, n - 1)] + (j == 0 && capped ? -0.05f : j == n + 1 && capped ? 0.05f : 0f)).y);
        }
        Sheet(sides, n - 1 + 2 * ends, P, look, true, true);
        if (grained) painted = null;
    }
}
