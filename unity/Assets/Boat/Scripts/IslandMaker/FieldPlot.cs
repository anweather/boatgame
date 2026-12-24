using System.Collections.Generic;
using UnityEngine;

// One plot of a hinterland's fields (C95): its four corners and what grows on it; whether a place is on it or how far from its edge, and whether two lie over one another.
public sealed class FieldPlot
{
    public Vector2 a, b, c, d;
    public int crop;

    public bool Holds(Vector2 p) => Side(a, b, p) >= 0f && Side(b, c, p) >= 0f && Side(c, d, p) >= 0f && Side(d, a, p) >= 0f || Side(a, b, p) <= 0f && Side(b, c, p) <= 0f && Side(c, d, p) <= 0f && Side(d, a, p) <= 0f;

    static float Side(Vector2 from, Vector2 to, Vector2 p) => (to.x - from.x) * (p.y - from.y) - (to.y - from.y) * (p.x - from.x);

    public float Edge(Vector2 p) => Mathf.Min(Mathf.Min(CityLines.Segment(p, a, b), CityLines.Segment(p, b, c)), Mathf.Min(CityLines.Segment(p, c, d), CityLines.Segment(p, d, a)));

    public Vector2[] Corners => new[] { a, b, c, d };

    public static bool Overlap(FieldPlot x, FieldPlot y)
    {
        var xs = x.Corners;
        var ys = y.Corners;
        foreach (var poly in new[] { xs, ys })
            for (int k = 0; k < 4; k++)
            {
                var e = poly[(k + 1) % 4] - poly[k];
                var axis = new Vector2(-e.y, e.x);
                float xl = float.MaxValue, xh = float.MinValue, yl = float.MaxValue, yh = float.MinValue;
                foreach (var v in xs) { float d = Vector2.Dot(v, axis); xl = Mathf.Min(xl, d); xh = Mathf.Max(xh, d); }
                foreach (var v in ys) { float d = Vector2.Dot(v, axis); yl = Mathf.Min(yl, d); yh = Mathf.Max(yh, d); }
                float slack = axis.magnitude * 0.05f;
                if (xh <= yl + slack || yh <= xl + slack) return false;
            }
        return true;
    }
}
