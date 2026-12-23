using System;
using System.Collections.Generic;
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

    public Vector2 UvOf(int vertex) => vertex < uvs.Count ? uvs[vertex] : Vector2.zero;

    public static void Lay(List<Vector2> uvs, int vertex, Vector2 uv)
    {
        while (uvs.Count < vertex) uvs.Add(Vector2.zero);
        if (uvs.Count == vertex) uvs.Add(uv);
        else uvs[vertex] = uv;
    }

    public bool Drawn(bool plain) => shown == GrownShown.Always || (shown == GrownShown.Plain) == plain;
}

public sealed class Grown
{
    readonly KitRecipe r;
    public GrownShown shown = GrownShown.Always;
    public bool within;
    public Vector3 at = Vector3.zero;
    public Quaternion turn = Quaternion.identity;
    public Func<int, int, Vector2> painted;

    public Grown(KitRecipe r) => this.r = r;

    public GrownSkin Of(string look)
    {
        foreach (var g in r.grown)
            if (g.look == look && g.shown == shown && g.within == within) return g;
        var made = new GrownSkin(look, shown, within);
        r.grown.Add(made);
        return made;
    }

    public void Sheet(int across, int along, Func<int, int, Vector3> point, Func<int, int, string> look, bool closed = false, bool turned = false, Func<int, int, bool> open = null)
    {
        int rows = along + 1, columns = closed ? across : across + 1;
        var p = new Vector3[columns, rows];
        for (int i = 0; i < columns; i++)
            for (int j = 0; j < rows; j++) p[i, j] = at + turn * point(i, j);
        var n = new Vector3[columns, rows];
        for (int i = 0; i < columns; i++)
            for (int j = 0; j < rows; j++)
            {
                int before = closed ? (i + columns - 1) % columns : Mathf.Max(0, i - 1), after = closed ? (i + 1) % columns : Mathf.Min(columns - 1, i + 1);
                var u = p[after, j] - p[before, j];
                if (u.sqrMagnitude < 1e-8f)
                {
                    int inner = j == 0 ? Mathf.Min(1, rows - 1) : j - 1;
                    u = p[after, inner] - p[before, inner];
                }
                var v = p[i, Mathf.Min(rows - 1, j + 1)] - p[i, Mathf.Max(0, j - 1)];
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
            for (int j = 0; j < rows; j++) n[i, j] = n[i, j].normalized;
        var placed = new Dictionary<(GrownSkin, int, int), int>();
        int Placed(GrownSkin g, int i, int j)
        {
            if (placed.TryGetValue((g, i, j), out int k)) return k;
            placed[(g, i, j)] = k = g.vertices.Count;
            g.vertices.Add(p[i, j]);
            g.normals.Add(n[i, j]);
            if (painted != null) GrownSkin.Lay(g.uvs, k, painted(i, j));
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
                int e = closed ? (i + 1) % columns : i + 1;
                Face(g, (i, j), (e, j), (e, j + 1));
                Face(g, (i, j), (e, j + 1), (i, j + 1));
            }
    }

    public void Leaf(int across, int along, Func<int, int, Vector3> point, string look, string under = null)
    {
        Sheet(across, along, point, (_, _) => look);
        Sheet(across, along, point, (_, _) => under ?? look, false, true);
    }

    public void Tube(IReadOnlyList<Vector3> path, Func<float, float> round, int sides, Func<int, int, string> look, Func<float, float, float> swell = null, bool capped = true)
    {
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
        Sheet(sides, n - 1 + 2 * ends, P, look, true, true);
    }
}
