using System.Collections.Generic;
using UnityEngine;

// The forest island as it is seen from far off (B148), as numbers from its plan and its trees (IslandSeen.Tree): a coarse grid of its ground with the canopy laid over it (each tree's crown as high as its top), coloured by what it is: the forest nearly black-green, mottled; the cliffs and the falls' face grey wet rock; the cove's sand black. Nothing under the sea. Plain arithmetic for a worker thread; FarShapes draws it, packed to the points its triangles use.
public static class ForestFar
{
    public const float Step = 8f, CrownTimber = 5.5f, CrownResin = 7.5f, CrownDip = 4f, Canopied = 3f, Under = -1.5f, MingledOver = 12f, MingledFrom = 6f;
    public static readonly Color Forest = new(0.011f, 0.022f, 0.009f), ForestLit = new(0.02f, 0.038f, 0.014f), Rock = new(0.045f, 0.045f, 0.043f), RockPale = new(0.085f, 0.085f, 0.08f), Sand = new(0.02f, 0.019f, 0.018f), Ground = new(0.025f, 0.03f, 0.018f);

    public sealed class Shape
    {
        public int n;
        public float step;
        public Vector3[] verts, normals;
        public Color[] colors;
        public int[] tris;
        public float highest;
        public Vector4[] was;
        public Vector3[] wasNormals;
        public float changesFor;
        public FarSight smoke, birds;

        public Shape Packed()
        {
            var at = new int[verts.Length];
            for (int k = 0; k < at.Length; k++) at[k] = -1;
            var kept = new List<int>();
            var t = new int[tris.Length];
            for (int k = 0; k < tris.Length; k++)
            {
                int v = tris[k];
                if (at[v] < 0)
                {
                    at[v] = kept.Count;
                    kept.Add(v);
                }
                t[k] = at[v];
            }
            var s = new Shape { n = n, step = step, highest = highest, smoke = smoke, birds = birds, tris = t, verts = new Vector3[kept.Count], normals = new Vector3[kept.Count], colors = new Color[kept.Count] };
            for (int k = 0; k < kept.Count; k++)
            {
                s.verts[k] = verts[kept[k]];
                s.normals[k] = normals[kept[k]];
                s.colors[k] = colors[kept[k]];
            }
            if (was == null) return s;
            s.changesFor = changesFor;
            s.was = new Vector4[kept.Count];
            s.wasNormals = new Vector3[kept.Count];
            for (int k = 0; k < kept.Count; k++)
            {
                s.was[k] = was[kept[k]];
                s.wasNormals[k] = wasNormals[kept[k]];
            }
            return s;
        }
    }

    public struct Top
    {
        public Vector3 tip;
        public float crown, dip;
        public Color leaf;
    }

    public delegate Color Colouring(IslandSeen plan, Vector3 local, float ground, float top, float rock, float ashore, float up);

    public static Shape Make(IslandSeen plan, List<IslandSeen.Tree> trees)
    {
        var tops = new List<Top>(trees.Count);
        foreach (var t in trees)
        {
            if (!t.standing) continue;
            tops.Add(new Top { tip = t.tip, crown = t.resin ? CrownResin : CrownTimber, dip = CrownDip });
        }
        return Lay(plan, Step, tops, ColourAt);
    }

    public static Shape Lay(IslandSeen plan, float want, List<Top> tops, Colouring colour, float dryFrom = Under)
    {
        float half = plan.half;
        int n = Mathf.CeilToInt(half * 2f / want) + 1;
        float step = half * 2f / (n - 1);
        var ground = new float[n * n];
        var rock = new float[n * n];
        var ashore = new float[n * n];
        var top = new float[n * n];
        Color[] leaves = null;
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                var xz = plan.centre + new Vector2(-half + i * step, -half + j * step);
                int k = j * n + i;
                ground[k] = plan.Shape(xz, out _, out rock[k], out ashore[k]);
                top[k] = float.MinValue;
            }
        });
        foreach (var t in tops)
        {
            float crown = t.crown;
            float x = t.tip.x + half, z = t.tip.z + half;
            int i0 = Mathf.Max(0, Mathf.FloorToInt((x - crown) / step)), i1 = Mathf.Min(n - 1, Mathf.CeilToInt((x + crown) / step));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((z - crown) / step)), j1 = Mathf.Min(n - 1, Mathf.CeilToInt((z + crown) / step));
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    float dx = i * step - x, dz = j * step - z;
                    float d = Mathf.Sqrt(dx * dx + dz * dz) / (crown + step * 0.75f);
                    if (d >= 1f) continue;
                    float h = t.tip.y - t.dip * d * d;
                    int k = j * n + i;
                    if (h <= top[k]) continue;
                    top[k] = h;
                    if (t.leaf.a > 0f) (leaves ??= new Color[n * n])[k] = t.leaf;
                    else if (leaves != null) leaves[k] = default;
                }
        }

        var s = new Shape { n = n, step = step, verts = new Vector3[n * n], normals = new Vector3[n * n], colors = new Color[n * n] };
        var heights = new float[n * n];
        for (int k = 0; k < n * n; k++) heights[k] = Mathf.Max(Mathf.Max(ground[k], top[k]), Under);
        var lit = plan.Grown ? LitHeights(heights, ground, n, step) : heights;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                float h = heights[k];
                s.highest = Mathf.Max(s.highest, h);
                s.verts[k] = new Vector3(-half + i * step, h, -half + j * step);
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, n - 1);
                float dx = (lit[j * n + r] - lit[j * n + l]) / ((r - l) * step), dz = (lit[u * n + i] - lit[d * n + i]) / ((u - d) * step);
                s.normals[k] = new Vector3(-dx, 1f, -dz).normalized;
                s.colors[k] = colour(plan, s.verts[k], ground[k], top[k], rock[k], ashore[k], s.normals[k].y);
                if (leaves != null && leaves[k].a > 0f && top[k] > ground[k])
                {
                    s.colors[k] = leaves[k] * Mathf.Lerp(0.82f, 1.18f, Mottle(plan.seed, s.verts[k].x, s.verts[k].z));
                    s.colors[k].a = 1f;
                }
            }

        if (plan.Grown) s.colors = Mingled(s.colors, heights, ground, n, step);

        var tris = new List<int>();
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                int a = j * n + i, b = a + 1, c = a + n, e = c + 1;
                if (heights[a] <= dryFrom && heights[b] <= dryFrom && heights[c] <= dryFrom && heights[e] <= dryFrom) continue;
                tris.Add(a); tris.Add(c); tris.Add(b);
                tris.Add(b); tris.Add(c); tris.Add(e);
            }
        s.tris = tris.ToArray();
        return s;
    }

    public static float[] LitHeights(float[] heights, float[] ground, int n, float step)
    {
        int reach = Mathf.Max(1, Mathf.RoundToInt(MingledOver / step));
        float[] over = new float[n * n], across = new float[n * n], lit = new float[n * n];
        for (int k = 0; k < over.Length; k++) over[k] = Mathf.Max(heights[k] - ground[k], 0f);
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) across[j * n + i] = Around(over, j * n, 1, i, n, reach);
        });
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) lit[j * n + i] = Mathf.Max(ground[j * n + i], Under) + Around(across, i, n, j, n, reach);
        });
        return lit;
    }

    public static Color[] Mingled(Color[] colors, float[] heights, float[] ground, int n, float step)
    {
        int reach = Mathf.Max(1, Mathf.RoundToInt(MingledOver / step));
        var wooded = new bool[n * n];
        for (int k = 0; k < wooded.Length; k++) wooded[k] = heights[k] > Mathf.Max(ground[k], Under);
        Color[] across = new Color[n * n], mingled = new Color[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) across[j * n + i] = Around(colors, j * n, 1, i, n, reach);
        });
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                bool near = ground[k] >= MingledFrom && (wooded[k] || wooded[j * n + Mathf.Max(i - 1, 0)] || wooded[j * n + Mathf.Min(i + 1, n - 1)] || wooded[Mathf.Max(j - 1, 0) * n + i] || wooded[Mathf.Min(j + 1, n - 1) * n + i]);
                mingled[k] = near ? Around(across, i, n, j, n, reach) : colors[k];
            }
        });
        return mingled;
    }

    static Color Around(Color[] from, int first, int apart, int at, int n, int reach)
    {
        float r = 0f, g = 0f, b = 0f, a = 0f, shares = 0f;
        for (int k = Mathf.Max(at - reach, 0); k <= Mathf.Min(at + reach, n - 1); k++)
        {
            float share = reach + 1 - Mathf.Abs(k - at);
            var c = from[first + k * apart];
            r += share * c.r;
            g += share * c.g;
            b += share * c.b;
            a += share * c.a;
            shares += share;
        }
        return new Color(r / shares, g / shares, b / shares, a / shares);
    }

    static float Around(float[] from, int first, int apart, int at, int n, int reach)
    {
        float sum = 0f, shares = 0f;
        for (int k = Mathf.Max(at - reach, 0); k <= Mathf.Min(at + reach, n - 1); k++)
        {
            float share = reach + 1 - Mathf.Abs(k - at);
            sum += share * from[first + k * apart];
            shares += share;
        }
        return sum / shares;
    }

    static Color ColourAt(IslandSeen plan, Vector3 local, float ground, float top, float rock, float ashore, float up)
    {
        float mottle = Mottle(plan.seed, local.x, local.z);
        if (top > ground + Canopied) return Color.Lerp(Forest, ForestLit, mottle);
        if (rock > 0.3f) return Color.Lerp(Rock, RockPale, Mathf.Clamp01((1f - up) * 1.4f) * (0.6f + 0.4f * mottle));
        if (ground < 3f || ashore < 4f) return Sand;
        return Color.Lerp(Ground, Forest, 0.5f + 0.5f * mottle);
    }

    public static float Mottle(int seed, float x, float z)
    {
        float a = Smooth(seed, x / 23f, z / 23f), b = Smooth(seed + 7, x / 9f, z / 9f);
        return Mathf.Clamp01(a * 0.65f + b * 0.35f);
    }

    static float Smooth(int seed, float x, float z)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(z);
        float fx = x - i, fz = z - j;
        fx = fx * fx * (3f - 2f * fx);
        fz = fz * fz * (3f - 2f * fz);
        float h00 = Hash(seed, i, j), h10 = Hash(seed, i + 1, j), h01 = Hash(seed, i, j + 1), h11 = Hash(seed, i + 1, j + 1);
        return Mathf.Lerp(Mathf.Lerp(h00, h10, fx), Mathf.Lerp(h01, h11, fx), fz);
    }

    static float Hash(int seed, int i, int j)
    {
        unchecked
        {
            uint h = (uint)seed * 374761393u + (uint)i * 668265263u + (uint)j * 2246822519u;
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xFFFFFF) / 16777215f;
        }
    }
}
