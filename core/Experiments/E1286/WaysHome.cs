// The quickest way to a place some kilometres off, straight, up, across or down the wind, from the ways a boat makes at the headings measured: one heading held, or two shared (tacks), either side of the wind.
using System.Collections.Generic;
using UnityEngine;

public static class WaysHome
{
    public static (float hours, string how) Quickest(IReadOnlyList<(Vector2 way, string name)> ways, float homeOff, float km)
    {
        var home = new Vector2(Mathf.Sin(homeOff * Mathf.Deg2Rad), Mathf.Cos(homeOff * Mathf.Deg2Rad));
        var beside = new Vector2(home.y, -home.x);
        var both = new List<(Vector2 way, string name)>(ways);
        foreach (var (way, name) in ways) both.Add((new Vector2(-way.x, way.y), name));
        float best = 0f;
        string how = "never";
        foreach (var a in both)
            foreach (var b in both)
            {
                float sa = Vector2.Dot(a.way, beside), sb = Vector2.Dot(b.way, beside);
                float share = Mathf.Abs(sa) < 0.05f ? 1f : sa * sb < 0f ? sb / (sb - sa) : -1f;
                if (share < 0f) continue;
                float good = Vector2.Dot(a.way, home) * share + Vector2.Dot(b.way, home) * (1f - share);
                if (good <= best) continue;
                best = good;
                how = share > 0.95f ? a.name : share < 0.05f ? b.name : a.name == b.name ? a.name + ", tacking" : a.name + " and " + b.name;
            }
        return best > 0.1f ? (km / (best * 1.852f), how) : (float.PositiveInfinity, "never");
    }
}
