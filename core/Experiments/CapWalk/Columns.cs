// The town's drawn triangles as columns of solid spans over a square of ground: where a body of a person's size can stand, how far it is from the nearest wall there, and the shortest way between two places that keeps off the walls.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class Columns
{
    public const float Cell = 0.1f, Knee = 0.46f, Tall = 1.74f, Broad = 0.2f, Step = 0.31f;
    readonly List<(float lo, float hi)>[] spans;
    readonly float[][] floors;
    public readonly Vector2 lo;
    public readonly int nx, nz;
    readonly Dictionary<long, float> roomy = new();

    public Columns(KitMesh mesh, Func<float, float, float> ground, Vector2 from, Vector2 to, float below, float above, IEnumerable<Vector3> people)
    {
        lo = from;
        nx = (int)((to.x - from.x) / Cell) + 1;
        nz = (int)((to.y - from.y) / Cell) + 1;
        spans = new List<(float, float)>[nx * nz];
        var heights = new float[nx * nz];
        Parallel.For(0, nx, x =>
        {
            for (int z = 0; z < nz; z++) heights[x * nz + z] = ground(lo.x + (x + 0.5f) * Cell, lo.y + (z + 0.5f) * Cell);
        });
        for (int i = 0; i < spans.Length; i++) spans[i] = new List<(float, float)> { (-1000f, heights[i]) };
        foreach (var s in mesh.skins)
            for (int t = 0; t + 2 < s.triangles.Count; t += 3) Lay(s.vertices[s.triangles[t]], s.vertices[s.triangles[t + 1]], s.vertices[s.triangles[t + 2]], below, above);
        foreach (var p in people)
            for (int x = Mathf.Max(0, X(p.x - 0.35f)); x <= Mathf.Min(nx - 1, X(p.x + 0.35f)); x++)
                for (int z = Mathf.Max(0, Z(p.z - 0.35f)); z <= Mathf.Min(nz - 1, Z(p.z + 0.35f)); z++)
                    if ((new Vector2(lo.x + (x + 0.5f) * Cell, lo.y + (z + 0.5f) * Cell) - new Vector2(p.x, p.z)).magnitude < 0.35f) spans[x * nz + z].Add((p.y, p.y + 1.7f));
        floors = new float[nx * nz][];
        Parallel.For(0, spans.Length, i =>
        {
            var merged = new List<(float lo, float hi)>();
            foreach (var s in spans[i].OrderBy(q => q.lo))
                if (merged.Count > 0 && s.lo <= merged[^1].hi + 0.03f) merged[^1] = (merged[^1].lo, Math.Max(merged[^1].hi, s.hi));
                else merged.Add(s);
            spans[i] = merged;
            floors[i] = merged.Where((s, k) => k == merged.Count - 1 || merged[k + 1].lo - s.hi > Tall).Select(s => s.hi).ToArray();
        });
    }

    public int X(float x) => (int)Math.Floor((x - lo.x) / Cell);

    public int Z(float z) => (int)Math.Floor((z - lo.y) / Cell);

    void Lay(Vector3 a, Vector3 b, Vector3 c, float below, float above)
    {
        if (Math.Min(a.y, Math.Min(b.y, c.y)) > above || Math.Max(a.y, Math.Max(b.y, c.y)) < below) return;
        int x0 = Math.Max(0, X(Math.Min(a.x, Math.Min(b.x, c.x)))), x1 = Math.Min(nx - 1, X(Math.Max(a.x, Math.Max(b.x, c.x))));
        int z0 = Math.Max(0, Z(Math.Min(a.z, Math.Min(b.z, c.z)))), z1 = Math.Min(nz - 1, Z(Math.Max(a.z, Math.Max(b.z, c.z))));
        if (x0 > x1 || z0 > z1) return;
        var whole = new List<Vector3> { a, b, c };
        for (int x = x0; x <= x1; x++)
        {
            var strip = Cut(Cut(whole, 0, lo.x + x * Cell, 1f), 0, lo.x + (x + 1) * Cell, -1f);
            if (strip.Count == 0) continue;
            for (int z = z0; z <= z1; z++)
            {
                var piece = Cut(Cut(strip, 2, lo.y + z * Cell, 1f), 2, lo.y + (z + 1) * Cell, -1f);
                if (piece.Count == 0) continue;
                spans[x * nz + z].Add((piece.Min(p => p.y), piece.Max(p => p.y)));
            }
        }
    }

    static List<Vector3> Cut(List<Vector3> shape, int axis, float at, float side)
    {
        var kept = new List<Vector3>(shape.Count + 1);
        for (int i = 0; i < shape.Count; i++)
        {
            var p = shape[i];
            var q = shape[(i + 1) % shape.Count];
            float dp = side * ((axis == 0 ? p.x : p.z) - at), dq = side * ((axis == 0 ? q.x : q.z) - at);
            if (dp >= 0f) kept.Add(p);
            if (dp * dq < 0f) kept.Add(p + (q - p) * (dp / (dp - dq)));
        }
        return kept;
    }

    bool Hits(int x, int z, float from, float to)
    {
        if (x < 0 || z < 0 || x >= nx || z >= nz) return true;
        foreach (var s in spans[x * nz + z])
            if (s.hi > from && s.lo < to) return true;
        return false;
    }

    public float Roomy(int x, int z, float y)
    {
        long key = ((long)x << 40) | ((long)z << 20) | (long)Mathf.RoundToInt((y + 50f) * 20f);
        lock (roomy) if (roomy.TryGetValue(key, out float known)) return known;
        float least = 0.9f;
        int r = (int)(least / Cell);
        for (int i = -r; i <= r; i++)
            for (int j = -r; j <= r; j++)
            {
                float d = Math.Max(0f, new Vector2(i, j).magnitude * Cell - 0.05f);
                if (d < least && Hits(x + i, z + j, y + Knee, y + Tall)) least = d;
            }
        lock (roomy) roomy[key] = least;
        return least;
    }

    string By(int x, int z, float y)
    {
        for (int r = 0; r < 4; r++)
            for (int i = -r; i <= r; i++)
                for (int j = -r; j <= r; j++)
                    if (x + i >= 0 && z + j >= 0 && x + i < nx && z + j < nz)
                        foreach (var s in spans[(x + i) * nz + z + j])
                            if (s.hi > y + Knee && s.lo < y + Tall) return $"by {s.lo:0.00}..{s.hi:0.00} at {lo.x + (x + i + 0.5f) * Cell:0.0},{lo.y + (z + j + 0.5f) * Cell:0.0}";
        return "";
    }

    public float? Floor(float x, float z, float near, float reach = Step)
    {
        int i = X(x), j = Z(z);
        if (i < 0 || j < 0 || i >= nx || j >= nz) return null;
        float? best = null;
        foreach (float f in floors[i * nz + j])
            if (Math.Abs(f - near) <= reach && (best == null || Math.Abs(f - near) < Math.Abs(best.Value - near))) best = f;
        return best;
    }

    public string Seen(float x, float z)
    {
        int i = X(x), j = Z(z);
        return i < 0 || j < 0 || i >= nx || j >= nz ? "outside" : string.Join(" ", spans[i * nz + j].Select(s => $"{s.lo:0.00}..{s.hi:0.00}"));
    }

    public Vector3? Nearest(Vector3 p, float within, float level, float broad = Broad)
    {
        Vector3? best = null;
        float least = within;
        for (int x = Math.Max(0, X(p.x - within)); x <= Math.Min(nx - 1, X(p.x + within)); x++)
            for (int z = Math.Max(0, Z(p.z - within)); z <= Math.Min(nz - 1, Z(p.z + within)); z++)
                foreach (float f in floors[x * nz + z])
                {
                    if (Math.Abs(f - p.y) > level) continue;
                    var q = new Vector3(lo.x + (x + 0.5f) * Cell, f, lo.y + (z + 0.5f) * Cell);
                    float d = new Vector2(q.x - p.x, q.z - p.z).magnitude + 0.5f * Math.Abs(f - p.y);
                    if (d < least && Roomy(x, z, f) >= broad) { least = d; best = q; }
                }
        return best;
    }

    public List<Vector3> Way(Vector3 from, Vector3 to, out string why)
    {
        string said;
        why = "";
        var start = (X(from.x), Z(from.z), from.y);
        var goal = new Vector2(to.x, to.z);
        var open = new PriorityQueue<(int x, int z, float y), float>();
        var cost = new Dictionary<(int, int, int), float>();
        var before = new Dictionary<(int, int, int), (int x, int z, float y)>();
        (int, int, int) K((int x, int z, float y) n) => (n.x, n.z, Mathf.RoundToInt(n.y * 20f));
        Vector2 P(int x, int z) => new(lo.x + (x + 0.5f) * Cell, lo.y + (z + 0.5f) * Cell);
        open.Enqueue(start, 0f);
        cost[K(start)] = 0f;
        float nearest = float.MaxValue;
        var closest = from;
        while (open.Count > 0)
        {
            var c = open.Dequeue();
            var at = P(c.x, c.z);
            float off = (at - goal).magnitude + Math.Abs(c.y - to.y);
            if (off < nearest) { nearest = off; closest = new Vector3(at.x, c.y, at.y); }
            if ((at - goal).magnitude < 0.12f && Math.Abs(c.y - to.y) < 0.35f)
            {
                var way = new List<Vector3>();
                var k = c;
                while (true)
                {
                    var p = P(k.x, k.z);
                    way.Add(new Vector3(p.x, k.y, p.y));
                    if (!before.TryGetValue(K(k), out var b)) break;
                    k = b;
                }
                way.Reverse();
                return way;
            }
            float so = cost[K(c)];
            for (int dx = -1; dx <= 1; dx++)
                for (int dz = -1; dz <= 1; dz++)
                {
                    if (dx == 0 && dz == 0) continue;
                    int x = c.x + dx, z = c.z + dz;
                    if (x < 0 || z < 0 || x >= nx || z >= nz) continue;
                    foreach (float f in floors[x * nz + z])
                    {
                        if (Math.Abs(f - c.y) > Step) continue;
                        float room = Roomy(x, z, f);
                        if (room < Broad) continue;
                        float tight = 1f - Math.Min(1f, (room - Broad) / 0.6f);
                        float next = so + (dx != 0 && dz != 0 ? 1.414f : 1f) * Cell * (1f + 2.2f * tight * tight) + 0.4f * Math.Abs(f - c.y);
                        var n = (x, z, f);
                        if (cost.TryGetValue(K(n), out float had) && had <= next) continue;
                        cost[K(n)] = next;
                        before[K(n)] = c;
                        open.Enqueue(n, next + (P(x, z) - goal).magnitude);
                    }
                }
        }
        var last = cost.Keys.OrderBy(k => Math.Abs(k.Item3 / 20f - to.y)).First();
        var round = new List<string>();
        for (int dx = -4; dx <= 4; dx += 2)
            for (int dz = -4; dz <= 4; dz += 2)
                foreach (float f in last.Item1 + dx < 0 || last.Item2 + dz < 0 || last.Item1 + dx >= nx || last.Item2 + dz >= nz ? Array.Empty<float>() : floors[(last.Item1 + dx) * nz + last.Item2 + dz])
                    if (Math.Abs(f - last.Item3 / 20f) < 0.7f && !cost.ContainsKey((last.Item1 + dx, last.Item2 + dz, Mathf.RoundToInt(f * 20f)))) round.Add($"({P(last.Item1 + dx, last.Item2 + dz).x:0.0},{f:0.00},{P(last.Item1 + dx, last.Item2 + dz).y:0.0} {Roomy(last.Item1 + dx, last.Item2 + dz, f):0.00} {By(last.Item1 + dx, last.Item2 + dz, f)})");
        said = $"; nearest its height at ({P(last.Item1, last.Item2).x:0.0},{last.Item3 / 20f:0.00},{P(last.Item1, last.Item2).y:0.0}), not reached beside it, with the room there: {string.Join(" ", round.Take(14))}";
        why = $"stopped at {closest.x:0.0},{closest.y:0.0},{closest.z:0.0}, {nearest:0.0} m short; there {Seen(closest.x, closest.z)}{said}";
        return null;
    }

    public bool Open(Vector3 a, Vector3 b, float broad)
    {
        float far = new Vector2(b.x - a.x, b.z - a.z).magnitude, y = a.y;
        int n = Math.Max(1, (int)Math.Ceiling(far / 0.06f));
        for (int i = 1; i <= n; i++)
        {
            var p = a + (b - a) * ((float)i / n);
            var f = Floor(p.x, p.z, y);
            if (f == null || Roomy(X(p.x), Z(p.z), f.Value) < broad) return false;
            y = f.Value;
        }
        return Math.Abs(y - b.y) < 0.12f;
    }
}
