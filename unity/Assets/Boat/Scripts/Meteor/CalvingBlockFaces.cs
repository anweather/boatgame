using System.Collections.Generic;
using UnityEngine;

// One block of a calving's slab as faces (CalvingSlab.Facets): its front laid on the wall's own face and its back the slab's thickness behind it, both jagged at their rims, closed by its top, its foot and its two ends, then every triangle given corners of its own so that its facets are drawn flat.
public sealed class CalvingBlockFaces
{
    readonly int seed, n, columns;
    readonly CalvingShown s;
    readonly IceCalving.Block b;
    readonly Vector3[,] front, back;
    readonly float[] shades;
    readonly Vector3 middle;
    readonly List<Vector3> points = new(), paint = new();
    readonly List<Vector2> uv = new(), look = new();
    readonly List<int> tris = new();

    public CalvingBlockFaces(int seed, CalvingShown s, in IceCalving.Block b, float[] outward, float[] up, float[] set)
    {
        this.seed = seed;
        this.s = s;
        this.b = b;
        n = Mathf.Max(3, Mathf.RoundToInt((b.y1 - b.y0) / 5f) + 1);
        columns = Mathf.Max(2, Mathf.RoundToInt((b.x1 - b.x0) / CalvingSlab.Step) + 1);
        front = new Vector3[columns, n];
        back = new Vector3[columns, n];
        shades = new float[columns];
        middle = s.pivot + b.middle;
        OnTheWall(outward, up, set);
        Jagged();
    }

    public SlabFacets Closed()
    {
        bool topOfSlab = b.y1 >= s.top - 0.1f;
        Band((i, j) => front[i, j], n, (i, j) => RowOf(front[i, j].y), 0f);
        Band((i, j) => j == 0 ? front[i, n - 1] : back[i, n - 1], 2, (i, j) => topOfSlab ? IceWall.SnowRow + 1f : 8f, topOfSlab ? 0f : 12f);
        Band((i, j) => back[i, n - 1 - j], n, (i, j) => 8f, 12f);
        Band((i, j) => j == 0 ? back[i, 0] : front[i, 0], 2, (i, j) => 6f, 12f);
        Ends();
        return Flat();
    }

    void OnTheWall(float[] outward, float[] up, float[] set)
    {
        var c = s.plan;
        for (int i = 0; i < columns; i++)
        {
            float x = Mathf.Lerp(b.x0, b.x1, (float)i / (columns - 1));
            float face = IceBreaks.Face(seed, x, c.at - 0.01, s.before);
            shades[i] = IceWall.ColumnAt(seed, x, outward, up, set);
            for (int j = 0; j < n; j++)
            {
                float y = Mathf.Lerp(b.y0, b.y1, (float)j / (n - 1));
                float o = CalvingSlab.OutwardAt(outward, up, y);
                float broken = (j == 0 && b.y0 > s.low + 0.1f) || (j == n - 1 && b.y1 < s.top - 0.1f) ? 1.2f * (Seeded.Unit(seed, i, j, 7593) - 0.5f) : 0f;
                front[i, j] = new Vector3(x, y + broken, face - o - CalvingSlab.Proud);
                back[i, j] = new Vector3(x, y + broken, face - o + c.thick);
            }
        }
    }

    void Jagged()
    {
        int key = Mathf.RoundToInt(b.x0 * 4f) ^ (Mathf.RoundToInt(b.y0 * 4f) << 12);
        float Jag(int i, int j, int salt) => Seeded.Unit(seed, key + i * 977, j, salt) - 0.5f;
        for (int i = 0; i < columns; i++)
            for (int j = 0; j < n; j++)
            {
                bool endI = i == 0 || i == columns - 1, endJ = j == 0 || j == n - 1;
                var rim = new Vector3(endI ? Jag(i, j, 7597) * 1.8f : 0f, endJ ? Jag(i, j, 7598) * 1.6f : 0f, 0f);
                if (endI && endJ) rim += new Vector3(i == 0 ? 0.9f : -0.9f, j == 0 ? 0.8f : -0.8f, 0f);
                front[i, j] += rim + new Vector3(0f, 0f, -Jag(i, j, 7599) * (endI || endJ ? 0.9f : 0.45f));
                back[i, j] += rim + new Vector3(Jag(i, j, 7600) * 0.8f, Jag(i, j, 7601) * 0.8f, Jag(i, j, 7602) * 0.45f * s.plan.thick);
            }
    }

    float RowOf(float y) => Mathf.Lerp(5f, 14f, Mathf.InverseLerp(s.low, s.top, y));

    void Add(Vector3 p, float row, float deep, float shade)
    {
        points.Add(p - middle);
        paint.Add(p);
        uv.Add(new Vector2(p.x, row));
        look.Add(new Vector2(deep, shade));
    }

    void Band(System.Func<int, int, Vector3> at, int count, System.Func<int, int, float> row, float deep)
    {
        int start = points.Count;
        for (int i = 0; i < columns; i++)
            for (int j = 0; j < count; j++) Add(at(i, j), row(i, j), deep, shades[i]);
        for (int i = 1; i < columns; i++)
            for (int j = 0; j + 1 < count; j++)
            {
                int a0 = start + (i - 1) * count + j, b0 = start + i * count + j;
                tris.Add(a0); tris.Add(a0 + 1); tris.Add(b0);
                tris.Add(b0); tris.Add(a0 + 1); tris.Add(b0 + 1);
            }
    }

    void Ends()
    {
        for (int side = 0; side < 2; side++)
        {
            int i = side == 0 ? 0 : columns - 1, start = points.Count;
            for (int j = 0; j < n; j++) Add(front[i, j], 8f, 12f, shades[i]);
            for (int j = n - 1; j >= 0; j--) Add(back[i, j], 8f, 12f, shades[i]);
            for (int k = 1; k + 1 < 2 * n; k++)
            {
                if (side == 0) { tris.Add(start); tris.Add(start + k + 1); tris.Add(start + k); }
                else { tris.Add(start); tris.Add(start + k); tris.Add(start + k + 1); }
            }
        }
    }

    SlabFacets Flat()
    {
        var facets = new List<int>(tris.Count);
        var fp = new List<Vector3>(tris.Count);
        var fpaint = new List<Vector4>(tris.Count);
        var fuv = new List<Vector2>(tris.Count);
        var flook = new List<Vector2>(tris.Count);
        foreach (int t in tris)
        {
            facets.Add(fp.Count);
            fp.Add(points[t]);
            fpaint.Add(new Vector4(paint[t].x, paint[t].y, paint[t].z, -1f));
            fuv.Add(uv[t]);
            flook.Add(look[t]);
        }
        return new SlabFacets { middle = middle, facets = facets, points = fp, paint = fpaint, uv = fuv, look = flook };
    }
}
