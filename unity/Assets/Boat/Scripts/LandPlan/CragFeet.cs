// Whether somebody who climbs about on a rock can be kept there (684): the ground and the rock's tops are laid on a small grid round it, the same points of the ground whoever asks, and from outside one walks back into every place that a jump or a climb gets out of; what is not reached so keeps whoever drops in. CragBlocks piles a mass anew that does.
using System.Collections.Generic;
using UnityEngine;

public sealed class CragFeet
{
    public const float Cell = 0.12f, Jumps = 1f;
    const int Coarse = 4;

    Vector2 from, middle;
    int n, cells;
    float[] top = System.Array.Empty<float>(), stood = System.Array.Empty<float>(), told = System.Array.Empty<float>();
    int[] todo = System.Array.Empty<int>();
    bool[] free = System.Array.Empty<bool>();

    public CragFeet Round(Vector2 middle, float half, System.Func<Vector2, float> ground, float shifted = 0f)
    {
        this.middle = middle;
        float Snapped(float v) => (Mathf.Floor((v - half) / Cell) + shifted) * Cell;
        from = new Vector2(Snapped(middle.x), Snapped(middle.y));
        n = Mathf.CeilToInt(2f * half / Cell) + 1;
        cells = n * n;
        if (top.Length < cells) (top, stood, todo, free) = (new float[cells], new float[cells], new int[cells], new bool[cells]);
        int wide = (n - 1) / Coarse + 2;
        if (told.Length < wide * wide) told = new float[wide * wide];
        for (int k = 0; k < wide * wide; k++) told[k] = ground(At(k % wide * Coarse, k / wide * Coarse));
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int a = j / Coarse * wide + i / Coarse;
                float u = i % Coarse / (float)Coarse, v = j % Coarse / (float)Coarse;
                top[j * n + i] = Mathf.Lerp(Mathf.Lerp(told[a], told[a + 1], u), Mathf.Lerp(told[a + wide], told[a + wide + 1], u), v);
            }
        return this;
    }

    public void Stands() => System.Array.Copy(top, stood, cells);

    public void Again() => System.Array.Copy(stood, top, cells);

    Vector2 At(int k) => At(k % n, k / n);

    Vector2 At(int i, int j) => from + new Vector2(i + 0.5f, j + 0.5f) * Cell;

    public void Laid(List<Vector3> verts, int first, int count)
    {
        for (int t = first; t < first + count; t += 3) Laid(verts[t], verts[t + 1], verts[t + 2]);
    }

    public void Laid(Vector3 a, Vector3 b, Vector3 c)
    {
        float area = (b.x - a.x) * (c.z - a.z) - (b.z - a.z) * (c.x - a.x);
        if (area > -1e-7f) return;
        int Of(float v, float o) => Mathf.FloorToInt((v - o) / Cell);
        int west = Mathf.Max(0, Of(Mathf.Min(a.x, Mathf.Min(b.x, c.x)), from.x)), east = Mathf.Min(n - 1, Of(Mathf.Max(a.x, Mathf.Max(b.x, c.x)), from.x));
        int south = Mathf.Max(0, Of(Mathf.Min(a.z, Mathf.Min(b.z, c.z)), from.y)), north = Mathf.Min(n - 1, Of(Mathf.Max(a.z, Mathf.Max(b.z, c.z)), from.y));
        for (int j = south; j <= north; j++)
        {
            float z = from.y + (j + 0.5f) * Cell, az = a.z - z, bz = b.z - z, cz = c.z - z;
            for (int i = west; i <= east; i++)
            {
                float x = from.x + (i + 0.5f) * Cell, p = (b.x - x) * cz - bz * (c.x - x), q = (c.x - x) * az - cz * (a.x - x);
                if (p > 0f || q > 0f) continue;
                float u = p / area, v = q / area, w = 1f - u - v;
                if (w >= 0f) top[j * n + i] = Mathf.Max(top[j * n + i], u * a.y + v * b.y + w * c.y);
            }
        }
    }

    public bool KeepsAnybody() => Freed() < cells;

    int Freed()
    {
        System.Array.Clear(free, 0, cells);
        int asked = 0, known = 0, last = cells - n;
        for (int k = 0; k < cells; k += k < n - 1 || k >= last || k % n == n - 1 ? 1 : n - 1)
        {
            free[k] = true;
            todo[known++] = k;
        }
        while (asked < known)
        {
            int k = todo[asked++], i = k % n;
            void Take(int o)
            {
                if (free[o] || top[k] - top[o] > Jumps) return;
                free[o] = true;
                todo[known++] = o;
            }
            if (i + 1 < n) Take(k + 1);
            if (i > 0) Take(k - 1);
            if (k < last) Take(k + n);
            if (k >= n) Take(k - n);
        }
        return known;
    }

    public int Keeps(float within, out Vector3 where)
    {
        Freed();
        where = default;
        int kept = 0;
        for (int k = 0; k < cells; k++)
            if (!free[k] && (At(k) - middle).magnitude < within && kept++ == 0) where = new Vector3(At(k).x, top[k], At(k).y);
        return kept;
    }
}
