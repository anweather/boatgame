using System.Collections.Generic;
using UnityEngine;

// A plant's shape as it is seen from far off, straight from the side: how many square metres of it stand before what is behind it (at size 1) and the mean colour of what shows, looked at from a few sides by laying its triangles on a small grid. For a far shape's woods (HomeFar), so that they are the colour and the thickness of the trees themselves.
public static class CrownSide
{
    public const float Dot = 0.25f;
    public const int Sides = 4;

    public struct Seen
    {
        public float area;
        public Color colour;
    }

    static readonly Dictionary<ForestShapes.Shape, Seen> known = new();

    public static Seen Of(ForestShapes.Shape shape)
    {
        lock (known)
        {
            if (!known.TryGetValue(shape, out var seen)) known[shape] = seen = Looked(shape);
            return seen;
        }
    }

    sealed class Look
    {
        public int wide, tall;
        public float reach;
        public Vector3 across, toEye;
        public float[] nearest;
        public Vector3[] shown;

        public Vector3 On(Vector3 v) => new((Vector3.Dot(v, across) + reach) / Dot, v.y / Dot, Vector3.Dot(v, toEye));

        public void Row(int y, Vector3 p, Vector3 q, Vector3 r, Vector3 a, Vector3 b, Vector3 c, float whole)
        {
            int x0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(p.x, Mathf.Min(q.x, r.x)))), x1 = Mathf.Min(wide - 1, Mathf.FloorToInt(Mathf.Max(p.x, Mathf.Max(q.x, r.x))));
            for (int x = x0; x <= x1; x++)
            {
                float u = ((x - p.x) * (r.y - p.y) - (r.x - p.x) * (y - p.y)) / whole, v = ((q.x - p.x) * (y - p.y) - (x - p.x) * (q.y - p.y)) / whole;
                float near = p.z + u * (q.z - p.z) + v * (r.z - p.z);
                int at = y * wide + x;
                if (u < 0f || v < 0f || u + v > 1f || near <= nearest[at]) continue;
                nearest[at] = near;
                shown[at] = a * (1f - u - v) + b * u + c * v;
            }
        }
    }

    static Look From(ForestShapes.Shape shape, float reach, float top, int side)
    {
        float turn = side * Mathf.PI / Sides;
        var look = new Look { reach = reach, wide = Mathf.CeilToInt(2f * reach / Dot) + 1, tall = Mathf.CeilToInt(top / Dot) + 1, across = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)), toEye = new Vector3(-Mathf.Sin(turn), 0f, Mathf.Cos(turn)) };
        look.nearest = new float[look.wide * look.tall];
        look.shown = new Vector3[look.wide * look.tall];
        for (int k = 0; k < look.nearest.Length; k++) look.nearest[k] = float.MinValue;
        for (int t = 0; t + 2 < shape.tris.Count; t += 3)
        {
            int i = shape.tris[t], j = shape.tris[t + 1], k = shape.tris[t + 2];
            Vector3 p = look.On(shape.verts[i]), q = look.On(shape.verts[j]), r = look.On(shape.verts[k]);
            float whole = (q.x - p.x) * (r.y - p.y) - (r.x - p.x) * (q.y - p.y);
            if (Mathf.Abs(whole) < 1e-6f) continue;
            int y0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(p.y, Mathf.Min(q.y, r.y)))), y1 = Mathf.Min(look.tall - 1, Mathf.FloorToInt(Mathf.Max(p.y, Mathf.Max(q.y, r.y))));
            for (int y = y0; y <= y1; y++) look.Row(y, p, q, r, Rgb(shape.colors[i]), Rgb(shape.colors[j]), Rgb(shape.colors[k]), whole);
        }
        return look;
    }

    static Seen Looked(ForestShapes.Shape shape)
    {
        float reach = 0f, top = 0f;
        foreach (var v in shape.verts)
        {
            reach = Mathf.Max(reach, Mathf.Max(Mathf.Abs(v.x), Mathf.Abs(v.z)) * 1.4143f);
            top = Mathf.Max(top, v.y);
        }
        int dots = 0;
        var sum = new Vector3();
        for (int side = 0; side < Sides; side++)
        {
            var look = From(shape, reach, top, side);
            for (int k = 0; k < look.nearest.Length; k++)
            {
                if (look.nearest[k] == float.MinValue) continue;
                dots++;
                sum += look.shown[k];
            }
        }
        if (dots == 0) return default;
        sum /= dots;
        return new Seen { area = dots * Dot * Dot / Sides, colour = new Color(sum.x, sum.y, sum.z, 1f) };
    }

    static Vector3 Rgb(Color c) => new(c.r, c.g, c.b);
}
