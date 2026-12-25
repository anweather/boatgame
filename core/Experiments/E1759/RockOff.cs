// How far a place is from a rock's stone, less than nothing inside it (#1759): a grid round the rock in the rock's own metres, the nearest of its finest form's faces from every point, a byte each. The ground asks it for its foot, one stone in an outcrop asks it of the next.
using System.Threading.Tasks;
using UnityEngine;

public sealed class RockOff
{
    public const int Wide = 48, High = 32, Deep = 32;
    public const float Far = 1.2f;
    public static readonly Vector3 Reach = new(2.35f, 1.6f, 1.6f);

    public readonly byte[] told = new byte[Wide * High * Deep];

    public RockOff(RockForm of)
    {
        int n = of.Triangles;
        var a = new Vector3[n];
        var b = new Vector3[n];
        var c = new Vector3[n];
        for (int t = 0; t < n; t++) (a[t], b[t], c[t]) = (of.at[of.tris[3 * t]], of.at[of.tris[3 * t + 1]], of.at[of.tris[3 * t + 2]]);
        Parallel.For(0, Deep, k =>
        {
            for (int j = 0; j < High; j++)
                for (int i = 0; i < Wide; i++)
                {
                    var p = At(i, j, k);
                    float best = float.MaxValue, turned = 0f;
                    for (int t = 0; t < n; t++)
                    {
                        Vector3 u = a[t] - p, v = b[t] - p, w = c[t] - p;
                        best = Mathf.Min(best, Near(p, a[t], b[t], c[t]));
                        float x = u.magnitude, y = v.magnitude, z = w.magnitude;
                        turned += 2f * Mathf.Atan2(Vector3.Dot(u, Vector3.Cross(v, w)), x * y * z + Vector3.Dot(u, v) * z + Vector3.Dot(v, w) * x + Vector3.Dot(w, u) * y);
                    }
                    float off = Mathf.Sqrt(best) * (Mathf.Abs(turned) > 2f * Mathf.PI ? -1f : 1f);
                    told[(k * High + j) * Wide + i] = (byte)Mathf.RoundToInt(Mathf.Clamp01(off / Far * 0.5f + 0.5f) * 255f);
                }
        });
    }

    static Vector3 At(int i, int j, int k) => new(((i + 0.5f) / Wide * 2f - 1f) * Reach.x, ((j + 0.5f) / High * 2f - 1f) * Reach.y, ((k + 0.5f) / Deep * 2f - 1f) * Reach.z);

    static float Near(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 ab = b - a, ac = c - a, ap = p - a;
        float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap);
        if (d1 <= 0f && d2 <= 0f) return ap.sqrMagnitude;
        var bp = p - b;
        float d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp);
        if (d3 >= 0f && d4 <= d3) return bp.sqrMagnitude;
        float vc = d1 * d4 - d3 * d2;
        if (vc <= 0f && d1 >= 0f && d3 <= 0f) return (ap - ab * (d1 / (d1 - d3))).sqrMagnitude;
        var cp = p - c;
        float d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp);
        if (d6 >= 0f && d5 <= d6) return cp.sqrMagnitude;
        float vb = d5 * d2 - d1 * d6;
        if (vb <= 0f && d2 >= 0f && d6 <= 0f) return (ap - ac * (d2 / (d2 - d6))).sqrMagnitude;
        float va = d3 * d6 - d5 * d4;
        if (va <= 0f && d4 - d3 >= 0f && d5 - d6 >= 0f) return (bp - (c - b) * ((d4 - d3) / (d4 - d3 + d5 - d6))).sqrMagnitude;
        var way = Vector3.Cross(ab, ac).normalized;
        float off = Vector3.Dot(way, ap);
        return off * off;
    }

    public float Of(Vector3 p)
    {
        Vector3 inside = Vector3.Min(Vector3.Max(p, -Reach), Reach), g = new((inside.x / Reach.x * 0.5f + 0.5f) * Wide - 0.5f, (inside.y / Reach.y * 0.5f + 0.5f) * High - 0.5f, (inside.z / Reach.z * 0.5f + 0.5f) * Deep - 0.5f);
        int i = Mathf.Clamp(Mathf.FloorToInt(g.x), 0, Wide - 2), j = Mathf.Clamp(Mathf.FloorToInt(g.y), 0, High - 2), k = Mathf.Clamp(Mathf.FloorToInt(g.z), 0, Deep - 2);
        float u = Mathf.Clamp01(g.x - i), v = Mathf.Clamp01(g.y - j), w = Mathf.Clamp01(g.z - k), sum = 0f;
        for (int c = 0; c < 8; c++) sum += told[((k + (c >> 2)) * High + j + (c >> 1 & 1)) * Wide + i + (c & 1)] * ((c & 1) == 1 ? u : 1f - u) * ((c >> 1 & 1) == 1 ? v : 1f - v) * (c >> 2 == 1 ? w : 1f - w);
        return (sum / 255f * 2f - 1f) * Far + (p - inside).magnitude;
    }
}
