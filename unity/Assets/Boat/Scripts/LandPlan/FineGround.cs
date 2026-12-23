using System.Collections.Generic;
using UnityEngine;

// A fine skin of an island's ground where worked ground (a levelled pad, a building's platform) is sharper than the island's grid can draw (C149, the review's point 3: at the old folk's platform the 3 m grid rose 0.8 m over the floor at its uphill corner and sank 0.5 m under it downhill). The grid's cells within Margin of an area are left out of the grid's mesh and collider (Holds) and drawn again here every Step: at the hole's outline the skin is the grid's own surface to the bit, so the two meet with no seam, and Blend in from it the skin is the true worked ground (its cut bank, its floor, its low fill). Where the worked ground stands steeper than EarthFrom (a cut face) it is bare earth (the colour's worn channel, earth) and grows no grass, nor does an area's own floor (grassless), but for a ragged lip of grass hanging over a cut face's top (Lip, about LipShare of its top row); the face is set with the path kit's stones, sized and sunk as a path's, and roots hang from under its lip (Bank, laid by the land with the paths' stones); HeightAt is the skin's drawn height, which the paths' stones stand on where it holds. Plain sums: the land draws the skin and its collider, the grass grows on it.
public readonly struct FineArea
{
    public readonly Vector2 centre;
    public readonly float wide, deep, turn;

    public FineArea(Vector2 centre, float wide, float deep, float turn)
    {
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

public sealed class FineGround
{
    public const float Step = 0.5f, Margin = 3f, Blend = 1.5f, EarthFrom = 0.86f, EarthAll = 0.74f, LipShare = 0.5f, LipGrass = 0.6f, StonesAVertex = 1.1f, RootShare = 0.45f, RootLongest = 0.45f, RootThickest = 0.025f;
    const int Salt = 7411;

    public delegate float Truth(Vector2 xz, out float coral, out float rock);

    public readonly int n, k;
    public readonly float step, half;
    public readonly HashSet<int> cells = new();
    public Vector3[] verts, normals;
    public Color[] colors;
    public float[] worked, earth, grassless;
    public int[] tris;
    readonly Dictionary<long, int> index = new();
    int side;
    float s;

    FineGround(int n, float step, float half)
    {
        this.n = n;
        this.step = step;
        this.half = half;
        k = Mathf.Max(1, Mathf.CeilToInt(step / Step - 0.01f));
    }

    public bool Holds(int i, int j) => cells.Contains(j * n + i);

    public bool Any => cells.Count > 0;

    public static FineGround Of(IReadOnlyList<FineArea> areas, float[] heights, Color[] coarse, int n, float step, float half, Vector2 centre, Truth truth)
    {
        var g = new FineGround(n, step, half);
        if (areas == null || areas.Count == 0) return g;
        float corner = step * 0.70711f;
        foreach (var a in areas)
        {
            var from = a.centre - centre + new Vector2(half, half);
            float reach = new Vector2(a.wide, a.deep).magnitude * 0.5f + corner + Margin + step;
            for (int j = Mathf.Max(0, Mathf.FloorToInt((from.y - reach) / step)); j < Mathf.Min(n - 1, (from.y + reach) / step); j++)
                for (int i = Mathf.Max(0, Mathf.FloorToInt((from.x - reach) / step)); i < Mathf.Min(n - 1, (from.x + reach) / step); i++)
                    if (a.Outside(centre + new Vector2(-half + (i + 0.5f) * step, -half + (j + 0.5f) * step)) - corner <= Margin) g.cells.Add(j * n + i);
        }
        g.Make(heights, coarse, centre, truth);
        g.Grassless(areas, centre);
        return g;
    }

    void Make(float[] heights, Color[] coarse, Vector2 centre, Truth truth)
    {
        side = (n - 1) * k + 1;
        s = step / k;
        var v = new List<Vector3>();
        var c = new List<Color>();
        var w = new List<float>();
        var cn = new List<Vector3>();
        var t = new List<int>();
        foreach (int cell in Sorted())
        {
            int i = cell % n, j = cell / n;
            var at = new int[(k + 1) * (k + 1)];
            for (int b = 0; b <= k; b++)
                for (int a = 0; a <= k; a++)
                {
                    long key = (long)(j * k + b) * side + (i * k + a);
                    if (!index.TryGetValue(key, out int id))
                    {
                        id = v.Count;
                        index[key] = id;
                        float u = a / (float)k, vv = b / (float)k;
                        var local = new Vector2(-half + i * step + a * s, -half + j * step + b * s);
                        float drawn = IslandPlan.Between(heights[j * n + i], heights[j * n + i + 1], heights[(j + 1) * n + i], heights[(j + 1) * n + i + 1], u, vv);
                        var cc = Color.Lerp(Color.Lerp(coarse[j * n + i], coarse[j * n + i + 1], u), Color.Lerp(coarse[(j + 1) * n + i], coarse[(j + 1) * n + i + 1], u), vv);
                        var nn = Vector3.Lerp(Vector3.Lerp(Node(heights, i, j), Node(heights, i + 1, j), u), Vector3.Lerp(Node(heights, i, j + 1), Node(heights, i + 1, j + 1), u), vv);
                        float into = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Inside(local) / Blend));
                        float h = drawn;
                        if (into > 0f)
                        {
                            float th = truth(centre + local, out float coral, out float rock);
                            h = Mathf.Lerp(drawn, th, into);
                            cc = Color.Lerp(cc, new Color(coral, rock, cc.b, cc.a), into);
                        }
                        v.Add(new Vector3(local.x, h, local.y));
                        c.Add(cc);
                        w.Add(into);
                        cn.Add(nn);
                    }
                    at[b * (k + 1) + a] = id;
                }
            for (int b = 0; b < k; b++)
                for (int a = 0; a < k; a++)
                {
                    int p = at[b * (k + 1) + a], q = at[b * (k + 1) + a + 1], r = at[(b + 1) * (k + 1) + a], d = at[(b + 1) * (k + 1) + a + 1];
                    t.Add(p); t.Add(r); t.Add(q);
                    t.Add(q); t.Add(r); t.Add(d);
                }
        }
        verts = v.ToArray();
        colors = c.ToArray();
        worked = w.ToArray();
        tris = t.ToArray();
        normals = new Vector3[verts.Length];
        for (int m = 0; m < tris.Length; m += 3)
        {
            var e = Vector3.Cross(verts[tris[m + 1]] - verts[tris[m]], verts[tris[m + 2]] - verts[tris[m]]);
            normals[tris[m]] += e;
            normals[tris[m + 1]] += e;
            normals[tris[m + 2]] += e;
        }
        earth = new float[verts.Length];
        for (int m = 0; m < normals.Length; m++)
        {
            var own = normals[m].normalized;
            earth[m] = worked[m] * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((EarthFrom - own.y) / (EarthFrom - EarthAll)));
            normals[m] = Vector3.Lerp(cn[m], own, worked[m]).normalized;
            colors[m].b = Mathf.Max(colors[m].b, earth[m]);
        }
    }

    void Grassless(IReadOnlyList<FineArea> areas, Vector2 centre)
    {
        grassless = new float[verts.Length];
        for (int m = 0; m < verts.Length; m++)
        {
            float on = 0f;
            var world = centre + new Vector2(verts[m].x, verts[m].z);
            foreach (var a in areas) on = Mathf.Max(on, Mathf.Clamp01(-a.Outside(world) / Step));
            grassless[m] = Mathf.Max(earth[m] * (1f - LipGrass * Lip(m)), on);
        }
    }

    public FineGround Near(Vector2 local, float within)
    {
        var g = new FineGround(n, step, half);
        var at = new int[verts.Length];
        var kept = new List<int>();
        var t = new List<int>();
        for (int m = 0; m < tris.Length; m += 3)
        {
            var v = verts[tris[m]];
            if ((new Vector2(v.x, v.z) - local).sqrMagnitude > within * within) continue;
            for (int c = m; c < m + 3; c++)
            {
                if (at[tris[c]] == 0)
                {
                    kept.Add(tris[c]);
                    at[tris[c]] = kept.Count;
                }
                t.Add(at[tris[c]] - 1);
            }
        }
        g.verts = kept.ConvertAll(o => verts[o]).ToArray();
        g.normals = kept.ConvertAll(o => normals[o]).ToArray();
        g.colors = kept.ConvertAll(o => colors[o]).ToArray();
        g.grassless = kept.ConvertAll(o => grassless[o]).ToArray();
        g.tris = t.ToArray();
        return g;
    }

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
        float fx = (local.x + half) / s, fz = (local.y + half) / s;
        int gx = Mathf.FloorToInt(fx), gz = Mathf.FloorToInt(fz);
        if (!index.TryGetValue((long)gz * side + gx, out int a) || !index.TryGetValue((long)gz * side + gx + 1, out int b) || !index.TryGetValue((long)(gz + 1) * side + gx, out int c) || !index.TryGetValue((long)(gz + 1) * side + gx + 1, out int d)) return false;
        if (!Holds(Mathf.Min(gx / k, n - 2), Mathf.Min(gz / k, n - 2))) return false;
        float u = fx - gx, w = fz - gz;
        h = Mathf.Lerp(Mathf.Lerp(verts[a].y, verts[b].y, u), Mathf.Lerp(verts[c].y, verts[d].y, u), w);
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
