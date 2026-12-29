using System.Collections.Generic;
using UnityEngine;

// One way of the castle island (#1823): a smooth line through the points it must pass, a station each metre with its height, half as wide everywhere as `half`; why it is there and which two places it joins. Its heights follow the ground it was given, gentled until nowhere steeper than `steepest`, its ends held to the places' own levels.
public sealed class CastleIsleWay
{
    public readonly string name, why, from, to;
    public readonly float half, steepest;
    public readonly Vector2[] at;
    public readonly Vector2[] ahead;
    public readonly float[] high;

    public CastleIsleWay(string name, string from, string to, float half, float steepest, string why, Vector2[] through)
    {
        (this.name, this.from, this.to, this.half, this.steepest, this.why) = (name, from, to, half, steepest, why);
        var fine = new List<Vector2>();
        for (int k = 0; k + 1 < through.Length; k++)
        {
            Vector2 a = k > 0 ? through[k - 1] : 2f * through[0] - through[1], b = through[k], c = through[k + 1], d = k + 2 < through.Length ? through[k + 2] : 2f * c - b;
            for (int i = 0; i < 24; i++) fine.Add(Curve(a, b, c, d, i / 24f));
        }
        fine.Add(through[^1]);
        float run = 0f;
        for (int k = 1; k < fine.Count; k++) run += (fine[k] - fine[k - 1]).magnitude;
        int n = Mathf.Max(2, Mathf.RoundToInt(run)) + 1;
        at = new Vector2[n];
        ahead = new Vector2[n];
        high = new float[n];
        float each = run / (n - 1), had = 0f;
        int seg = 1;
        for (int k = 0; k < n; k++)
        {
            float want = k * each;
            while (seg < fine.Count - 1 && had + (fine[seg] - fine[seg - 1]).magnitude < want) had += (fine[seg] - fine[seg++ - 1]).magnitude;
            float l = (fine[seg] - fine[seg - 1]).magnitude;
            at[k] = Vector2.Lerp(fine[seg - 1], fine[seg], l > 0f ? (want - had) / l : 0f);
        }
        for (int k = 0; k < n; k++) ahead[k] = (at[Mathf.Min(k + 1, n - 1)] - at[Mathf.Max(k - 1, 0)]).normalized;
    }

    static Vector2 Curve(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t)
    {
        float ab = Mathf.Sqrt((b - a).magnitude), bc = Mathf.Sqrt((c - b).magnitude), cd = Mathf.Sqrt((d - c).magnitude), t1 = ab, t2 = ab + bc, t3 = t2 + cd, u = Mathf.Lerp(t1, t2, t);
        Vector2 a1 = a * ((t1 - u) / t1) + b * (u / t1), a2 = b * ((t2 - u) / bc) + c * ((u - t1) / bc), a3 = c * ((t3 - u) / cd) + d * ((u - t2) / cd);
        Vector2 b1 = a1 * ((t2 - u) / t2) + a2 * (u / t2), b2 = a2 * ((t3 - u) / (t3 - t1)) + a3 * ((u - t1) / (t3 - t1));
        return b1 * ((t2 - u) / bc) + b2 * ((u - t1) / bc);
    }

    public Vector2 Left(int k) => new(-ahead[k].y, ahead[k].x);

    public Vector2 Beside(int k, float left) => at[k] + Left(k) * left;

    public void Climb(System.Func<Vector2, float> ground, float first, float last, float least, float flatFirst = 0f, float flatLast = 0f)
    {
        int n = at.Length;
        var was = new float[n];
        for (int k = 0; k < n; k++) was[k] = Mathf.Max(least, ground(at[k]));
        for (int k = 0; k < n; k++)
        {
            float sum = 0f, w = 0f;
            for (int j = -14; j <= 14; j++)
            {
                float v = 1f - Mathf.Abs(j) / 15f;
                sum += was[Mathf.Clamp(k + j, 0, n - 1)] * v;
                w += v;
            }
            high[k] = sum / w;
        }
        for (int turn = 0; turn < 400; turn++)
        {
            Ends();
            for (int k = 1; k < n; k++) high[k] = Mathf.Clamp(high[k], high[k - 1] - steepest, high[k - 1] + steepest);
            Ends();
            for (int k = n - 2; k >= 0; k--) high[k] = Mathf.Clamp(high[k], high[k + 1] - steepest, high[k + 1] + steepest);
            for (int k = 1; k + 1 < n; k++) high[k] = Mathf.Lerp(high[k], (high[k - 1] + high[k + 1]) * 0.5f, 0.6f);
        }
        Ends();

        void Ends()
        {
            for (int k = 0; k <= Mathf.Min(flatFirst, n * 0.4f); k++) high[k] = first;
            for (int k = 0; k <= Mathf.Min(flatLast, n * 0.4f); k++) high[n - 1 - k] = last;
        }
    }

    public float Off(Vector2 p, out float station)
    {
        float best = 1e9f;
        station = 0f;
        for (int k = 0; k + 1 < at.Length; k++)
        {
            Vector2 d = at[k + 1] - at[k], e = p - at[k];
            float t = Mathf.Clamp01(Vector2.Dot(e, d) / d.sqrMagnitude), off = (e - d * t).sqrMagnitude;
            if (off >= best) continue;
            best = off;
            station = k + t;
        }
        return Mathf.Sqrt(best);
    }

    public float Off(Vector2 p, int near, out float station)
    {
        float best = 1e9f;
        station = near;
        for (int k = Mathf.Max(0, near - 4); k < Mathf.Min(at.Length - 1, near + 4); k++)
        {
            Vector2 d = at[k + 1] - at[k], e = p - at[k];
            float t = Mathf.Clamp01(Vector2.Dot(e, d) / d.sqrMagnitude), off = (e - d * t).sqrMagnitude;
            if (off >= best) continue;
            best = off;
            station = k + t;
        }
        return Mathf.Sqrt(best);
    }

    public float HighAt(float station)
    {
        int k = Mathf.Clamp((int)station, 0, high.Length - 2);
        return Mathf.Lerp(high[k], high[k + 1], station - k);
    }
}
