using System.Collections.Generic;
using UnityEngine;

// An island as the search sees it (#1662): its shore as points round it (the game's own landing rule, 180 ways out from its middle), how far round one point lies from another, and whether land stands between two eyes.
public sealed class Coast
{
    public const int Ways = 180;
    public readonly IslandPlan plan;
    public readonly Vector2[] shore = new Vector2[Ways], off = new Vector2[Ways];
    public readonly float[] round = new float[Ways + 1];
    public readonly bool any;
    public readonly float widest;
    public readonly int underTheTop;

    public Coast(IslandPlan plan)
    {
        this.plan = plan;
        var anchor = plan.Anchor;
        var outward = new float[Ways];
        float top = float.MinValue;
        for (int k = 0; k < Ways; k++)
        {
            float a = k * 2f * Mathf.PI / Ways;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            if (Strewn.Edge(plan, way, WashUpPlan.AboveSea, out var at)) { outward[k] = (at - anchor).magnitude; any = true; }
            for (float r = 0f; r < outward[k]; r += 25f)
            {
                float h = plan.Height(anchor + way * r);
                if (h > top) { top = h; underTheTop = k; }
            }
        }
        for (int k = 0; k < Ways; k++)
        {
            float a = k * 2f * Mathf.PI / Ways;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            shore[k] = anchor + way * outward[k];
            float most = outward[k];
            for (int i = -4; i <= 4; i++) most = Mathf.Max(most, outward[(k + i + Ways) % Ways]);
            off[k] = anchor + way * (most + Searching.OffShore);
            widest = Mathf.Max(widest, outward[k]);
        }
        for (int k = 0; k < Ways; k++) round[k + 1] = round[k] + (shore[(k + 1) % Ways] - shore[k]).magnitude;
    }

    public int Nearest(Vector2 to)
    {
        int best = 0;
        for (int k = 1; k < Ways; k++) if ((shore[k] - to).sqrMagnitude < (shore[best] - to).sqrMagnitude) best = k;
        return best;
    }

    public float Away(Vector2 from) => (shore[Nearest(from)] - from).magnitude;

    public float WalkedTo(int from, int to)
    {
        float d = Mathf.Abs(round[to] - round[from]);
        return Mathf.Min(d, round[Ways] - d);
    }

    public int Steps(int from, int to) => (to - from + Ways) % Ways <= Ways / 2 ? 1 : -1;

    public static bool Clear(List<Coast> coasts, Vector2 a, float highA, Vector2 b, float highB)
    {
        foreach (var c in coasts)
        {
            var d = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(c.plan.Anchor - a, d) / Mathf.Max(d.sqrMagnitude, 1f));
            if ((a + d * t - c.plan.Anchor).magnitude > c.widest) continue;
            int n = Mathf.Clamp(Mathf.CeilToInt(d.magnitude / 20f), 4, 60);
            for (int i = 1; i < n; i++)
            {
                float s = i / (float)n;
                if (c.plan.Height(a + d * s) > Mathf.Lerp(highA, highB, s) + 0.5f) return false;
            }
        }
        return true;
    }
}
