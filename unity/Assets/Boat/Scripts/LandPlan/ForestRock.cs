using System;
using System.Collections.Generic;
using UnityEngine;

// The forest island's cliffs as the game draws and touches them (C185): the ground grid's quads where the cut rock leaves the height map (more than Tolerance off it, or the grid steeper than Steep) and a ring round them are the hole the grid leaves out; there the rock is meshed by surface nets in chunks, its field the grid's own drawn ground sunk a little under the grid at the hole's outline and the cliffs' field a few metres in, and under the grid by more than Below the cliffs' field everywhere in the zone (its caves); the ground below a point is the rock's first surface down in the hole and the drawn grid elsewhere; each vertex painted by where it lies (face, top, floor, a fallen block), how open it is to the sky, how wet from the seeps and the falls, and how green.
public sealed class ForestRock
{
    public const float Tolerance = 0.12f, Steep = 1.5f, Blend = 2f, Below = 1f, SinkLeast = 0.1f, SinkPerCell = 0.1f;
    public const float FineCell = 0.5f, NearCell = 1f, MidCell = 2f, FineChunk = 16f, MidChunk = 32f, Lipschitz = 1.3f;
    public const int Fine = 0, Near = 1, Mid = 2, Rim = 1;

    public readonly ForestCliffs cliffs;
    public readonly int n;
    public readonly float step, half;
    public readonly bool[] hole;
    public readonly int holes;
    public readonly Vector3 low, high;
    readonly float[] heights, inside;
    readonly bool[] zone;

    public static ForestRock Of(ForestCliffs cliffs, float[] heights, int n, float step, float half) => new(cliffs, heights, n, step, half);

    ForestRock(ForestCliffs cliffs, float[] heights, int n, float step, float half)
    {
        this.cliffs = cliffs;
        this.heights = heights;
        this.n = n;
        this.step = step;
        this.half = half;
        int q = n - 1;
        var off = new bool[n * n];
        zone = new bool[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var xz = Point(i, j);
                if (!cliffs.InZone(xz)) continue;
                zone[j * n + i] = true;
                float h = heights[j * n + i];
                float top = Topmost(xz);
                float slope = Mathf.Max(Mathf.Abs(H(i + 1, j) - H(i - 1, j)), Mathf.Abs(H(i, j + 1) - H(i, j - 1))) / (2f * step);
                off[j * n + i] = Mathf.Abs(top - h) > Tolerance || slope > Steep;
            }
        var marked = new bool[q * q];
        for (int j = 0; j < q; j++)
            for (int i = 0; i < q; i++)
                marked[j * q + i] = off[j * n + i] || off[j * n + i + 1] || off[(j + 1) * n + i] || off[(j + 1) * n + i + 1];
        hole = new bool[q * q];
        var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var hi = new Vector3(float.MinValue, float.MinValue, float.MinValue);
        for (int j = 0; j < q; j++)
            for (int i = 0; i < q; i++)
            {
                bool any = false;
                for (int b = Mathf.Max(0, j - 1); b <= Mathf.Min(q - 1, j + 1) && !any; b++)
                    for (int a = Mathf.Max(0, i - 1); a <= Mathf.Min(q - 1, i + 1); a++)
                        if (marked[b * q + a])
                        {
                            any = true;
                            break;
                        }
                if (!any) continue;
                hole[j * q + i] = true;
                holes++;
                var p = Point(i, j);
                lo = Vector3.Min(lo, new Vector3(p.x, 0f, p.y));
                hi = Vector3.Max(hi, new Vector3(p.x + step, 0f, p.y + step));
            }
        lo.y = Mathf.Min(cliffs.sea.zLow, cliffs.falls.zLow);
        hi.y = Mathf.Max(cliffs.sea.zHigh, cliffs.falls.zHigh);
        low = lo - new Vector3(step, 0f, step);
        high = hi + new Vector3(step, 0f, step);
        inside = Inside();
    }

    float H(int i, int j) => heights[Mathf.Clamp(j, 0, n - 1) * n + Mathf.Clamp(i, 0, n - 1)];

    public Vector2 Point(int i, int j) => new(-half + i * step, -half + j * step);

    public bool Holds(int i, int j) => i >= 0 && j >= 0 && i < n - 1 && j < n - 1 && hole[j * (n - 1) + i];

    float[] Inside()
    {
        int q = n - 1;
        var d = new float[n * n];
        var queue = new Queue<int>();
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int on = 0, of = 0;
                for (int b = j - 1; b <= j; b++)
                    for (int a = i - 1; a <= i; a++)
                    {
                        if (a < 0 || b < 0 || a >= q || b >= q) { of++; continue; }
                        if (hole[b * q + a]) on++;
                        else of++;
                    }
                d[j * n + i] = on > 0 && of > 0 ? 0f : float.MaxValue;
                if (on > 0 && of > 0) queue.Enqueue(j * n + i);
            }
        while (queue.Count > 0)
        {
            int c = queue.Dequeue();
            int ci = c % n, cj = c / n;
            for (int e = 0; e < 4; e++)
            {
                int a = ci + (e == 0 ? 1 : e == 1 ? -1 : 0), b = cj + (e == 2 ? 1 : e == 3 ? -1 : 0);
                if (a < 0 || b < 0 || a >= n || b >= n) continue;
                int k = b * n + a;
                if (d[k] <= d[c] + step) continue;
                d[k] = d[c] + step;
                queue.Enqueue(k);
            }
        }
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                bool inHole = Holds(i, j) && Holds(i - 1, j) && Holds(i, j - 1) && Holds(i - 1, j - 1);
                if (d[k] == float.MaxValue) d[k] = 1e4f;
                if (!inHole && d[k] > 0f) d[k] = -d[k];
            }
        return d;
    }

    public float Drawn(Vector2 xz)
    {
        float fx = (xz.x + half) / step, fz = (xz.y + half) / step;
        int i = Mathf.Clamp(Mathf.FloorToInt(fx), 0, n - 2), j = Mathf.Clamp(Mathf.FloorToInt(fz), 0, n - 2);
        float u = Mathf.Clamp01(fx - i), v = Mathf.Clamp01(fz - j);
        return IslandPlan.Between(heights[j * n + i], heights[j * n + i + 1], heights[(j + 1) * n + i], heights[(j + 1) * n + i + 1], u, v);
    }

    public float InsideAt(Vector2 xz)
    {
        float fx = (xz.x + half) / step, fz = (xz.y + half) / step;
        int i = Mathf.Clamp(Mathf.FloorToInt(fx), 0, n - 2), j = Mathf.Clamp(Mathf.FloorToInt(fz), 0, n - 2);
        float u = Mathf.Clamp01(fx - i), v = Mathf.Clamp01(fz - j);
        float a = inside[j * n + i], b = inside[j * n + i + 1], c = inside[(j + 1) * n + i], d = inside[(j + 1) * n + i + 1];
        return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
    }

    public bool InZone(Vector2 xz)
    {
        float fx = (xz.x + half) / step, fz = (xz.y + half) / step;
        int i = Mathf.Clamp(Mathf.RoundToInt(fx), 0, n - 1), j = Mathf.Clamp(Mathf.RoundToInt(fz), 0, n - 1);
        return zone[j * n + i];
    }

    public static float Sink(float cell) => SinkLeast + SinkPerCell * cell;

    public float Field(Vector3 p, float sink)
    {
        var xz = new Vector2(p.x, p.z);
        float h = Drawn(xz);
        float inner = InsideAt(xz);
        float under = h - p.y;
        float t = Mathf.Max(Smooth(0f, Blend, inner), InZone(xz) ? Smooth(Below, Below + Blend, under) : 0f);
        float gx = Drawn(xz + new Vector2(0.25f, 0f)) - Drawn(xz - new Vector2(0.25f, 0f)), gz = Drawn(xz + new Vector2(0f, 0.25f)) - Drawn(xz - new Vector2(0f, 0.25f));
        float g = (p.y - h + sink) / Mathf.Sqrt(1f + (gx * gx + gz * gz) * 4f);
        if (t <= 0f) return g;
        float c = cliffs.Distance(p);
        return t >= 1f ? c : Mathf.Lerp(g, c, t);
    }

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public bool Keep(Vector3 p)
    {
        var xz = new Vector2(p.x, p.z);
        if (InsideAt(xz) > -step * 1.01f) return true;
        return InZone(xz) && p.y < Drawn(xz) - Below;
    }

    public float Topmost(Vector2 xz)
    {
        float y = high.y > low.y ? high.y + 1f : Mathf.Max(cliffs.sea.zHigh, cliffs.falls.zHigh) + 1f;
        return Down(cliffs.Distance, new Vector3(xz.x, y, xz.y), -50f);
    }

    public bool Covers(Vector3 from)
    {
        var xz = new Vector2(from.x, from.z);
        if (Mathf.Abs(xz.x) > half || Mathf.Abs(xz.y) > half) return false;
        return InsideAt(xz) > 0f || InZone(xz) && from.y < Drawn(xz) - Below;
    }

    public float GroundBelow(Vector3 from)
    {
        if (!Covers(from)) return float.NaN;
        float sink = Sink(FineCell);
        float Rock(Vector3 p) => Field(p, sink);
        var at = from;
        for (int k = 0; k < 16 && Rock(at) < 0f; k++) at.y += 0.25f;
        return Down(Rock, at, Mathf.Min(cliffs.sea.zLow, cliffs.falls.zLow) - 2f);
    }

    static float Down(Func<Vector3, float> field, Vector3 at, float floor)
    {
        float d = field(at);
        for (int k = 0; k < 400 && at.y > floor; k++)
        {
            if (d < 0.01f) break;
            at.y -= Mathf.Max(d / Lipschitz, 0.02f);
            d = field(at);
        }
        if (d < 0f)
        {
            float a = at.y, b = at.y + 0.6f;
            for (int k = 0; k < 4 && field(new Vector3(at.x, b, at.z)) < 0f; k++) b += 0.6f;
            for (int it = 0; it < 14; it++)
            {
                float m = 0.5f * (a + b);
                if (field(new Vector3(at.x, m, at.z)) < 0f) a = m;
                else b = m;
            }
            return 0.5f * (a + b);
        }
        return at.y;
    }

    public readonly struct Key : IEquatable<Key>
    {
        public readonly int x, y, z, level;

        public Key(int x, int y, int z, int level)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.level = level;
        }

        public bool Equals(Key o) => x == o.x && y == o.y && z == o.z && level == o.level;
        public override bool Equals(object o) => o is Key k && Equals(k);
        public override int GetHashCode() => ((x * 73856093) ^ (y * 19349663) ^ (z * 83492791)) + level;
        public override string ToString() => $"{(level == Fine ? "fine" : level == Near ? "near" : "mid")} {x},{y},{z}";
    }

    public static float Size(int level) => level == Fine ? FineChunk : MidChunk;

    public static float Cell(int level) => level == Fine ? FineCell : level == Near ? NearCell : MidCell;

    public Vector3 Min(Key k) => new Vector3(k.x, k.y, k.z) * Size(k.level);

    public Vector3 Middle(Key k) => Min(k) + Vector3.one * (Size(k.level) * 0.5f);

    public List<Key> Chunks(int level)
    {
        float size = Size(level), cell = Cell(level), sink = Sink(cell);
        var all = new List<Key>();
        int x0 = Mathf.FloorToInt(low.x / size), x1 = Mathf.FloorToInt(high.x / size);
        int y0 = Mathf.FloorToInt(low.y / size), y1 = Mathf.FloorToInt(high.y / size);
        int z0 = Mathf.FloorToInt(low.z / size), z1 = Mathf.FloorToInt(high.z / size);
        float reach = size * 0.8661f * Lipschitz + 2f * cell;
        for (int x = x0; x <= x1; x++)
            for (int z = z0; z <= z1; z++)
            {
                if (!Touches(x * size, z * size, size)) continue;
                for (int y = y0; y <= y1; y++)
                {
                    var middle = new Vector3((x + 0.5f) * size, (y + 0.5f) * size, (z + 0.5f) * size);
                    if (Mathf.Abs(Field(middle, sink)) > reach) continue;
                    all.Add(new Key(x, y, z, level));
                }
            }
        return all;
    }

    bool Touches(float x, float z, float size)
    {
        int i0 = Mathf.Max(0, Mathf.FloorToInt((x - step + half) / step)), i1 = Mathf.Min(n - 1, Mathf.CeilToInt((x + size + step + half) / step));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((z - step + half) / step)), j1 = Mathf.Min(n - 1, Mathf.CeilToInt((z + size + step + half) / step));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
                if (zone[j * n + i]) return true;
        return false;
    }

    public sealed class Piece
    {
        public Key key;
        public Vector3[] verts, normals;
        public Color[] paint;
        public Vector2[] along;
        public int[] tris;
        public Vector3 lowest, highest;
        public int samples;
        public bool Empty => tris == null || tris.Length == 0;
    }

    public Piece Mesh(Key key)
    {
        float cell = Cell(key.level), size = Size(key.level), sink = Sink(cell);
        int cells = Mathf.RoundToInt(size / cell);
        float Rock(Vector3 p) => Field(p, sink);
        var made = CliffMesh.Build(Rock, Min(key) - Vector3.one * (cell * Rim), cells + 2 * Rim, cells + 2 * Rim, cells + 2 * Rim, cell, null, true, Keep);
        var piece = new Piece { key = key, samples = made.samples };
        var used = new int[made.verts.Count];
        for (int v = 0; v < used.Length; v++) used[v] = -1;
        int count = 0;
        foreach (int t in made.tris)
            if (used[t] < 0) used[t] = count++;
        piece.verts = new Vector3[count];
        piece.normals = new Vector3[count];
        piece.paint = new Color[count];
        piece.along = new Vector2[count];
        piece.tris = new int[made.tris.Count];
        for (int t = 0; t < made.tris.Count; t++) piece.tris[t] = used[made.tris[t]];
        var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var hi = new Vector3(float.MinValue, float.MinValue, float.MinValue);
        for (int v = 0; v < used.Length; v++)
        {
            int to = used[v];
            if (to < 0) continue;
            var p = made.verts[v];
            piece.verts[to] = p;
            piece.normals[to] = made.normals[v];
            Paint(p, made.normals[v], Rock, out piece.paint[to], out piece.along[to]);
            lo = Vector3.Min(lo, p);
            hi = Vector3.Max(hi, p);
        }
        piece.lowest = lo;
        piece.highest = hi;
        return piece;
    }

    public const float Open1 = 0.6f, Open2 = 2f, Open3 = 6f, SeepFall = 9f, SeepReach = 24f, SprayReach = 14f, FallsMossOpen = 0.35f;

    public void Paint(Vector3 p, Vector3 normal, Func<Vector3, float> rock, out Color paint, out Vector2 along)
    {
        float open = 0f;
        open += Mathf.Clamp01(rock(p + normal * Open1) / Open1);
        open += Mathf.Clamp01(rock(p + normal * Open2) / Open2);
        open += Mathf.Clamp01(rock(p + normal * Open3) / Open3);
        float sky = Mathf.Clamp01(rock(p + Vector3.up * Open3) / Open3);
        open = Mathf.Clamp01(open / 3f * 0.7f + sky * 0.3f);
        var xz = new Vector2(p.x, p.z);
        CliffFace face;
        float s, nOut, faceId;
        if (cliffs.InFalls(xz, out float fs, out float fn))
        {
            face = cliffs.falls;
            s = fs;
            nOut = fn;
            faceId = 1f;
        }
        else
        {
            cliffs.InSea(xz, out s, out nOut);
            face = cliffs.sea;
            faceId = 0f;
            if (s < -1f) s = 0f;
        }
        s = Mathf.Clamp(s, 0f, face.frame.length);
        var part = face.PartAt(s, nOut, p.y);
        float wet = 0f;
        if (faceId > 0.5f)
        {
            float across = Mathf.Abs(s - ForestCliffs.FallsReach);
            wet = Mathf.Clamp01(1.2f - across / SprayReach);
        }
        else
        {
            float seep = face.SeepAt(s);
            float above = PermeableTopAbove(xz, p.y);
            if (above < float.MaxValue) wet = seep * Mathf.Exp(-(above - p.y) / SeepFall) * Mathf.Clamp01(1.5f - nOut / 30f);
        }
        float green = part == CliffPart.Top ? Mathf.Clamp01((normal.y - 0.55f) / 0.25f) : 0f;
        if (faceId > 0.5f) green = Mathf.Max(green, wet * Mathf.Clamp01((open - FallsMossOpen) / 0.25f) * Mathf.Clamp01(1.2f - Mathf.Abs(normal.y)));
        else green = Mathf.Max(green, wet * Mathf.Clamp01((normal.y + 0.3f) / 0.6f) * Mathf.Clamp01((p.y - 2.5f) / 3f) * 0.8f);
        paint = new Color(open, Mathf.Clamp01(wet), Mathf.Clamp01(green), ((int)part + 0.5f) / 4f);
        along = new Vector2(s, faceId);
    }

    float PermeableTopAbove(Vector2 xz, float y)
    {
        var beds = cliffs.beds;
        int b = beds.At(xz, y);
        float datum = beds.Datum(xz);
        for (int k = b; k < beds.beds.Count; k++)
        {
            var bed = beds.beds[k];
            if (bed.bottom + datum > y + SeepReach) break;
            if (bed.Permeability >= 0.5f && k + 1 < beds.beds.Count && beds.beds[k + 1].Permeability < 0.5f) return bed.top + datum;
        }
        return float.MaxValue;
    }
}
