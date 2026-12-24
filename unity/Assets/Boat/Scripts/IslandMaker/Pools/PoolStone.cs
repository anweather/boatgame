using System.Collections.Generic;
using UnityEngine;

// The stone of an island of pools as shapes (brief 419), in four finenesses: a basin whole (Basin: its floor, its thin rim and the wall that hangs under it in folds, as far down as it is seen) and a tile of the slope between the basins (Cloth), each a body of its own that reaches into what it stands on, so that no two need to meet at an edge. Every corner says how wet its stone is, how old it looks (0 new and white, 1 rust; dry stone is grey), which part of the stone it is and how open it lies. And the water in a basin (Water), a flat face whose corners carry its depth, the few flat stones somebody left on the highest rim (Cairn), and the narrow threads that cross its rim and run down its wall (Veils), whose corners carry how far along the rim they are and how far they have fallen (under nought: no sheet).
public struct PoolCorner
{
    public Vector3 at, way;
    public float wet, old, open, across, fallen;
    public byte part;
}

public sealed class PoolStone
{
    public const byte Wall = 0, Floor = 1, Slope = 2, Crag = 3;
    public const float Tile = 16f;
    static readonly float[] Arcs = { 3f, 1.8f, 0.8f, 0.42f };
    static readonly int[] Least = { 14, 18, 26, 34 }, Rows = { 2, 2, 5, 8 }, TileParts = { 3, 5, 10, 16 };
    const float Hidden = 4f, DryWall = 0.24f;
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
        float seen = 0.12f, under = isle.Land(lip + to * b.wall), hidden = 0f;
        for (float o = 0.12f, was = 0f; o < b.wall && b.Rim - was * steep > under - 1f && hidden < Hidden; was = o, o += Mathf.Max(0.12f, 0.25f / steep))
            if (isle.Top(lip + to * o, b) > b.Rim - o * steep) hidden += o - was;
            else (seen, hidden) = (o, 0f);
        return seen * steep;
    }

    static float Hangs(PoolIsle isle, PoolBasin b, float arc, float fallen, float steep)
    {
        float folds = isle.Noise(arc * 0.75f + b.salt, fallen * 0.07f, 3f, 533) * 0.3f + isle.Noise(arc * 2.1f + b.salt, fallen * 0.1f, 7f, 534) * 0.13f;
        float under = 0.16f * Mathf.Exp(-(fallen - 0.7f) * (fallen - 0.7f) * 3f) * Mathf.Clamp01(steep / 5f - 0.4f);
        return fallen / steep + folds * Mathf.Clamp01(fallen * 1.2f) - under + 0.05f * Mathf.Clamp01(1f - fallen * 3f);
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
                float out1 = Hangs(isle, b, arc, fallen, steep);
                float open = Mathf.Lerp(1f, 0.74f, Mathf.Clamp01(fallen / 1.2f)) * Mathf.Lerp(1f, 0.7f, share * share);
                float runs = b.Crossing(turned, fallen, Arcs[fine]);
                Put(Lifted(b.at + to[k] * (edge[k] + out1), b.Rim - fallen), PoolStone.Wall, b.Wet ? Mathf.Lerp(DryWall, Mathf.Max(b.wet, 0.7f), runs) : b.wet, b.Wet ? Mathf.Lerp(0.6f * b.old, Mathf.Max(b.old, 0.62f), runs) : b.old, open);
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
        int n = Parts(b, fine), first = corners.Count, rings = fine == 0 ? 2 : 5;
        for (int k = 0; k < n; k++)
        {
            float turned = 2f * Mathf.PI * k / n - Mathf.PI, edge = b.Edge(turned);
            var to = b.Way(turned);
            for (int r = 0; r < rings; r++)
            {
                float inset = r == 0 ? 0.12f : rings == 2 ? 0.45f * edge : edge * new[] { 0f, 0.08f, 0.2f, 0.42f, 0.7f }[r];
                corners.Add(new PoolCorner { at = Lifted(b.at + to * (edge - inset), b.level), way = Vector3.up, wet = b.level - b.Floor(inset), old = b.old, open = 1f, fallen = -1f });
            }
        }
        corners.Add(new PoolCorner { at = Lifted(b.at, b.level), way = Vector3.up, wet = b.deep, old = b.old, open = 1f, fallen = -1f });
        int middle = corners.Count - 1;
        for (int k = 0; k < n; k++)
        {
            int o = first + k * rings, p = first + (k + 1) % n * rings;
            for (int r = 0; r < rings - 1; r++)
                if (!Buried(isle, b, corners[o + r + 1].at) || !Buried(isle, b, corners[p + r].at)) Four(o + r + 1, o + r, p + r, p + r + 1);
            tris.AddRange(new[] { middle, o + rings - 1, p + rings - 1 });
        }
    }

    public void Lump(Vector3 at, Vector3 x, Vector3 y, Vector3 z, float old)
    {
        const int Round = 10, Tall = 6;
        int fromCorner = corners.Count, fromTri = tris.Count;
        bool turns = Vector3.Dot(Vector3.Cross(x, y), z) > 0f;
        for (int j = 0; j <= Tall; j++)
            for (int k = 0; k < Round; k++)
            {
                float a = 2f * Mathf.PI * k / Round * (turns ? 1f : -1f), up = Mathf.PI * j / Tall - 0.5f * Mathf.PI, flat = Mathf.Sqrt(Mathf.Max(0f, Mathf.Cos(up)));
                Put(at + x * (Mathf.Cos(a) * flat) + z * (Mathf.Sin(a) * flat) + y * Mathf.Sin(up), Floor, 0.5f, old, 0.95f);
            }
        for (int j = 0; j < Tall; j++)
            for (int k = 0; k < Round; k++) Four(fromCorner + j * Round + k, fromCorner + (j + 1) * Round + k, fromCorner + (j + 1) * Round + (k + 1) % Round, fromCorner + j * Round + (k + 1) % Round);
        Ways(fromCorner, fromTri);
    }

    public void Cairn(PoolIsle isle)
    {
        int fromCorner = corners.Count, fromTri = tris.Count;
        var b = isle.last;
        float turned = Mathf.DeltaAngle(b.facing * Mathf.Rad2Deg, isle.facing) * Mathf.Deg2Rad - 0.5f, high = b.Rim;
        var at = b.at + b.Way(turned) * (b.Edge(turned) - 0.1f);
        for (int stone = 0; stone < 4; stone++)
        {
            float round = 0.24f - 0.045f * stone, tall = 0.11f - 0.012f * stone;
            int first = corners.Count;
            for (int ring = 0; ring < 4; ring++)
                for (int k = 0; k < 9; k++)
                {
                    float a = 2f * Mathf.PI * k / 9f + stone, out1 = round * (ring is 0 or 3 ? 0.72f : 1f) * (1f + 0.16f * isle.Noise(k * 0.9f, stone, 3f, 536));
                    Put(Lifted(at + new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.8f) * out1, high + tall * (ring == 0 ? 0f : ring == 1 ? 0.3f : ring == 2 ? 0.75f : 1f)), Crag, 0f, 0.4f + 0.12f * stone, 0.9f);
                }
            for (int ring = 0; ring < 3; ring++)
                for (int k = 0; k < 9; k++) Four(first + ring * 9 + k, first + ring * 9 + 9 + k, first + ring * 9 + 9 + (k + 1) % 9, first + ring * 9 + (k + 1) % 9);
            for (int k = 1; k < 8; k++) tris.AddRange(new[] { first + 27, first + 27 + k + 1, first + 27 + k });
            high += tall * 0.96f;
        }
        Ways(fromCorner, fromTri);
    }

    public const float LeastFall = 0.35f, Proud = 0.05f;
    const int VeilRows = 9;
    static readonly float[] Strands = { -1f, -0.45f, 0.45f, 1f };

    public void Veils(PoolIsle isle, PoolBasin b)
    {
        if (!b.Wet) return;
        for (int c = 0; c < b.Crosses.Count; c++)
        {
            float round = b.round * b.broad, middle = b.Crosses[c], steep = b.Steep(middle);
            var way = b.Way(middle);
            float drop = Foot(isle, b, b.at + way * b.Edge(middle), way, steep);
            if (drop < LeastFall) continue;
            int first = corners.Count, wide = Strands.Length;
            for (int r = 0; r <= VeilRows; r++)
            {
                float fallen = r < 2 ? 0f : (drop + 0.25f) * (r - 1) / (VeilRows - 1f), half = PoolBasin.CrossHalf * (r < 2 ? 1f : 0.75f + 0.35f * isle.Noise(fallen * 0.8f, b.salt, c, 538));
                foreach (float strand in Strands)
                {
                    float arc = middle * round + b.Wanders(c, fallen) + half * strand, turned = arc / round, edge = b.Edge(turned), leans = b.Steep(turned);
                    var to = b.Way(turned);
                    float out1 = r == 0 ? -0.35f : r == 1 ? 0.02f : Hangs(isle, b, arc, fallen, leans) + (Mathf.Abs(strand) < 0.9f ? Proud : -0.02f);
                    corners.Add(new PoolCorner { at = Lifted(b.at + to * (edge + out1), r == 0 ? b.level + 0.01f : b.Rim + 0.03f - fallen), way = new Vector3(to.x, 0.25f, to.y).normalized, wet = b.wet, old = b.old, open = 1f, across = arc + 17f * b.salt, fallen = r == 0 ? 0f : fallen + 0.35f });
                }
            }
            for (int r = 0; r < VeilRows; r++)
                for (int k = 0; k + 1 < wide; k++) Four(first + r * wide + k, first + (r + 1) * wide + k, first + (r + 1) * wide + k + 1, first + r * wide + k + 1);
        }
    }
}
