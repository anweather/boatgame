using System.Collections.Generic;
using UnityEngine;

// A fine skin of an island's ground where worked ground (a levelled pad, a building's platform) is sharper than the island's grid can draw (C149, the review's point 3: at the old folk's platform the 3 m grid rose 0.8 m over the floor at its uphill corner and sank 0.5 m under it downhill). The grid's cells within Margin of an area are left out of the grid's mesh and collider (Holds) and drawn again here every Step: at the hole's outline the skin is the grid's own surface to the bit, so the two meet with no seam, and Blend in from it the skin is the true worked ground (its cut bank, its floor, its low fill). Where the worked ground stands steeper than EarthFrom (a cut face) it is bare earth (the colour's worn channel, earth) and grows no grass, nor does an area's own floor (grassless), but for a ragged lip of grass hanging over a cut face's top (Lip, about LipShare of its top row); the face is set with the path kit's stones, sized and sunk as a path's, and roots hang from under its lip (Bank, laid by the land with the paths' stones); HeightAt is the skin's drawn height, which the paths' stones stand on where it holds. Plain sums: the land draws the skin and its collider, the grass grows on it.
public readonly struct FineArea
{
    public readonly Vector2 centre;
    public readonly float wide, deep, turn;
    public readonly bool grassy;
    public readonly int every;
    public readonly bool alongBanks;

    public FineArea(Vector2 centre, float wide, float deep, float turn, bool grassy = false, int every = 1, bool alongBanks = false)
    {
        this.alongBanks = alongBanks;
        this.every = every;
        this.grassy = grassy;
        this.centre = centre;
        this.wide = wide;
        this.deep = deep;
        this.turn = turn;
    }

    public float Outside(Vector2 p)
    {
        var d = p - centre;
        float r = turn * Mathf.Deg2Rad;
        float lx = d.x * Mathf.Cos(r) - d.y * Mathf.Sin(r), lz = d.x * Mathf.Sin(r) + d.y * Mathf.Cos(r);
        float qx = Mathf.Abs(lx) - wide * 0.5f, qz = Mathf.Abs(lz) - deep * 0.5f;
        return new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qz, 0f)).magnitude + Mathf.Min(Mathf.Max(qx, qz), 0f);
    }
}

public sealed partial class FineGround
{
    public const float Step = 0.5f, Margin = 3f, Blend = 1.5f, EarthFrom = 0.86f, EarthAll = 0.74f, BankGrass = 0.1f, LipShare = 0.5f, LipGrass = 0.6f, StonesAVertex = 1.1f, RootShare = 0.45f, RootLongest = 0.45f, RootThickest = 0.025f, SheerFrom = 0.78f, SheerWithin = 0.1f, FloorSquare = 12f;
    const int Salt = 7411;

    public delegate float Truth(Vector2 xz, out float coral, out float rock);

    public readonly int n, k;
    public readonly float step, half;
    public readonly HashSet<int> cells = new();
    readonly Dictionary<int, int> wider = new();
    public Vector3[] verts, normals, sunk;
    public Vector3[] Drawn => sunk ?? verts;
    public Color[] colors;
    public float[] worked, earth, grassless;
    public int[] tris;
    readonly Dictionary<long, int> index = new();
    int side;
    float s;
    bool turfed, alongBanks;

    FineGround(int n, float step, float half)
    {
        this.n = n;
        this.step = step;
        this.half = half;
        k = Mathf.Max(1, Mathf.CeilToInt(step / Step - 0.01f));
    }

    public bool Holds(int i, int j) => cells.Contains(j * n + i);

    public bool Any => cells.Count > 0;

    public void LetEarthGo() => earth = worked = null;

    public int Every(int cell) => wider.TryGetValue(cell, out int every) ? every : 1;

    void Take(int cell, int every)
    {
        cells.Add(cell);
        if (every > 1) wider[cell] = every;
        else wider.Remove(cell);
    }

    public static FineGround Of(IReadOnlyList<FineArea> areas, float[] heights, Color[] coarse, int n, float step, float half, Vector2 centre, Truth truth) => Of(areas, heights, k => coarse[k], n, step, half, centre, truth);

    public static FineGround Of(IReadOnlyList<FineArea> areas, float[] heights, System.Func<int, Color> coarse, int n, float step, float half, Vector2 centre, Truth truth, System.Func<Vector2, float, Vector2> edges = null)
    {
        var g = new FineGround(n, step, half) { edges = edges };
        if (areas == null || areas.Count == 0) return g;
        float corner = step * 0.70711f;
        foreach (var a in areas)
        {
            float margin = a.grassy ? 0f : Margin, inside = a.grassy ? 0f : corner, round = new Vector2(a.wide, a.deep).magnitude * 0.5f + margin + corner;
            var low = a.centre - centre + new Vector2(half - round, half - round);
            for (int j = Mathf.Max(0, Mathf.FloorToInt(low.y / step) - 1); j < n - 1 && j <= (low.y + 2f * round) / step + 1f; j++)
                for (int i = Mathf.Max(0, Mathf.FloorToInt(low.x / step) - 1); i < n - 1 && i <= (low.x + 2f * round) / step + 1f; i++)
                    if ((!g.cells.Contains(j * n + i) || g.Every(j * n + i) > a.every) && a.Outside(centre + new Vector2(-half + (i + 0.5f) * step, -half + (j + 0.5f) * step)) - inside <= margin) g.Take(j * n + i, g.k % a.every == 0 ? a.every : 1);
        }
        g.turfed = true;
        foreach (var a in areas) (g.turfed, g.alongBanks) = (g.turfed && a.grassy, g.alongBanks || a.alongBanks);
        g.Make(heights, coarse, centre, truth);
        g.Grassless(areas, centre);
        return g;
    }

    public void Sink(System.Func<Vector2, float> by)
    {
        var drawn = new Vector3[verts.Length];
        GridRows.Each(verts.Length, k => drawn[k] = verts[k] - Vector3.up * by(new Vector2(verts[k].x, verts[k].z)));
        sunk = drawn;
    }

    public static System.Func<int, Color> AskedOnce(System.Func<int, Color> of)
    {
        var known = new Dictionary<int, Color>();
        return k =>
        {
            lock (known)
                if (known.TryGetValue(k, out var had)) return had;
            var colour = of(k);
            lock (known) known[k] = colour;
            return colour;
        };
    }

    sealed class Sown
    {
        public readonly List<(int cell, int a, int b, (int, int, int, int) posts)> at = new();
        public readonly List<(int p, int q, int r, int d)> squares = new();
        public readonly List<int> grid = new();
    }

    Sown Sow()
    {
        var sown = new Sown();
        var ids = new int[(k + 1) * (k + 1)];
        var posts = new Dictionary<int, int>();
        int PostOf(int point)
        {
            if (posts.TryGetValue(point, out int known)) return known;
            sown.grid.Add(point);
            return posts[point] = sown.grid.Count - 1;
        }
        foreach (int cell in Sorted())
        {
            int i = cell % n, j = cell / n;
            int every = Every(cell);
            var posted = (PostOf(cell), PostOf(cell + 1), PostOf(cell + n), PostOf(cell + n + 1));
            for (int b = 0; b <= k; b += every)
                for (int a = 0; a <= k; a += every)
                {
                    long key = (long)(j * k + b) * side + (i * k + a);
                    if (!index.TryGetValue(key, out int id))
                    {
                        index[key] = id = sown.at.Count;
                        sown.at.Add((cell, a, b, posted));
                    }
                    ids[b * (k + 1) + a] = id;
                }
            for (int b = 0; b < k; b += every)
                for (int a = 0; a < k; a += every) sown.squares.Add((ids[b * (k + 1) + a], ids[b * (k + 1) + a + every], ids[(b + every) * (k + 1) + a], ids[(b + every) * (k + 1) + a + every]));
        }
        return sown;
    }

    void Make(float[] heights, System.Func<int, Color> coarse, Vector2 centre, Truth truth)
    {
        side = (n - 1) * k + 1;
        s = step / k;
        var sown = Sow();
        var (at, t, grid) = (sown.at, sown.squares, sown.grid);
        var shown = new Color[grid.Count];
        var stands = new Vector3[grid.Count];
        GridRows.Each(grid.Count, p =>
        {
            shown[p] = coarse(grid[p]);
            stands[p] = Node(heights, grid[p] % n, grid[p] / n);
        });
        var v = new Vector3[at.Count];
        var c = new Color[at.Count];
        var w = new float[at.Count];
        var cn = new Vector3[at.Count];
        onAnEdge = edges == null ? null : new bool[at.Count];
        void Corner(int id)
        {
            var (cell, a, b, (pa, pb, pc, pd)) = at[id];
            int i = cell % n, j = cell / n;
            float u = a / (float)k, vv = b / (float)k;
            var local = new Vector2(-half + i * step + a * s, -half + j * step + b * s);
            float drawn = IslandPlan.Between(heights[j * n + i], heights[j * n + i + 1], heights[(j + 1) * n + i], heights[(j + 1) * n + i + 1], u, vv);
            if (a % k == 0 && b % k == 0) (local, drawn) = (new Vector2(-half + (i + a / k) * step, -half + (j + b / k) * step), heights[(j + b / k) * n + i + a / k]);
            var cc = Color.Lerp(Color.Lerp(shown[pa], shown[pb], u), Color.Lerp(shown[pc], shown[pd], u), vv);
            cn[id] = Vector3.Lerp(Vector3.Lerp(stands[pa], stands[pb], u), Vector3.Lerp(stands[pc], stands[pd], u), vv);
            float into = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Inside(local) / Blend));
            float h = drawn;
            if (into > 0f)
            {
                float th = truth(centre + local, out float coral, out float rock);
                h = turfed ? th : Mathf.Lerp(drawn, th, into);
                cc = Color.Lerp(cc, new Color(coral, rock, cc.b, cc.a), into);
            }
            if (edges != null && into >= 1f && edges(local, s * Every(cell)) is var moved && moved != Vector2.zero) (local, onAnEdge[id]) = (local + moved, true);
            (v[id], c[id], w[id]) = (new Vector3(local.x, h, local.y), cc, into);
        }
        GridRows.Each(at.Count, Corner);
        var corners = new int[t.Count * 6];
        for (int m = 0; m < t.Count; m++)
        {
            var (p, q, r, d) = t[m];
            bool level = (alongBanks || edges != null) && Mathf.Abs(v[p].y - v[d].y) < Mathf.Abs(v[q].y - v[r].y);
            (corners[m * 6], corners[m * 6 + 1], corners[m * 6 + 2]) = (p, r, level ? d : q);
            (corners[m * 6 + 3], corners[m * 6 + 4], corners[m * 6 + 5]) = (level ? p : q, level ? d : r, level ? q : d);
        }
        Joined(v);
        (verts, colors, worked, tris) = (v, c, w, corners);
        if (edges != null) Creased(ref cn);
        Leaning(cn);
        MeetsTheCoarser();
    }

    void Leaning(Vector3[] coarse)
    {
        normals = new Vector3[verts.Length];
        for (int m = 0; m < tris.Length; m += 3)
        {
            var e = Vector3.Cross(verts[tris[m + 1]] - verts[tris[m]], verts[tris[m + 2]] - verts[tris[m]]);
            normals[tris[m]] += e;
            normals[tris[m + 1]] += e;
            normals[tris[m + 2]] += e;
        }
        earth = new float[verts.Length];
        float bankGrass = alongBanks ? BankGrass : 0f;
        for (int m = 0; m < normals.Length; m++)
        {
            var own = normals[m].normalized;
            earth[m] = turfed ? 0f : worked[m] * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((EarthFrom - bankGrass - own.y) / (EarthFrom - EarthAll)));
            if (alongBanks) earth[m] *= 1f - Mathf.Clamp01(colors[m].g * 1.5f);
            normals[m] = Vector3.Lerp(coarse[m], own, worked[m]).normalized;
            colors[m].b = Mathf.Max(colors[m].b, earth[m]);
        }
    }

    void Joined(Vector3[] v)
    {
        foreach (int cell in wider.Keys)
        {
            int i = cell % n, j = cell / n, every = wider[cell];
            void Side(int ni, int nj, int x, int z, int dx, int dz)
            {
                if (ni < 0 || nj < 0 || !Holds(ni, nj) || Every(nj * n + ni) >= every) return;
                long At(int t) => (long)(j * k + z + dz * t) * side + (i * k + x + dx * t);
                for (int a = 0; a < k; a += every)
                {
                    Vector3 low = v[index[At(a)]], high = v[index[At(a + every)]];
                    float from = low.y, to = high.y;
                    for (int t = 1; t < every; t++)
                        if (index.TryGetValue(At(a + t), out int id)) v[id] = edges != null ? Vector3.Lerp(low, high, t / (float)every) : new Vector3(v[id].x, Mathf.Lerp(from, to, t / (float)every), v[id].z);
                }
            }
            Side(i - 1, j, 0, 0, 0, 1);
            Side(i + 1, j, k, 0, 0, 1);
            Side(i, j - 1, 0, 0, 1, 0);
            Side(i, j + 1, 0, k, 1, 0);
        }
    }

    static Dictionary<(int, int), List<FineArea>> FloorsBySquare(IReadOnlyList<FineArea> areas)
    {
        var floors = new Dictionary<(int, int), List<FineArea>>();
        foreach (var a in areas)
        {
            if (a.grassy) continue;
            float round = new Vector2(a.wide, a.deep).magnitude * 0.5f + Step;
            int i0 = Square(a.centre.x - round), j0 = Square(a.centre.y - round), wide = Square(a.centre.x + round) - i0 + 1, deep = Square(a.centre.y + round) - j0 + 1;
            for (int k = 0; k < wide * deep; k++)
            {
                var square = (i0 + k % wide, j0 + k / wide);
                if (!floors.TryGetValue(square, out var here)) floors[square] = here = new List<FineArea>();
                here.Add(a);
            }
        }
        return floors;
    }

    void Grassless(IReadOnlyList<FineArea> areas, Vector2 centre)
    {
        grassless = new float[verts.Length];
        var floors = FloorsBySquare(areas);
        GridRows.Each(verts.Length, m =>
        {
            float on = 0f;
            var world = centre + new Vector2(verts[m].x, verts[m].z);
            if (floors.TryGetValue((Square(world.x), Square(world.y)), out var here))
                foreach (var a in here) on = Mathf.Max(on, Mathf.Clamp01(-a.Outside(world) / Step));
            grassless[m] = Mathf.Max(turfed ? Mathf.Clamp01((SheerFrom - normals[m].y) / SheerWithin) : earth[m] * (1f - LipGrass * Lip(m)), on);
        });
    }

    static int Square(float at) => Mathf.FloorToInt(at / FloorSquare);

    public float Lip(int m)
    {
        if (earth[m] < 0.2f || !Top(m)) return 0f;
        var (gx, gz) = GridOf(m);
        return Seeded.Unit(Salt, gx, gz) < LipShare ? 1f : 0f;
    }

    public bool Top(int m)
    {
        var uphill = Uphill(m);
        if (uphill == Vector2.zero) return false;
        var above = new Vector2(verts[m].x, verts[m].z) + uphill * s;
        int up = Nearest(above);
        return up >= 0 && earth[up] < 0.2f && verts[up].y > verts[m].y;
    }

    Vector2 Uphill(int m)
    {
        var flat = new Vector2(-normals[m].x, -normals[m].z);
        return flat.sqrMagnitude < 1e-4f ? Vector2.zero : flat.normalized;
    }

    (int, int) GridOf(int m) => (Mathf.RoundToInt((verts[m].x + half) / s), Mathf.RoundToInt((verts[m].z + half) / s));

    int Nearest(Vector2 local)
    {
        int gx = Mathf.RoundToInt((local.x + half) / s), gz = Mathf.RoundToInt((local.y + half) / s);
        return index.TryGetValue((long)gz * side + gx, out int id) ? id : -1;
    }

    public bool HeightAt(Vector2 local, out float h)
    {
        h = 0f;
        int ci = Mathf.FloorToInt((local.x + half) / step), cj = Mathf.FloorToInt((local.y + half) / step);
        if (ci < 0 || cj < 0 || ci > n - 2 || cj > n - 2 || !Holds(ci, cj)) return false;
        int every = Every(cj * n + ci);
        float fx = (local.x + half) / (s * every), fz = (local.y + half) / (s * every);
        int gx = Mathf.Clamp(Mathf.FloorToInt(fx), ci * k / every, (ci + 1) * k / every - 1), gz = Mathf.Clamp(Mathf.FloorToInt(fz), cj * k / every, (cj + 1) * k / every - 1);
        float At(int x, int z) => verts[index[(long)(z * every) * side + x * every]].y;
        float u = fx - gx, w = fz - gz;
        h = Mathf.Lerp(Mathf.Lerp(At(gx, gz), At(gx + 1, gz), u), Mathf.Lerp(At(gx, gz + 1), At(gx + 1, gz + 1), u), w);
        return true;
    }

    public void Bank(PathStones stones)
    {
        int laid = 0;
        for (int m = 0; m < verts.Length; m++)
        {
            if (earth[m] < 0.5f) continue;
            var (gx, gz) = GridOf(m);
            int seed = gx * 7919 + gz;
            for (int j = 0; j < 3; j++)
            {
                if (Seeded.Unit(Salt + 1, seed, j) > StonesAVertex / 3f * (1f + earth[m])) continue;
                var at = new Vector2(verts[m].x, verts[m].z) + new Vector2(Seeded.Unit(Salt + 2, seed, j) - 0.5f, Seeded.Unit(Salt + 3, seed, j) - 0.5f) * s;
                if (!HeightAt(at, out float h)) continue;
                float size = Mathf.Lerp(PathStones.Smallest, PathStones.Largest * 1.4f, Mathf.Pow(Seeded.Unit(Salt + 4, seed, j), 1.8f));
                stones.Bedded(new Vector3(at.x, h, at.y), size, Salt, laid++);
            }
            if (!Top(m) || Seeded.Unit(Salt + 5, gx, gz) > RootShare) continue;
            Root(stones, m, seed);
        }
    }

    void Root(PathStones stones, int m, int seed)
    {
        var down = -Uphill(m);
        var across = new Vector2(-down.y, down.x);
        var start = new Vector2(verts[m].x, verts[m].z) + across * ((Seeded.Unit(Salt + 6, seed, 0) - 0.5f) * s) - down * (s * 0.3f);
        float length = Mathf.Lerp(0.15f, RootLongest, Seeded.Unit(Salt + 7, seed, 0));
        float sway = (Seeded.Unit(Salt + 8, seed, 0) - 0.5f) * 0.12f;
        var line = new List<Vector3>();
        for (int i = 0; i <= 4; i++)
        {
            float t = i / 4f;
            var at = start + down * (length * t * 0.6f) + across * (sway * t * t);
            if (!HeightAt(at, out float h)) return;
            line.Add(new Vector3(at.x, h + 0.012f + 0.02f * Mathf.Sin(t * Mathf.PI), at.y));
        }
        stones.Root(line, Mathf.Lerp(0.006f, RootThickest, Seeded.Unit(Salt + 9, seed, 0)));
    }

    Vector3 Node(float[] heights, int i, int j)
    {
        int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, n - 1);
        float dx = (heights[j * n + r] - heights[j * n + l]) / ((r - l) * step), dz = (heights[u * n + i] - heights[d * n + i]) / ((u - d) * step);
        return new Vector3(-dx, 1f, -dz).normalized;
    }

    List<int> Sorted()
    {
        var list = new List<int>(cells);
        list.Sort();
        return list;
    }

    public float Inside(Vector2 local)
    {
        int reach = Mathf.CeilToInt(Blend / step) + 1;
        int ci = Mathf.FloorToInt((local.x + half) / step), cj = Mathf.FloorToInt((local.y + half) / step);
        float nearest = Blend;
        for (int j = cj - reach; j <= cj + reach; j++)
            for (int i = ci - reach; i <= ci + reach; i++)
            {
                if (i >= 0 && j >= 0 && i < n - 1 && j < n - 1 && Holds(i, j)) continue;
                float x0 = -half + i * step, z0 = -half + j * step;
                float dx = Mathf.Max(0f, Mathf.Max(x0 - local.x, local.x - (x0 + step)));
                float dz = Mathf.Max(0f, Mathf.Max(z0 - local.y, local.y - (z0 + step)));
                nearest = Mathf.Min(nearest, Mathf.Sqrt(dx * dx + dz * dz));
            }
        return nearest;
    }
}
