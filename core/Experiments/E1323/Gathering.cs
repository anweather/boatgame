using System.Collections.Generic;
using UnityEngine;

// The rule experiment #1323 tries: how much an open-sea square gathers fish, a thin floor everywhere and up to one more along a stream's edge (its line of foam, where the stream's share is a half), in the slack water just past an island's waters on its down-current side, and past a channel current's outflow; all read from W15's SeaCurrents, fixed by the seed and the islands' places.
public sealed class Gathering
{
    public readonly float thin, edgeBand;
    public const float LeeOff = 300f, LeeRadius = 500f, OutflowRadius = 500f;

    public readonly SeaCurrents currents;
    readonly List<(Vector2 at, float strength)> lees = new();
    readonly List<(Vector2 at, float radius)> outflows = new();

    public Gathering(SeaCurrents currents, IEnumerable<(Vector2 centre, float radius, float half)> islands, float thin, float edgeBand)
    {
        this.currents = currents;
        this.thin = thin;
        this.edgeBand = edgeBand;
        foreach (var p in islands)
        {
            if (p.radius < SeaCurrents.LeastRadius) continue;
            float share = currents.StreamShare(p.centre);
            if (share < 0.2f) continue;
            lees.Add((p.centre + currents.StreamWay(p.centre) * (p.half + PlanWater.IslandWaters + LeeOff), share));
        }
        foreach (var c in currents.channels)
        {
            var along = (c.b - c.a).normalized;
            var middle = c.a + along * (c.ra + c.gap * 0.5f);
            outflows.Add((middle + c.way * c.half * 1.25f, Mathf.Max(OutflowRadius, c.gap * 0.5f)));
        }
    }

    public IReadOnlyList<(Vector2 at, float strength)> Lees => lees;
    public IReadOnlyList<(Vector2 at, float radius)> Outflows => outflows;

    public float FoamLine => SeaCurrents.StreamHalf + SeaCurrents.StreamFade * 0.5f;

    public float FromFoam(Vector2 at)
    {
        var belts = currents.belts;
        float f = belts.Across(at) - belts.Band(at);
        float fromMiddle = Mathf.Abs(f - 0.5f) * belts.width;
        return Mathf.Abs(fromMiddle - FoamLine);
    }

    public float Rich(Vector2 at)
    {
        float e = FromFoam(at) / edgeBand;
        float g = Mathf.Exp(-e * e);
        foreach (var l in lees)
        {
            float d = (at - l.at).magnitude / LeeRadius;
            if (d < 3f) g = Mathf.Max(g, l.strength * Mathf.Exp(-d * d));
        }
        foreach (var o in outflows)
        {
            float d = (at - o.at).magnitude / o.radius;
            if (d < 3f) g = Mathf.Max(g, Mathf.Exp(-d * d));
        }
        return g;
    }

    public float At(Vector2 at) => thin + Rich(at);
}
