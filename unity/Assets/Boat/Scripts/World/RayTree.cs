// A tree of boxes over a place's triangles, asked whether a straight line is free and what it meets first: for the light that is laid once into a dark place (LaidLight), on a worker, never while the game draws.
using System;
using UnityEngine;

public sealed class RayTree
{
    public const int Deepest = 96;
    const int Bins = 16, Few = 4;

    readonly float[] box;
    readonly int[] left, count;
    readonly float[] shape;
    readonly int[] order;
    int used = 1;

    public int Triangles => order.Length;

    public RayTree(Vector3[] at, int[] tris)
    {
        int n = tris.Length / 3, nodes = Math.Max(2, n * 2);
        box = new float[nodes * 6];
        left = new int[nodes];
        count = new int[nodes];
        order = new int[n];
        shape = new float[n * 9];
        if (n == 0) return;
        var bounds = new float[n * 6];
        for (int i = 0; i < n; i++)
        {
            order[i] = i;
            for (int c = 0; c < 3; c++)
            {
                float p = at[tris[i * 3]][c], q = at[tris[i * 3 + 1]][c], r = at[tris[i * 3 + 2]][c];
                bounds[i * 6 + c] = Math.Min(p, Math.Min(q, r));
                bounds[i * 6 + 3 + c] = Math.Max(p, Math.Max(q, r));
            }
        }
        Split(0, 0, n, bounds);
        for (int i = 0; i < n; i++)
        {
            int t = order[i] * 3;
            for (int c = 0; c < 3; c++)
            {
                float from = at[tris[t]][c];
                shape[i * 9 + c] = from;
                shape[i * 9 + 3 + c] = at[tris[t + 1]][c] - from;
                shape[i * 9 + 6 + c] = at[tris[t + 2]][c] - from;
            }
        }
    }

    static float Middle(float[] b, int t, int axis) => (b[t * 6 + axis] + b[t * 6 + 3 + axis]) * 0.5f;

    static void Wipe(float[] b, int at)
    {
        for (int c = 0; c < 3; c++) (b[at + c], b[at + 3 + c]) = (float.MaxValue, float.MinValue);
    }

    static void Take(float[] b, int at, float[] from, int of)
    {
        for (int c = 0; c < 3; c++)
        {
            b[at + c] = Math.Min(b[at + c], from[of + c]);
            b[at + 3 + c] = Math.Max(b[at + 3 + c], from[of + 3 + c]);
        }
    }

    static float Skin(float[] b, int at)
    {
        float x = b[at + 3] - b[at], y = b[at + 4] - b[at + 1], z = b[at + 5] - b[at + 2];
        return x < 0f ? 0f : x * y + y * z + z * x;
    }

    void Split(int node, int from, int to, float[] bounds)
    {
        Wipe(box, node * 6);
        var middles = new float[6];
        Wipe(middles, 0);
        for (int i = from; i < to; i++)
        {
            Take(box, node * 6, bounds, order[i] * 6);
            for (int c = 0; c < 3; c++)
            {
                float m = Middle(bounds, order[i], c);
                middles[c] = Math.Min(middles[c], m);
                middles[3 + c] = Math.Max(middles[3 + c], m);
            }
        }
        float x = middles[3] - middles[0], y = middles[4] - middles[1], z = middles[5] - middles[2];
        int axis = x >= y && x >= z ? 0 : y >= z ? 1 : 2;
        float wide = middles[3 + axis] - middles[axis], start = middles[axis];
        if (to - from <= Few || wide < 1e-6f)
        {
            left[node] = from;
            count[node] = to - from;
            return;
        }
        int cut = Cut(from, to, bounds, axis, start, wide), mark = from;
        for (int i = from; i < to; i++)
            if (Bin(bounds, order[i], axis, start, wide) < cut) (order[i], order[mark], mark) = (order[mark], order[i], mark + 1);
        if (mark == from || mark == to) mark = (from + to) / 2;
        int next = used;
        used += 2;
        left[node] = next;
        Split(next, from, mark, bounds);
        Split(next + 1, mark, to, bounds);
    }

    static int Bin(float[] bounds, int t, int axis, float start, float wide) => Math.Min(Bins - 1, (int)((Middle(bounds, t, axis) - start) / wide * Bins));

    int Cut(int from, int to, float[] bounds, int axis, float start, float wide)
    {
        var many = new int[Bins];
        var bins = new float[Bins * 6];
        for (int b = 0; b < Bins; b++) Wipe(bins, b * 6);
        for (int i = from; i < to; i++)
        {
            int b = Bin(bounds, order[i], axis, start, wide);
            many[b]++;
            Take(bins, b * 6, bounds, order[i] * 6);
        }
        var after = new float[Bins];
        var sum = new float[6];
        Wipe(sum, 0);
        for (int b = Bins - 1, more = 0; b > 0; b--)
        {
            Take(sum, 0, bins, b * 6);
            more += many[b];
            after[b] = more * Skin(sum, 0);
        }
        Wipe(sum, 0);
        float best = float.MaxValue;
        int cut = 1;
        for (int b = 1, fewer = 0; b < Bins; b++)
        {
            Take(sum, 0, bins, (b - 1) * 6);
            fewer += many[b - 1];
            float cost = fewer * Skin(sum, 0) + after[b];
            if (fewer > 0 && fewer < to - from && cost < best) (best, cut) = (cost, b);
        }
        return cut;
    }

    public bool Free(Vector3 from, Vector3 way, float reach, int[] stack) => Met(from, way, reach, true, stack, out _, out _, out _) < 0;

    public int Met(Vector3 from, Vector3 way, float reach, bool any, int[] stack, out float far, out float u, out float v)
    {
        far = reach;
        u = v = 0f;
        int met = -1, top = 0;
        if (order.Length == 0) return met;
        stack[top++] = 0;
        float ox = from.x, oy = from.y, oz = from.z, wx = way.x, wy = way.y, wz = way.z;
        float bx = 1f / (Math.Abs(wx) < 1e-9f ? 1e-9f : wx), by = 1f / (Math.Abs(wy) < 1e-9f ? 1e-9f : wy), bz = 1f / (Math.Abs(wz) < 1e-9f ? 1e-9f : wz);
        while (top > 0)
        {
            int node = stack[--top], b = node * 6;
            float ax = (box[b] - ox) * bx, cx = (box[b + 3] - ox) * bx, ay = (box[b + 1] - oy) * by, cy = (box[b + 4] - oy) * by, az = (box[b + 2] - oz) * bz, cz = (box[b + 5] - oz) * bz;
            float near = Math.Max(Math.Max(Math.Min(ax, cx), Math.Min(ay, cy)), Math.Max(Math.Min(az, cz), 0f)), last = Math.Min(Math.Min(Math.Max(ax, cx), Math.Max(ay, cy)), Math.Min(Math.Max(az, cz), far));
            if (near > last * 1.0000004f) continue;
            if (count[node] == 0)
            {
                stack[top++] = left[node] + 1;
                stack[top++] = left[node];
                continue;
            }
            for (int i = left[node], end = i + count[node]; i < end; i++)
            {
                int s = i * 9;
                float ex = shape[s + 3], ey = shape[s + 4], ez = shape[s + 5], fx = shape[s + 6], fy = shape[s + 7], fz = shape[s + 8];
                float px = wy * fz - wz * fy, py = wz * fx - wx * fz, pz = wx * fy - wy * fx, det = ex * px + ey * py + ez * pz;
                if (det > -1e-12f && det < 1e-12f) continue;
                float inv = 1f / det, tx = ox - shape[s], ty = oy - shape[s + 1], tz = oz - shape[s + 2], x = (tx * px + ty * py + tz * pz) * inv;
                if (x < 0f || x > 1f) continue;
                float qx = ty * ez - tz * ey, qy = tz * ex - tx * ez, qz = tx * ey - ty * ex, y = (wx * qx + wy * qy + wz * qz) * inv;
                if (y < 0f || x + y > 1f) continue;
                float t = (fx * qx + fy * qy + fz * qz) * inv;
                if (t <= 1e-4f || t >= far) continue;
                (met, far, u, v) = (order[i], t, x, y);
                if (any) return met;
            }
        }
        return met;
    }
}
