using System.Collections.Generic;
using UnityEngine;

// The castle town's bridges as its people know them (#1824): where each leaf lies when it is down, on the town's own ground, whether somebody's feet are on it, and when in the people's day each was drawn up, whenever in that day it is asked.
public static class CastleGates
{
    public const float OverLeaf = 2.2f, Edge = 0.35f;

    public static CastleAlive.Span[] Spans(CastlePlan plan)
    {
        var all = new List<CastleAlive.Span>();
        foreach (var g in plan.gates) all.Add(new CastleAlive.Span(g.at, g.outward.normalized, g.leafFrom, g.leafTo));
        return all.ToArray();
    }

    public static bool On(CastleAlive.Span span, float level, Vector3 feet) => span.Holds(new Vector2(feet.x, feet.z), Edge) && Mathf.Abs(feet.y - level) < OverLeaf;

    public static IReadOnlyList<CastleAlive.Shut> ShutToday(IEnumerable<CastleBridges.Shut> shuts, double world, float seconds)
    {
        var all = new List<CastleAlive.Shut>();
        foreach (var s in shuts)
        {
            float to = double.IsPositiveInfinity(s.to) ? float.PositiveInfinity : seconds + (float)(s.to - world);
            if (to > 0f) all.Add(new CastleAlive.Shut(s.gate, seconds + (float)(s.from - world), Mathf.Min(to, 1e6f)));
        }
        return all;
    }
}
