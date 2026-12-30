using System.Collections.Generic;
using UnityEngine;

// The castle town's bridges as its people know them (#1824): where each leaf lies when it is down, on the town's own ground, and whether somebody's feet are on it.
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
}
