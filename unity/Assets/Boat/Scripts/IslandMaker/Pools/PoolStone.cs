using System.Collections.Generic;
using UnityEngine;

// The stone of an island of pools as shapes (brief 419), in four finenesses: a basin whole (Basin: its floor, its thin rim and the wall that hangs under it in folds, as far down as it is seen) and a tile of the slope between the basins (Cloth), each a body of its own that reaches into what it stands on, so that no two need to meet at an edge. Every corner says how wet its stone is, how old it looks (0 new and white, 1 rust; dry stone is grey), which part of the stone it is and how open it lies. And the water in a basin (Water), a flat face whose corners carry its depth.
public struct PoolCorner
{
    public Vector3 at, way;
    public float wet, old, open;
    public byte part;
}

public sealed class PoolStone
{
    public const byte Wall = 0, Floor = 1, Slope = 2, Crag = 3;
    public const float Tile = 16f;
    static readonly float[] Arcs = { 3f, 1.8f, 0.8f, 0.42f };
    static readonly int[] Least = { 14, 18, 26, 34 }, Rows = { 2, 2, 5, 8 }, TileParts = { 3, 5, 10, 16 };
    static readonly float[] Insets = { 0.1f, 0.24f, 0.4f, 0.8f, 1.5f };

    public readonly List<PoolCorner> corners = new();
    public readonly List<int> tris = new();

    int Put(Vector3 at, byte part, float wet, float old, float open)
    {
        corners.Add(new PoolCorner { at = at, part = part, wet = wet, old = old, open = open });
        return corners.Count - 1;
    }

    void Four(int a, int b, int c, int d)
    {
        tris.AddRange(new[] { a, b, c, a, c, d });
    }

    void Ways(int fromCorner, int fromTri)
    {
        for (int t = fromTri; t < tris.Count; t += 3)
        {
            var a = corners[tris[t]].at;
            var faces = Vector3.Cross(corners[tris[t + 1]].at - a, corners[tris[t + 2]].at - a);
            for (int c = 0; c < 3; c++)
            {
                var v = corners[tris[t + c]];
                v.way += faces;
                corners[tris[t + c]] = v;
            }
        }
        for (int k = fromCorner; k < corners.Count; k++)
        {
            var v = corners[k];
            v.way = v.way.sqrMagnitude > 1e-12f ? v.way.normalized : Vector3.up;
            corners[k] = v;
        }
    }

    static Vector3 Lifted(Vector2 p, float y) => new(p.x, y, p.y);

    public static int Parts(PoolBasin b, int fine) => Mathf.Clamp(Mathf.CeilToInt(2f * Mathf.PI * b.round * b.broad / Arcs[fine]), Least[fine], 150);

    public static float Foot(PoolIsle isle, PoolBasin b, Vector2 lip, Vector2 to, float steep)
    {
        for (float o = 0.12f; o < PoolBasin.WallReach; o += Mathf.Max(0.12f, 0.25f / steep))
            if (isle.Top(lip + to * o, b) > b.Rim - o * steep) return o * steep;
        return PoolBasin.WallReach * steep;
    }

    public void Basin(PoolIsle isle, PoolBasin b, int fine)
    {
        int fromCorner = corners.Count, fromTri = tris.Count, n = Parts(b, fine), rows = Rows[fine], insets = fine < 2 ? 2 : Insets.Length;
        var drop = new float[n];
        var edge = new float[n];
        var to = new Vector2[n];
        for (int k = 0; k < n; k++)
        {
            float turned = 2f * Mathf.PI * k / n - Mathf.PI;
            to[k] = b.Way(turned);
            edge[k] = b.Edge(turned);
            drop[k] = Foot(isle, b, b.at + to[k] * edge[k], to[k], b.Steep(turned));
        }
        int stride = insets + 1 + rows, first = corners.Count;
        for (int k = 0; k < n; k++)
        {
            float turned = 2f * Mathf.PI * k / n - Mathf.PI, steep = b.Steep(turned), arc = turned * b.round * b.broad;
            for (int i = insets - 1; i >= 0; i--)
            {
                float inset = fine < 2 ? (i == 0 ? 0.3f : 1.4f) : Insets[i];
                inset = Mathf.Min(inset, edge[k] * (0.2f + 0.14f * i));
                Put(Lifted(b.at + to[k] * (edge[k] - inset), b.Floor(inset)), PoolStone.Floor, b.wet, b.old, 1f);
            }
            Put(Lifted(b.at + to[k] * edge[k], b.Rim), PoolStone.Floor, b.wet, b.old, 1f);
            float down = drop[k] + 1.8f;
            for (int r = 1; r <= rows; r++)
            {
                float share = r / (float)rows, fallen = down * (rows > 3 ? Mathf.Pow(share, 1.5f) : share);
                float folds = isle.Noise(arc * 0.75f + b.salt, fallen * 0.07f, 3f, 533) * 0.3f + isle.Noise(arc * 2.1f + b.salt, fallen * 0.1f, 7f, 534) * 0.13f;
                float under = 0.16f * Mathf.Exp(-(fallen - 0.7f) * (fallen - 0.7f) * 3f) * Mathf.Clamp01(steep / 5f - 0.4f);
                float out1 = fallen / steep + folds * Mathf.Clamp01(fallen * 1.2f) - under + 0.05f * Mathf.Clamp01(1f - fallen * 3f);
                float open = Mathf.Lerp(1f, 0.74f, Mathf.Clamp01(fallen / 1.2f)) * Mathf.Lerp(1f, 0.7f, share * share);
                Put(Lifted(b.at + to[k] * (edge[k] + out1), b.Rim - fallen), PoolStone.Wall, b.wet, b.old, open);
            }
        }
        for (int k = 0; k < n; k++)
        {
            int o = first + k * stride, p = first + (k + 1) % n * stride, l = (k + 1) % n;
            bool seen = drop[k] > 0.2f || drop[l] > 0.2f;
            for (int r = 0; r < stride - 1; r++)
            {
                if (r >= insets && !seen) break;
                if (r < insets && !seen && Buried(isle, b, corners[o + r].at) && Buried(isle, b, corners[p + r].at)) continue;
                Four(o + r, o + r + 1, p + r + 1, p + r);
            }
        }
        int middle = Put(Lifted(b.at, b.Floor(b.round)), PoolStone.Floor, b.wet, b.old, 1f);
        for (int k = 0; k < n; k++)
        {
            int o = first + k * stride, p = first + (k + 1) % n * stride;
            if (Buried(isle, b, corners[o].at) && Buried(isle, b, corners[p].at) && Buried(isle, b, (corners[o].at + corners[middle].at) * 0.5f)) continue;
            tris.AddRange(new[] { middle, o, p });
        }
        Ways(fromCorner, fromTri);
    }

    static bool Buried(PoolIsle isle, PoolBasin b, Vector3 p) => isle.Top(new Vector2(p.x, p.z), b) > p.y + 0.3f;

    public void Cloth(PoolIsle isle, int x, int z, int fine)
    {
        int fromCorner = corners.Count, fromTri = tris.Count, m = TileParts[fine], first = corners.Count;
        float step = Tile / m;
        var seen = new bool[(m + 1) * (m + 1)];
        for (int j = 0; j <= m; j++)
            for (int i = 0; i <= m; i++)
            {
                var p = new Vector2(x * Tile + i * step, z * Tile + j * step);
                float y = isle.Cloth(p), wet = isle.Wet(p);
                seen[j * (m + 1) + i] = isle.Fan(p) > -9f && isle.Inland(p) > -9f;
                Put(Lifted(p, y), Slope, wet, wet < PoolBasin.DryUnder ? 0.9f : 0.5f - 0.35f * wet, 0.9f);
            }
        for (int j = 0; j < m; j++)
            for (int i = 0; i < m; i++)
            {
                int k = j * (m + 1) + i;
                if (!seen[k] || !seen[k + 1] || !seen[k + m + 1] || !seen[k + m + 2]) continue;
                Four(first + k, first + k + m + 1, first + k + m + 2, first + k + 1);
            }
        Ways(fromCorner, fromTri);
    }

    public void Water(PoolIsle isle, PoolBasin b, int fine)
    {
        if (!b.Wet) return;
        int n = Parts(b, fine), first = corners.Count, rings = fine < 2 ? 2 : 5;
        for (int k = 0; k < n; k++)
        {
            float turned = 2f * Mathf.PI * k / n - Mathf.PI, edge = b.Edge(turned);
            var to = b.Way(turned);
            for (int r = 0; r < rings; r++)
            {
                float inset = r == 0 ? 0.12f : rings == 2 ? 0.45f * edge : edge * new[] { 0f, 0.08f, 0.2f, 0.42f, 0.7f }[r];
                corners.Add(new PoolCorner { at = Lifted(b.at + to * (edge - inset), b.level), way = Vector3.up, wet = b.level - b.Floor(inset), old = b.old, open = 1f });
            }
        }
        corners.Add(new PoolCorner { at = Lifted(b.at, b.level), way = Vector3.up, wet = b.deep, old = b.old, open = 1f });
        int middle = corners.Count - 1;
        for (int k = 0; k < n; k++)
        {
            int o = first + k * rings, p = first + (k + 1) % n * rings;
            for (int r = 0; r < rings - 1; r++)
                if (!Buried(isle, b, corners[o + r + 1].at) || !Buried(isle, b, corners[p + r].at)) Four(o + r + 1, o + r, p + r, p + r + 1);
            tris.AddRange(new[] { middle, o + rings - 1, p + rings - 1 });
        }
    }
}
