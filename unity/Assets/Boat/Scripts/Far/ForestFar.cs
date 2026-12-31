using System.Collections.Generic;
using UnityEngine;

// The forest island as it is seen from far off (B148), as numbers from its plan and its trees (IslandSeen.Tree): a coarse grid of its ground with the canopy laid over it (each tree's crown as high as its top), coloured by what it is: the forest nearly black-green, mottled; the cliffs and the falls' face grey wet rock; the cove's sand black. Nothing under the sea. Plain arithmetic for a worker thread; FarShapes draws it, packed to the points its triangles use.
public static class ForestFar
{
    public const float Step = 8f, CrownTimber = 5.5f, CrownResin = 7.5f, CrownDip = 4f, Canopied = 3f, Under = -1.5f;
    public static readonly Color Forest = new(0.011f, 0.022f, 0.009f), ForestLit = new(0.02f, 0.038f, 0.014f), Rock = new(0.045f, 0.045f, 0.043f), RockPale = new(0.085f, 0.085f, 0.08f), Sand = new(0.02f, 0.019f, 0.018f), Ground = new(0.025f, 0.03f, 0.018f);

    public sealed class Shape
    {
        public int n;
        public float step;
        public Vector3[] verts, normals;
        public Color[] colors;
        public Vector2[] lets;
        public float[] ground, rock;
        public int[] tris, things;
        public int standing, finerCorners;
        public int[] finer;
        public bool[] finerCells;
        public int[] crownOf;
        public float[] goesAt;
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
            var s = new Shape { n = n, step = step, highest = highest, smoke = smoke, birds = birds, tris = t, things = things, verts = new Vector3[kept.Count], normals = new Vector3[kept.Count], colors = new Color[kept.Count] };
            for (int k = 0; k < kept.Count; k++)
            {
                s.verts[k] = verts[kept[k]];
                s.normals[k] = normals[kept[k]];
                s.colors[k] = colors[kept[k]];
            }
            if (lets != null)
            {
                s.lets = new Vector2[kept.Count];
                for (int k = 0; k < kept.Count; k++) s.lets[k] = lets[kept[k]];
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
        public float crown, dip, stem;
        public bool round, stone, palm;
        public IslandSeen.Heap[] heaps;
        public Color leaf, bark;
    }

    public delegate Color Colouring(IslandSeen plan, Vector3 local, float ground, float top, float rock, float ashore, float up);

    public static Shape Make(IslandSeen plan, List<IslandSeen.Tree> trees)
    {
        var tops = new List<Top>(trees.Count);
        foreach (var t in trees)
        {
            if (!t.standing || TrueSize.On && TrueSize.Dead(t.tip.x, t.tip.z)) continue;
            float left = t.blown > 0f ? t.kept : 1f;
            tops.Add(new Top { tip = t.tip, crown = (t.resin ? CrownResin : CrownTimber) * (t.broad > 0f ? Mathf.Sqrt(left) * t.broad : Mathf.Sqrt(left)), dip = CrownDip * left });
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

        var s = new Shape { n = n, step = step, ground = ground, rock = rock, verts = new Vector3[n * n], normals = new Vector3[n * n], colors = new Color[n * n] };
        var heights = new float[n * n];
        for (int k = 0; k < n * n; k++) heights[k] = Mathf.Max(Mathf.Max(ground[k], top[k]), Under);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                float h = heights[k];
                s.highest = Mathf.Max(s.highest, h);
                s.verts[k] = new Vector3(-half + i * step, h, -half + j * step);
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, n - 1);
                float dx = (heights[j * n + r] - heights[j * n + l]) / ((r - l) * step), dz = (heights[u * n + i] - heights[d * n + i]) / ((u - d) * step);
                s.normals[k] = new Vector3(-dx, 1f, -dz).normalized;
                s.colors[k] = colour(plan, s.verts[k], ground[k], top[k], rock[k], ashore[k], s.normals[k].y);
                if (leaves != null && leaves[k].a > 0f && top[k] > ground[k])
                {
                    s.colors[k] = leaves[k] * Mathf.Lerp(0.82f, 1.18f, Mottle(plan.seed, s.verts[k].x, s.verts[k].z));
                    s.colors[k].a = 1f;
                }
            }

        var tris = new List<int>();
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                int a = j * n + i, b = a + 1, c = a + n, e = c + 1;
                if (heights[b] > dryFrom || heights[c] > dryFrom || heights[a] > dryFrom) Add(a, c, b);
                if (heights[b] > dryFrom || heights[c] > dryFrom || heights[e] > dryFrom) Add(b, c, e);
            }
        s.tris = tris.ToArray();
        return s;

        void Add(int one, int two, int three)
        {
            tris.Add(one);
            tris.Add(two);
            tris.Add(three);
        }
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
