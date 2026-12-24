using System.Collections.Generic;
using UnityEngine;

// Lines of streets against each other (C84): a street's line flat, the nearest place on one, where two cross and at what angle.
public sealed class CityStreetCrossings
{
    public const float Step = 2f;

    public static bool Drawn(CityStreet s) => s.kind != CityStreetKind.Bridge && s.way.points.Count >= 2;

    public static float HalfOf(CityStreet s) => Mathf.Max(0.6f, s.way.halfWidth);

    public static List<Vector2> Line(CityStreet s)
    {
        var pts = s.way.points;
        var line = new List<Vector2> { new(pts[0].x, pts[0].z) };
        for (int i = 1; i < pts.Count; i++)
        {
            var a = new Vector2(pts[i - 1].x, pts[i - 1].z);
            var b = new Vector2(pts[i].x, pts[i].z);
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Step));
            for (int j = 1; j <= n; j++) line.Add(Vector2.Lerp(a, b, j / (float)n));
        }
        return line;
    }

    public static (Vector2 l, Vector2 r) Sides(List<Vector2> line, int i, float half)
    {
        var dir = (i + 1 < line.Count ? line[i + 1] : line[i]) - (i > 0 ? line[i - 1] : line[i]);
        if (dir.sqrMagnitude < 1e-6f) dir = Vector2.up;
        dir.Normalize();
        var side = new Vector2(dir.y, -dir.x);
        return (line[i] - side * half, line[i] + side * half);
    }

    internal static float Degrees(Vector2 a, Vector2 b)
    {
        float d = Vector2.Angle(a, b);
        return d > 90f ? 180f - d : d;
    }

    internal static Vector2 DirAt(List<Vector2> line, int i)
    {
        var d = line[Mathf.Min(line.Count - 1, i + 1)] - line[Mathf.Max(0, i - 1)];
        return d.sqrMagnitude > 1e-6f ? d.normalized : Vector2.up;
    }

    public static float Nearest(List<Vector2> line, Vector2 p, out int segment, out Vector2 foot)
    {
        float best = float.MaxValue;
        segment = 0;
        foot = line[0];
        for (int i = 1; i < line.Count; i++)
        {
            var a = line[i - 1];
            var ab = line[i] - a;
            float t = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            var q = a + ab * t;
            float d = (q - p).magnitude;
            if (d < best)
            {
                best = d;
                segment = i - 1;
                foot = q;
            }
        }
        return best;
    }

    public static IEnumerable<(Vector2 at, float degrees)> Crossings(List<Vector2> a, List<Vector2> b) => Crossings(new CrossingRuns(a), new CrossingRuns(b));

    internal static List<(Vector2 at, float degrees)> Crossings(CrossingRuns of, CrossingRuns with)
    {
        Vector2[] a = of.line, b = with.line;
        var found = new List<(Vector2, float)>();
        for (int i = 1; i < a.Length; i++)
        {
            var p = a[i - 1];
            var r = a[i] - p;
            for (int run = 0; run < with.Count; run++)
            {
                if (with.Misses(run, p, r)) continue;
                for (int j = with.From(run), to = with.To(run); j < to; j++)
                {
                    var q = b[j - 1];
                    var s = b[j] - q;
                    float den = CityStreetSurface.Cross(r, s);
                    if (Mathf.Abs(den) < 1e-6f) continue;
                    float t = CityStreetSurface.Cross(q - p, s) / den, u = CityStreetSurface.Cross(q - p, r) / den;
                    bool endA = (i == 1 && t < 0.02f) || (i == a.Length - 1 && t > 0.98f);
                    bool endB = (j == 1 && u < 0.02f) || (j == b.Length - 1 && u > 0.98f);
                    if (t < 0f || t > 1f || u < 0f || u > 1f || endA || endB) continue;
                    var at = p + r * t;
                    bool again = false;
                    foreach (var (o, _) in found)
                        if ((o - at).magnitude < 4f) again = true;
                    if (!again) found.Add((at, Degrees(r, s)));
                }
            }
        }
        return found;
    }
}
