using System.Collections.Generic;
using UnityEngine;

// A way on the dam's island (701): its corners rounded into a line of points a metre apart, each with the height it lies at, how wide it is and how steeply the ground may leave it.
public sealed class DamWay
{
    public readonly string name;
    public readonly float half, bank;
    public readonly Vector3[] at;

    public DamWay(string name, float half, float bank, params Vector3[] corners)
    {
        (this.name, this.half, this.bank) = (name, half, bank);
        var all = new List<Vector3>();
        for (int k = 0; k + 1 < corners.Length; k++)
        {
            Vector3 a = corners[Mathf.Max(0, k - 1)], b = corners[k], c = corners[k + 1], d = corners[Mathf.Min(corners.Length - 1, k + 2)];
            int n = Mathf.Max(1, Mathf.RoundToInt((c - b).magnitude));
            for (int i = 0; i < n; i++) all.Add((c - b).magnitude < 6f ? Vector3.Lerp(b, c, i / (float)n) : Bent(b + (a - b).normalized * Mathf.Min((a - b).magnitude, (c - b).magnitude), b, c, c + (d - c).normalized * Mathf.Min((d - c).magnitude, (c - b).magnitude), i / (float)n));
        }
        all.Add(corners[^1]);
        at = all.ToArray();
    }

    static Vector3 Bent(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
    {
        var p = (b * 2f + (c - a) * t + (a * 2f - b * 5f + c * 4f - d) * (t * t) + (b * 3f - a - c * 3f + d) * (t * t * t)) * 0.5f;
        return new Vector3(p.x, Mathf.Lerp(b.y, c.y, t), p.z);
    }

    public float From(Vector2 p, out float high)
    {
        float best = 1e9f;
        high = 0f;
        for (int k = 0; k + 1 < at.Length; k++)
        {
            Vector2 a = new(at[k].x, at[k].z), d = new Vector2(at[k + 1].x, at[k + 1].z) - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / Mathf.Max(d.sqrMagnitude, 1e-6f)), far = (p - a - d * t).sqrMagnitude;
            if (far >= best) continue;
            best = far;
            high = Mathf.Lerp(at[k].y, at[k + 1].y, t);
        }
        return Mathf.Sqrt(best);
    }
}
