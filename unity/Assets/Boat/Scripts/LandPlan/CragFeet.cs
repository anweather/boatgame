// Whether somebody who climbs about on a rock can be kept there (684): the ground and the rock's tops are laid on a small grid round it, and from outside one walks back into every place that a jump or a climb gets out of; what is not reached so keeps whoever drops in. CragBlocks piles a mass anew that does.
using System.Collections.Generic;
using UnityEngine;

public sealed class CragFeet
{
    public const float Cell = 0.12f, Jumps = 1f;

    readonly Vector2 from;
    readonly int n;
    readonly float[] top;

    public CragFeet(Vector2 middle, float half, System.Func<Vector2, float> ground)
    {
        from = middle - new Vector2(half, half);
        n = Mathf.CeilToInt(2f * half / Cell);
        top = new float[n * n];
        for (int k = 0; k < top.Length; k++) top[k] = ground(At(k));
    }

    Vector2 At(int k) => from + new Vector2(k % n + 0.5f, k / n + 0.5f) * Cell;

    public void Laid(List<Vector3> verts, int first)
    {
        for (int t = first; t < verts.Count; t += 3) Laid(verts[t], verts[t + 1], verts[t + 2]);
    }

    public void Laid(Vector3 a, Vector3 b, Vector3 c)
    {
        float area = (b.x - a.x) * (c.z - a.z) - (b.z - a.z) * (c.x - a.x);
        if (area > -1e-7f) return;
        int Of(float v, float o) => Mathf.FloorToInt((v - o) / Cell);
        int west = Mathf.Max(0, Of(Mathf.Min(a.x, Mathf.Min(b.x, c.x)), from.x)), east = Mathf.Min(n - 1, Of(Mathf.Max(a.x, Mathf.Max(b.x, c.x)), from.x));
        int south = Mathf.Max(0, Of(Mathf.Min(a.z, Mathf.Min(b.z, c.z)), from.y)), north = Mathf.Min(n - 1, Of(Mathf.Max(a.z, Mathf.Max(b.z, c.z)), from.y));
        for (int j = south; j <= north; j++)
            for (int i = west; i <= east; i++)
            {
                float x = from.x + (i + 0.5f) * Cell, z = from.y + (j + 0.5f) * Cell;
                float u = ((b.x - x) * (c.z - z) - (b.z - z) * (c.x - x)) / area, v = ((c.x - x) * (a.z - z) - (c.z - z) * (a.x - x)) / area, w = 1f - u - v;
                if (u >= 0f && v >= 0f && w >= 0f) top[j * n + i] = Mathf.Max(top[j * n + i], u * a.y + v * b.y + w * c.y);
            }
    }

    public int Keeps(float within, out Vector3 where)
    {
        var free = new bool[n * n];
        var todo = new Queue<int>();
        for (int k = 0; k < top.Length; k++)
            if (k % n == 0 || k % n == n - 1 || k / n == 0 || k / n == n - 1)
            {
                free[k] = true;
                todo.Enqueue(k);
            }
        while (todo.Count > 0)
        {
            int k = todo.Dequeue(), i = k % n, j = k / n;
            for (int w = 0; w < 4; w++)
            {
                int a = i + (w == 0 ? 1 : w == 1 ? -1 : 0), b = j + (w == 2 ? 1 : w == 3 ? -1 : 0), o = b * n + a;
                if (a < 0 || b < 0 || a >= n || b >= n || free[o] || top[k] - top[o] > Jumps) continue;
                free[o] = true;
                todo.Enqueue(o);
            }
        }
        where = default;
        int kept = 0;
        var middle = from + new Vector2(n, n) * (0.5f * Cell);
        for (int k = 0; k < top.Length; k++)
            if (!free[k] && (At(k) - middle).magnitude < within && kept++ == 0) where = new Vector3(At(k).x, top[k], At(k).y);
        return kept;
    }
}
