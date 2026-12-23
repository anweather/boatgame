using System;
using System.Collections.Generic;
using UnityEngine;

// Which faces of a built thing nobody can see: the thing is laid in a grid of small cells, the air outside is let in from the grid's edge as far as it runs, and a face is seen if that air stands before any point of it; what looks into a closed wall, under a floor or into the back of another thing is not. Beside it, a face all of which lies under the ground.
public sealed class KitHidden
{
    public const float Finest = 0.1f, OffEdge = 0.3f;
    public const int Most = 1500000;
    public const float Lee = 0.6f;
    readonly float cell;
    readonly Vector3 lo;
    readonly int nx, ny, nz;
    readonly byte[] cells;
    const byte Solid = 1, Open = 2;

    public KitHidden(IReadOnlyList<(Vector3 a, Vector3 b, Vector3 c)> faces)
    {
        lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var hi = -lo;
        foreach (var (a, b, c) in faces)
        {
            lo = Vector3.Min(lo, Vector3.Min(a, Vector3.Min(b, c)));
            hi = Vector3.Max(hi, Vector3.Max(a, Vector3.Max(b, c)));
        }
        var size = faces.Count == 0 ? Vector3.zero : hi - lo;
        cell = Mathf.Max(Finest, Mathf.Pow((size.x + 1f) * (size.y + 1f) * (size.z + 1f) / Most, 1f / 3f));
        lo -= Vector3.one * (cell * 2.5f);
        nx = Mathf.CeilToInt(size.x / cell) + 5;
        ny = Mathf.CeilToInt(size.y / cell) + 5;
        nz = Mathf.CeilToInt(size.z / cell) + 5;
        cells = new byte[nx * ny * nz];
        foreach (var (a, b, c) in faces) Over(a, b, c, 0.6f, p => { cells[At(p)] = Solid; return false; });
        var open = new int[cells.Length];
        int count = 1, layer = nx * ny;
        cells[0] = Open;
        while (count > 0)
        {
            int i = open[--count], x = i % nx, y = i / nx % ny, z = i / layer;
            if (x > 0 && cells[i - 1] == 0) cells[open[count++] = i - 1] = Open;
            if (x < nx - 1 && cells[i + 1] == 0) cells[open[count++] = i + 1] = Open;
            if (y > 0 && cells[i - nx] == 0) cells[open[count++] = i - nx] = Open;
            if (y < ny - 1 && cells[i + nx] == 0) cells[open[count++] = i + nx] = Open;
            if (z > 0 && cells[i - layer] == 0) cells[open[count++] = i - layer] = Open;
            if (z < nz - 1 && cells[i + layer] == 0) cells[open[count++] = i + layer] = Open;
        }
    }

    int At(Vector3 p)
    {
        int x = Mathf.Clamp((int)((p.x - lo.x) / cell), 0, nx - 1), y = Mathf.Clamp((int)((p.y - lo.y) / cell), 0, ny - 1), z = Mathf.Clamp((int)((p.z - lo.z) / cell), 0, nz - 1);
        return x + nx * (y + ny * z);
    }

    bool Over(Vector3 a, Vector3 b, Vector3 c, float every, Func<Vector3, bool> until)
    {
        float most = Mathf.Sqrt(Mathf.Max((b - a).sqrMagnitude, Mathf.Max((c - a).sqrMagnitude, (c - b).sqrMagnitude)));
        int n = Mathf.Max(1, Mathf.CeilToInt(most / (cell * every)));
        for (int i = 0; i <= n; i++)
            for (int j = 0; j <= n - i; j++)
                if (until(a + (b - a) * (i / (float)n) + (c - a) * (j / (float)n))) return true;
        return false;
    }

    bool Airy(Vector3 p, bool strict)
    {
        if (cells[At(p)] == Open) return true;
        if (strict) return false;
        for (float out_ = cell; out_ <= Lee; out_ += cell)
            for (int k = 0; k < 6; k++)
            {
                var q = p;
                q[k / 2] += k % 2 == 0 ? out_ : -out_;
                if (cells[At(q)] == Open) return true;
            }
        return false;
    }

    public bool Seen(Vector3 a, Vector3 b, Vector3 c, bool strict = false)
    {
        var n = Vector3.Cross(b - a, c - a).normalized * cell;
        if (strict)
        {
            var middle = (a + b + c) / 3f;
            (a, b, c) = (Vector3.Lerp(a, middle, OffEdge), Vector3.Lerp(b, middle, OffEdge), Vector3.Lerp(c, middle, OffEdge));
        }
        return Over(a, b, c, 1.2f, p => Airy(p + n, strict));
    }
}
